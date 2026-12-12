using EficazFramework.SPED.Extensions;
using EficazFramework.SPED.Services.Primitives;
using EficazFramework.SPED.Utilities.XML;

namespace EficazFramework.SPED.Services.NFeABI;

/// <summary>
/// Serviços (Web Services SOAP síncronos) da NFe-ABI - Nota Fiscal Eletrônica de Alienação de Bens Imóveis (modelo 77).
/// </summary>
public sealed class NFeABIService : SoapServiceBase
{
    private const string Namespace = "http://www.portalfiscal.inf.br/nfeabi";

    /// <summary>
    /// Transmite uma NFe-ABI para autorização (processamento síncrono, um documento por requisição).
    /// </summary>
    public async Task<Schemas.NFeABI.RetornoAutorizacaoNFeABI> AutorizaAsync(
        Schemas.NFeABI.NFeABI nfe,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Homologacao)
    {
        ArgumentNullException.ThrowIfNull(nfe);
        if (nfe.Chave?.Length != 44)
            throw new ArgumentException("A chave informada não é válida");

        //! o Serialize() já normaliza conforme o XSD (ordem, casas decimais, opcionais vazios)
        XmlDocument nfeXml = new() { PreserveWhitespace = true };
        nfeXml.LoadXml(nfe.Serialize().RemoveW3CNamespaces());
        return await AutorizaAsync(nfeXml, ambiente);
    }

    /// <summary>
    /// Transmite uma NFe-ABI já montada em XML (elemento raiz &lt;NFeABI&gt;). O <c>infNFeABI</c> é assinado caso ainda
    /// não haja &lt;Signature&gt;. O documento recebido é alterado (recebe a assinatura).
    /// </summary>
    public async Task<Schemas.NFeABI.RetornoAutorizacaoNFeABI> AutorizaAsync(
        XmlDocument nfe,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Homologacao)
    {
        ArgumentNullException.ThrowIfNull(nfe);

        //! validações iniciais:
        var inf = nfe.GetElementsByTagName("infNFeABI").Item(0) as XmlElement
            ?? throw new ArgumentException("O XML informado não contém o elemento infNFeABI.", nameof(nfe));
        var id = inf.GetAttribute("Id");
        var chave = id.StartsWith("NFeABI", StringComparison.Ordinal) ? id[6..] : id;
        if (chave.Length != 44)
            throw new ArgumentException("A chave informada não é válida");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");

        //! valida no XSD antes de assinar e chamar o WebService
        if (nfe.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#").Count == 0)
        {
            ValidaXmlAntesDoEnvio(nfe.OuterXml, v => v.ForNFeABI());
            Certificado.SignXml(nfe, "NFeABI", "infNFeABI", false, false);
        }

        //! execução:
        var request = new Contracts.nfeABIAutorizacaoRequest { nfeDadosMsg = nfe.DocumentElement };
        return await ExecuteAsync<SoapClients.NFeABIAutorizacaoSoapClient, Schemas.NFeABI.RetornoAutorizacaoNFeABI>(request, ambiente.ToString());
    }


    /// <summary>
    /// Consulta a situação atual de uma NFe-ABI pela chave de acesso.
    /// </summary>
    public async Task<Schemas.NFeABI.RetornoConsultaSituacaoNFeABI> ConsultaSituacaoAsync(
        string chave,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Homologacao)
    {
        if (chave?.Length != 44)
            throw new ArgumentException("A chave informada não é válida");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");

        var dados = new Schemas.NFeABI.PedidoConsultaSituacaoNFeABI { Ambiente = ambiente, Chave = chave };
        var request = new Contracts.nfeABIConsultaRequest { nfeDadosMsg = dados.SerializeToXMLDocument().DocumentElement };
        return await ExecuteAsync<SoapClients.NFeABIConsultaSoapClient, Schemas.NFeABI.RetornoConsultaSituacaoNFeABI>(request, ambiente.ToString());
    }


    /// <summary>
    /// Consulta a situação de funcionamento do serviço da NFe-ABI.
    /// </summary>
    public async Task<Schemas.NFeABI.RetornoConsultaStatusServicoNFeABI> ConsultaStatusServicoAsync(
        Schemas.NFe.OrgaoIBGE uf,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Homologacao)
    {
        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");

        var dados = new Schemas.NFeABI.PedidoConsultaStatusServicoNFeABI { Ambiente = ambiente, UF = uf };
        var request = new Contracts.nfeABIStatusServicoRequest { nfeDadosMsg = dados.SerializeToXMLDocument().DocumentElement };
        return await ExecuteAsync<SoapClients.NFeABIStatusServicoSoapClient, Schemas.NFeABI.RetornoConsultaStatusServicoNFeABI>(request, ambiente.ToString());
    }


    /// <summary>
    /// Envia um evento da NFe-ABI (cancelamento, pagamento de parcela, desfazimento da alienação ou apropriação de créditos individuais).
    /// </summary>
    /// <param name="cnpjCpf">CNPJ ou CPF do autor do evento</param>
    /// <param name="chave">Chave da NFe-ABI</param>
    /// <param name="tpEvento">Código do evento</param>
    /// <param name="detalhe">Conteúdo do evento (preencher a propriedade correspondente ao <paramref name="tpEvento"/>)</param>
    /// <param name="numeroSequencial">Número sequencial do evento (1 a 999)</param>
    public async Task<Schemas.NFeABI.RetornoEventoABI> EnvioEventoAsync(
        string cnpjCpf,
        string chave,
        Schemas.NFeABI.CodigoEventoABI tpEvento,
        Schemas.NFeABI.DetalheEventoABI detalhe,
        int numeroSequencial = 1,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Homologacao)
    {
        (Schemas.NFeABI.RetornoEventoABI retorno, _) = await EnvioEventoInternoAsync(cnpjCpf, chave, tpEvento, detalhe, numeroSequencial, ambiente);
        return retorno;
    }

    /// <summary>
    /// Cancela uma NFe-ABI autorizada (evento 110111) e, homologado o evento (cStat 135 ou 155), devolve também o
    /// <c>procEventoNFeABI</c>, que deve ser guardado junto da nota.
    /// </summary>
    public async Task<ResultadoCancelamentoNFeABI> CancelamentoAsync(
        string cnpjCpf,
        string chave,
        string protocolo,
        string justificativa,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Homologacao)
    {
        if (string.IsNullOrWhiteSpace(protocolo))
            throw new ArgumentException("Informe o protocolo de autorização da NFe-ABI.", nameof(protocolo));

        int tamanho = justificativa?.Trim().Length ?? 0;
        if (tamanho < 15 || tamanho > 255)
            throw new ArgumentException("A justificativa do cancelamento deve ter de 15 a 255 caracteres.", nameof(justificativa));

        var detalhe = new Schemas.NFeABI.DetalheEventoABI
        {
            Cancelamento = new() { Protocolo = protocolo.Trim(), Justificativa = justificativa.Trim() }
        };
        (Schemas.NFeABI.RetornoEventoABI retorno, XmlDocument eventoAssinado) =
            await EnvioEventoInternoAsync(cnpjCpf, chave, Schemas.NFeABI.CodigoEventoABI.Cancelamento, detalhe, 1, ambiente);

        string processo = retorno?.InformacaoEvento?.RetornoCodigo is "135" or "155"
            ? ProcessoEventoXml(eventoAssinado.OuterXml, retorno)
            : null;
        return new ResultadoCancelamentoNFeABI(retorno, processo);
    }

    /// <summary>
    /// Monta o <c>procEventoNFeABI</c> a partir do XML do evento assinado, como enviado, e do <c>retEventoNFeABI</c> devolvido.
    /// </summary>
    public static string ProcessoEventoXml(string eventoAssinado, Schemas.NFeABI.RetornoEventoABI retorno)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventoAssinado);
        ArgumentNullException.ThrowIfNull(retorno);

        XmlDocument doc = new() { PreserveWhitespace = true };
        XmlElement raiz = doc.CreateElement("procEventoNFeABI", Namespace);
        raiz.SetAttribute("versao", "1.00");
        doc.AppendChild(raiz);

        // o evento entra exatamente como foi assinado (qualquer alteração invalida a assinatura)
        XmlDocument evento = new() { PreserveWhitespace = true };
        evento.LoadXml(eventoAssinado);
        raiz.AppendChild(doc.ImportNode(evento.DocumentElement!, true));

        XmlDocument ret = new();
        ret.LoadXml(retorno.Serialize().RemoveW3CNamespaces());
        raiz.AppendChild(doc.ImportNode(ret.DocumentElement!, true));
        return doc.OuterXml;
    }

    private static string ValidaXmlAntesDoEnvio(string xml, Func<Validators.XmlValidator, Validators.XmlValidator> perfil)
    {
        // ainda sem Signature: a assinatura é aplicada logo após a validação
        var validator = perfil(Validators.XmlValidator.Create()).AllowUnsigned();
        xml = validator.Normalize(xml);
        var resultado = validator.Validate(xml);
        if (!resultado.IsValid)
            throw new System.Xml.Schema.XmlSchemaValidationException($"XML fora do schema oficial; nada foi enviado ao WebService:{Environment.NewLine}{resultado}");
        return xml;
    }

    private async Task<(Schemas.NFeABI.RetornoEventoABI Retorno, XmlDocument EventoAssinado)> EnvioEventoInternoAsync(
        string cnpjCpf,
        string chave,
        Schemas.NFeABI.CodigoEventoABI tpEvento,
        Schemas.NFeABI.DetalheEventoABI detalhe,
        int numeroSequencial,
        Schemas.NFe.Ambiente ambiente)
    {
        //! validações iniciais:
        if (chave?.Length != 44)
            throw new ArgumentException("A chave informada não é válida");
        ArgumentNullException.ThrowIfNull(detalhe);
        if (numeroSequencial is < 1 or > 999)
            throw new ArgumentOutOfRangeException(nameof(numeroSequencial), "O número sequencial do evento deve estar entre 1 e 999.");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");

        //! montagem dos argumentos:
        var uf = (Schemas.NFe.OrgaoIBGE)int.Parse(chave[..2]);
        var codigo = (int)tpEvento;

        Schemas.NFeABI.EventoNFeABI evento = new()
        {
            InformacaoEvento = new()
            {
                Id = $"ID{codigo}{chave}{numeroSequencial:000}",
                Orgao = uf,
                Ambiente = ambiente,
                CNPJ_CPF = cnpjCpf,
                AutorPersonalidadeJuridica = cnpjCpf.IsValidCNPJ() ? Schemas.NFeABI.PersonalidadeJuridicaABI.CNPJ : Schemas.NFeABI.PersonalidadeJuridicaABI.CPF,
                Chave = chave,
                DataHoraEvento = DateTime.Now,
                Codigo = tpEvento,
                NumeroSequencial = numeroSequencial,
                Detalhe = detalhe
            }
        };

        //! valida no XSD (envelope + detEvento) antes de assinar e chamar o WebService
        var eventoTexto = ValidaXmlAntesDoEnvio(evento.Serialize().RemoveW3CNamespaces(), v => v.ForNFeABIEvento());
        XmlDocument eventoXml = new() { PreserveWhitespace = true };
        eventoXml.LoadXml(eventoTexto);
        Certificado.SignXml(eventoXml, "evento", "infEvento", false, false);

        //! execução:
        var request = new Contracts.nfeABIRecepcaoEventoRequest { nfeDadosMsg = eventoXml.DocumentElement };
        var retorno = await ExecuteAsync<SoapClients.NFeABIRecepcaoEventoSoapClient, Schemas.NFeABI.RetornoEventoABI>(request, ambiente.ToString());
        return (retorno, eventoXml);
    }
}
