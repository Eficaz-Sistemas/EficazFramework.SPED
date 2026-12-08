using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum FormaTransporte
{
    [System.ComponentModel.Description("Enum_FormaTransporte_Balsa")]
    balsa,
    [System.ComponentModel.Description("Enum_FormaTransporte_Reboque")]
    reboque,
    [System.ComponentModel.Description("Enum_FormaTransporte_Vagao")]
    vagao,
    [System.ComponentModel.Description("Enum_FormaTransporte_Veiculo")]
    veicTransp
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum ModalidadeFrete
{
    [System.ComponentModel.Description("Enum_ModalidadeFrete_Emitente")]
    [System.Xml.Serialization.XmlEnum("0")]
    Emitente = 0,
    [System.ComponentModel.Description("Enum_ModalidadeFrete_Destinatario")]
    [System.Xml.Serialization.XmlEnum("1")]
    Destinatario = 1,
    [System.ComponentModel.Description("Enum_ModalidadeFrete_Outros")]
    [System.Xml.Serialization.XmlEnum("2")]
    Outros = 2,
    [System.ComponentModel.Description("Enum_ModalidadeFrete_ProprioRemetente")]
    [System.Xml.Serialization.XmlEnum("3")]
    ProprioRemetente = 3,
    [System.ComponentModel.Description("Enum_ModalidadeFrete_ProprioDestinatario")]
    [System.Xml.Serialization.XmlEnum("4")]
    ProprioDestinatario = 4,
    [System.ComponentModel.Description("Enum_ModalidadeFrete_SemFrete")]
    [System.Xml.Serialization.XmlEnum("9")]
    SemFrete = 9
}
