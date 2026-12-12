#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Informações da NFe-ABI (infNFeABI).
/// </summary>
public partial class InformacoesNFeABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private string idField;
    private IdentificacaoABI identificacaoField;
    private List<ReferenciaNFeABI> referenciasField = [];
    private PagamentoAntecipadoABI pagamentoAntecipadoField;
    private EmitenteABI emitenteField;
    private List<TransmitenteABI> transmitentesField = [];
    private List<AdquirenteABI> adquirentesField = [];
    private ImovelABI imovelField;
    private List<AutorizadoXmlABI> autorizadosXmlField = [];
    private OperacaoABI operacaoField;
    private TributacaoABI tributacaoField;
    private TributacaoTransicaoABI tributacaoTransicaoField;
    private PagamentoABI pagamentoField;
    private TotaisABI totaisField;
    private InformacoesAdicionaisABI informacoesAdicionaisField;
    private ResponsavelTecnicoABI responsavelTecnicoField;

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

    [XmlElement("ide")]
    public IdentificacaoABI Identificacao
    {
        get => identificacaoField;
        set
        {
            if (!Equals(identificacaoField, value))
            {
                identificacaoField = value;
                OnPropertyChanged(nameof(Identificacao));
            }
        }
    }

    [XmlElement("NFref")]
    public List<ReferenciaNFeABI> Referencias
    {
        get => referenciasField;
        set
        {
            referenciasField = value;
            OnPropertyChanged(nameof(Referencias));
        }
    }

    [XmlElement("gPagAntecipado")]
    public PagamentoAntecipadoABI PagamentoAntecipado
    {
        get => pagamentoAntecipadoField;
        set
        {
            if (!Equals(pagamentoAntecipadoField, value))
            {
                pagamentoAntecipadoField = value;
                OnPropertyChanged(nameof(PagamentoAntecipado));
            }
        }
    }

    [XmlElement("emit")]
    public EmitenteABI Emitente
    {
        get => emitenteField;
        set
        {
            if (!Equals(emitenteField, value))
            {
                emitenteField = value;
                OnPropertyChanged(nameof(Emitente));
            }
        }
    }

    [XmlElement("transmit")]
    public List<TransmitenteABI> Transmitentes
    {
        get => transmitentesField;
        set
        {
            transmitentesField = value;
            OnPropertyChanged(nameof(Transmitentes));
        }
    }

    [XmlElement("adquirente")]
    public List<AdquirenteABI> Adquirentes
    {
        get => adquirentesField;
        set
        {
            adquirentesField = value;
            OnPropertyChanged(nameof(Adquirentes));
        }
    }

    [XmlElement("imovel")]
    public ImovelABI Imovel
    {
        get => imovelField;
        set
        {
            if (!Equals(imovelField, value))
            {
                imovelField = value;
                OnPropertyChanged(nameof(Imovel));
            }
        }
    }

    [XmlElement("autXML")]
    public List<AutorizadoXmlABI> AutorizadosXml
    {
        get => autorizadosXmlField;
        set
        {
            autorizadosXmlField = value;
            OnPropertyChanged(nameof(AutorizadosXml));
        }
    }

    [XmlElement("infOper")]
    public OperacaoABI Operacao
    {
        get => operacaoField;
        set
        {
            if (!Equals(operacaoField, value))
            {
                operacaoField = value;
                OnPropertyChanged(nameof(Operacao));
            }
        }
    }

    [XmlElement("gInfTrib")]
    public TributacaoABI Tributacao
    {
        get => tributacaoField;
        set
        {
            if (!Equals(tributacaoField, value))
            {
                tributacaoField = value;
                OnPropertyChanged(nameof(Tributacao));
            }
        }
    }

    [XmlElement("gInfTribTransic")]
    public TributacaoTransicaoABI TributacaoTransicao
    {
        get => tributacaoTransicaoField;
        set
        {
            if (!Equals(tributacaoTransicaoField, value))
            {
                tributacaoTransicaoField = value;
                OnPropertyChanged(nameof(TributacaoTransicao));
            }
        }
    }

    [XmlElement("pag")]
    public PagamentoABI Pagamento
    {
        get => pagamentoField;
        set
        {
            if (!Equals(pagamentoField, value))
            {
                pagamentoField = value;
                OnPropertyChanged(nameof(Pagamento));
            }
        }
    }

    [XmlElement("total")]
    public TotaisABI Totais
    {
        get => totaisField;
        set
        {
            if (!Equals(totaisField, value))
            {
                totaisField = value;
                OnPropertyChanged(nameof(Totais));
            }
        }
    }

    [XmlElement("infAdic")]
    public InformacoesAdicionaisABI InformacoesAdicionais
    {
        get => informacoesAdicionaisField;
        set
        {
            if (!Equals(informacoesAdicionaisField, value))
            {
                informacoesAdicionaisField = value;
                OnPropertyChanged(nameof(InformacoesAdicionais));
            }
        }
    }

    [XmlElement("infRespTec")]
    public ResponsavelTecnicoABI ResponsavelTecnico
    {
        get => responsavelTecnicoField;
        set
        {
            if (!Equals(responsavelTecnicoField, value))
            {
                responsavelTecnicoField = value;
                OnPropertyChanged(nameof(ResponsavelTecnico));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// NFe-ABI (Nota Fiscal Eletrônica de Alienação de Bens Imóveis, modelo 77).
/// </summary>
[Serializable()]
[XmlType(TypeName = "NFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("NFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class NFeABI : INotifyPropertyChanged, IXmlSpedDocument
{
    private InformacoesNFeABI informacoesNFeABIField;
    private InformacoesSuplementaresABI informacoesSuplementaresField;
    private Schemas.NFe.SignatureType signatureField;
    private static XmlSerializer sSerializer;

    [XmlElement("infNFeABI")]
    public InformacoesNFeABI InformacoesNFeABI
    {
        get => informacoesNFeABIField;
        set
        {
            if (!Equals(informacoesNFeABIField, value))
            {
                informacoesNFeABIField = value;
                OnPropertyChanged(nameof(InformacoesNFeABI));
            }
        }
    }

    [XmlElement("infNFeSupl")]
    public InformacoesSuplementaresABI InformacoesSuplementares
    {
        get => informacoesSuplementaresField;
        set
        {
            if (!Equals(informacoesSuplementaresField, value))
            {
                informacoesSuplementaresField = value;
                OnPropertyChanged(nameof(InformacoesSuplementares));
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

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(NFeABI));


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

    public static NFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (NFeABI)Serializer.Deserialize(xmlReader);
    }

    public static NFeABI Deserialize(System.IO.Stream s) => (NFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref NFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref NFeABI obj)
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

    public static NFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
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

    public static async Task<NFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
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
/// NFe-ABI processada (nfeabiProc): NFeABI + protocolo de autorização.
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("nfeabiProc", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class ProcessoNFeABI : INotifyPropertyChanged, IXmlSpedDocument
{
    private string versaoField = "1.00";
    private string ipTransmissorField;
    private string portaConexaoField;
    private string dataHoraConexaoField;
    private NFeABI nFeABIField;
    private ProtocoloNFeABI protocoloAutorizacaoField;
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

    [XmlElement("NFeABI")]
    public NFeABI NFeABI
    {
        get => nFeABIField;
        set
        {
            if (!Equals(nFeABIField, value))
            {
                nFeABIField = value;
                OnPropertyChanged(nameof(NFeABI));
            }
        }
    }

    [XmlElement("protNFeABI")]
    public ProtocoloNFeABI ProtocoloAutorizacao
    {
        get => protocoloAutorizacaoField;
        set
        {
            if (!Equals(protocoloAutorizacaoField, value))
            {
                protocoloAutorizacaoField = value;
                OnPropertyChanged(nameof(ProtocoloAutorizacao));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(ProcessoNFeABI));

    /// <summary>
    /// Serializes current ProcessoNFeABI object into an XML document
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

    public static ProcessoNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (ProcessoNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static ProcessoNFeABI Deserialize(System.IO.Stream s) => (ProcessoNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref ProcessoNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref ProcessoNFeABI obj)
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

    public static ProcessoNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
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

    public static async Task<ProcessoNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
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


