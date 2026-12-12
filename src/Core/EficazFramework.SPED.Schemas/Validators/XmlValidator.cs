using EficazFramework.SPED.Schemas;
using System.Xml.Schema;

namespace EficazFramework.SPED.Validators;

/// <summary>
/// Validador fluente de XML contra os schemas XSD oficiais (embutidos) da NF-e e serviços relacionados.
/// </summary>
/// <example>
/// <code>
/// var resultado = XmlValidator.Create()
///     .ForNFe()
///     .AllowUnsigned()
///     .Validate(xml);
/// if (!resultado.IsValid) foreach (var erro in resultado) Console.WriteLine(erro);
/// </code>
/// </example>
public sealed class XmlValidator
{
    private const string NfeNs = "http://www.portalfiscal.inf.br/nfe";
    private const string DsNs = "http://www.w3.org/2000/09/xmldsig#";

    private XmlSchemaSet? _schemas;
    private bool _validateEventDetails;
    private bool _eventDetailsAbi;
    private bool _allowUnsigned;
    private bool _ignoreWarnings;

    private XmlValidator() { }

    /// <summary>Conjunto de schemas compilados do perfil selecionado (<c>null</c> se nenhum).</summary>
    public XmlSchemaSet? Schemas => _schemas;

    /// <summary>Cria um novo validador (sem schema selecionado).</summary>
    public static XmlValidator Create() => new();

    #region Seleção de schema

    /// <summary>NF-e/NFC-e 4.00: elementos <c>NFe</c>, <c>nfeProc</c>, <c>enviNFe</c> e <c>retEnviNFe</c>.</summary>
    public XmlValidator ForNFe()
    {
        _schemas = XmlSchemaCatalog.Get("nfe", NFeSchemaPackages.Leiaute, ["nfe_v4.00.xsd"], NFeWrapperXsd);
        _validateEventDetails = false;
        return this;
    }

    /// <summary>
    /// Eventos da NF-e: elementos <c>envEvento</c>, <c>retEnvEvento</c> e <c>procEventoNFe</c>; o conteúdo de cada
    /// <c>detEvento</c> é validado contra o XSD específico do <c>tpEvento</c> (quando embutido).
    /// </summary>
    public XmlValidator ForEvento()
    {
        _schemas = XmlSchemaCatalog.Get("evento", NFeSchemaPackages.EventoEnvelope,
            ["envEvento_v1.00.xsd", "retEnvEvento_v1.00.xsd", "procEventoNFe_v1.00.xsd"], EventoWrapperXsd);
        _validateEventDetails = true;
        _eventDetailsAbi = false;
        return this;
    }

    /// <summary>Inutilização: <c>inutNFe</c>, <c>retInutNFe</c> e <c>ProcInutNFe</c>.</summary>
    public XmlValidator ForInutilizacao()
    {
        _schemas = XmlSchemaCatalog.Get("inut", NFeSchemaPackages.Servicos, ["procInutNFe_v4.00.xsd"], InutWrapperXsd);
        _validateEventDetails = false;
        return this;
    }

    /// <summary>Consulta situação da NF-e 4.00: <c>consSitNFe</c> e <c>retConsSitNFe</c>.</summary>
    public XmlValidator ForConsultaSituacao() =>
        ForPackage(NFeSchemaPackages.Servicos, "consSitNFe_v4.00.xsd", "retConsSitNFe_v4.00.xsd");

    /// <summary>Consulta cadastro de contribuintes v2.00: <c>ConsCad</c> e <c>retConsCad</c>.</summary>
    public XmlValidator ForConsultaCadastro() =>
        ForPackage(NFeSchemaPackages.ConsultaCadastro, "consCad_v2.00.xsd", "retConsCad_v2.00.xsd");

    /// <summary>Distribuição DF-e v1.04: <c>distDFeInt</c>, <c>retDistDFeInt</c>, <c>resNFe</c> e <c>resEvento</c>.</summary>
    public XmlValidator ForDistDFe() =>
        ForPackage(NFeSchemaPackages.DistribuicaoDFe,
            "distDFeInt_v1.01.xsd", "retDistDFeInt_v1.01.xsd", "resNFe_v1.01.xsd", "resEvento_v1.01.xsd");

    /// <summary>Consulta GTIN v1.00: <c>consGTIN</c> e <c>retConsGTIN</c>.</summary>
    public XmlValidator ForConsultaGtin() =>
        ForPackage(NFeSchemaPackages.ConsultaGtin, "consGTIN_v1.00.xsd", "retConsGTIN_v1.00.xsd");

    /// <summary>
    /// Qualquer pacote embutido (<c>XSD/NFe/&lt;package&gt;/&lt;arquivo&gt;</c>), informando os XSDs raiz;
    /// includes/imports são resolvidos dentro do mesmo pacote.
    /// </summary>
    public XmlValidator ForPackage(string package, params string[] files)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(package);
        if (files is null || files.Length == 0)
            throw new ArgumentException("Informe ao menos um XSD.", nameof(files));
        _schemas = XmlSchemaCatalog.Get($"pkg:{package}|{string.Join('|', files)}", package, files);
        _validateEventDetails = false;
        return this;
    }

    /// <summary>
    /// Schema próprio, em disco (includes/imports resolvidos relativamente ao arquivo).
    /// Não é cacheado: use para schemas fora do pacote embutido.
    /// </summary>
    public XmlValidator ForSchemaFile(string xsdPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(xsdPath);
        var set = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = new XmlUrlResolver() };
        using (var reader = XmlReader.Create(xsdPath, settings))
            set.Add(null, reader);
        set.Compile();
        _schemas = set;
        _validateEventDetails = false;
        return this;
    }


    #region NFS-e Nacional (leiaute 1.02)

    /// <summary>NFS-e Nacional 1.02: elemento <c>NFSe</c> (NFS-e gerada pela Sefin/ADN).</summary>
    public XmlValidator ForNfse() => NfseNacional();

    /// <summary>NFS-e Nacional 1.02: elemento <c>DPS</c> (Declaração de Prestação de Serviços).</summary>
    public XmlValidator ForDps() => NfseNacional();

    /// <summary>NFS-e Nacional 1.02: elemento <c>pedRegEvento</c> (pedido de registro de evento).</summary>
    public XmlValidator ForPedidoRegistroEvento() => NfseNacional();

    /// <summary>NFS-e Nacional 1.02: elemento <c>evento</c> (evento registrado).</summary>
    public XmlValidator ForEventoNfse() => NfseNacional();

    /// <summary>NFS-e Nacional: Cadastro Nacional de Contribuintes (<c>CNC</c>).</summary>
    public XmlValidator ForCnc()
    {
        _schemas = XmlSchemaCatalog.Get("nfse-cnc", NFSeSchemaPackages.Leiaute, ["CNC_v1.00.xsd"], null, XmlSchemaCatalog.RootNfse);
        _validateEventDetails = false;
        return this;
    }

    // DPS, NFSe, pedRegEvento e evento compartilham namespace e tipos: um único conjunto compilado atende a todos.
    private XmlValidator NfseNacional()
    {
        _schemas = XmlSchemaCatalog.Get("nfse", NFSeSchemaPackages.Leiaute,
            ["DPS_v1.02.xsd", "NFSe_v1.02.xsd", "pedRegEvento_v1.02.xsd", "evento_v1.02.xsd"], null, XmlSchemaCatalog.RootNfse);
        _validateEventDetails = false;
        return this;
    }

    #endregion
    #endregion

    #region NFe-ABI

    /// <summary>NFe-ABI 1.00 (modelo 77): elementos <c>NFeABI</c>, <c>nfeabiProc</c> e <c>retNFeABI</c>.</summary>
    public XmlValidator ForNFeABI() =>
        ForAbi("abi", "procNFeABI_v1.00.xsd", "retNFeABI_v1.00.xsd");

    /// <summary>
    /// Eventos da NFe-ABI: <c>evento</c>, <c>procEventoNFeABI</c> e <c>retEventoNFeABI</c>; o conteúdo de cada
    /// <c>detEvento</c> é validado contra o XSD específico do <c>tpEvento</c> (110111, 112310, 112320, 211310).
    /// </summary>
    public XmlValidator ForNFeABIEvento()
    {
        ForAbi("abi-evento", "eventoNFeABI_v1.00.xsd", "procEventoNFeABI_v1.00.xsd", "retEventoNFeABI_v1.00.xsd");
        _validateEventDetails = true;
        _eventDetailsAbi = true;
        return this;
    }

    /// <summary>Consulta situação da NFe-ABI: <c>consSitNFeABI</c> e <c>retConsSitNFeABI</c>.</summary>
    public XmlValidator ForNFeABIConsultaSituacao() =>
        ForAbi("abi-cons", "consSitNFeABI_v1.00.xsd", "retConsSitNFeABI_v1.00.xsd");

    /// <summary>Status do serviço da NFe-ABI: <c>consStatServNFeABI</c> e <c>retConsStatServNFeABI</c>.</summary>
    public XmlValidator ForNFeABIStatusServico() =>
        ForAbi("abi-status", "consStatServNFeABI_v1.00.xsd", "retConsStatServNFeABI_v1.00.xsd");

    private XmlValidator ForAbi(string key, params string[] files)
    {
        _schemas = XmlSchemaCatalog.Get(key, NFeABISchemaPackages.Leiaute, files, null, XmlSchemaCatalog.RootAbi);
        _validateEventDetails = false;
        _eventDetailsAbi = false;
        return this;
    }

    #endregion

    #region Opções

    /// <summary>
    /// Aceita documentos ainda sem assinatura (rascunho antes de assinar): insere uma assinatura fictícia
    /// estruturalmente válida em <c>NFe</c>, <c>evento</c>, <c>inutNFe</c>, <c>NFSe</c>, <c>DPS</c> e <c>pedRegEvento</c> que não tenham <c>Signature</c>.
    /// </summary>
    public XmlValidator AllowUnsigned(bool allow = true)
    {
        _allowUnsigned = allow;
        return this;
    }

    /// <summary>Não reporta avisos (por exemplo, schema de <c>detEvento</c> não embutido).</summary>
    public XmlValidator IgnoreWarnings(bool ignore = true)
    {
        _ignoreWarnings = ignore;
        return this;
    }

    #endregion

    #region Normalização

    /// <summary>
    /// Retorna uma cópia do documento ajustada ao schema selecionado: ordem dos elementos conforme o XSD, decimais
    /// com a escala do tipo, remoção de elementos vazios, <c>xsi:nil</c> e elementos não declarados, e quebras de
    /// linha/tabulação trocadas por espaço. Use antes de assinar/transmitir XML gerado pelas classes do pacote.
    /// </summary>
    public XDocument Normalize(XDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (_schemas is null)
            throw new InvalidOperationException("Selecione o schema antes de normalizar (ForNFe, ForEvento, ForPackage...).");
        var copia = new XDocument(document);
        XmlNormalizer.Normalizar(copia, _schemas);
        return copia;
    }

    /// <summary>Normaliza o texto XML (ver <see cref="Normalize(XDocument)"/>); preserva a declaração XML, se houver.</summary>
    public string Normalize(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        if (xml.Length > 0 && xml[0] == '﻿')
            xml = xml[1..];
        var doc = Normalize(XDocument.Parse(xml));
        var declaracao = xml.TrimStart().StartsWith("<?xml", StringComparison.Ordinal) ? doc.Declaration ?? new XDeclaration("1.0", "utf-8", null) : null;
        var corpo = doc.ToString(SaveOptions.DisableFormatting);
        return declaracao is null ? corpo : declaracao + corpo;
    }

    #endregion

    #region Validação

    /// <summary>Valida o texto XML.</summary>
    public XmlValidationResult Validate(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        if (xml.Length > 0 && xml[0] == '﻿')
            xml = xml[1..];
        using var reader = XmlReader.Create(new StringReader(xml), LeituraSegura);
        return Validate(reader);
    }

    /// <summary>Valida o XML de um fluxo.</summary>
    public XmlValidationResult Validate(Stream xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        using var reader = XmlReader.Create(xml, LeituraSegura);
        return Validate(reader);
    }

    /// <summary>Serializa e valida um documento (ex.: <c>NFe</c>, <c>ProcessoNFe</c>).</summary>
    public XmlValidationResult Validate(IXmlSpedDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Validate(document.Serialize());
    }

    /// <summary>Valida um <see cref="XDocument"/> (não é alterado).</summary>
    public XmlValidationResult Validate(XDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return ValidarDocumento(new XDocument(document));
    }

    public Task<XmlValidationResult> ValidateAsync(string xml, CancellationToken cancellationToken = default) =>
        Task.Run(() => Validate(xml), cancellationToken);

    public Task<XmlValidationResult> ValidateAsync(Stream xml, CancellationToken cancellationToken = default) =>
        Task.Run(() => Validate(xml), cancellationToken);

    public Task<XmlValidationResult> ValidateAsync(IXmlSpedDocument document, CancellationToken cancellationToken = default) =>
        Task.Run(() => Validate(document), cancellationToken);

    private static XmlReaderSettings LeituraSegura => new() { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };

    private XmlValidationResult Validate(XmlReader reader)
    {
        XDocument doc;
        try
        {
            doc = XDocument.Load(reader, LoadOptions.SetLineInfo);
        }
        catch (XmlException ex)
        {
            return new XmlValidationResult([new XmlValidationError(XmlSeverityType.Error, $"XML malformado: {ex.Message}", ex.LineNumber, ex.LinePosition, null)]);
        }
        return ValidarDocumento(doc);
    }

    private XmlValidationResult ValidarDocumento(XDocument doc)
    {
        if (_schemas is null)
            throw new InvalidOperationException("Selecione o schema antes de validar (ForNFe, ForEvento, ForPackage...).");

        var itens = new List<XmlValidationError>();
        if (_allowUnsigned)
            InserirAssinaturasFicticias(doc);

        doc.Validate(_schemas, (_, e) => Registrar(itens, e));

        if (_validateEventDetails)
            ValidarDetalhesDeEvento(doc, itens, _eventDetailsAbi);

        if (_ignoreWarnings)
            itens.RemoveAll(i => i.Severity == XmlSeverityType.Warning);
        return new XmlValidationResult(itens);
    }

    private static void Registrar(List<XmlValidationError> itens, ValidationEventArgs e)
    {
        var origem = (e.Exception as XmlSchemaValidationException)?.SourceObject as XObject;
        var elemento = origem as XElement ?? (origem as XAttribute)?.Parent;
        var info = (origem as IXmlLineInfo) ?? (elemento as IXmlLineInfo);
        var linha = info is { } li && li.HasLineInfo() ? li.LineNumber : (e.Exception?.LineNumber ?? 0);
        var coluna = info is { } lc && lc.HasLineInfo() ? lc.LinePosition : (e.Exception?.LinePosition ?? 0);
        var caminho = Caminho(origem);
        itens.Add(new XmlValidationError(e.Severity, e.Message, linha, coluna, caminho));
    }

    private static string? Caminho(XObject? obj)
    {
        var atributo = obj as XAttribute;
        var elemento = obj as XElement ?? atributo?.Parent;
        if (elemento is null)
            return null;
        var partes = new Stack<string>();
        for (var atual = elemento; atual is not null; atual = atual.Parent)
        {
            var nome = atual.Name.LocalName;
            if (atual.Parent is { } pai)
            {
                var irmaos = pai.Elements(atual.Name).ToList();
                if (irmaos.Count > 1)
                    nome += $"[{irmaos.IndexOf(atual) + 1}]";
            }
            partes.Push(nome);
        }
        var caminho = "/" + string.Join('/', partes);
        return atributo is null ? caminho : $"{caminho}/@{atributo.Name.LocalName}";
    }

    #endregion

    #region Eventos (detEvento)

    private static void ValidarDetalhesDeEvento(XDocument doc, List<XmlValidationError> itens, bool abi = false)
    {
        foreach (var det in doc.Descendants().Where(e => e.Name.LocalName == "detEvento").ToList())
        {
            var tpEvento = det.Parent?.Elements().FirstOrDefault(e => e.Name.LocalName == "tpEvento")?.Value.Trim();
            if (string.IsNullOrEmpty(tpEvento))
                continue;

            var set = abi ? XmlSchemaCatalog.GetDetalheEventoAbi(tpEvento) : XmlSchemaCatalog.GetDetalheEvento(tpEvento);
            var info = (IXmlLineInfo)det;
            if (set is null)
            {
                itens.Add(new XmlValidationError(XmlSeverityType.Warning,
                    $"Schema do detEvento do evento {tpEvento} não está embutido; conteúdo não validado.",
                    info.HasLineInfo() ? info.LineNumber : 0, info.HasLineInfo() ? info.LinePosition : 0, Caminho(det)));
                continue;
            }

            // NFe: o XSD do evento declara o próprio detEvento; NFe-ABI: declara o elemento filho (ex.: evCancNFeABI)
            var alvo = abi ? det.Elements().FirstOrDefault() : det;
            var esperado = abi ? XmlSchemaCatalog.GetElementoDetalheEventoAbi(tpEvento) : null;
            if (alvo is null || (esperado is not null && alvo.Name.LocalName != esperado))
            {
                itens.Add(new XmlValidationError(XmlSeverityType.Error,
                    $"O detEvento do evento {tpEvento} deve conter o elemento {esperado}.",
                    info.HasLineInfo() ? info.LineNumber : 0, info.HasLineInfo() ? info.LinePosition : 0, Caminho(det)));
                continue;
            }

            var raizAlvo = $"/{alvo.Name.LocalName}";
            var isolado = new XDocument(new XElement(alvo));
            isolado.Validate(set, (_, e) =>
            {
                var origem = (e.Exception as XmlSchemaValidationException)?.SourceObject as XObject;
                var elemento = origem as XElement ?? (origem as XAttribute)?.Parent;
                var relativo = elemento is null ? string.Empty : Caminho(origem)![raizAlvo.Length..];
                itens.Add(new XmlValidationError(e.Severity, e.Message,
                    info.HasLineInfo() ? info.LineNumber : 0, info.HasLineInfo() ? info.LinePosition : 0,
                    $"{Caminho(det)}{(abi ? raizAlvo : string.Empty)}{relativo}"));
            });
        }
    }

    #endregion

    #region Assinatura fictícia e schemas auxiliares

    // elemento assinado -> elemento pai que recebe a Signature
    private static readonly Dictionary<string, string> AssinadosPorPai = new()
    {
        ["infNFe"] = "NFe",
        ["infNFeABI"] = "NFeABI",
        ["infEvento"] = "evento",
        ["infInut"] = "inutNFe",
        ["infNFSe"] = "NFSe",
        ["infDPS"] = "DPS",
        ["infPedReg"] = "pedRegEvento",
    };

    private static void InserirAssinaturasFicticias(XDocument doc)
    {
        XNamespace nfe = NfeNs;
        XNamespace ds = DsNs;
        foreach (var inf in doc.Descendants().Where(e => AssinadosPorPai.ContainsKey(e.Name.LocalName)).ToList())
        {
            var pai = inf.Parent;
            if (pai is null || pai.Name.LocalName != AssinadosPorPai[inf.Name.LocalName] || pai.Element(ds + "Signature") is not null)
                continue;

            var id = (string?)inf.Attribute("Id") ?? "NFe00000000000000000000000000000000000000000000";
            pai.Add(new XElement(ds + "Signature",
                new XElement(ds + "SignedInfo",
                    new XElement(ds + "CanonicalizationMethod", new XAttribute("Algorithm", "http://www.w3.org/TR/2001/REC-xml-c14n-20010315")),
                    new XElement(ds + "SignatureMethod", new XAttribute("Algorithm", "http://www.w3.org/2000/09/xmldsig#rsa-sha1")),
                    new XElement(ds + "Reference", new XAttribute("URI", "#" + id),
                        new XElement(ds + "Transforms",
                            new XElement(ds + "Transform", new XAttribute("Algorithm", "http://www.w3.org/2000/09/xmldsig#enveloped-signature")),
                            new XElement(ds + "Transform", new XAttribute("Algorithm", "http://www.w3.org/TR/2001/REC-xml-c14n-20010315"))),
                        new XElement(ds + "DigestMethod", new XAttribute("Algorithm", "http://www.w3.org/2000/09/xmldsig#sha1")),
                        new XElement(ds + "DigestValue", Convert.ToBase64String(new byte[20])))),
                new XElement(ds + "SignatureValue", Convert.ToBase64String(new byte[256])),
                new XElement(ds + "KeyInfo",
                    new XElement(ds + "X509Data",
                        new XElement(ds + "X509Certificate", Convert.ToBase64String(new byte[16]))))));
        }
    }

    // O PL 010i não traz os XSDs raiz abaixo (apenas os tipos): declaramos os elementos globais correspondentes.
    private const string NFeWrapperXsd = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns="http://www.portalfiscal.inf.br/nfe"
                   targetNamespace="http://www.portalfiscal.inf.br/nfe" elementFormDefault="qualified">
          <xs:element name="nfeProc" type="TNfeProc"/>
          <xs:element name="enviNFe" type="TEnviNFe"/>
          <xs:element name="retEnviNFe" type="TRetEnviNFe"/>
        </xs:schema>
        """;

    private const string EventoWrapperXsd = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns="http://www.portalfiscal.inf.br/nfe"
                   targetNamespace="http://www.portalfiscal.inf.br/nfe" elementFormDefault="qualified">
          <xs:element name="evento" type="TEvento"/>
        </xs:schema>
        """;

    private const string InutWrapperXsd = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns="http://www.portalfiscal.inf.br/nfe"
                   targetNamespace="http://www.portalfiscal.inf.br/nfe" elementFormDefault="qualified">
          <xs:element name="inutNFe" type="TInutNFe"/>
          <xs:element name="retInutNFe" type="TRetInutNFe"/>
        </xs:schema>
        """;

    #endregion
}
