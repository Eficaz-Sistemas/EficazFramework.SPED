#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

public partial class NFeABI
{
    /// <summary>
    /// Quando <c>true</c> (padrão), <see cref="Serialize"/> ajusta o XML ao XSD da NFe-ABI (ordem dos elementos, casas decimais,
    /// opcionais vazios) via <see cref="Validators.XmlValidator.Normalize(string)"/>. Não se aplica a documentos já assinados.
    /// </summary>
    [XmlIgnore()]
    public bool NormalizarAoSerializar { get; set; } = true;

    public XmlDocumentType DocumentType => XmlDocumentType.NFeABIWithoutProtocol;

    public DateTime? DataEmissao => InformacoesNFeABI?.Identificacao?.DataHoraEmissao;

    /// <summary>Chave de acesso (44 caracteres; CNPJ alfanumérico), extraída do atributo <c>Id</c> (<c>NFeABI</c> + chave) de <c>infNFeABI</c>.</summary>
    public string Chave => ChaveDoId(InformacoesNFeABI?.Id);

    internal static string ChaveDoId(string id) =>
        string.IsNullOrEmpty(id) ? string.Empty : (id.StartsWith("NFeABI", StringComparison.Ordinal) ? id[6..] : id);

    /// <summary>
    /// Serializes current NFeABI object into an XML document
    /// </summary>
    public virtual string Serialize()
    {
        using var memoryStream = new System.IO.MemoryStream();
        Serializer.Serialize(memoryStream, this);
        memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
        using var streamReader = new System.IO.StreamReader(memoryStream);
        var xml = streamReader.ReadToEnd();
        return NormalizarAoSerializar && signatureField is null
            ? Validators.XmlValidator.Create().ForNFeABI().AllowUnsigned().Normalize(xml)
            : xml;
    }
}

public partial class ProcessoNFeABI
{
    public XmlDocumentType DocumentType => XmlDocumentType.NFeABIWithProtocol;

    public DateTime? DataEmissao => NFeABI?.DataEmissao;

    public string Chave => NFeABI?.Chave ?? string.Empty;
}

public partial class ProcessoEventoNFeABI
{
    public XmlDocumentType DocumentType => XmlDocumentType.NFeABIEvent;

    public DateTime? DataEmissao => Evento?.InformacaoEvento?.DataHoraEvento;

    public string Chave => Evento?.InformacaoEvento?.Chave ?? string.Empty;
}
