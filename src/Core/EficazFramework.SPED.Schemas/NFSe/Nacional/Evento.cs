namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Evento registrado em uma NFS-e (elemento raiz <c>evento</c>, tipo <c>TCEvento</c>): devolvido pela Sefin Nacional / ADN
/// com o pedido de registro (<see cref="PedidoRegistroEvento"/>) e a assinatura do ambiente gerador.
/// </summary>
[XmlRoot("evento", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
[XmlType("TCEvento", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoNfse : NFSeNacionalBase, IXmlSpedDocument
{
    private InformacoesEvento? _infEvento;
    private XmlElement? _signature;
    private string? _versao = "1.02";

    /// <summary>Informações do evento registrado.</summary>
    [XmlElement("infEvento")]
    public InformacoesEvento? InfEvento
    {
        get => _infEvento;
        set { _infEvento = value; OnPropertyChanged(); }
    }

    /// <summary>Assinatura XML (XML Digital Signature) do ambiente gerador.</summary>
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

    public XmlDocumentType DocumentType => XmlDocumentType.NFS_e_Nacional_Evento;
    public DateTime? DataEmissao => InfEvento?.DataHoraProcessamento?.DateTime;
    public string Chave => InfEvento?.Id ?? string.Empty;

    /// <summary>Chave de acesso da NFS-e à qual o evento está vinculado.</summary>
    [XmlIgnore]
    public string? ChaveAcesso =>
        InfEvento?.PedidoRegistroEvento?.InfPedReg?.ChaveAcesso
        ?? (InfEvento?.Id is { Length: >= 53 } id ? id.Substring(3, 50) : null);

    /// <summary>Tipo do evento (do grupo <c>eNNNNNN</c> do pedido; senão, do <c>Id</c>: EVT + chave(50) + código(6) + nº(3)).</summary>
    [XmlIgnore]
    public TipoEventoNfse? TipoEvento =>
        InfEvento?.PedidoRegistroEvento?.InfPedReg?.TipoEvento
        ?? (InfEvento?.Id is { Length: >= 59 } id && int.TryParse(id.AsSpan(53, 6), out var codigo) && Enum.IsDefined(typeof(TipoEventoNfse), codigo)
            ? (TipoEventoNfse)codigo
            : null);

    /// <summary>
    /// O evento deixa a NFS-e cancelada: cancelamento (101101), por substituição (105102),
    /// deferido por análise fiscal (105104) ou por ofício (305101).
    /// </summary>
    [XmlIgnore]
    public bool CancelaNfse => TipoEvento is TipoEventoNfse.Cancelamento
        or TipoEventoNfse.CancelamentoPorSubstituicao
        or TipoEventoNfse.CancelamentoDeferido
        or TipoEventoNfse.CancelamentoPorOficio;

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
            sSerializer ??= new XmlSerializer(typeof(EventoNfse));
            return sSerializer;
        }
    }

    /// <summary>Serializa a instância atual em uma string XML.</summary>
    public virtual string Serialize() =>
        NFSeNacionalXml.Normalizar(NFSeNacionalXml.Serialize(Serializer, this), NormalizarAoSerializar, Signature is not null);

    public static bool CanDeserialize(string xml, ref EventoNfse obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref EventoNfse obj)
    {
        Exception exception = null!;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static EventoNfse Deserialize(string xml) => NFSeNacionalXml.Deserialize<EventoNfse>(Serializer, xml);

    public static EventoNfse Deserialize(System.IO.Stream s) => Deserialize(NFSeNacionalXml.Read(s, closeStream: false));

    /// <summary>Grava o XML no stream informado (o stream é fechado ao final, como nos demais documentos).</summary>
    public virtual void SaveTo(System.IO.Stream target) => NFSeNacionalXml.SaveTo(target, Serialize());

    /// <summary>Grava o XML no stream informado (o stream é fechado ao final, como nos demais documentos).</summary>
    public virtual Task SaveToAsync(System.IO.Stream target) => NFSeNacionalXml.SaveToAsync(target, Serialize());

    public static EventoNfse LoadFrom(System.IO.Stream source) => Deserialize(NFSeNacionalXml.Read(source, closeStream: true));

    public static async Task<EventoNfse> LoadFromAsync(System.IO.Stream source, bool close_stream = true) =>
        Deserialize(await NFSeNacionalXml.ReadAsync(source, close_stream));
}

/// <summary>
/// Informações do evento registrado (tipo <c>TCInfEvento</c>).
/// </summary>
[XmlType("TCInfEvento", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InformacoesEvento : NFSeNacionalBase
{
    private EmitenteRepresentante? _emitRepres;
    private string? _id;
    private string? _verAplic;
    private AmbienteGeradorEvento _ambGer;
    private int _nSeqEvento;
    private DateTimeOffset? _dhProc;
    private string? _nDFSe;
    private PedidoRegistroEvento? _pedRegEvento;

    /// <summary>Identificador do evento: <c>EVT</c> + chave de acesso (50) + código do evento (6) + nº sequencial (3).</summary>
    [XmlAttribute("Id")]
    public string? Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(); }
    }

    /// <summary>Versão do aplicativo que gerou o evento.</summary>
    [XmlElement("verAplic")]
    public string? VersaoAplicativo
    {
        get => _verAplic;
        set { _verAplic = value; OnPropertyChanged(); }
    }

    /// <summary>Ambiente gerador do evento.</summary>
    [XmlElement("ambGer")]
    public AmbienteGeradorEvento AmbienteGerador
    {
        get => _ambGer;
        set { _ambGer = value; OnPropertyChanged(); }
    }

    /// <summary>Número sequencial do evento para o mesmo tipo (cancelamento: 1).</summary>
    [XmlElement("nSeqEvento")]
    public int NumeroSequencial
    {
        get => _nSeqEvento;
        set { _nSeqEvento = value; OnPropertyChanged(); }
    }

    /// <summary>Data/hora do registro do evento.</summary>
    [XmlElement("dhProc")]
    public DateTimeOffset? DataHoraProcessamento
    {
        get => _dhProc;
        set { _dhProc = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeDataHoraProcessamento() => DataHoraProcessamento.HasValue;

    /// <summary>Número sequencial do documento gerado pelo ambiente gerador.</summary>
    [XmlElement("nDFSe")]
    public string? NumeroDFSe
    {
        get => _nDFSe;
        set { _nDFSe = value; OnPropertyChanged(); }
    }

    /// <summary>Pedido de registro do evento, como enviado pelo autor.</summary>
    [XmlElement("pedRegEvento")]
    public PedidoRegistroEvento? PedidoRegistroEvento
    {
        get => _pedRegEvento;
        set { _pedRegEvento = value; OnPropertyChanged(); }
    }


    /// <summary>Grupo de informações do representante do emitente (v1.02).</summary>
    [XmlElement("emitRepres")]
    public EmitenteRepresentante? emitRepres
    {
        get => _emitRepres;
        set { _emitRepres = value; OnPropertyChanged(); }
    }
}
