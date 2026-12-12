#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Pedido de consulta da situação da NFe-ABI (consSitNFeABI).
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("consSitNFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class PedidoConsultaSituacaoNFeABI
{
    private static XmlSerializer sSerializer;

    [XmlAttribute("versao")]
    public string Versao { get; set; } = "1.00";

    [XmlElement("tpAmb")]
    public Ambiente Ambiente { get; set; }

    [XmlElement("xServ")]
    public string Servico { get; set; } = "CONSULTAR";

    [XmlElement("chNFeABI")]
    public string Chave { get; set; }

    private static void OnPropertyChanged(string propertyName) { }

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(PedidoConsultaSituacaoNFeABI));

    /// <summary>
    /// Serializes current PedidoConsultaSituacaoNFeABI object into an XML document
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

    public static PedidoConsultaSituacaoNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (PedidoConsultaSituacaoNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static PedidoConsultaSituacaoNFeABI Deserialize(System.IO.Stream s) => (PedidoConsultaSituacaoNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref PedidoConsultaSituacaoNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref PedidoConsultaSituacaoNFeABI obj)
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

    public static PedidoConsultaSituacaoNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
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

    public static async Task<PedidoConsultaSituacaoNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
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
/// Retorno da consulta da situação da NFe-ABI (retConsSitNFeABI).
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("retConsSitNFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class RetornoConsultaSituacaoNFeABI
{
    private DateTime? dataHoraRecebimentoField;
    private List<ProcessoEventoNFeABI> eventosField = [];
    private static XmlSerializer sSerializer;

    [XmlAttribute("versao")]
    public string Versao { get; set; } = "1.00";

    [XmlElement("tpAmb")]
    public Ambiente Ambiente { get; set; }

    [XmlElement("verAplic")]
    public string VersaoAplicativo { get; set; }

    [XmlElement("cStat")]
    public string RetornoCodigo { get; set; }

    [XmlElement("xMotivo")]
    public string RetornoDescricao { get; set; }

    [XmlElement("cUF")]
    public OrgaoIBGE UF { get; set; }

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

    [XmlElement("chNFeABI")]
    public string Chave { get; set; }

    [XmlElement("protNFeABI")]
    public ProtocoloNFeABI ProtocoloAutorizacao { get; set; }

    [XmlElement("procEventoNFeABI")]
    public List<ProcessoEventoNFeABI> Eventos
    {
        get => eventosField;
        set
        {
            eventosField = value;
        }
    }

    private static void OnPropertyChanged(string propertyName) { }

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(RetornoConsultaSituacaoNFeABI));

    /// <summary>
    /// Serializes current RetornoConsultaSituacaoNFeABI object into an XML document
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

    public static RetornoConsultaSituacaoNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (RetornoConsultaSituacaoNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static RetornoConsultaSituacaoNFeABI Deserialize(System.IO.Stream s) => (RetornoConsultaSituacaoNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref RetornoConsultaSituacaoNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref RetornoConsultaSituacaoNFeABI obj)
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

    public static RetornoConsultaSituacaoNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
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

    public static async Task<RetornoConsultaSituacaoNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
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
/// Pedido de consulta do status do serviço (consStatServNFeABI).
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("consStatServNFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class PedidoConsultaStatusServicoNFeABI
{
    private static XmlSerializer sSerializer;

    [XmlAttribute("versao")]
    public string Versao { get; set; } = "1.00";

    [XmlElement("tpAmb")]
    public Ambiente Ambiente { get; set; }

    [XmlElement("cUF")]
    public OrgaoIBGE UF { get; set; }

    [XmlElement("xServ")]
    public string Servico { get; set; } = "STATUS";

    private static void OnPropertyChanged(string propertyName) { }

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(PedidoConsultaStatusServicoNFeABI));

    /// <summary>
    /// Serializes current PedidoConsultaStatusServicoNFeABI object into an XML document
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

    public static PedidoConsultaStatusServicoNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (PedidoConsultaStatusServicoNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static PedidoConsultaStatusServicoNFeABI Deserialize(System.IO.Stream s) => (PedidoConsultaStatusServicoNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref PedidoConsultaStatusServicoNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref PedidoConsultaStatusServicoNFeABI obj)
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

    public static PedidoConsultaStatusServicoNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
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

    public static async Task<PedidoConsultaStatusServicoNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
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
/// Retorno da consulta do status do serviço (retConsStatServNFeABI).
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("retConsStatServNFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class RetornoConsultaStatusServicoNFeABI
{
    private DateTime? dataHoraRecebimentoField;
    private DateTime? dataHoraRetornoField;
    private static XmlSerializer sSerializer;

    [XmlAttribute("versao")]
    public string Versao { get; set; } = "1.00";

    [XmlElement("tpAmb")]
    public Ambiente Ambiente { get; set; }

    [XmlElement("verAplic")]
    public string VersaoAplicativo { get; set; }

    [XmlElement("cStat")]
    public string RetornoCodigo { get; set; }

    [XmlElement("xMotivo")]
    public string RetornoDescricao { get; set; }

    [XmlElement("cUF")]
    public OrgaoIBGE UF { get; set; }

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

    [XmlElement("tMed")]
    public string TempoMedio { get; set; }

    [XmlIgnore()]
    public DateTime? DataHoraRetorno
    {
        get => dataHoraRetornoField;
        set
        {
            if (dataHoraRetornoField != value)
            {
                dataHoraRetornoField = value;
                OnPropertyChanged(nameof(DataHoraRetorno));
            }
        }
    }

    [XmlElement("dhRetorno")]
    public string DataHoraRetornoXml
    {
        get => dataHoraRetornoField.HasValue ? $"{dataHoraRetornoField.Value:yyyy-MM-ddTHH:mm:ssK}" : null;
        set => DataHoraRetorno = string.IsNullOrWhiteSpace(value) ? null : DateTime.Parse(value);
    }

    public bool ShouldSerializeDataHoraRetornoXml() => dataHoraRetornoField.HasValue;

    [XmlElement("xObs")]
    public string Observacao { get; set; }

    private static void OnPropertyChanged(string propertyName) { }

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(RetornoConsultaStatusServicoNFeABI));

    /// <summary>
    /// Serializes current RetornoConsultaStatusServicoNFeABI object into an XML document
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

    public static RetornoConsultaStatusServicoNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (RetornoConsultaStatusServicoNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static RetornoConsultaStatusServicoNFeABI Deserialize(System.IO.Stream s) => (RetornoConsultaStatusServicoNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref RetornoConsultaStatusServicoNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref RetornoConsultaStatusServicoNFeABI obj)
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

    public static RetornoConsultaStatusServicoNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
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

    public static async Task<RetornoConsultaStatusServicoNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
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
/// Retorno da autorização da NFe-ABI (retNFeABI).
/// </summary>
[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi")]
[XmlRoot("retNFeABI", Namespace = "http://www.portalfiscal.inf.br/nfeabi", IsNullable = false)]
public partial class RetornoAutorizacaoNFeABI
{
    private DateTime? dataHoraRecebimentoField;
    private static XmlSerializer sSerializer;

    [XmlAttribute("versao")]
    public string Versao { get; set; } = "1.00";

    [XmlElement("tpAmb")]
    public Ambiente Ambiente { get; set; }

    [XmlElement("verAplic")]
    public string VersaoAplicativo { get; set; }

    [XmlElement("cStat")]
    public string RetornoCodigo { get; set; }

    [XmlElement("xMotivo")]
    public string RetornoDescricao { get; set; }

    [XmlElement("cUF")]
    public OrgaoIBGE UF { get; set; }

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

    [XmlElement("protNFeABI")]
    public ProtocoloNFeABI ProtocoloAutorizacao { get; set; }

    private static void OnPropertyChanged(string propertyName) { }

    private static XmlSerializer Serializer => sSerializer ??= new XmlSerializer(typeof(RetornoAutorizacaoNFeABI));

    /// <summary>
    /// Serializes current RetornoAutorizacaoNFeABI object into an XML document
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

    public static RetornoAutorizacaoNFeABI Deserialize(string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (RetornoAutorizacaoNFeABI)Serializer.Deserialize(xmlReader);
    }

    public static RetornoAutorizacaoNFeABI Deserialize(System.IO.Stream s) => (RetornoAutorizacaoNFeABI)Serializer.Deserialize(s);

    public static bool CanDeserialize(string xml, ref RetornoAutorizacaoNFeABI obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref RetornoAutorizacaoNFeABI obj)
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

    public static RetornoAutorizacaoNFeABI LoadFrom(System.IO.Stream source, bool close_stream = true)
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

    public static async Task<RetornoAutorizacaoNFeABI> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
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


