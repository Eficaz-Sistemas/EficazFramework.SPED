using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum TipoDocumentoReferencia
{
    [System.ComponentModel.Description("Conhecimento de Transporte Eletrônico")] // , False)>
    [System.Xml.Serialization.XmlEnum("refCTe")]
    CTe,
    [System.ComponentModel.Description("ECF - Cupom Fiscal")] // , False)>
    [System.Xml.Serialization.XmlEnum("refECF")]
    ECF,
    [System.ComponentModel.Description("Nota Fiscal")] // , False)>
    [System.Xml.Serialization.XmlEnum("refNF")]
    NF,
    [System.ComponentModel.Description("Nota Fiscal de Produtor Rural")] // , False)>
    [System.Xml.Serialization.XmlEnum("refNFP")]
    NFP,
    [System.ComponentModel.Description("Nota Fiscal Eletrônica")] // , False)>
    [System.Xml.Serialization.XmlEnum("refNFe")]
    NFe
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum ModeloECF
{
    [System.ComponentModel.Description("2B")] // , False)>
    [System.Xml.Serialization.XmlEnum("2B")]
    Modelo2B = 0,
    [System.ComponentModel.Description("2C")] // , False)>
    [System.Xml.Serialization.XmlEnum("2C")]
    Modelo2C = 1,
    [System.ComponentModel.Description("2D")] // , False)>
    [System.Xml.Serialization.XmlEnum("2D")]
    Modelo2D = 2
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum ModeloNF
{
    [System.ComponentModel.Description("Enum_ModeloDocumento_01")]
    [System.Xml.Serialization.XmlEnum("01")]
    Modelo_1 = 1
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum ModeloNFProdutor
{
    [System.ComponentModel.Description("Enum_ModeloDocumento_01")]
    [System.Xml.Serialization.XmlEnum("01")]
    Modelo_1 = 1,
    [System.ComponentModel.Description("Enum_ModeloDocumento_04")]
    [System.Xml.Serialization.XmlEnum("04")]
    Modelo_4 = 4
}
