using EficazFramework.SPED.Schemas.DFeBase;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Informações do Evento de Imobilização de Item
/// </summary>
[XmlType("ev211130", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public class ev211130 : IbsCbsEventoBase
{
    /// <summary>
    /// Informações de itens integrados ao ativo imobilizado
    /// </summary>
    [XmlElement("gImobilizacao")]
    public List<Imobilizacao> Imobilizacoes { get; set; } = new();
}

public class Imobilizacao
{
    /// <summary>
    /// Valor do IBS relativo à imobilização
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
    /// Valor da CBS relativo à imobilização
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
    /// Controle de estoque do item imobilizado
    /// </summary>
    [XmlElement("gControleEstoque")]
    public ControleEstoqueImobilizacao ControleEstoque { get; set; } = new();

    /// <summary>
    /// Corresponde ao atributo “nItem” do elemento “det” da NF-e de importação
    /// </summary>
    [XmlAttribute("nItem")]
    public int NumeroItem { get; set; }
}

public class ControleEstoqueImobilizacao
{
    /// <summary>
    /// Informar a quantidade do item a ser imobilizado
    /// </summary>
    [XmlIgnore]
    public decimal QuantidadeImobilizado { get; set; }

    [XmlElement("qImobilizado")]
    public string QuantidadeImobilizado_XML
    {
        get => DfeFormat.Decimal(QuantidadeImobilizado, 4, 4)!;
        set => QuantidadeImobilizado = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Informar a unidade relativa ao campo qImobilizado
    /// </summary>
    [XmlElement("uImobilizado")]
    public string UnidadeImobilizado { get; set; } = string.Empty;
}