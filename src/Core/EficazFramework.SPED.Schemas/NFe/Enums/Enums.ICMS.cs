using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

/* TODO ERROR: Skipped RegionDirectiveTrivia */

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum CST_ICMS
{
    [System.Xml.Serialization.XmlEnum("00")]
    [System.ComponentModel.Description("00")]
    CST_00 = 0,
    [System.Xml.Serialization.XmlEnum("02")]
    [System.ComponentModel.Description("02")]
    CST_02 = 2,
    [System.ComponentModel.Description("10")]
    [System.Xml.Serialization.XmlEnum("10")]
    CST_10 = 10,
    [System.ComponentModel.Description("15")]
    [System.Xml.Serialization.XmlEnum("15")]
    CST_15 = 15,
    [System.ComponentModel.Description("20")]
    [System.Xml.Serialization.XmlEnum("20")]
    CST_20 = 20,
    [System.ComponentModel.Description("30")]
    [System.Xml.Serialization.XmlEnum("30")]
    CST_30 = 30,
    [System.ComponentModel.Description("40")]
    [System.Xml.Serialization.XmlEnum("40")]
    CST_40 = 40,
    [System.ComponentModel.Description("41")]
    [System.Xml.Serialization.XmlEnum("41")]
    CST_41 = 41,
    [System.ComponentModel.Description("50")]
    [System.Xml.Serialization.XmlEnum("50")]
    CST_50 = 50,
    [System.ComponentModel.Description("51")]
    [System.Xml.Serialization.XmlEnum("51")]
    CST_51 = 51,
    [System.ComponentModel.Description("53")]
    [System.Xml.Serialization.XmlEnum("53")]
    CST_53 = 53,
    [System.ComponentModel.Description("60")]
    [System.Xml.Serialization.XmlEnum("60")]
    CST_60 = 60,
    [System.ComponentModel.Description("61")]
    [System.Xml.Serialization.XmlEnum("61")]
    CST_61 = 61,
    [System.ComponentModel.Description("70")]
    [System.Xml.Serialization.XmlEnum("70")]
    CST_70 = 70,
    [System.ComponentModel.Description("90")]
    [System.Xml.Serialization.XmlEnum("90")]
    CST_90 = 90,
    [System.ComponentModel.Description("999")]
    [System.Xml.Serialization.XmlEnum("999")]
    CST_NA = 999
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum CSOSN_ICMS
{
    [System.ComponentModel.Description("101")]
    [System.Xml.Serialization.XmlEnum("101")]
    CST101 = 101,
    [System.ComponentModel.Description("102")]
    [System.Xml.Serialization.XmlEnum("102")]
    CST102 = 102,
    [System.ComponentModel.Description("103")]
    [System.Xml.Serialization.XmlEnum("103")]
    CST103 = 103,
    [System.ComponentModel.Description("201")]
    [System.Xml.Serialization.XmlEnum("201")]
    CST201 = 201,
    [System.ComponentModel.Description("202")]
    [System.Xml.Serialization.XmlEnum("202")]
    CST202 = 202,
    [System.ComponentModel.Description("203")]
    [System.Xml.Serialization.XmlEnum("203")]
    CST203 = 203,
    [System.ComponentModel.Description("300")]
    [System.Xml.Serialization.XmlEnum("300")]
    CST300 = 300,
    [System.ComponentModel.Description("400")]
    [System.Xml.Serialization.XmlEnum("400")]
    CST400 = 400,
    [System.ComponentModel.Description("500")]
    [System.Xml.Serialization.XmlEnum("500")]
    CST500 = 500,
    [System.ComponentModel.Description("900")]
    [System.Xml.Serialization.XmlEnum("900")]
    CST900 = 900,
    [System.ComponentModel.Description("999")]
    [System.Xml.Serialization.XmlEnum("999")]
    CSTNA = 999
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "ItemChoiceTypeICMSTrib", Namespace = "http://www.portalfiscal.inf.br/nfe", IncludeInSchema = false)]
public enum Tributacao_ICMS_Identifier
{
    ICMS00,
    ICMS02,
    ICMS10,
    ICMS15,
    ICMS20,
    ICMS30,
    ICMS40,
    ICMS51,
    ICMS53,
    ICMS60,
    ICMS61,
    ICMS70,
    ICMS90,
    ICMSPart,
    ICMSSN101,
    ICMSSN102,
    ICMSSN201,
    ICMSSN202,
    ICMSSN500,
    ICMSSN900,
    ICMSST
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST00_ModBC
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    MargeValorAgregado = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    PautaValor = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_TabeladoMaxValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    PrecoTabeladoMaxVal = 2,
    [System.ComponentModel.Description("Enum_ICMS_ModBC_Valor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ValorOperacao = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST10_ModBC
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    MargeValorAgregado = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    PautaValor = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_TabeladoMaxValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    PrecoTabeladoMaxVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_Valor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ValorOperacao = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST10_ModBCST
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_TabeladoMaxSugerido")]
    [System.Xml.Serialization.XmlEnum("0")]
    PrecoTabMaxSugerido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNegativaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    ListaNegativaVal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaPositivaValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    ListaPositivaVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNeutraValor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ListaNeutraVal = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("4")]
    MVA = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("5")]
    PautaVal = 5
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST20_ModBC
{
    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    MargeValorAgregado = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    PautaValor = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_TabeladoMaxValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    PrecoTabeladoMaxVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_Valor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ValorOperacao = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST30_ModBCST
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_TabeladoMaxSugerido")]
    [System.Xml.Serialization.XmlEnum("0")]
    PrecoTabMaxSugerido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNegativaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    ListaNegativaVal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaPositivaValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    ListaPositivaVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNeutraValor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ListaNeutraVal = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("4")]
    MVA = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("5")]
    PautaVal = 5
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST40_MotivoDesoneracao
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_Taxi")]
    [System.Xml.Serialization.XmlEnum("1")]
    Taxi = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_DefFisico")]
    [System.Xml.Serialization.XmlEnum("2")]
    DeficienteFisico = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_ProdAgrop")]
    [System.Xml.Serialization.XmlEnum("3")]
    ProdutorAgropecuario = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_FrotistaLocadora")]
    [System.Xml.Serialization.XmlEnum("4")]
    FrotistaLocadora = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_DiploConsular")]
    [System.Xml.Serialization.XmlEnum("5")]
    DiplomáticoConsular = 5,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_AmazoniaALC")]
    [System.Xml.Serialization.XmlEnum("6")]
    UtilMotocAmOcidALC = 6,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_Suframa")]
    [System.Xml.Serialization.XmlEnum("7")]
    SUFRAMA = 7,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_VendaOrgPublico")]
    [System.Xml.Serialization.XmlEnum("8")]
    VendaOrgaosPublicos = 8,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_Outros")]
    [System.Xml.Serialization.XmlEnum("9")]
    Outros = 9,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_DeficienteCondutor")]
    [System.Xml.Serialization.XmlEnum("10")]
    DeficienteCondutor = 10,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_DeficienteNaoCondutor")]
    [System.Xml.Serialization.XmlEnum("11")]
    DeficienteNaoCondutor = 11,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_OrgaoFomentoAgropecuario")]
    [System.Xml.Serialization.XmlEnum("12")]
    OrgaoFomentoDesenvolvimentoAgropecuario = 12,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_Olimpiadas")]
    [System.Xml.Serialization.XmlEnum("16")]
    OlimpiadasRio2016 = 16,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_MotivoDesoneracao_SolicitadoPeloFisco")]
    [System.Xml.Serialization.XmlEnum("90")]
    SolicitadoPeloFisco = 90
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST51_ModBC
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    MargeValorAgregado = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    PautaValor = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_TabeladoMaxValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    PrecoTabeladoMaxVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_Valor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ValorOperacao = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST70_ModBC
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    MargeValorAgregado = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    PautaValor = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_TabeladoMaxValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    PrecoTabeladoMaxVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_Valor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ValorOperacao = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST70_ModBCST
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_TabeladoMaxSugerido")]
    [System.Xml.Serialization.XmlEnum("0")]
    PrecoTabMaxSugerido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNegativaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    ListaNegativaVal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaPositivaValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    ListaPositivaVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNeutraValor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ListaNeutraVal = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("4")]
    MVA = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("5")]
    PautaVal = 5
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST90_ModBC
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    MargeValorAgregado = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    PautaValor = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_TabeladoMaxValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    PrecoTabeladoMaxVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_Valor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ValorOperacao = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_CST90_ModBCST
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    PrecoTabMaxSugerido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNegativaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    ListaNegativaVal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaPositivaValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    ListaPositivaVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNeutraValor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ListaNeutraVal = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("4")]
    MVA = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("5")]
    PautaVal = 5
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMSSN_CSOSN201_ModBCST
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_TabeladoMaxSugerido")]
    [System.Xml.Serialization.XmlEnum("0")]
    PrecoTabMaxSugerido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNegativaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    ListaNegativaVal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaPositivaValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    ListaPositivaVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNeutraValor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ListaNeutraVal = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("4")]
    MVA = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("5")]
    PautaVal = 5
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMSSN_CSOSN202_ModBCST
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_TabeladoMaxSugerido")]
    [System.Xml.Serialization.XmlEnum("0")]
    PrecoTabMaxSugerido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNegativaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    ListaNegativaVal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaPositivaValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    ListaPositivaVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNeutraValor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ListaNeutraVal = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("4")]
    MVA = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("5")]
    PautaVal = 5
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMSSN_CSOSN900_ModBC
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    MargeValorAgregado = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    PautaValor = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_TabeladoMaxValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    PrecoTabeladoMaxVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_Valor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ValorOperacao = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMSSN_CSOSN900_ModBCST
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_TabeladoMaxSugerido")]
    [System.Xml.Serialization.XmlEnum("0")]
    PrecoTabMaxSugerido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNegativaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    ListaNegativaVal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaPositivaValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    ListaPositivaVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNeutraValor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ListaNeutraVal = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("4")]
    MVA = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("5")]
    PautaVal = 5
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_Part_ModBC
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("0")]
    MargeValorAgregado = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    PautaValor = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_TabeladoMaxValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    PrecoTabeladoMaxVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMS_ModBC_Valor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ValorOperacao = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DetalhamentoICMS_Part_ModBCST
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_TabeladoMaxSugerido")]
    [System.Xml.Serialization.XmlEnum("0")]
    PrecoTabMaxSugerido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNegativaValor")]
    [System.Xml.Serialization.XmlEnum("1")]
    ListaNegativaVal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaPositivaValor")]
    [System.Xml.Serialization.XmlEnum("2")]
    ListaPositivaVal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_ListaNeutraValor")]
    [System.Xml.Serialization.XmlEnum("3")]
    ListaNeutraVal = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_MVA")]
    [System.Xml.Serialization.XmlEnum("4")]
    MVA = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_ICMSST_ModBC_PautaValor")]
    [System.Xml.Serialization.XmlEnum("5")]
    PautaVal = 5
}
