using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

/* TODO ERROR: Skipped EndRegionDirectiveTrivia */
/* TODO ERROR: Skipped RegionDirectiveTrivia */

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum CST_COFINS
{
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpTribAliqNormal")]
    [System.Xml.Serialization.XmlEnum("01")]
    AliquotaNormal = 1,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpTribAliqDif")]
    [System.Xml.Serialization.XmlEnum("02")]
    AliquotaDiferenciada = 2,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpTribAliqUnProd")]
    [System.Xml.Serialization.XmlEnum("03")]
    TributavelQuant = 3,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpTribMonoAliqZero")]
    [System.Xml.Serialization.XmlEnum("04")]
    TribMonofasica = 4,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpTribST")]
    [System.Xml.Serialization.XmlEnum("05")]
    SubstituicaoTributaria = 5,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpTribAliqZero")]
    [System.Xml.Serialization.XmlEnum("06")]
    AliqZero = 6,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpIsenta")]
    [System.Xml.Serialization.XmlEnum("07")]
    Isenta = 7,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpSemIncidencia")]
    [System.Xml.Serialization.XmlEnum("08")]
    SemIncidencia = 8,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpSuspensao")]
    [System.Xml.Serialization.XmlEnum("09")]
    Suspensao = 9,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_SaidasOutras")]
    [System.Xml.Serialization.XmlEnum("49")]
    OutrasOpSaidas = 49,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpCreditoMercInterno")]
    [System.Xml.Serialization.XmlEnum("50")]
    CreditoTribMercadoInterno = 50,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpCreditoNTMercInterno")]
    [System.Xml.Serialization.XmlEnum("51")]
    CreditoNaoTribMercadoInterno = 51,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpCreditoExp")]
    [System.Xml.Serialization.XmlEnum("52")]
    CreditoTribExportacao = 52,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpCreditoTribNTMercInterno")]
    [System.Xml.Serialization.XmlEnum("53")]
    CreditoTribNaoTribMercadoInterno = 53,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpCreditoMercIntExp")]
    [System.Xml.Serialization.XmlEnum("54")]
    CreditoTribMercadoInternoExportacao = 54,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpCreditoNTMercIntExp")]
    [System.Xml.Serialization.XmlEnum("55")]
    CreditoNaoTribMercadoInternoExportacao = 55,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpCreditoTribNTMercIntExp")]
    [System.Xml.Serialization.XmlEnum("56")]
    CreditoTribNaoTribMercadoInternoExportacao = 56,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_CreditoPresMercInterno")]
    [System.Xml.Serialization.XmlEnum("60")]
    CredPresumidoTribMercadoInterno = 60,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_CreditoPresNTMercInterno")]
    [System.Xml.Serialization.XmlEnum("61")]
    CredPresumidoNaoTribMercadoInterno = 61,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_CreditoPresExportacao")]
    [System.Xml.Serialization.XmlEnum("62")]
    CredPresumidoTribExportacao = 62,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_CreditoPresTribNTMercInt")]
    [System.Xml.Serialization.XmlEnum("63")]
    CredPresumidoTribNaoTribMercadoInterno = 63,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_CreditoPresTribMercIntExp")]
    [System.Xml.Serialization.XmlEnum("64")]
    CredPresumidoMercadoInternoExportacao = 64,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_CreditoPresNTTribMercIntExp")]
    [System.Xml.Serialization.XmlEnum("65")]
    CredPresumidoNaoTribMercadoInternoExportacao = 65,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_CreditoPresTribNTMercIntExp")]
    [System.Xml.Serialization.XmlEnum("66")]
    CredPresumidoTribNaoTribMercadoInternoExportacao = 66,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_CreditoPresOutras")]
    [System.Xml.Serialization.XmlEnum("67")]
    CredPresumidoOutrasOp = 67,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpAquisSemCredito")]
    [System.Xml.Serialization.XmlEnum("70")]
    AquisSemDireitoCredito = 70,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpAquisIsencao")]
    [System.Xml.Serialization.XmlEnum("71")]
    AquisIsencao = 71,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpAquisSuspensao")]
    [System.Xml.Serialization.XmlEnum("72")]
    AquisSuspensao = 72,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpAquisAliqZero")]
    [System.Xml.Serialization.XmlEnum("73")]
    AquisAliqZero = 73,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpAquisSemIncidencia")]
    [System.Xml.Serialization.XmlEnum("74")]
    AquisSemIncidencia = 74,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpAquisST")]
    [System.Xml.Serialization.XmlEnum("75")]
    AquisST = 75,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OpAquisOutras")]
    [System.Xml.Serialization.XmlEnum("98")]
    OutrasOpEntradas = 98,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_OutrasOperacoes")]
    [System.Xml.Serialization.XmlEnum("99")]
    OutrasOp = 99,
    [System.ComponentModel.Description("Enum_PISCOFINS_CST_NotValid")]
    [System.Xml.Serialization.XmlEnum("999")]
    NotValid = 999
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "ItemChoiceTypeCOFINS", Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum Tributacao_COFINS_Identifier
{
    COFINSAliq,
    COFINSNT,
    COFINSOutr,
    COFINSQtde
}

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum DetalhamentoCOFINSST_ModoCalculo
{


    /// <remarks/>
    pPIS,

    /// <remarks/>
    qBCProd,

    /// <remarks/>
    vAliqProd,

    /// <remarks/>
    vBC
}
