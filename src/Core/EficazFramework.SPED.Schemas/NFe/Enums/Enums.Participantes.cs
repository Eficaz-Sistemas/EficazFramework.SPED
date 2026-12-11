using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "TNFeInfNFeIdeIndPag", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]


public enum IndicadorIeDestinatario
{
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("1 – Contribuinte ICMS, pagamento à vista")]
    Contribuinte = 1,

    [System.Xml.Serialization.XmlEnum("2")]
    [System.ComponentModel.Description("2 – Contribuinte isento de inscrição")]
    Isento = 2,

    [System.Xml.Serialization.XmlEnum("9")]
    [System.ComponentModel.Description("9 – Não Contribuinte")]
    NaoContribuinte = 9
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum RegimeTributario
{
    [System.ComponentModel.Description("Enum_RegimeTributario_SN")]
    [System.Xml.Serialization.XmlEnum("1")]
    SimplesNacional = 1,
    [System.ComponentModel.Description("Enum_RegimeTributario_SNExcesso")]
    [System.Xml.Serialization.XmlEnum("2")]
    SimplesNacionalExcesso = 2,
    [System.ComponentModel.Description("Enum_RegimeTributario_Normal")]
    [System.Xml.Serialization.XmlEnum("3")]
    RegimeNormal = 3,
    [System.ComponentModel.Description("Enum_RegimeTributario_Mei")]
    [System.Xml.Serialization.XmlEnum("4")]
    Mei = 4

}
