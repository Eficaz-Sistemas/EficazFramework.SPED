using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

/* TODO ERROR: Skipped EndRegionDirectiveTrivia */
/* TODO ERROR: Skipped RegionDirectiveTrivia */

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum CST_IPI
{
    [System.ComponentModel.Description("Enum_IPI_CST_EntrRecupCredito")]
    [System.Xml.Serialization.XmlEnum("00")]
    EntradaCredito = 0,
    [System.ComponentModel.Description("Enum_IPI_CST_EntrTribAliqZero")]
    [System.Xml.Serialization.XmlEnum("01")]
    EntAliqZero = 1,
    [System.ComponentModel.Description("Enum_IPI_CST_EntrIsenta")]
    [System.Xml.Serialization.XmlEnum("02")]
    EntIsenta = 2,
    [System.ComponentModel.Description("Enum_IPI_CST_EntrNaoTrib")]
    [System.Xml.Serialization.XmlEnum("03")]
    EntNTributada = 3,
    [System.ComponentModel.Description("Enum_IPI_CST_EntrImune")]
    [System.Xml.Serialization.XmlEnum("04")]
    EntImune = 4,
    [System.ComponentModel.Description("Enum_IPI_CST_EntrSuspensao")]
    [System.Xml.Serialization.XmlEnum("05")]
    EntSuspensao = 5,
    [System.ComponentModel.Description("Enum_IPI_CST_EntrOutras")]
    [System.Xml.Serialization.XmlEnum("49")]
    OutrasEntradas = 49,
    [System.ComponentModel.Description("Enum_IPI_CST_SaidaTrib")]
    [System.Xml.Serialization.XmlEnum("50")]
    SaidaTributada = 50,
    [System.ComponentModel.Description("Enum_IPI_CST_SaidaTribAliqZero")]
    [System.Xml.Serialization.XmlEnum("51")]
    SaiAliqZero = 51,
    [System.ComponentModel.Description("Enum_IPI_CST_SaidaIsenta")]
    [System.Xml.Serialization.XmlEnum("52")]
    SaiIsenta = 52,
    [System.ComponentModel.Description("Enum_IPI_CST_SaidaNaoTrib")]
    [System.Xml.Serialization.XmlEnum("53")]
    SaiNTributada = 53,
    [System.ComponentModel.Description("Enum_IPI_CST_SaidaImune")]
    [System.Xml.Serialization.XmlEnum("54")]
    SaiImune = 54,
    [System.ComponentModel.Description("Enum_IPI_CST_SaidaSuspensao")]
    [System.Xml.Serialization.XmlEnum("55")]
    SaiSuspensao = 55,
    [System.ComponentModel.Description("Enum_IPI_CST_SaidaOutras")]
    [System.Xml.Serialization.XmlEnum("99")]
    OutrasSaidas = 99
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "ItemChoiceTypeIPITrib", Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum Tributacao_IPI_Identifier
{
    IPINT,
    IPITrib
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "ItemChoiceTypeIPISTTrib", Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum Tributacao_IPI_ST_Identifier
{
    IPINT,
    IPITrib
}

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum DetalhamentoIPI_Tributado_ModoCalculo
{

    /// <remarks/>
    pIPI,

    /// <remarks/>
    qUnid,

    /// <remarks/>
    vBC,

    /// <remarks/>
    vUnid
}
