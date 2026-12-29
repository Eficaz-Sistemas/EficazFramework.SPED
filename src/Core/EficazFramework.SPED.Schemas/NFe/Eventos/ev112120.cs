using EficazFramework.SPED.Schemas.DFeBase;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Informações do Evento de Importação em ALC/ZFM não convertida em isenção
/// </summary>
[XmlType("ev112120", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public class ev112120 : IbsCbsEventoBase
{
    [XmlElement("gConsumo")]
    public List<ConsumoImob> Consumos { get; set; } = [];
}

/// <summary>
/// Informações de itens integrados ao ativo imobilizado
/// </summary>
public class ConsumoImob
{
    /// <summary>
    /// Corresponde ao atributo “nItem” do elemento “det” da NF-e de importação
    /// </summary>
    [XmlAttribute("nItem")]
    public string NItem { get; set; } = null!;

    /// <summary>
    /// Valor do IBS correspondente à quantidade que não atendeu aos requisitos para a conversão em isenção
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
    /// Valor do CBS correspondente à quantidade que não atendeu aos requisitos para a conversão em isenção
    /// </summary>
    [XmlIgnore]
    public decimal VCBS { get; set; }

    [XmlElement("vCBS")]
    public string VCBS_XML
    {
        get => DfeFormat.Decimal(VCBS, 2, 2)!;
        set => VCBS = DfeFormat.ParseDecimal(value) ?? 0;
    }

    [XmlElement("gControleEstoque")]
    public ControleEstoqueImob? ControleEstoque { get; set; }
}


public class ControleEstoqueImob
{
    /// <summary>
    /// Informar a quantidade que não atendeu os requisitos para a conversão em isenção
    /// </summary>
    [XmlIgnore]
    public decimal Qtde { get; set; }

    [XmlElement("qtde")]
    public string Qtde_XML
    {
        get => DfeFormat.Decimal(Qtde, 4, 4)!;
        set => Qtde = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Informar a unidade relativa ao campo gConsumo
    /// </summary>
    [XmlElement("unidade")]
    public string Unidade { get; set; }
}
