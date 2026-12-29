using EficazFramework.SPED.Schemas.DFeBase;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Informações do Evento de Fornecimento não realizado com pagamento antecipado
/// </summary>
[XmlType("ev112140", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public class ev112140 : IbsCbsEventoBase
{
    /// <summary>
    /// Informações por item da Nota de Fornecimento não realizado
    /// </summary>
    [XmlElement("gItemNaoFornecido")]
    public List<ItemNaoFornecido>? ItensNaoFornecidos { get; set; }
}

/// <summary>
/// Informações por item da Nota de Fornecimento não realizado
/// </summary>
public class ItemNaoFornecido
{
    /// <summary>
    /// Valor do IBS na nota de débito de pagamento antecipado correspondente à quantidade que não foi fornecida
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
    /// Valor da CBS na nota de débito de pagamento antecipado correspondente à quantidade que não foi fornecida.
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
    public ControleEstoqueNaoFornecido ControleEstoque { get; set; } = new();

    /// <summary>
    /// Corresponde ao atributo “nItem” do elemento “det” da NF-e de importação
    /// </summary>
    [XmlAttribute("nItem")]
    public string NItem { get; set; }
}

/// <summary>
/// Controle de estoque para item não fornecido
/// </summary>
public class ControleEstoqueNaoFornecido
{
    /// <summary>
    /// Informar a quantidade que não foi fornecida e teve o imposto antecipado
    /// </summary>
    [XmlIgnore]
    public decimal QNaoFornecida { get; set; }

    [XmlElement("qNaoFornecida")]
    public string QNaoFornecida_XML
    {
        get => DfeFormat.Decimal(QNaoFornecida, 4, 4)!;
        set => QNaoFornecida = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Informar a unidade relativa ao campo qNaoFornecida
    /// </summary>
    [XmlElement("uNaoFornecida")]
    public string UNaoFornecida { get; set; }
}


