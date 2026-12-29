using System.Xml.Serialization;
using EficazFramework.SPED.Schemas.DFeBase;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Informações do Evento de Solicitação de Apropriação de Crédito de Combustível
/// </summary>
[XmlType("ev211140", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public class ev211140 : IbsCbsEventoBase
{
    /// <summary>
    /// Informações de consumo de combustíveis
    /// </summary>
    [XmlElement("gConsumoComb")]
    public List<ConsumoCombustivel> ConsumosCombustivel { get; set; } = new();
}

public class ConsumoCombustivel
{
    /// <summary>
    /// Valor do IBS relativo ao consumo de combustível na nota de aquisição
    /// </summary>
    [XmlIgnore]
    public decimal ValorIBS { get; set; }

    [XmlElement("vIBS")]
    public string ValorIBS_XML
    {
        get => DfeFormat.Decimal(ValorIBS, 2, 2)!;
        set => ValorIBS = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Valor da CBS relativo ao consumo de combustível na nota de aquisição
    /// </summary>
    [XmlIgnore]
    public decimal ValorCBS { get; set; }

    [XmlElement("vCBS")]
    public string ValorCBS_XML
    {
        get => DfeFormat.Decimal(ValorCBS, 2, 2)!;
        set => ValorCBS = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Informações de controle de estoque
    /// </summary>
    [XmlElement("gControleEstoque")]
    public ControleEstoqueCombustivel ControleEstoque { get; set; } = new();

    /// <summary>
    /// Corresponde ao atributo “nItem” do elemento “det” da NF-e de importação
    /// </summary>
    [XmlAttribute("nItem")]
    public int NumeroItem { get; set; }
}

public class ControleEstoqueCombustivel
{
    /// <summary>
    /// Informar a quantidade de consumo do item
    /// </summary>
    [XmlIgnore]
    public decimal QuantidadeCombustivel { get; set; }

    [XmlElement("qComb")]
    public string QuantidadeCombustivel_XML
    {
        get => DfeFormat.Decimal(QuantidadeCombustivel, 4, 4)!;
        set => QuantidadeCombustivel = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Informar a unidade relativa ao campo qComb
    /// </summary>
    [XmlElement("uComb")]
    public string UnidadeCombustivel { get; set; }
}