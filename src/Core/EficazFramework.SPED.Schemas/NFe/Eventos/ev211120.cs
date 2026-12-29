using EficazFramework.SPED.Schemas.DFeBase;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Informações do Evento de Destinação de item para consumo pessoal
/// </summary>
[XmlType("ev211120", Namespace = "http://www.portalfiscal.inf.br/nfe")]
[Obsolete("O evento 211120 foi eliminado pela NT 2025.002-RTC v1.40: não envie. A classe serve para ler XML antigo.")]
public class ev211120 : IbsCbsEventoBase
{
    /// <summary>
    /// Informações por item da NF-e de Aquisição
    /// </summary>
    [XmlElement("gConsumo")]
    public List<Consumo> Consumo { get; set; } = [];
}

/// <summary>
/// Informações por item da NF-e de Aquisição
/// </summary>
public class Consumo
{
    /// <summary>
    /// Corresponde ao atributo “nItem” do elemento “det” da NF-e de importação
    /// </summary>
    [XmlAttribute("nItem")]
    public int NItem { get; set; }

    /// <summary>
    /// Valor do IBS na nota de aquisição correspondente à quantidade destinada a uso e consumo pessoal
    /// </summary>
    [XmlIgnore]
    public decimal VIBS { get; set; }

    [XmlElement("vIBS")]
    public string VIBS_XML
    {
        get => DfeFormat.Decimal(VIBS, 2, 2)!;
        set => VIBS = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Valor da CBS na nota de aquisição correspondente à quantidade destinada a uso e consumo pessoal
    /// </summary>
    [XmlIgnore]
    public decimal VCBS { get; set; }

    [XmlElement("vCBS")]
    public string VCBS_XML
    {
        get => DfeFormat.Decimal(VCBS, 2, 2)!;
        set => VCBS = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Controle de estoque para consumo pessoal
    /// </summary>
    [XmlElement("gControleEstoque")]
    public ControleEstoqueConsumo ControleEstoque { get; set; } = new();

    /// <summary>
    /// Documento Fiscal Eletrônico Referenciado
    /// </summary>
    [XmlElement("DFeReferenciado")]
    public DFeReferenciadoConsumo DFeReferenciado { get; set; } = new();
}

/// <summary>
/// Controle de estoque para consumo pessoal
/// </summary>
public class ControleEstoqueConsumo
{
    /// <summary>
    /// Informar a quantidade para consumo de pessoa física
    /// </summary>
    [XmlIgnore]
    public decimal QConsumo { get; set; }

    [XmlElement("qConsumo")]
    public string QConsumo_XML
    {
        get => DfeFormat.Decimal(QConsumo, 4, 4)!;
        set => QConsumo = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Informar a unidade relativa ao campo gConsumo
    /// </summary>
    [XmlElement("uConsumo")]
    public string UConsumo { get; set; } = string.Empty;
}

/// <summary>
/// Documento Fiscal Eletrônico Referenciado
/// </summary>
public class DFeReferenciadoConsumo
{
    /// <summary>
    /// Informar a chave da nota (NFe ou NFCe) emitida para o fornecimento nos casos em que a legislação obriga a emissão de documento fiscal.
    /// </summary>
    [XmlElement("chaveAcesso")]
    public string ChaveAcesso { get; set; } = string.Empty;

    /// <summary>
    /// Corresponde ao atributo “nItem” do elemento “det” do documento referenciado
    /// </summary>
    [XmlElement("nItem")]
    public int NItem { get; set; }
}

