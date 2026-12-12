#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Protocolo de autorização da NFe-ABI (protNFeABI).
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("protNFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class ProtocoloNFeABI : INotifyPropertyChanged
{
    private string versaoField = "1.00";
    private InformacoesProtocoloABI informacoesProtocoloField;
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

    [XmlElement("infProt")]
    public InformacoesProtocoloABI InformacoesProtocolo
    {
        get => informacoesProtocoloField;
        set
        {
            if (!Equals(informacoesProtocoloField, value))
            {
                informacoesProtocoloField = value;
                OnPropertyChanged(nameof(InformacoesProtocolo));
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

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(ProtocoloNFeABI));

    /// <summary>
    /// Serializes current ProtocoloNFeABI object into an XML document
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

    public static ProtocoloNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (ProtocoloNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static ProtocoloNFeABI Deserialize(System.IO.Stream s) => (ProtocoloNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref ProtocoloNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref ProtocoloNFeABI obj)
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

    public static ProtocoloNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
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

    public static async Task<ProtocoloNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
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
/// Informações do protocolo (infProt).
/// </summary>
public partial class InformacoesProtocoloABI : INotifyPropertyChanged
{
    private string idField;
    private Ambiente ambienteField;
    private string versaoAplicativoField;
    private string chaveField;
    private DateTime? dataHoraRecebimentoField;
    private string protocoloField;
    private string digestValueField;
    private string retornoCodigoField;
    private string retornoDescricaoField;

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
    public DateTime? DataHoraRecebimento
    {
        get => dataHoraRecebimentoField;
        set
        {
            if (dataHoraRecebimentoField != value)
            {
                dataHoraRecebimentoField = value;
                OnPropertyChanged(nameof(DataHoraRecebimento));
            }
        }
    }

    [XmlElement("dhRecbto")]
    public string DataHoraRecebimentoXml
    {
        get => dataHoraRecebimentoField.HasValue ? $"{dataHoraRecebimentoField.Value:yyyy-MM-ddTHH:mm:ssK}" : null;
        set => DataHoraRecebimento = string.IsNullOrWhiteSpace(value) ? null : DateTime.Parse(value);
    }

    public bool ShouldSerializeDataHoraRecebimentoXml() => dataHoraRecebimentoField.HasValue;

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

    [XmlElement("digVal")]
    public string DigestValue
    {
        get => digestValueField;
        set
        {
            if (!Equals(digestValueField, value))
            {
                digestValueField = value;
                OnPropertyChanged(nameof(DigestValue));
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

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


