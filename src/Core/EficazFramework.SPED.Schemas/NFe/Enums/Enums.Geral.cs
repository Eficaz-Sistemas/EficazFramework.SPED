using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

// ############
// CABEÇALHO '
// ############

[System.Xml.Serialization.XmlType(TypeName = "TAmb", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum Ambiente
{
    [EnumMember(Value="1")]
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Enum_Ambiente_Producao")]
    Producao = 1,
    [EnumMember(Value = "2")]
    [System.Xml.Serialization.XmlEnum("2")]
    [System.ComponentModel.Description("Enum_Ambiente_Homologacao")]
    Homologacao = 2
}

[System.Xml.Serialization.XmlType(TypeName = "TConsNFeDestXServ", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum ServicoSolicitado
{

    /// <summary>
    /// Web Service 'nfeConsultaNFDest'
    /// </summary>
    /// <remarks></remarks>
    [System.Xml.Serialization.XmlEnum("CONSULTAR NFE DEST")]
    [System.ComponentModel.Description("Enum_ServicoSolicitado_ConsultaNFeDest")]
    CONSULTARNFEDEST
}

[System.Xml.Serialization.XmlType(TypeName = "ItemChoiceType1", Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum PersonalidadeJuridica
{

    /// <summary>
    /// CNPJ: 14 dígitos
    /// </summary>
    /// <remarks></remarks>
    CNPJ,

    /// <summary>
    /// CPF: 11 dígitos
    /// </summary>
    /// <remarks></remarks>
    CPF
}

[System.Xml.Serialization.XmlType(TypeName = "TRetConsNFeDestRetResCancCSitNFe", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum SituacaoNFe
{
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Autorizada")]
    Autorizada = 1,
    [System.Xml.Serialization.XmlEnum("2")]
    [System.ComponentModel.Description("Denegada")]
    Denegada = 2,
    [System.Xml.Serialization.XmlEnum("3")]
    [System.ComponentModel.Description("Cancelada")]
    Cancelada = 3
}

[System.Xml.Serialization.XmlType(TypeName = "TRetConsNFeDestRetResCancCSitConf", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum SituacaoManifestacaoDestinatario
{
    [System.Xml.Serialization.XmlEnum("0")]
    [System.ComponentModel.Description("Sem manifestação")]
    SemManifestacao = 0,
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Confirmada")]
    Confirmada = 1,
    [System.Xml.Serialization.XmlEnum("2")]
    [System.ComponentModel.Description("Desconhecida")]
    Desconhecida = 2,
    [System.Xml.Serialization.XmlEnum("3")]
    [System.ComponentModel.Description("Não realizada")]
    NaoRealizada = 3,
    [System.Xml.Serialization.XmlEnum("4")]
    [System.ComponentModel.Description("Ciência")]
    Ciencia = 4
}

[System.Xml.Serialization.XmlType(TypeName = "TCOrgaoIBGE", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum OrgaoIBGE
{
    [System.ComponentModel.Description("Rondônia")] // , False)>
    [System.Xml.Serialization.XmlEnum("11")]
    RO = 11,
    [System.ComponentModel.Description("Acre")] // , False)>
    [System.Xml.Serialization.XmlEnum("12")]
    AC = 12,
    [System.ComponentModel.Description("Amazonas")] // , False)>
    [System.Xml.Serialization.XmlEnum("13")]
    AM = 13,
    [System.ComponentModel.Description("Roraima")] // , False)>
    [System.Xml.Serialization.XmlEnum("14")]
    RR = 14,
    [System.ComponentModel.Description("Pará")] // , False)>
    [System.Xml.Serialization.XmlEnum("15")]
    PA = 15,
    [System.ComponentModel.Description("Amapá")] // , False)>
    [System.Xml.Serialization.XmlEnum("16")]
    AP = 16,
    [System.ComponentModel.Description("Tocantins")] // , False)>
    [System.Xml.Serialization.XmlEnum("17")]
    TO = 17,
    [System.ComponentModel.Description("Maranhão")] // , False)>
    [System.Xml.Serialization.XmlEnum("21")]
    MA = 21,
    [System.ComponentModel.Description("Piauí")] // , False)>
    [System.Xml.Serialization.XmlEnum("22")]
    PI = 22,
    [System.ComponentModel.Description("Ceará")] // , False)>
    [System.Xml.Serialization.XmlEnum("23")]
    CE = 23,
    [System.ComponentModel.Description("Rio Grande do Norte")] // , False)>
    [System.Xml.Serialization.XmlEnum("24")]
    RN = 24,
    [System.ComponentModel.Description("Paraíba")] // , False)>
    [System.Xml.Serialization.XmlEnum("25")]
    PB = 25,
    [System.ComponentModel.Description("Pernambuco")] // , False)>
    [System.Xml.Serialization.XmlEnum("26")]
    PE = 26,
    [System.ComponentModel.Description("Alagoas")] // , False)>
    [System.Xml.Serialization.XmlEnum("27")]
    AL = 27,
    [System.ComponentModel.Description("Sergipe")] // , False)>
    [System.Xml.Serialization.XmlEnum("28")]
    SE = 28,
    [System.ComponentModel.Description("Bahia")] // , False)>
    [System.Xml.Serialization.XmlEnum("29")]
    BA = 29,
    [System.ComponentModel.Description("Minas Gerais")] // , False)>
    [System.Xml.Serialization.XmlEnum("31")]
    MG = 31,
    [System.ComponentModel.Description("Espírito Santo")] // , False)>
    [System.Xml.Serialization.XmlEnum("32")]
    ES = 32,
    [System.ComponentModel.Description("Rio de Janeiro")] // , False)>
    [System.Xml.Serialization.XmlEnum("33")]
    RJ = 33,
    [System.ComponentModel.Description("São Paulo")] // , False)>
    [System.Xml.Serialization.XmlEnum("35")]
    SP = 35,
    [System.ComponentModel.Description("Paraná")] // , False)>
    [System.Xml.Serialization.XmlEnum("41")]
    PR = 41,
    [System.ComponentModel.Description("Santa Catarina")] // , False)>
    [System.Xml.Serialization.XmlEnum("42")]
    SC = 42,
    [System.ComponentModel.Description("Rio Grande do Sul")] // , False)>
    [System.Xml.Serialization.XmlEnum("43")]
    RS = 43,
    [System.ComponentModel.Description("Mato Grosso do Sul")] // , False)>
    [System.Xml.Serialization.XmlEnum("50")]
    MS = 50,
    [System.ComponentModel.Description("Mato Grosso")] // , False)>
    [System.Xml.Serialization.XmlEnum("51")]
    MT = 51,
    [System.ComponentModel.Description("Goiás")] // , False)>
    [System.Xml.Serialization.XmlEnum("52")]
    GO = 52,
    [System.ComponentModel.Description("Distrito Federal")]
    [System.Xml.Serialization.XmlEnum("53")]
    DF = 53,
    [System.ComponentModel.Description("Distrito Federal")] // , False)>
    [System.Xml.Serialization.XmlEnum("")]
    NN = 0,
    [System.ComponentModel.Description("Enum_OrgaoIBGE_SCAN")]
    [System.Xml.Serialization.XmlEnum("90")]
    SefazNacional_SVCAN = 90,
    [System.ComponentModel.Description("Enum_OrgaoIBGE_SVAN")]
    [System.Xml.Serialization.XmlEnum("91")]
    SefazNacional_SVCRS = 91,
    [System.ComponentModel.Description("Enum_OrgaoIBGE_AN")]
    [System.Xml.Serialization.XmlEnum("92")]
    SefazNacional_AN = 92,
    [System.ComponentModel.Description("Enum_OrgaoIBGE_SVAN")]
    [System.Xml.Serialization.XmlEnum("93")]
    SefazNacional_SVCSP = 93,
    [System.ComponentModel.Description("Exporacao")] // , False)>
    [System.Xml.Serialization.XmlEnum("99")]
    EX = 99
}

[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum Estado
{
    [System.ComponentModel.Description("Acre")] // , False)>
    AC,
    [System.ComponentModel.Description("Alagoas")] // , False)>
    AL,
    [System.ComponentModel.Description("Amazonas")] // , False)>
    AM,
    [System.ComponentModel.Description("Amapá")] // , False)>
    AP,
    [System.ComponentModel.Description("Bahia")] // , False)>
    BA,
    [System.ComponentModel.Description("Ceará")] // , False)>
    CE,
    [System.ComponentModel.Description("Distrito Federal")] // , False)>
    DF,
    [System.ComponentModel.Description("Espírito Santo")] // , False)>
    ES,
    [System.ComponentModel.Description("Goiás")] // , False)>
    GO,
    [System.ComponentModel.Description("Maranhão")] // , False)>
    MA,
    [System.ComponentModel.Description("Minas Gerais")] // , False)>
    MG,
    [System.ComponentModel.Description("Mato Grosso do Sul")] // , False)>
    MS,
    [System.ComponentModel.Description("Mato Grosso")] // , False)>
    MT,
    [System.ComponentModel.Description("Pará")] // , False)>
    PA,
    [System.ComponentModel.Description("Paraíba")] // , False)>
    PB,
    [System.ComponentModel.Description("Pernambuco")] // , False)>
    PE,
    [System.ComponentModel.Description("Piauí")] // , False)>
    PI,
    [System.ComponentModel.Description("Paraná")] // , False)>
    PR,
    [System.ComponentModel.Description("Rio de Janeiro")] // , False)>
    RJ,
    [System.ComponentModel.Description("Rio Grande do Norte")] // , False)>
    RN,
    [System.ComponentModel.Description("Rondônia")] // , False)>
    RO,
    [System.ComponentModel.Description("Roraima")] // , False)>
    RR,
    [System.ComponentModel.Description("Rio Grande do Sul")] // , False)>
    RS,
    [System.ComponentModel.Description("Santa Catarina")] // , False)>
    SC,
    [System.ComponentModel.Description("Sergipe")] // , False)>
    SE,
    [System.ComponentModel.Description("São Paulo")] // , False)>
    SP,
    [System.ComponentModel.Description("Tocantins")] // , False)>
    TO,
    [System.ComponentModel.Description("Enum_Estado_EX")]
    EX
}

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum ModeloDocumento
{
    [System.ComponentModel.Description("Enum_ModeloDocumento_55")]
    [System.Xml.Serialization.XmlEnum("55")]
    NFe = 55,
    [System.ComponentModel.Description("Enum_ModeloDocumento_65")]
    [System.Xml.Serialization.XmlEnum("65")]
    NFCe = 65
}
