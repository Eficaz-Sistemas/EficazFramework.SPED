using EficazFramework.SPED.Schemas.DFeBase;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Informações do Evento de Solicitação de Apropriação de crédito presumido
/// </summary>
[XmlType("ev211110", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public class ev211110 : IbsCbsEventoBase
{
    public ev211110() => Descricao = "Solicitação de Apropriação de crédito presumido";

    /// <summary>
    /// Crédito presumido por item do documento referenciado
    /// </summary>
    [XmlElement("gCredPresOper")]
    public List<CreditoPresumidoOperacao> CreditosPresumidos { get; set; } = [];
}

/// <summary>
/// Informações de crédito presumido por item (<c>gCredPresOper</c>)
/// </summary>
public class CreditoPresumidoOperacao
{
    /// <summary>
    /// Corresponde ao atributo “nItem” do elemento “det” do documento referenciado
    /// </summary>
    [XmlAttribute("nItem")]
    public int NumeroItem { get; set; }

    /// <summary>
    /// Valor da base de cálculo do item
    /// </summary>
    [XmlIgnore]
    public decimal BaseCalculo { get; set; }

    [XmlElement("vBCCredPres")]
    public string BaseCalculo_XML
    {
        get => DfeFormat.Decimal(BaseCalculo, 2, 2)!;
        set => BaseCalculo = DfeFormat.ParseDecimal(value) ?? 0;
    }

    /// <summary>
    /// Código de classificação do crédito presumido (tabela cCredPres)
    /// </summary>
    [XmlElement("cCredPres")]
    public string Codigo { get; set; } = string.Empty;

    [XmlElement("gIBSCredPres")]
    public CreditoPresumidoTributo? Ibs { get; set; }

    [XmlElement("gCBSCredPres")]
    public CreditoPresumidoTributo? Cbs { get; set; }
}

/// <summary>
/// Percentual e valor do crédito presumido de um tributo
/// </summary>
public class CreditoPresumidoTributo
{
    [XmlIgnore]
    public decimal Percentual { get; set; }

    [XmlElement("pCredPres")]
    public string Percentual_XML
    {
        get => DfeFormat.Decimal(Percentual, 2, 4)!;
        set => Percentual = DfeFormat.ParseDecimal(value) ?? 0;
    }

    [XmlIgnore]
    public decimal Valor { get; set; }

    [XmlElement("vCredPres")]
    public string Valor_XML
    {
        get => DfeFormat.Decimal(Valor, 2, 2)!;
        set => Valor = DfeFormat.ParseDecimal(value) ?? 0;
    }
}
