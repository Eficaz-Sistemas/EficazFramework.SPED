namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Pedido de registro de evento (elemento raiz <c>pedRegEvento</c>, tipo <c>TCPedRegEvt</c>), assinado pelo autor
/// e enviado em POST /nfse/{chaveAcesso}/eventos.
/// </summary>
[XmlRoot("pedRegEvento", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
[XmlType("TCPedRegEvt", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class PedidoRegistroEvento : NFSeNacionalBase, IXmlSpedDocument
{
    private InformacoesPedidoRegistroEvento? _infPedReg;
    private XmlElement? _signature;
    private string? _versao = "1.02";

    /// <summary>Informações do pedido.</summary>
    [XmlElement("infPedReg")]
    public InformacoesPedidoRegistroEvento? InfPedReg
    {
        get => _infPedReg;
        set { _infPedReg = value; OnPropertyChanged(); }
    }

    /// <summary>Assinatura XML do autor (opcional no leiaute; exigida no envio).</summary>
    [XmlElement("Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public XmlElement? Signature
    {
        get => _signature;
        set { _signature = value; OnPropertyChanged(); }
    }

    /// <summary>Versão do leiaute (atributo obrigatório).</summary>
    [XmlAttribute("versao")]
    public string? versao
    {
        get => _versao;
        set { _versao = value; OnPropertyChanged(); }
    }

    public XmlDocumentType DocumentType => XmlDocumentType.NFS_e_Nacional_PedidoEvento;
    public DateTime? DataEmissao => InfPedReg?.DataHoraEvento?.DateTime;
    public string Chave => InfPedReg?.Id ?? string.Empty;

    /// <summary>
    /// Quando <c>true</c> (padrão), <see cref="Serialize"/> ajusta o XML não assinado ao XSD 1.02 (ordem, decimais, opcionais vazios).
    /// </summary>
    [XmlIgnore]
    public bool NormalizarAoSerializar { get; set; } = true;

    private static XmlSerializer sSerializer = null!;
    private static XmlSerializer Serializer
    {
        get
        {
            sSerializer ??= new XmlSerializer(typeof(PedidoRegistroEvento));
            return sSerializer;
        }
    }

    /// <summary>Serializa a instância atual em uma string XML.</summary>
    public virtual string Serialize() =>
        NFSeNacionalXml.Normalizar(NFSeNacionalXml.Serialize(Serializer, this), NormalizarAoSerializar, Signature is not null);

    public static bool CanDeserialize(string xml, ref PedidoRegistroEvento obj, ref Exception exception)
    {
        exception = null!;
        obj = default!;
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

    public static bool CanDeserialize(string xml, ref PedidoRegistroEvento obj)
    {
        Exception exception = null!;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static PedidoRegistroEvento Deserialize(string xml) => NFSeNacionalXml.Deserialize<PedidoRegistroEvento>(Serializer, xml);

    public static PedidoRegistroEvento Deserialize(System.IO.Stream s) => Deserialize(NFSeNacionalXml.Read(s, closeStream: false));

    /// <summary>Grava o XML no stream informado (o stream é fechado ao final, como nos demais documentos).</summary>
    public virtual void SaveTo(System.IO.Stream target) => NFSeNacionalXml.SaveTo(target, Serialize());

    /// <summary>Grava o XML no stream informado (o stream é fechado ao final, como nos demais documentos).</summary>
    public virtual Task SaveToAsync(System.IO.Stream target) => NFSeNacionalXml.SaveToAsync(target, Serialize());

    public static PedidoRegistroEvento LoadFrom(System.IO.Stream source) => Deserialize(NFSeNacionalXml.Read(source, closeStream: true));

    public static async Task<PedidoRegistroEvento> LoadFromAsync(System.IO.Stream source, bool close_stream = true) =>
        Deserialize(await NFSeNacionalXml.ReadAsync(source, close_stream));
}

/// <summary>
/// Informações do pedido de registro de evento (tipo <c>TCInfPedReg</c>).
/// </summary>
[XmlType("TCInfPedReg", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InformacoesPedidoRegistroEvento : NFSeNacionalBase
{
    private string? _id;
    private Ambiente _tpAmb;
    private string? _verAplic;
    private DateTimeOffset? _dhEvento;
    private string? _cnpjAutor;
    private string? _cpfAutor;
    private string? _chNFSe;
    private DetalheEventoNfse? _detalhe;

    /// <summary>Identificador do pedido: <c>PRE</c> + chave de acesso (50) + código do evento (6) — TSIdPedRegEvt.</summary>
    [XmlAttribute("Id")]
    public string? Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(); }
    }

    /// <summary>Ambiente: 1 - Produção; 2 - Homologação.</summary>
    [XmlElement("tpAmb")]
    public Ambiente TipoAmbiente
    {
        get => _tpAmb;
        set { _tpAmb = value; OnPropertyChanged(); }
    }

    /// <summary>Versão do aplicativo que gerou o pedido (1 a 20 caracteres).</summary>
    [XmlElement("verAplic")]
    public string? VersaoAplicativo
    {
        get => _verAplic;
        set { _verAplic = value; OnPropertyChanged(); }
    }

    /// <summary>Data/hora do evento (AAAA-MM-DDThh:mm:ssTZD, sem frações de segundo).</summary>
    [XmlElement("dhEvento")]
    public DateTimeOffset? DataHoraEvento
    {
        get => _dhEvento;
        set { _dhEvento = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeDataHoraEvento() => DataHoraEvento.HasValue;

    /// <summary>CNPJ do autor do evento (preencher este ou <see cref="CPFAutor"/>).</summary>
    [XmlElement("CNPJAutor")]
    public string? CNPJAutor
    {
        get => _cnpjAutor;
        set { _cnpjAutor = value; OnPropertyChanged(); }
    }

    /// <summary>CPF do autor do evento (preencher este ou <see cref="CNPJAutor"/>).</summary>
    [XmlElement("CPFAutor")]
    public string? CPFAutor
    {
        get => _cpfAutor;
        set { _cpfAutor = value; OnPropertyChanged(); }
    }

    /// <summary>Chave de acesso da NFS-e (50 dígitos).</summary>
    [XmlElement("chNFSe")]
    public string? ChaveAcesso
    {
        get => _chNFSe;
        set { _chNFSe = value; OnPropertyChanged(); }
    }

    /// <summary>Grupo específico do evento (escolha entre os 16 tipos do leiaute).</summary>
    [XmlElement("e101101", typeof(EventoCancelamento))]
    [XmlElement("e105102", typeof(EventoCancelamentoSubstituicao))]
    [XmlElement("e101103", typeof(EventoSolicitacaoAnaliseFiscal))]
    [XmlElement("e105104", typeof(EventoCancelamentoDeferido))]
    [XmlElement("e105105", typeof(EventoCancelamentoIndeferido))]
    [XmlElement("e202201", typeof(EventoConfirmacaoPrestador))]
    [XmlElement("e203202", typeof(EventoConfirmacaoTomador))]
    [XmlElement("e204203", typeof(EventoConfirmacaoIntermediario))]
    [XmlElement("e205204", typeof(EventoConfirmacaoTacita))]
    [XmlElement("e202205", typeof(EventoRejeicaoPrestador))]
    [XmlElement("e203206", typeof(EventoRejeicaoTomador))]
    [XmlElement("e204207", typeof(EventoRejeicaoIntermediario))]
    [XmlElement("e205208", typeof(EventoAnulacaoRejeicao))]
    [XmlElement("e305101", typeof(EventoCancelamentoOficio))]
    [XmlElement("e305102", typeof(EventoBloqueioOficio))]
    [XmlElement("e305103", typeof(EventoDesbloqueioOficio))]
    public DetalheEventoNfse? Detalhe
    {
        get => _detalhe;
        set { _detalhe = value; OnPropertyChanged(); }
    }

    /// <summary>Tipo do evento, conforme o grupo em <see cref="Detalhe"/>.</summary>
    [XmlIgnore]
    public TipoEventoNfse? TipoEvento => Detalhe?.Tipo;
}
