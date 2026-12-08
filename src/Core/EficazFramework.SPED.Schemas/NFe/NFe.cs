using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
[XmlRoot("procNFe", IsNullable = false)]
public partial class ProcessoNFeBase : INotifyPropertyChanged, IXmlSpedDocument
{
    public ProcessoNFeBase() : base()
    {
        nFeField = new ProcessoNFe();
    }

    private ProcessoNFe nFeField;
    private string versaoField;
    private static XmlSerializer sSerializer;

    [XmlElement("nfeProc", Namespace = "http://www.portalfiscal.inf.br/nfe")]
    public ProcessoNFe Processo
    {
        get => nFeField;        
        set
        {
            if (nFeField is null || nFeField.Equals(value) != true)
            {
                nFeField = value;
                OnPropertyChanged(nameof(Processo));
            }
        }
    }

    [XmlAttribute(AttributeName = "schema")]
    public string Schema
    {
        get => versaoField;
        set
        {
            if (versaoField is null || versaoField.Equals(value) != true)
            {
                versaoField = value;
                OnPropertyChanged(nameof(Schema));
            }
        }
    }

    private static XmlSerializer Serializer
    {
        get
        {
            sSerializer ??= new XmlSerializer(typeof(ProcessoNFeBase));
            return sSerializer;
        }
    }

    public XmlDocumentType DocumentType => XmlDocumentType.NFeWithProtocol_Base;

    public DateTime? DataEmissao => Processo.DataEmissao;

    public string Chave
    {
        get
        {
            // Return Me.Processo.Chave
            if (Processo.NFe.InformacoesNFe.Id != null)
                return System.Text.RegularExpressions.Regex.Replace(Processo.NFe.InformacoesNFe.Id, "[^0-9]", "");
            else
                return string.Empty;
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public override string ToString() => base.ToString();// Return Me.NFe.InformacoesNFe.IdentificacaoOperacao.Chave

    /// <summary>
    /// Serializes current TNfeProc object into an XML document
    /// </summary>
    /// <returns>string XML value</returns>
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
            return streamReader.ReadToEnd();
        }
        finally
        {
            streamReader?.Dispose();
            memoryStream?.Dispose();
        }
    }

    /// <summary>
    /// Deserializes workflow markup into an TNfeProc object
    /// </summary>
    /// <param name="xml">string workflow markup to deserialize</param>
    /// <param name="obj">Output TNfeProc object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanDeserialize(string xml, ref ProcessoNFeBase obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref ProcessoNFeBase obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static ProcessoNFeBase Deserialize(string xml)
    {
        System.IO.StringReader stringReader = null;
        try
        {
            stringReader = new System.IO.StringReader(xml);
            // stringReader.ReadToEnd() 'TESTING...
            return (ProcessoNFeBase)Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader));
        }
        // Return CType(Serializer.Deserialize(stringReader), ProcessoNFeBase)
        finally
        {
            stringReader?.Dispose();
        }
    }

    public static ProcessoNFeBase Deserialize(System.IO.Stream s) => (ProcessoNFeBase)Serializer.Deserialize(s);


    /// <summary>
    /// Serializes current TNfeProc object into file
    /// </summary>
    /// <param name="target">target stream of outupt xml file</param>
    /// <param name="exception">output Exception value if failed</param>
    /// <returns>true if can serialize and save into file; otherwise, false</returns>
    public virtual bool CanSaveToFile(System.IO.Stream target, ref Exception exception)
    {
        exception = null;
        try
        {
            SaveTo(target);
            return true;
        }
        catch (Exception e)
        {
            exception = e;
            return false;
        }
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            // Dim xmlFile As System.IO.FileInfo = New System.IO.FileInfo(fileName)
            // streamWriter = xmlFile.CreateText
            streamWriter.WriteLine(xmlString);
            streamWriter.Flush();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            await streamWriter.WriteLineAsync(xmlString);
            await streamWriter.FlushAsync();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }


    /// <summary>
    /// Deserializes xml markup from file into an TNfeProc object
    /// </summary>
    /// <param name="source">target stream of outupt xml file</param>
    /// <param name="obj">Output TNfeProc object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanLoadFrom(System.IO.Stream source, ref ProcessoNFeBase obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = LoadFrom(source, false);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanLoadFrom(System.IO.Stream source, ref ProcessoNFeBase obj)
    {
        Exception exception = null;
        return CanLoadFrom(source, ref obj, ref exception);
    }

    public static ProcessoNFeBase LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            // file = New System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read)
            sr = new System.IO.StreamReader(source);
            string xmlString = sr.ReadToEnd();
            // sr.Close()
            // file.Close()
            return Deserialize(xmlString);
        }
        finally
        {
            if (source != null & close_stream == true)
            {
                source.Dispose();
            }

            sr?.Dispose();
        }
    }

    public static async Task<ProcessoNFeBase> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            // file = New System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read)
            sr = new System.IO.StreamReader(source);
            string xmlString = await sr.ReadToEndAsync();
            // sr.Close()
            // file.Close()
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }
}

[Serializable()]
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
[XmlRoot("nfeProc", Namespace = "http://www.portalfiscal.inf.br/nfe", IsNullable = false)]
public partial class ProcessoNFe : INotifyPropertyChanged, IXmlSpedDocument
{
    private NFe nFeField;
    private ProtocoloRecebimento protNFeField;
    private string versaoField;
    private static XmlSerializer sSerializer;

    public NFe NFe
    {
        get => nFeField;
        set
        {
            if (nFeField is null || nFeField.Equals(value) != true)
            {
                nFeField = value;
                OnPropertyChanged(nameof(NFe));
            }
        }
    }

    [XmlElement("protNFe")]
    public ProtocoloRecebimento ProtocoloAutorizacao
    {
        get => protNFeField;
        set
        {
            if (protNFeField is null || protNFeField.Equals(value) != true)
            {
                protNFeField = value;
                OnPropertyChanged(nameof(ProtocoloAutorizacao));
            }
        }
    }

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (versaoField is null || versaoField.Equals(value) != true)
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    private static XmlSerializer Serializer
    {
        get
        {
            sSerializer ??= new XmlSerializer(typeof(ProcessoNFe));
            return sSerializer;
        }
    }

    [XmlIgnore()]
    public XmlDocumentType DocumentType => XmlDocumentType.NFeWithProtocol;

    [XmlIgnore()]
    public DateTime? DataEmissao => NFe.InformacoesNFe.IdentificacaoOperacao.DataEmissao;

    [XmlIgnore()]
    public string Chave
    {
        get
        {
            // Return Me.NFe.InformacoesNFe.Id
            if (NFe.InformacoesNFe.Id != null)
                return System.Text.RegularExpressions.Regex.Replace(NFe.InformacoesNFe.Id, "[^0-9]", "");
            else
                return string.Empty;
        }
    }


    public event PropertyChangedEventHandler PropertyChanged;

    public static void RefreshSerializer() => sSerializer = null;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    public override string ToString() => base.ToString();// Return Me.NFe.InformacoesNFe.IdentificacaoOperacao.Chave

    /// <summary>
    /// Serializes current TNfeProc object into an XML document
    /// </summary>
    /// <returns>string XML value</returns>
    public virtual string Serialize()
    {
        System.IO.StreamReader streamReader = null;
        System.IO.MemoryStream memoryStream = null;
        try
        {
            memoryStream = new System.IO.MemoryStream();
            Serializer.Serialize(memoryStream, this);
            memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
            streamReader = new System.IO.StreamReader(memoryStream);
            return streamReader.ReadToEnd();
        }
        finally
        {
            streamReader?.Dispose();
            memoryStream?.Dispose();
        }
    }

    /// <summary>
    /// Deserializes workflow markup into an TNfeProc object
    /// </summary>
    /// <param name="xml">string workflow markup to deserialize</param>
    /// <param name="obj">Output TNfeProc object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanDeserialize(string xml, ref ProcessoNFe obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref ProcessoNFe obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static ProcessoNFe Deserialize(string xml)
    {
        System.IO.StringReader stringReader = null;
        try
        {
            stringReader = new System.IO.StringReader(xml);
            // stringReader.ReadToEnd() 'TESTING...
            return (ProcessoNFe)Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader));
        }
        // Return CType(Serializer.Deserialize(stringReader), ProcessoNFeBase)
        finally
        {
            stringReader?.Dispose();
        }
    }

    public static ProcessoNFe Deserialize(System.IO.Stream s) => (ProcessoNFe)Serializer.Deserialize(s);


    /// <summary>
    /// Serializes current TNfeProc object into file
    /// </summary>
    /// <param name="target">target stream of outupt xml file</param>
    /// <param name="exception">output Exception value if failed</param>
    /// <returns>true if can serialize and save into file; otherwise, false</returns>
    public virtual bool CanSaveToFile(System.IO.Stream target, ref Exception exception)
    {
        exception = null;
        try
        {
            SaveTo(target);
            return true;
        }
        catch (Exception e)
        {
            exception = e;
            return false;
        }
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            // Dim xmlFile As System.IO.FileInfo = New System.IO.FileInfo(fileName)
            // streamWriter = xmlFile.CreateText
            streamWriter.WriteLine(xmlString);
            streamWriter.Flush();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            await streamWriter.WriteLineAsync(xmlString);
            await streamWriter.FlushAsync();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }


    /// <summary>
    /// Deserializes xml markup from file into an TNfeProc object
    /// </summary>
    /// <param name="source">target stream of outupt xml file</param>
    /// <param name="obj">Output TNfeProc object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanLoadFrom(System.IO.Stream source, ref ProcessoNFe obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = LoadFrom(source, false);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanLoadFrom(System.IO.Stream source, ref ProcessoNFe obj)
    {
        Exception exception = null;
        return CanLoadFrom(source, ref obj, ref exception);
    }

    public static ProcessoNFe LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            // file = New System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read)
            sr = new System.IO.StreamReader(source);
            string xmlString = sr.ReadToEnd();
            // sr.Close()
            // file.Close()
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }

    public static async Task<ProcessoNFe> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            // file = New System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read)
            sr = new System.IO.StreamReader(source);
            string xmlString = await sr.ReadToEndAsync();
            // sr.Close()
            // file.Close()
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }
}

[Serializable()]
[XmlType(TypeName = "NFe", Namespace = "http://www.portalfiscal.inf.br/nfe")]
[XmlRoot("NFe", Namespace = "http://www.portalfiscal.inf.br/nfe", IsNullable = false)]
public partial class NFe : INotifyPropertyChanged, IXmlSpedDocument
{
    private InformacoesNFe infNFeField;
    private InformacoesSuplementaresNFe infNFeSuplField;
    private SignatureType signatureField;
    private static XmlSerializer sSerializer;

    [XmlElement("infNFe")]
    public InformacoesNFe InformacoesNFe
    {
        get => infNFeField;
        set
        {
            if (infNFeField is null || infNFeField.Equals(value) != true)
            {
                infNFeField = value;
                OnPropertyChanged(nameof(InformacoesNFe));
            }
        }
    }

    /// <summary>
    /// Informações suplementares da NF-e (grupo ZX), com o conteúdo do QR Code do DANFE.
    /// </summary>
    [XmlElement("infNFeSupl")]
    public InformacoesSuplementaresNFe InformacoesSuplementares
    {
        get => infNFeSuplField;
        set
        {
            if (infNFeSuplField is null || infNFeSuplField.Equals(value) != true)
            {
                infNFeSuplField = value;
                OnPropertyChanged(nameof(InformacoesSuplementares));
            }
        }
    }

    [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public SignatureType Signature
    {
        get => signatureField;
        set
        {
            if (signatureField is null || signatureField.Equals(value) != true)
            {
                signatureField = value;
                OnPropertyChanged(nameof(Signature));
            }
        }
    }

    private static XmlSerializer Serializer
    {
        get
        {
            sSerializer ??= new XmlSerializer(typeof(NFe));
            return sSerializer;
        }
    }

    [XmlIgnore()]
    public XmlDocumentType DocumentType => XmlDocumentType.NFeWithoutProtocol;

    [XmlIgnore()]
    public DateTime? DataEmissao => InformacoesNFe.IdentificacaoOperacao.DataEmissao;

    [XmlIgnore()]
    public string Chave
    {
        get
        {
            // Return Me.InformacoesNFe.Id
            if (InformacoesNFe.Id != null)
                return System.Text.RegularExpressions.Regex.Replace(InformacoesNFe.Id, "[^0-9]", "");
            else
                return string.Empty;
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    /// </summary>
    /// <summary>
    /// Quando <c>true</c> (padrão), <see cref="Serialize"/> ajusta o XML de NF-e 4.00 ao XSD (ordem dos elementos, casas decimais,
    /// opcionais vazios) via <see cref="Validators.XmlValidator.Normalize(string)"/>. Não se aplica a documentos já assinados
    /// (a alteração invalidaria o digest) nem a outras versões do leiaute.
    /// </summary>
    [XmlIgnore]
    public bool NormalizarAoSerializar { get; set; } = true;

    /// <summary>
    /// Serializes current NFe object into an XML document
    /// </summary>
    /// <returns>string XML value</returns>
    public virtual string Serialize()
    {
        System.IO.StreamReader streamReader = null;
        System.IO.MemoryStream memoryStream = null;
        try
        {
            memoryStream = new System.IO.MemoryStream();
            Serializer.Serialize(memoryStream, this);
            memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
            streamReader = new System.IO.StreamReader(memoryStream);
            var xml = streamReader.ReadToEnd();
            return NormalizarAoSerializar && signatureField is null && infNFeField?.Versao == "4.00"
                ? Validators.XmlValidator.Create().ForNFe().AllowUnsigned().Normalize(xml)
                : xml;
        }
        finally
        {
            streamReader?.Dispose();
            memoryStream?.Dispose();
        }
    }

    /// <summary>
    /// Deserializes workflow markup into an TNfeProc object
    /// </summary>
    /// <param name="xml">string workflow markup to deserialize</param>
    /// <param name="obj">Output TNfeProc object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanDeserialize(string xml, ref NFe obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref NFe obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static NFe Deserialize(string xml)
    {
        System.IO.StringReader stringReader = null;
        try
        {
            stringReader = new System.IO.StringReader(xml);
            // stringReader.ReadToEnd() 'TESTING...
            return (NFe)Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader));
        }
        // Return CType(Serializer.Deserialize(stringReader), ProcessoNFeBase)
        finally
        {
            stringReader?.Dispose();
        }
    }

    public static NFe Deserialize(System.IO.Stream s) => (NFe)Serializer.Deserialize(s);


    /// <summary>
    /// Serializes current TNfeProc object into file
    /// </summary>
    /// <param name="target">target stream of outupt xml file</param>
    /// <param name="exception">output Exception value if failed</param>
    /// <returns>true if can serialize and save into file; otherwise, false</returns>
    public virtual bool CanSaveToFile(System.IO.Stream target, ref Exception exception)
    {
        exception = null;
        try
        {
            SaveTo(target);
            return true;
        }
        catch (Exception e)
        {
            exception = e;
            return false;
        }
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            // Dim xmlFile As System.IO.FileInfo = New System.IO.FileInfo(fileName)
            // streamWriter = xmlFile.CreateText
            streamWriter.WriteLine(xmlString);
            streamWriter.Flush();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            await streamWriter.WriteLineAsync(xmlString);
            await streamWriter.FlushAsync();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }


    /// <summary>
    /// Deserializes xml markup from file into an TNfeProc object
    /// </summary>
    /// <param name="source">target stream of outupt xml file</param>
    /// <param name="obj">Output TNfeProc object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanLoadFrom(System.IO.Stream source, ref NFe obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = LoadFrom(source, false);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanLoadFrom(System.IO.Stream source, ref NFe obj)
    {
        Exception exception = null;
        return CanLoadFrom(source, ref obj, ref exception);
    }

    public static NFe LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            // file = New System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read)
            sr = new System.IO.StreamReader(source);
            string xmlString = sr.ReadToEnd();
            // sr.Close()
            // file.Close()
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }

    public static async Task<NFe> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            // file = New System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read)
            sr = new System.IO.StreamReader(source);
            string xmlString = await sr.ReadToEndAsync();
            // sr.Close()
            // file.Close()
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }
}

/// <summary>
/// Grupo ZX - Informações suplementares da NF-e (QR Code para consulta pública por dispositivo móvel).
/// </summary>
public partial class InformacoesSuplementaresNFe : INotifyPropertyChanged
{
    private string qrCodeField;
    private string urlChaveField;

    [XmlElement("qrCode")]
    public string QrCode
    {
        get => qrCodeField;
        set
        {
            if (qrCodeField is null || qrCodeField.Equals(value) != true)
            {
                qrCodeField = value;
                OnPropertyChanged(nameof(QrCode));
            }
        }
    }

    [XmlElement("urlChave")]
    public string UrlChave
    {
        get => urlChaveField;
        set
        {
            if (urlChaveField is null || urlChaveField.Equals(value) != true)
            {
                urlChaveField = value;
                OnPropertyChanged(nameof(UrlChave));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class InformacoesNFe : INotifyPropertyChanged
{
    public InformacoesNFe() : base()
    {
        // Me.canaField = New TNFeInfNFeCana()
        // Me.compraField = New TNFeInfNFeCompra()
        // Me.exportaField = New TNFeInfNFeExporta()
        // Me.infAdicField = New TNFeInfNFeInfAdic()
        // Me.cobrField = New TNFeInfNFeCobr()
        // Me.transpField = New InformacoesTransporte()
        // Me.totalField = New Totais()
        detField = [];
        // Me.entregaField = New Local()
        // Me.retiradaField = New Local()
        // Me.destField = New Destinatario()
        // Me.avulsaField = New Fisco()
        // Me.emitField = New Emitente()
        // Me.ideField = New IdentificacaoNFe()
    }

    private IdentificacaoNFe ideField;

    private Emitente emitField;

    private Fisco avulsaField;

    private Destinatario destField;

    private Local retiradaField;

    private Local entregaField;

    private List<Item> detField;

    private Totais totalField;

    private InformacoesTransporte transpField;

    private Cobranca cobrField;

    private Pagamento pagField;

    private InformacoesAdicionais infAdicField;

    private Exportacao exportaField;

    private Compra compraField;

    private Cana canaField;

    private string versaoField;

    private string idField;

    [XmlElement("ide")]
    public IdentificacaoNFe IdentificacaoOperacao
    {
        get => ideField;
        set
        {
            if (ideField is null || ideField.Equals(value) != true)
            {
                ideField = value;
                OnPropertyChanged(nameof(IdentificacaoOperacao));
            }
        }
    }

    [XmlElement("emit")]
    public Emitente Emitente
    {
        get => emitField;
        set
        {
            if (emitField is null || emitField.Equals(value) != true)
            {
                emitField = value;
                OnPropertyChanged(nameof(Emitente));
            }
        }
    }

    [XmlElement("avulsa")]
    public Fisco Avulsa
    {
        get => avulsaField;
        set
        {
            if (avulsaField is null || avulsaField.Equals(value) != true)
            {
                avulsaField = value;
                OnPropertyChanged(nameof(Avulsa));
            }
        }
    }

    [XmlElement("dest")]
    public Destinatario Destinatario
    {
        get => destField;
        set
        {
            if (destField is null || destField.Equals(value) != true)
            {
                destField = value;
                OnPropertyChanged(nameof(Destinatario));
            }
        }
    }

    [XmlElement("retirada")]
    public Local LocalRetirada
    {
        get => retiradaField;
        set
        {
            if (retiradaField is null || retiradaField.Equals(value) != true)
            {
                retiradaField = value;
                OnPropertyChanged(nameof(LocalRetirada));
            }
        }
    }

    [XmlElement("entrega")]
    public Local LocalEntrega
    {
        get => entregaField;
        set
        {
            if (entregaField is null || entregaField.Equals(value) != true)
            {
                entregaField = value;
                OnPropertyChanged(nameof(LocalEntrega));
            }
        }
    }

    /// <summary>
    /// Pessoas autorizadas a acessar o XML da NF-e (grupo <c>autXML</c>, até 10 ocorrências). Lista vazia não gera o grupo.
    /// </summary>
    [XmlElement("autXML")]
    public List<AutorizadoDownloadXml> AutorizadosDownloadXml { get; set; } = [];

    [XmlElement("det")]
    public List<Item> Items
    {
        get => detField;
        set
        {
            if (detField is null || detField.Equals(value) != true)
            {
                detField = value;
                OnPropertyChanged(nameof(Items));
            }
        }
    }

    [XmlElement("total")]
    public Totais Totais
    {
        get => totalField;
        set
        {
            if (totalField is null || totalField.Equals(value) != true)
            {
                totalField = value;
                OnPropertyChanged(nameof(Totais));
            }
        }
    }

    [XmlElement("transp")]
    public InformacoesTransporte Transporte
    {
        get => transpField;
        set
        {
            if (transpField is null || transpField.Equals(value) != true)
            {
                transpField = value;
                OnPropertyChanged(nameof(Transporte));
            }
        }
    }

    [XmlElement("cobr")]
    public Cobranca Cobranca
    {
        get => cobrField;
        set
        {
            if (cobrField is null || cobrField.Equals(value) != true)
            {
                cobrField = value;
                OnPropertyChanged(nameof(Cobranca));
            }
        }
    }

    [XmlElement("pag")]
    public Pagamento Pagamento
    {
        get => pagField;
        set
        {
            if (pagField is null || pagField.Equals(value) != true)
            {
                pagField = value;
                OnPropertyChanged(nameof(Pagamento));
            }
        }
    }

    [XmlElement("infIntermed")]
    public InformacoesNFe_infIntermed infIntermed { get; set; }

    [XmlElement("gPgtoVinc")]
    public TPgtoVinc gPgtoVinc { get; set; }

    [XmlElement("infAdic")]
    public InformacoesAdicionais InformacoesAdicionais
    {
        get => infAdicField;
        set
        {
            if (infAdicField is null || infAdicField.Equals(value) != true)
            {
                infAdicField = value;
                OnPropertyChanged(nameof(InformacoesAdicionais));
            }
        }
    }

    [XmlElement("exporta")]
    public Exportacao Exportacao
    {
        get => exportaField;
        set
        {
            if (exportaField is null || exportaField.Equals(value) != true)
            {
                exportaField = value;
                OnPropertyChanged(nameof(Exportacao));
            }
        }
    }

    [XmlElement("compra")]
    public Compra InformacaoAdicionalCompra
    {
        get => compraField;
        set
        {
            if (compraField is null || compraField.Equals(value) != true)
            {
                compraField = value;
                OnPropertyChanged(nameof(InformacaoAdicionalCompra));
            }
        }
    }

    [XmlElement("cana")]
    public Cana Cana
    {
        get => canaField;
        set
        {
            if (canaField is null || canaField.Equals(value) != true)
            {
                canaField = value;
                OnPropertyChanged(nameof(Cana));
            }
        }
    }

    [XmlElement("infRespTec")]
    public TInfRespTec infRespTec { get; set; }

    [XmlElement("infSolicNFF")]
    public InformacoesNFe_infSolicNFF infSolicNFF { get; set; }

    [XmlElement("agropecuario")]
    public InformacoesNFe_agropecuario agropecuario { get; set; }

    [XmlElement("infPAA")]
    public InformacoesNFe_infPAA infPAA { get; set; }

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (versaoField is null || versaoField.Equals(value) != true)
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
            }
        }
    }

    [XmlAttribute("Id")]
    public string Id
    {
        get => idField;
        set
        {
            if (idField is null || idField.Equals(value) != true)
            {
                idField = value;
                OnPropertyChanged(nameof(Id));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
