using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo DPS (`DeclaracaoPrestacaoServico`).
/// </summary>
[XmlRoot("DPS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
[XmlType("TCDPS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class DeclaracaoPrestacaoServico : NFSeNacionalBase, IXmlSpedDocument
{
    private InformacoesDps? _infDPS;
    private XmlElement? _signature;
    private string? _versao = "1.02";

    /// <summary>
    /// Informações da DPS.
    /// </summary>
    [XmlElement("infDPS")]
    public InformacoesDps? InfDPS
    {
        get => _infDPS;
        set { _infDPS = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Assinatura XML (opcional).
    /// </summary>
    [XmlElement("Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public XmlElement? Signature
    {
        get => _signature;
        set { _signature = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Versão do documento (atributo obrigatório).
    /// </summary>
    [XmlAttribute("versao")]
    public string? versao
    {
        get => _versao;
        set { _versao = value; OnPropertyChanged(); }
    }

    public XmlDocumentType DocumentType => XmlDocumentType.NFS_e_Nacional_DPS;
    public DateTime? DataEmissao => InfDPS?.DataHoraEmissao?.DateTime;
    public string Chave => InfDPS?.Id ?? string.Empty;

    /// <summary>
    /// Quando <c>true</c> (padrão), <see cref="Serialize"/> ajusta o XML não assinado ao XSD 1.02 (ordem, decimais, opcionais vazios).
    /// </summary>
    [XmlIgnore]
    public bool NormalizarAoSerializar { get; set; } = true;

    /// <summary>
    /// Versão do leiaute do XML lido quando anterior à 1.02 ("1.00"/"1.01"); <c>null</c> se já estava na 1.02 ou se o objeto foi criado em código.
    /// Documentos 1.01 são convertidos para a forma 1.02 na leitura e, ao serem serializados, saem como 1.02.
    /// </summary>
    [XmlIgnore]
    public string? VersaoOriginal { get; private set; }

    private static XmlSerializer sSerializer = null!;
    private static XmlSerializer Serializer
    {
        get
        {
            sSerializer ??= new XmlSerializer(typeof(DeclaracaoPrestacaoServico));
            return sSerializer;
        }
    }

    /// <summary>
    /// Serializa a instância atual da DPS em uma string XML.
    /// </summary>
    public virtual string Serialize()
    {
        System.IO.StreamReader streamReader = null!;
        System.IO.MemoryStream memoryStream = null!;
        try
        {
            memoryStream = new System.IO.MemoryStream();
            Serializer.Serialize(memoryStream, this);
            memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
            streamReader = new System.IO.StreamReader(memoryStream);
            return NFSeNacionalXml.Normalizar(streamReader.ReadToEnd(), NormalizarAoSerializar, Signature is not null);
        }
        finally
        {
            streamReader?.Dispose();
            memoryStream?.Dispose();
        }
    }

    public static bool CanDeserialize(string xml, ref DeclaracaoPrestacaoServico obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = Deserialize(xml);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanDeserialize(string xml, ref DeclaracaoPrestacaoServico obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static DeclaracaoPrestacaoServico Deserialize(string xml)
    {
        // Leiautes 1.00/1.01 são aceitos somente para leitura: convertidos para a forma 1.02 antes de desserializar.
        xml = NFSeV101Upgrader.Upgrade(xml, out var versaoOriginal);
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        var obj = (DeclaracaoPrestacaoServico)Serializer.Deserialize(xmlReader)!;
        obj.VersaoOriginal = versaoOriginal;
        return obj;
    }

    public static DeclaracaoPrestacaoServico Deserialize(System.IO.Stream s) => Deserialize(NFSeNacionalXml.Read(s, closeStream: false));

    /// <summary>Grava o XML da DPS no stream informado (o stream é fechado ao final, como nos demais documentos).</summary>
    public virtual void SaveTo(System.IO.Stream target) => NFSeNacionalXml.SaveTo(target, Serialize());

    /// <summary>Grava o XML da DPS no stream informado (o stream é fechado ao final, como nos demais documentos).</summary>
    public virtual Task SaveToAsync(System.IO.Stream target) => NFSeNacionalXml.SaveToAsync(target, Serialize());

    public static DeclaracaoPrestacaoServico LoadFrom(System.IO.Stream source) => Deserialize(NFSeNacionalXml.Read(source, closeStream: true));

    public static async Task<DeclaracaoPrestacaoServico> LoadFromAsync(System.IO.Stream source, bool close_stream = true) =>
        Deserialize(await NFSeNacionalXml.ReadAsync(source, close_stream));
}

/// <summary>
/// Tipo complexo para informações da DPS (`InformacoesDps`).
/// </summary>
[XmlType("TCInfDPS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InformacoesDps : NFSeNacionalBase
{
    private string? _finNFSe = "0";
    private string? _indDest = "0";
    private TCRTCInfoDest? _dest;
    private Ambiente _tpAmb;
    private DateTimeOffset? _dhEmi;
    private string? _verAplic;
    private string? _serie;
    private long _nDPS;
    private string? _dCompet;
    private EmitenteDps _tpEmit;
    private string? _cMotivoEmisTI;
    private string? _chNFSeRej;
    private string? _cLocEmi;
    private TCSubstituicao? _subst;
    private InfoDpsPrestador? _prest;
    private InfoDpsTomadorOuIntermediario? _toma;
    private InfoDpsTomadorOuIntermediario? _interm;
    private Servico? _serv;
    private TotalValores? _valores;
    private TotalIBsCbs? _iBSCBS;
    private string? _id;

    /// <summary>
    /// Identificação do Ambiente: 1 - Produção; 2 - Homologação.
    /// </summary>
    [XmlElement("tpAmb")]
    public Ambiente Ambiente
    {
        get => _tpAmb;
        set { _tpAmb = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Data e hora da emissão do DPS (UTC).
    /// </summary>
    [XmlElement("dhEmi")]
    public DateTimeOffset? DataHoraEmissao
    {
        get => _dhEmi;
        set { _dhEmi = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeDataHoraEmissao() => DataHoraEmissao.HasValue;

    /// <summary>
    /// Versão do aplicativo que gerou o DPS.
    /// </summary>
    [XmlElement("verAplic")]
    public string? VersaoAplicativo
    {
        get => _verAplic;
        set { _verAplic = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Número do equipamento emissor do DPS ou série do DPS.
    /// </summary>
    [XmlElement("serie")]
    public string? Serie
    {
        get => _serie;
        set { _serie = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Número do DPS.
    /// </summary>
    [XmlElement("nDPS")]
    public long Numero
    {
        get => _nDPS;
        set { _nDPS = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Data em que se iniciou a prestação do serviço (AAAA-MM-DD).
    /// </summary>
    [XmlElement("dCompet")]
    public string? Competencia
    {
        get => _dCompet;
        set { _dCompet = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Emitente da DPS: 1 - Prestador; 2 - Tomador; 3 - Intermediário.
    /// </summary>
    [XmlElement("tpEmit")]
    public EmitenteDps TipoEmitente
    {
        get => _tpEmit;
        set { _tpEmit = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Motivo da Emissão da DPS pelo Tomador/Intermediário - opcional.
    /// </summary>
    [XmlElement("cMotivoEmisTI")]
    public string? cMotivoEmisTI
    {
        get => _cMotivoEmisTI;
        set { _cMotivoEmisTI = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Chave de Acesso da NFS-e rejeitada pelo Tomador/Intermediário - opcional.
    /// </summary>
    [XmlElement("chNFSeRej")]
    public string? chNFSeRej
    {
        get => _chNFSeRej;
        set { _chNFSeRej = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Código do município emissor do DPS (IBGE).
    /// </summary>
    [XmlElement("cLocEmi")]
    public string? LocalEmissaoCodigo
    {
        get => _cLocEmi;
        set { _cLocEmi = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Dados da NFS-e a ser substituída - opcional.
    /// </summary>
    [XmlElement("subst")]
    public TCSubstituicao? subst
    {
        get => _subst;
        set { _subst = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações do DPS relativas ao Prestador de Serviços.
    /// </summary>
    [XmlElement("prest")]
    public InfoDpsPrestador? Prestador
    {
        get => _prest;
        set { _prest = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações do DPS relativas ao Tomador de Serviços - opcional.
    /// </summary>
    [XmlElement("toma")]
    public InfoDpsTomadorOuIntermediario? Tomador
    {
        get => _toma;
        set { _toma = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações do DPS relativas ao Intermediário de Serviços - opcional.
    /// </summary>
    [XmlElement("interm")]
    public InfoDpsTomadorOuIntermediario? interm
    {
        get => _interm;
        set { _interm = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações do DPS relativas ao Serviço Prestado.
    /// </summary>
    [XmlElement("serv")]
    public Servico? Servico
    {
        get => _serv;
        set { _serv = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações relativas a valores do serviço prestado.
    /// </summary>
    [XmlElement("valores")]
    public TotalValores? Valores
    {
        get => _valores;
        set { _valores = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações declaradas pelo emitente referentes ao IBS e à CBS - opcional.
    /// </summary>
    [XmlElement("IBSCBS")]
    public TotalIBsCbs? IBSCBS
    {
        get => _iBSCBS;
        set { _iBSCBS = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Identificador do elemento (atributo Id) - obrigatório.
    /// </summary>
    [XmlAttribute("Id")]
    public string? Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(); }
    }


    /// <summary>Indicador da finalidade da emissão de NFS-e (v1.02: movido do grupo IBSCBS para infDPS).</summary>
    [XmlElement("finNFSe")]
    public string? finNFSe
    {
        get => _finNFSe;
        set { _finNFSe = value; OnPropertyChanged(); }
    }

    /// <summary>Indicador a respeito do destinatário dos serviços (v1.02: movido do grupo IBSCBS para infDPS).</summary>
    [XmlElement("indDest")]
    public string? indDest
    {
        get => _indDest;
        set { _indDest = value; OnPropertyChanged(); }
    }

    /// <summary>Informações do destinatário (v1.02: movido do grupo IBSCBS para infDPS).</summary>
    [XmlElement("dest")]
    public TCRTCInfoDest? dest
    {
        get => _dest;
        set { _dest = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para informações de substituição de NFS-e (`TCSubstituicao`).
/// </summary>
[XmlType("TCSubstituicao", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCSubstituicao : NFSeNacionalBase
{
    private string? _chSubstda;
    private string? _cMotivo;
    private string? _xMotivo;

    /// <summary>
    /// Chave de acesso da NFS-e a ser substituída.
    /// </summary>
    [XmlElement("chSubstda")]
    public string? chSubstda
    {
        get => _chSubstda;
        set { _chSubstda = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Código de justificativa para substituição de NFS-e.
    /// </summary>
    [XmlElement("cMotivo")]
    public string? cMotivo
    {
        get => _cMotivo;
        set { _cMotivo = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Descrição do motivo da substituição da NFS-e - opcional.
    /// </summary>
    [XmlElement("xMotivo")]
    public string? xMotivo
    {
        get => _xMotivo;
        set { _xMotivo = value; OnPropertyChanged(); }
    }
}
