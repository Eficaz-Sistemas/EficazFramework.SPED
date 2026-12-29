using EficazFramework.SPED.Schemas.DFeBase;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Informações do Evento de Perecimento, perda, roubo ou furto durante o transporte contratado pelo adquirente
/// </summary>
[XmlType("ev211124", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public class ev211124 : IbsCbsEventoBase
{
    [XmlElement("gPerecimento")]
    public List<PerecimentoAdq>? Perecimento { get; set; }
}

/// <summary>
/// Informações por item da Nota de Aquisição
/// </summary>
public class PerecimentoAdq
{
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

    [XmlElement("gControleEstoque")]
    public PerecimentoControleEstoqueAdq ControleEstoque { get; set; } = new();

    /// <summary>
    /// Corresponde ao atributo “nItem” do elemento “det” da NF-e de importação
    /// </summary>
    [XmlAttribute("nItem")]
    public int NItem { get; set; }
}

public class PerecimentoControleEstoqueAdq
{
    /// <summary>
    /// Informar a quantidade que foi objeto de roubo, perda, furto ou perecimento
    /// </summary>
    [XmlIgnore]
    public decimal QPerecimento { get; set; }

    [XmlElement("qPerecimento")]
    public string QPerecimento_XML
    {
        get => DfeFormat.Decimal(QPerecimento, 4, 4)!;
        set => QPerecimento = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Informar a unidade relativa ao campo qPerecimento
    /// </summary>
    [XmlElement("uPerecimento")]
    public string UPerecimento { get; set; } = string.Empty;
}


