#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Pedido de registro de evento da NFe-ABI (evento).
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("evento", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class EventoNFeABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private InformacaoEventoABI informacaoEventoField;
    private Schemas.NFe.SignatureType signatureField;
    private static XmlSerializer sSerializer;

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (!Equals(versaoField, value))
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlElement("infEvento")]
    public InformacaoEventoABI InformacaoEvento
    {
        get => informacaoEventoField;
        set
        {
            if (!Equals(informacaoEventoField, value))
            {
                informacaoEventoField = value;
                OnPropertyChanged(nameof(InformacaoEvento));
            }
        }
    }

    [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public Schemas.NFe.SignatureType Signature
    {
        get => signatureField;
        set
        {
            if (!Equals(signatureField, value))
            {
                signatureField = value;
                OnPropertyChanged(nameof(Signature));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(EventoNFeABI));

    /// <summary>
    /// Serializes current EventoNFeABI object into an XML document
    /// </summary>
    public virtual string Serialize()
    {
        using var memoryStream = new System.IO.MemoryStream();
        Serializer.Serialize(memoryStream, this);
        memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
        using var streamReader = new System.IO.StreamReader(memoryStream);
        return streamReader.ReadToEnd();
    }

    /// <summary>
    /// Semelhante a Serialize, porÃ©m jÃ¡ retorna o resultado em uma instÃ¢ncia de XmlDocument,
    /// agilizando o processo de assinatura digital.
    /// </summary>
    public virtual XmlDocument SerializeToXMLDocument()
    {
        string str = Serialize();
        if (string.IsNullOrWhiteSpace(str))
            return null;
        var doc = new XmlDocument();
        doc.LoadXml(str);
        return doc;
    }

    public static EventoNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (EventoNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static EventoNFeABI Deserialize(System.IO.Stream s) => (EventoNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref EventoNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref EventoNFeABI obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        using var streamWriter = new System.IO.StreamWriter(target);
        streamWriter.WriteLine(Serialize());
        streamWriter.Flush();
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        using var streamWriter = new System.IO.StreamWriter(target);
        await streamWriter.WriteLineAsync(Serialize());
        await streamWriter.FlushAsync();
    }

    public static EventoNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            return Deserialize(sr.ReadToEnd());
        }
        finally
        {
            if (close_stream)
                source.Dispose();
            sr?.Dispose();
        }
    }

    public static async Task<EventoNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            return Deserialize(await sr.ReadToEndAsync());
        }
        finally
        {
            if (close_stream)
                source.Dispose();
            sr?.Dispose();
        }
    }
}


/// <summary>
/// Grupo de informações do evento (infEvento).
/// </summary>
public partial class InformacaoEventoABI : INotifyPropertyChanged
{
    private string idField;
    private OrgaoIBGE orgaoField;
    private Ambiente ambienteField;
    private string cNPJ_CPFItemField;
    private PersonalidadeJuridicaABI cNPJ_CPFItemElementNameField;
    private string chaveField;
    private DateTime? dataHoraEventoField;
    private CodigoEventoABI codigoField;
    private int numeroSequencialField;
    private string versaoEventoField = "1.00";
    private DetalheEventoABI detalheField;

    [XmlAttribute(AttributeName = "Id")]
    public string Id
    {
        get => idField;
        set
        {
            if (!Equals(idField, value))
            {
                idField = value;
                OnPropertyChanged(nameof(Id));
            }
        }
    }

    [XmlElement("cOrgao")]
    public OrgaoIBGE Orgao
    {
        get => orgaoField;
        set
        {
            if (!Equals(orgaoField, value))
            {
                orgaoField = value;
                OnPropertyChanged(nameof(Orgao));
            }
        }
    }

    [XmlElement("tpAmb")]
    public Ambiente Ambiente
    {
        get => ambienteField;
        set
        {
            if (!Equals(ambienteField, value))
            {
                ambienteField = value;
                OnPropertyChanged(nameof(Ambiente));
            }
        }
    }

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("AutorPersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => cNPJ_CPFItemField;
        set
        {
            if (!Equals(cNPJ_CPFItemField, value))
            {
                cNPJ_CPFItemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public PersonalidadeJuridicaABI AutorPersonalidadeJuridica
    {
        get => cNPJ_CPFItemElementNameField;
        set
        {
            if (cNPJ_CPFItemElementNameField != value)
            {
                cNPJ_CPFItemElementNameField = value;
                OnPropertyChanged(nameof(AutorPersonalidadeJuridica));
            }
        }
    }

    [XmlElement("chNFeABI")]
    public string Chave
    {
        get => chaveField;
        set
        {
            if (!Equals(chaveField, value))
            {
                chaveField = value;
                OnPropertyChanged(nameof(Chave));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataHoraEvento
    {
        get => dataHoraEventoField;
        set
        {
            if (dataHoraEventoField != value)
            {
                dataHoraEventoField = value;
                OnPropertyChanged(nameof(DataHoraEvento));
            }
        }
    }

    [XmlElement("dhEvento")]
    public string DataHoraEventoXml
    {
        get => dataHoraEventoField.HasValue ? $"{dataHoraEventoField.Value:yyyy-MM-ddTHH:mm:ssK}" : null;
        set => DataHoraEvento = string.IsNullOrWhiteSpace(value) ? null : DateTime.Parse(value);
    }

    public bool ShouldSerializeDataHoraEventoXml() => dataHoraEventoField.HasValue;

    [XmlElement("tpEvento")]
    public CodigoEventoABI Codigo
    {
        get => codigoField;
        set
        {
            if (!Equals(codigoField, value))
            {
                codigoField = value;
                OnPropertyChanged(nameof(Codigo));
            }
        }
    }

    [XmlElement("nSeqEvento")]
    public int NumeroSequencial
    {
        get => numeroSequencialField;
        set
        {
            if (!Equals(numeroSequencialField, value))
            {
                numeroSequencialField = value;
                OnPropertyChanged(nameof(NumeroSequencial));
            }
        }
    }

    [XmlElement("verEvento")]
    public string VersaoEvento
    {
        get => versaoEventoField;
        set
        {
            if (!Equals(versaoEventoField, value))
            {
                versaoEventoField = value;
                OnPropertyChanged(nameof(VersaoEvento));
            }
        }
    }

    [XmlElement("detEvento")]
    public DetalheEventoABI Detalhe
    {
        get => detalheField;
        set
        {
            if (!Equals(detalheField, value))
            {
                detalheField = value;
                OnPropertyChanged(nameof(Detalhe));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Detalhe do evento (detEvento): o conteúdo depende do tpEvento.
/// </summary>
public partial class DetalheEventoABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private CancelamentoEventoABI cancelamentoField;
    private PagamentoParcelaEventoABI pagamentoParcelaField;
    private DesfazimentoAlienacaoEventoABI desfazimentoAlienacaoField;
    private ApropriacaoCreditoIndividualEventoABI apropriacaoCreditoIndividualField;

    [XmlAttribute(AttributeName = "versaoEvento")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (!Equals(versaoField, value))
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlElement("evCancNFeABI")]
    public CancelamentoEventoABI Cancelamento
    {
        get => cancelamentoField;
        set
        {
            if (!Equals(cancelamentoField, value))
            {
                cancelamentoField = value;
                OnPropertyChanged(nameof(Cancelamento));
            }
        }
    }

    [XmlElement("evPagParcelaNFeABI")]
    public PagamentoParcelaEventoABI PagamentoParcela
    {
        get => pagamentoParcelaField;
        set
        {
            if (!Equals(pagamentoParcelaField, value))
            {
                pagamentoParcelaField = value;
                OnPropertyChanged(nameof(PagamentoParcela));
            }
        }
    }

    [XmlElement("evDesfazimAlienac")]
    public DesfazimentoAlienacaoEventoABI DesfazimentoAlienacao
    {
        get => desfazimentoAlienacaoField;
        set
        {
            if (!Equals(desfazimentoAlienacaoField, value))
            {
                desfazimentoAlienacaoField = value;
                OnPropertyChanged(nameof(DesfazimentoAlienacao));
            }
        }
    }

    [XmlElement("evApropCredIndNFeABI")]
    public ApropriacaoCreditoIndividualEventoABI ApropriacaoCreditoIndividual
    {
        get => apropriacaoCreditoIndividualField;
        set
        {
            if (!Equals(apropriacaoCreditoIndividualField, value))
            {
                apropriacaoCreditoIndividualField = value;
                OnPropertyChanged(nameof(ApropriacaoCreditoIndividual));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Evento 110111 - Cancelamento (evCancNFeABI).
/// </summary>
public partial class CancelamentoEventoABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private string descricaoField = "Cancelamento";
    private string protocoloField;
    private string justificativaField;

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (!Equals(versaoField, value))
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlElement("descEvento")]
    public string Descricao
    {
        get => descricaoField;
        set
        {
            if (!Equals(descricaoField, value))
            {
                descricaoField = value;
                OnPropertyChanged(nameof(Descricao));
            }
        }
    }

    [XmlElement("nProt")]
    public string Protocolo
    {
        get => protocoloField;
        set
        {
            if (!Equals(protocoloField, value))
            {
                protocoloField = value;
                OnPropertyChanged(nameof(Protocolo));
            }
        }
    }

    [XmlElement("xJust")]
    public string Justificativa
    {
        get => justificativaField;
        set
        {
            if (!Equals(justificativaField, value))
            {
                justificativaField = value;
                OnPropertyChanged(nameof(Justificativa));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Evento 112310 - Pagamento de parcela (evPagParcelaNFeABI).
/// </summary>
public partial class PagamentoParcelaEventoABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private string descricaoField = "Pagamento de Parcela";
    private string codigoEventoPagamentoField;
    private decimal? valorParcelaField;
    private decimal? valorAcrescimosField;
    private decimal? valorTotalParcelaField;
    private decimal? valorOriginalParcelaField;
    private decimal? valorAcrescimosParcelaField;
    private DateTime? dataPagamentoField;
    private string cSTField;
    private string classificacaoTributariaField;
    private GrupoIbsCbsPagamentoParcelaABI grupoIBSCBSField;

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (!Equals(versaoField, value))
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlElement("descEvento")]
    public string Descricao
    {
        get => descricaoField;
        set
        {
            if (!Equals(descricaoField, value))
            {
                descricaoField = value;
                OnPropertyChanged(nameof(Descricao));
            }
        }
    }

    [XmlElement("cdEventoPag")]
    public string CodigoEventoPagamento
    {
        get => codigoEventoPagamentoField;
        set
        {
            if (!Equals(codigoEventoPagamentoField, value))
            {
                codigoEventoPagamentoField = value;
                OnPropertyChanged(nameof(CodigoEventoPagamento));
            }
        }
    }

    [XmlIgnore()]
    public decimal? ValorParcela
    {
        get => valorParcelaField;
        set
        {
            if (valorParcelaField != value)
            {
                valorParcelaField = value;
                OnPropertyChanged(nameof(ValorParcela));
            }
        }
    }

    [XmlElement("vParcela")]
    public string ValorParcela_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorParcela, 2, 2);
        set => ValorParcela = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorParcela_XML() => valorParcelaField.HasValue;

    [XmlIgnore()]
    public decimal? ValorAcrescimos
    {
        get => valorAcrescimosField;
        set
        {
            if (valorAcrescimosField != value)
            {
                valorAcrescimosField = value;
                OnPropertyChanged(nameof(ValorAcrescimos));
            }
        }
    }

    [XmlElement("vAcrescimos")]
    public string ValorAcrescimos_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorAcrescimos, 2, 2);
        set => ValorAcrescimos = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorAcrescimos_XML() => valorAcrescimosField.HasValue;

    [XmlIgnore()]
    public decimal? ValorTotalParcela
    {
        get => valorTotalParcelaField;
        set
        {
            if (valorTotalParcelaField != value)
            {
                valorTotalParcelaField = value;
                OnPropertyChanged(nameof(ValorTotalParcela));
            }
        }
    }

    [XmlElement("vTotalParcela")]
    public string ValorTotalParcela_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorTotalParcela, 2, 2);
        set => ValorTotalParcela = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorTotalParcela_XML() => valorTotalParcelaField.HasValue;

    [XmlIgnore()]
    public decimal? ValorOriginalParcela
    {
        get => valorOriginalParcelaField;
        set
        {
            if (valorOriginalParcelaField != value)
            {
                valorOriginalParcelaField = value;
                OnPropertyChanged(nameof(ValorOriginalParcela));
            }
        }
    }

    [XmlElement("vOrigParcela")]
    public string ValorOriginalParcela_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorOriginalParcela, 2, 2);
        set => ValorOriginalParcela = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorOriginalParcela_XML() => valorOriginalParcelaField.HasValue;

    [XmlIgnore()]
    public decimal? ValorAcrescimosParcela
    {
        get => valorAcrescimosParcelaField;
        set
        {
            if (valorAcrescimosParcelaField != value)
            {
                valorAcrescimosParcelaField = value;
                OnPropertyChanged(nameof(ValorAcrescimosParcela));
            }
        }
    }

    [XmlElement("vAcrescParcela")]
    public string ValorAcrescimosParcela_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorAcrescimosParcela, 2, 2);
        set => ValorAcrescimosParcela = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorAcrescimosParcela_XML() => valorAcrescimosParcelaField.HasValue;

    [XmlIgnore()]
    public DateTime? DataPagamento
    {
        get => dataPagamentoField;
        set
        {
            if (dataPagamentoField != value)
            {
                dataPagamentoField = value;
                OnPropertyChanged(nameof(DataPagamento));
            }
        }
    }

    [XmlElement("dataPag")]
    public string DataPagamentoXml
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Date(DataPagamento);
        set => DataPagamento = EficazFramework.SPED.Schemas.DfeFormat.ParseDate(value);
    }

    public bool ShouldSerializeDataPagamentoXml() => dataPagamentoField.HasValue;

    [XmlElement("CST")]
    public string CST
    {
        get => cSTField;
        set
        {
            if (!Equals(cSTField, value))
            {
                cSTField = value;
                OnPropertyChanged(nameof(CST));
            }
        }
    }

    [XmlElement("cClassTrib")]
    public string ClassificacaoTributaria
    {
        get => classificacaoTributariaField;
        set
        {
            if (!Equals(classificacaoTributariaField, value))
            {
                classificacaoTributariaField = value;
                OnPropertyChanged(nameof(ClassificacaoTributaria));
            }
        }
    }

    [XmlElement("gIBSCBS")]
    public GrupoIbsCbsPagamentoParcelaABI GrupoIBSCBS
    {
        get => grupoIBSCBSField;
        set
        {
            if (!Equals(grupoIBSCBSField, value))
            {
                grupoIBSCBSField = value;
                OnPropertyChanged(nameof(GrupoIBSCBS));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// IBS/CBS do evento de pagamento de parcela.
/// </summary>
public partial class GrupoIbsCbsPagamentoParcelaABI : INotifyPropertyChanged
{
    private decimal? valorOperacaoIndividualField;
    private decimal? valorRedutorAjusteIndividualField;
    private decimal? valorRedutorSocialIndividualField;
    private decimal? baseCalculoField;
    private IbsUFABI iBSUFField;
    private IbsMunABI iBSMunField;
    private CbsABI cBSField;
    private TributacaoCompraGovABI tributacaoCompraGovField;

    [XmlIgnore()]
    public decimal? ValorOperacaoIndividual
    {
        get => valorOperacaoIndividualField;
        set
        {
            if (valorOperacaoIndividualField != value)
            {
                valorOperacaoIndividualField = value;
                OnPropertyChanged(nameof(ValorOperacaoIndividual));
            }
        }
    }

    [XmlElement("vOperacIndiv")]
    public string ValorOperacaoIndividual_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorOperacaoIndividual, 2, 2);
        set => ValorOperacaoIndividual = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorOperacaoIndividual_XML() => valorOperacaoIndividualField.HasValue;

    [XmlIgnore()]
    public decimal? ValorRedutorAjusteIndividual
    {
        get => valorRedutorAjusteIndividualField;
        set
        {
            if (valorRedutorAjusteIndividualField != value)
            {
                valorRedutorAjusteIndividualField = value;
                OnPropertyChanged(nameof(ValorRedutorAjusteIndividual));
            }
        }
    }

    [XmlElement("vRedAjusteIndiv")]
    public string ValorRedutorAjusteIndividual_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorRedutorAjusteIndividual, 2, 2);
        set => ValorRedutorAjusteIndividual = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorRedutorAjusteIndividual_XML() => valorRedutorAjusteIndividualField.HasValue;

    [XmlIgnore()]
    public decimal? ValorRedutorSocialIndividual
    {
        get => valorRedutorSocialIndividualField;
        set
        {
            if (valorRedutorSocialIndividualField != value)
            {
                valorRedutorSocialIndividualField = value;
                OnPropertyChanged(nameof(ValorRedutorSocialIndividual));
            }
        }
    }

    [XmlElement("vRedSocialIndiv")]
    public string ValorRedutorSocialIndividual_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorRedutorSocialIndividual, 2, 2);
        set => ValorRedutorSocialIndividual = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorRedutorSocialIndividual_XML() => valorRedutorSocialIndividualField.HasValue;

    [XmlIgnore()]
    public decimal? BaseCalculo
    {
        get => baseCalculoField;
        set
        {
            if (baseCalculoField != value)
            {
                baseCalculoField = value;
                OnPropertyChanged(nameof(BaseCalculo));
            }
        }
    }

    [XmlElement("vBC")]
    public string BaseCalculo_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(BaseCalculo, 2, 2);
        set => BaseCalculo = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeBaseCalculo_XML() => baseCalculoField.HasValue;

    [XmlElement("gIBSUF")]
    public IbsUFABI IBSUF
    {
        get => iBSUFField;
        set
        {
            if (!Equals(iBSUFField, value))
            {
                iBSUFField = value;
                OnPropertyChanged(nameof(IBSUF));
            }
        }
    }

    [XmlElement("gIBSMun")]
    public IbsMunABI IBSMun
    {
        get => iBSMunField;
        set
        {
            if (!Equals(iBSMunField, value))
            {
                iBSMunField = value;
                OnPropertyChanged(nameof(IBSMun));
            }
        }
    }

    [XmlElement("gCBS")]
    public CbsABI CBS
    {
        get => cBSField;
        set
        {
            if (!Equals(cBSField, value))
            {
                cBSField = value;
                OnPropertyChanged(nameof(CBS));
            }
        }
    }

    [XmlElement("gTribCompraGov")]
    public TributacaoCompraGovABI TributacaoCompraGov
    {
        get => tributacaoCompraGovField;
        set
        {
            if (!Equals(tributacaoCompraGovField, value))
            {
                tributacaoCompraGovField = value;
                OnPropertyChanged(nameof(TributacaoCompraGov));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Evento 112320 - Desfazimento da alienação (evDesfazimAlienac).
/// </summary>
public partial class DesfazimentoAlienacaoEventoABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private string descricaoField = "Desfazimento da Alienação";
    private string tipoDesfazimentoField;
    private DateTime? dataDesfazimentoField;
    private string justificativaField;

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (!Equals(versaoField, value))
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlElement("descEvento")]
    public string Descricao
    {
        get => descricaoField;
        set
        {
            if (!Equals(descricaoField, value))
            {
                descricaoField = value;
                OnPropertyChanged(nameof(Descricao));
            }
        }
    }

    [XmlElement("tpDesfaz")]
    public string TipoDesfazimento
    {
        get => tipoDesfazimentoField;
        set
        {
            if (!Equals(tipoDesfazimentoField, value))
            {
                tipoDesfazimentoField = value;
                OnPropertyChanged(nameof(TipoDesfazimento));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataDesfazimento
    {
        get => dataDesfazimentoField;
        set
        {
            if (dataDesfazimentoField != value)
            {
                dataDesfazimentoField = value;
                OnPropertyChanged(nameof(DataDesfazimento));
            }
        }
    }

    [XmlElement("dtDesfaz")]
    public string DataDesfazimentoXml
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Date(DataDesfazimento);
        set => DataDesfazimento = EficazFramework.SPED.Schemas.DfeFormat.ParseDate(value);
    }

    public bool ShouldSerializeDataDesfazimentoXml() => dataDesfazimentoField.HasValue;

    [XmlElement("xDesfaz")]
    public string Justificativa
    {
        get => justificativaField;
        set
        {
            if (!Equals(justificativaField, value))
            {
                justificativaField = value;
                OnPropertyChanged(nameof(Justificativa));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Evento 211310 - Apropriação de créditos individuais (evApropCredIndNFeABI).
/// </summary>
public partial class ApropriacaoCreditoIndividualEventoABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private string descricaoField = "Apropriação de Créditos Individuais";
    private List<AdquirenteApropriacaoCreditoABI> adquirentesField = [];

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (!Equals(versaoField, value))
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlElement("descEvento")]
    public string Descricao
    {
        get => descricaoField;
        set
        {
            if (!Equals(descricaoField, value))
            {
                descricaoField = value;
                OnPropertyChanged(nameof(Descricao));
            }
        }
    }

    [XmlElement("adquirente")]
    public List<AdquirenteApropriacaoCreditoABI> Adquirentes
    {
        get => adquirentesField;
        set
        {
            adquirentesField = value;
            OnPropertyChanged(nameof(Adquirentes));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Adquirente na apropriação de créditos individuais.
/// </summary>
public partial class AdquirenteApropriacaoCreditoABI : INotifyPropertyChanged
{
    private string numeroField;
    private string cNPJ_CPFItemField;
    private PersonalidadeJuridicaABI cNPJ_CPFItemElementNameField;
    private string razaoSocialField;
    private decimal? percentualParticipacaoField;

    [XmlAttribute(AttributeName = "nAdquir")]
    public string Numero
    {
        get => numeroField;
        set
        {
            if (!Equals(numeroField, value))
            {
                numeroField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("AdquirentePersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => cNPJ_CPFItemField;
        set
        {
            if (!Equals(cNPJ_CPFItemField, value))
            {
                cNPJ_CPFItemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public PersonalidadeJuridicaABI AdquirentePersonalidadeJuridica
    {
        get => cNPJ_CPFItemElementNameField;
        set
        {
            if (cNPJ_CPFItemElementNameField != value)
            {
                cNPJ_CPFItemElementNameField = value;
                OnPropertyChanged(nameof(AdquirentePersonalidadeJuridica));
            }
        }
    }

    [XmlElement("xNome")]
    public string RazaoSocial
    {
        get => razaoSocialField;
        set
        {
            if (!Equals(razaoSocialField, value))
            {
                razaoSocialField = value;
                OnPropertyChanged(nameof(RazaoSocial));
            }
        }
    }

    [XmlIgnore()]
    public decimal? PercentualParticipacao
    {
        get => percentualParticipacaoField;
        set
        {
            if (percentualParticipacaoField != value)
            {
                percentualParticipacaoField = value;
                OnPropertyChanged(nameof(PercentualParticipacao));
            }
        }
    }

    [XmlElement("pParticip")]
    public string PercentualParticipacao_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(PercentualParticipacao, 2, 4);
        set => PercentualParticipacao = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializePercentualParticipacao_XML() => percentualParticipacaoField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Retorno do pedido de evento (retEventoNFeABI).
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("retEventoNFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class RetornoEventoABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private InformacaoRetornoEventoABI informacaoEventoField;
    private Schemas.NFe.SignatureType signatureField;
    private static XmlSerializer sSerializer;

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (!Equals(versaoField, value))
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlElement("infEvento")]
    public InformacaoRetornoEventoABI InformacaoEvento
    {
        get => informacaoEventoField;
        set
        {
            if (!Equals(informacaoEventoField, value))
            {
                informacaoEventoField = value;
                OnPropertyChanged(nameof(InformacaoEvento));
            }
        }
    }

    [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public Schemas.NFe.SignatureType Signature
    {
        get => signatureField;
        set
        {
            if (!Equals(signatureField, value))
            {
                signatureField = value;
                OnPropertyChanged(nameof(Signature));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(RetornoEventoABI));

    /// <summary>
    /// Serializes current RetornoEventoABI object into an XML document
    /// </summary>
    public virtual string Serialize()
    {
        using var memoryStream = new System.IO.MemoryStream();
        Serializer.Serialize(memoryStream, this);
        memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
        using var streamReader = new System.IO.StreamReader(memoryStream);
        return streamReader.ReadToEnd();
    }

    /// <summary>
    /// Semelhante a Serialize, porÃ©m jÃ¡ retorna o resultado em uma instÃ¢ncia de XmlDocument,
    /// agilizando o processo de assinatura digital.
    /// </summary>
    public virtual XmlDocument SerializeToXMLDocument()
    {
        string str = Serialize();
        if (string.IsNullOrWhiteSpace(str))
            return null;
        var doc = new XmlDocument();
        doc.LoadXml(str);
        return doc;
    }

    public static RetornoEventoABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (RetornoEventoABI)Serializer.Deserialize(xmlReader);
    }

    public static RetornoEventoABI Deserialize(System.IO.Stream s) => (RetornoEventoABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref RetornoEventoABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref RetornoEventoABI obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        using var streamWriter = new System.IO.StreamWriter(target);
        streamWriter.WriteLine(Serialize());
        streamWriter.Flush();
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        using var streamWriter = new System.IO.StreamWriter(target);
        await streamWriter.WriteLineAsync(Serialize());
        await streamWriter.FlushAsync();
    }

    public static RetornoEventoABI LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            return Deserialize(sr.ReadToEnd());
        }
        finally
        {
            if (close_stream)
                source.Dispose();
            sr?.Dispose();
        }
    }

    public static async Task<RetornoEventoABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            return Deserialize(await sr.ReadToEndAsync());
        }
        finally
        {
            if (close_stream)
                source.Dispose();
            sr?.Dispose();
        }
    }
}


/// <summary>
/// Informações do retorno do evento (infEvento).
/// </summary>
public partial class InformacaoRetornoEventoABI : INotifyPropertyChanged
{
    private string idField;
    private Ambiente ambienteField;
    private string versaoAplicativoField;
    private OrgaoIBGE orgaoField;
    private string retornoCodigoField;
    private string retornoDescricaoField;
    private string chaveField;
    private string codigoField;
    private string descricaoEventoField;
    private string numeroSequencialField;
    private DateTime? dataHoraRegistroField;
    private string protocoloField;

    [XmlElement("Id")]
    public string Id
    {
        get => idField;
        set
        {
            if (!Equals(idField, value))
            {
                idField = value;
                OnPropertyChanged(nameof(Id));
            }
        }
    }

    [XmlElement("tpAmb")]
    public Ambiente Ambiente
    {
        get => ambienteField;
        set
        {
            if (!Equals(ambienteField, value))
            {
                ambienteField = value;
                OnPropertyChanged(nameof(Ambiente));
            }
        }
    }

    [XmlElement("verAplic")]
    public string VersaoAplicativo
    {
        get => versaoAplicativoField;
        set
        {
            if (!Equals(versaoAplicativoField, value))
            {
                versaoAplicativoField = value;
                OnPropertyChanged(nameof(VersaoAplicativo));
            }
        }
    }

    [XmlElement("cOrgao")]
    public OrgaoIBGE Orgao
    {
        get => orgaoField;
        set
        {
            if (!Equals(orgaoField, value))
            {
                orgaoField = value;
                OnPropertyChanged(nameof(Orgao));
            }
        }
    }

    [XmlElement("cStat")]
    public string RetornoCodigo
    {
        get => retornoCodigoField;
        set
        {
            if (!Equals(retornoCodigoField, value))
            {
                retornoCodigoField = value;
                OnPropertyChanged(nameof(RetornoCodigo));
            }
        }
    }

    [XmlElement("xMotivo")]
    public string RetornoDescricao
    {
        get => retornoDescricaoField;
        set
        {
            if (!Equals(retornoDescricaoField, value))
            {
                retornoDescricaoField = value;
                OnPropertyChanged(nameof(RetornoDescricao));
            }
        }
    }

    [XmlElement("chNFeABI")]
    public string Chave
    {
        get => chaveField;
        set
        {
            if (!Equals(chaveField, value))
            {
                chaveField = value;
                OnPropertyChanged(nameof(Chave));
            }
        }
    }

    [XmlElement("tpEvento")]
    public string Codigo
    {
        get => codigoField;
        set
        {
            if (!Equals(codigoField, value))
            {
                codigoField = value;
                OnPropertyChanged(nameof(Codigo));
            }
        }
    }

    [XmlElement("xEvento")]
    public string DescricaoEvento
    {
        get => descricaoEventoField;
        set
        {
            if (!Equals(descricaoEventoField, value))
            {
                descricaoEventoField = value;
                OnPropertyChanged(nameof(DescricaoEvento));
            }
        }
    }

    [XmlElement("nSeqEvento")]
    public string NumeroSequencial
    {
        get => numeroSequencialField;
        set
        {
            if (!Equals(numeroSequencialField, value))
            {
                numeroSequencialField = value;
                OnPropertyChanged(nameof(NumeroSequencial));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataHoraRegistro
    {
        get => dataHoraRegistroField;
        set
        {
            if (dataHoraRegistroField != value)
            {
                dataHoraRegistroField = value;
                OnPropertyChanged(nameof(DataHoraRegistro));
            }
        }
    }

    [XmlElement("dhRegEvento")]
    public string DataHoraRegistroXml
    {
        get => dataHoraRegistroField.HasValue ? $"{dataHoraRegistroField.Value:yyyy-MM-ddTHH:mm:ssK}" : null;
        set => DataHoraRegistro = string.IsNullOrWhiteSpace(value) ? null : DateTime.Parse(value);
    }

    public bool ShouldSerializeDataHoraRegistroXml() => dataHoraRegistroField.HasValue;

    [XmlElement("nProt")]
    public string Protocolo
    {
        get => protocoloField;
        set
        {
            if (!Equals(protocoloField, value))
            {
                protocoloField = value;
                OnPropertyChanged(nameof(Protocolo));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Evento processado (procEventoNFeABI): evento + retorno.
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("procEventoNFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class ProcessoEventoNFeABI : INotifyPropertyChanged, IXmlSpedDocument
{
    private string versaoField = "1.00";
    private string ipTransmissorField;
    private string portaConexaoField;
    private string dataHoraConexaoField;
    private EventoNFeABI eventoField;
    private RetornoEventoABI retornoField;
    private static XmlSerializer sSerializer;

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (!Equals(versaoField, value))
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlAttribute(AttributeName = "ipTransmissor")]
    public string IpTransmissor
    {
        get => ipTransmissorField;
        set
        {
            if (!Equals(ipTransmissorField, value))
            {
                ipTransmissorField = value;
                OnPropertyChanged(nameof(IpTransmissor));
            }
        }
    }

    [XmlAttribute(AttributeName = "nPortaCon")]
    public string PortaConexao
    {
        get => portaConexaoField;
        set
        {
            if (!Equals(portaConexaoField, value))
            {
                portaConexaoField = value;
                OnPropertyChanged(nameof(PortaConexao));
            }
        }
    }

    [XmlAttribute(AttributeName = "dhConexao")]
    public string DataHoraConexao
    {
        get => dataHoraConexaoField;
        set
        {
            if (!Equals(dataHoraConexaoField, value))
            {
                dataHoraConexaoField = value;
                OnPropertyChanged(nameof(DataHoraConexao));
            }
        }
    }

    [XmlElement("evento")]
    public EventoNFeABI Evento
    {
        get => eventoField;
        set
        {
            if (!Equals(eventoField, value))
            {
                eventoField = value;
                OnPropertyChanged(nameof(Evento));
            }
        }
    }

    [XmlElement("retEventoNFeABI")]
    public RetornoEventoABI Retorno
    {
        get => retornoField;
        set
        {
            if (!Equals(retornoField, value))
            {
                retornoField = value;
                OnPropertyChanged(nameof(Retorno));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(ProcessoEventoNFeABI));

    /// <summary>
    /// Serializes current ProcessoEventoNFeABI object into an XML document
    /// </summary>
    public virtual string Serialize()
    {
        using var memoryStream = new System.IO.MemoryStream();
        Serializer.Serialize(memoryStream, this);
        memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
        using var streamReader = new System.IO.StreamReader(memoryStream);
        return streamReader.ReadToEnd();
    }

    /// <summary>
    /// Semelhante a Serialize, porÃ©m jÃ¡ retorna o resultado em uma instÃ¢ncia de XmlDocument,
    /// agilizando o processo de assinatura digital.
    /// </summary>
    public virtual XmlDocument SerializeToXMLDocument()
    {
        string str = Serialize();
        if (string.IsNullOrWhiteSpace(str))
            return null;
        var doc = new XmlDocument();
        doc.LoadXml(str);
        return doc;
    }

    public static ProcessoEventoNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (ProcessoEventoNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static ProcessoEventoNFeABI Deserialize(System.IO.Stream s) => (ProcessoEventoNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref ProcessoEventoNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref ProcessoEventoNFeABI obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        using var streamWriter = new System.IO.StreamWriter(target);
        streamWriter.WriteLine(Serialize());
        streamWriter.Flush();
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        using var streamWriter = new System.IO.StreamWriter(target);
        await streamWriter.WriteLineAsync(Serialize());
        await streamWriter.FlushAsync();
    }

    public static ProcessoEventoNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            return Deserialize(sr.ReadToEnd());
        }
        finally
        {
            if (close_stream)
                source.Dispose();
            sr?.Dispose();
        }
    }

    public static async Task<ProcessoEventoNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            return Deserialize(await sr.ReadToEndAsync());
        }
        finally
        {
            if (close_stream)
                source.Dispose();
            sr?.Dispose();
        }
    }
}


