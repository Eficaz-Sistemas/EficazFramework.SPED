using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Elemento raiz NFSe (schema `NFSe`, namespace http://www.sped.fazenda.gov.br/nfse).
/// </summary>
[XmlRoot("NFSe", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class NFSe : NFSeNacionalBase, IXmlSpedDocument
{
    private InformacoesNfse? _infNFSe;
    private XmlElement? _signature;
    private string? _versao = "1.02";

    /// <summary>
    /// Grupo de informações da NFS-e.
    /// </summary>
    [XmlElement("infNFSe")]
    public InformacoesNfse? InfNFSe
    {
        get => _infNFSe;
        set { _infNFSe = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Assinatura XML (XML Digital Signature) no namespace ds.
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

    public XmlDocumentType DocumentType => XmlDocumentType.NFS_e_Nacional;
    public DateTime? DataEmissao => InfNFSe?.DataHoraProcessamento.DateTime;
    public string Chave => InfNFSe?.Id ?? string.Empty;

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
            sSerializer ??= new XmlSerializer(typeof(NFSe));
            return sSerializer;
        }
    }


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
            return NFSeNacionalXml.Normalizar(streamReader.ReadToEnd(), NormalizarAoSerializar, Signature is not null);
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
    public static bool CanDeserialize(string xml, ref NFSe obj, ref Exception exception)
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

    public static bool CanDeserialize(string xml, ref NFSe obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static NFSe Deserialize(string xml)
    {
        // Leiautes 1.00/1.01 são aceitos somente para leitura: convertidos para a forma 1.02 antes de desserializar.
        xml = NFSeV101Upgrader.Upgrade(xml, out var versaoOriginal);
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        var obj = (NFSe)Serializer.Deserialize(xmlReader)!;
        obj.VersaoOriginal = versaoOriginal;
        return obj;
    }

    public static NFSe Deserialize(System.IO.Stream s) => Deserialize(NFSeNacionalXml.Read(s, closeStream: false));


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

    /// <summary>Grava o XML da NFS-e no stream informado (o stream é fechado ao final, como nos demais documentos).</summary>
    public virtual void SaveTo(System.IO.Stream target) => NFSeNacionalXml.SaveTo(target, Serialize());

    /// <summary>Grava o XML da NFS-e no stream informado (o stream é fechado ao final, como nos demais documentos).</summary>
    public virtual Task SaveToAsync(System.IO.Stream target) => NFSeNacionalXml.SaveToAsync(target, Serialize());


    /// <summary>
    /// Deserializes xml markup from file into an TNfeProc object
    /// </summary>
    /// <param name="source">target stream of outupt xml file</param>
    /// <param name="obj">Output TNfeProc object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanLoadFrom(System.IO.Stream source, ref NFSe obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = LoadFrom(source);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanLoadFrom(System.IO.Stream source, ref NFSe obj)
    {
        Exception exception = null;
        return CanLoadFrom(source, ref obj, ref exception);
    }

    public static NFSe LoadFrom(System.IO.Stream source) => Deserialize(NFSeNacionalXml.Read(source, closeStream: true));

    public static async Task<NFSe> LoadFromAsync(System.IO.Stream source, bool close_stream = true) =>
        Deserialize(await NFSeNacionalXml.ReadAsync(source, close_stream));
}
