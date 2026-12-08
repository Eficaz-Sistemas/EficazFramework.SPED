using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum TipoViaTransporteDI
{
    [System.ComponentModel.Description("Marítima")]
    [System.Xml.Serialization.XmlEnum("1")]
    Maritima = 1,
    [System.ComponentModel.Description("Fluvial")]
    [System.Xml.Serialization.XmlEnum("2")]
    Fluvial = 2,
    [System.ComponentModel.Description("Lacustre")]
    [System.Xml.Serialization.XmlEnum("3")]
    Lacustre = 3,
    [System.ComponentModel.Description("Aérea")]
    [System.Xml.Serialization.XmlEnum("4")]
    Aerea = 4,
    [System.ComponentModel.Description("Postal")]
    [System.Xml.Serialization.XmlEnum("5")]
    Postal = 5,
    [System.ComponentModel.Description("Ferroviária")]
    [System.Xml.Serialization.XmlEnum("6")]
    Ferroviaria = 6,
    [System.ComponentModel.Description("Rodoviária")]
    [System.Xml.Serialization.XmlEnum("7")]
    Rodoviaria = 7,
    [System.ComponentModel.Description("Conduto")]
    [System.Xml.Serialization.XmlEnum("8")]
    Conduto = 8,
    [System.ComponentModel.Description("Meios Próprios")]
    [System.Xml.Serialization.XmlEnum("9")]
    MeiosProprios = 9,
    [System.ComponentModel.Description("Entrada / Saída Fictícia")]
    [System.Xml.Serialization.XmlEnum("10")]
    EntradaSaidaFicticia = 10,
    [System.ComponentModel.Description("Desconhecido")]
    [System.Xml.Serialization.XmlEnum("11")]
    NA11 = 11,
    [System.ComponentModel.Description("Desconhecido")]
    [System.Xml.Serialization.XmlEnum("12")]
    NA12 = 12
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum TipoIntermedioDI
{
    [System.ComponentModel.Description("Por Conta Própria")]
    [System.Xml.Serialization.XmlEnum("1")]
    ContaPropria = 1,
    [System.ComponentModel.Description("Por Conta e Ordem")]
    [System.Xml.Serialization.XmlEnum("2")]
    ContaOrdem = 2,
    [System.ComponentModel.Description("Encomendda")]
    [System.Xml.Serialization.XmlEnum("3")]
    Encomenda = 3
}

// ############
// ITEMS   '
// ############

/* TODO ERROR: Skipped RegionDirectiveTrivia */

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum IndicadorTotal
{
    [System.ComponentModel.Description("Enum_IndicadorTotal_NaoCompoeTotal")]
    [System.Xml.Serialization.XmlEnum("0")]
    NaoCompoeTotal = 0,
    [System.ComponentModel.Description("Enum_IndicadorTotal_CompoeTotal")]
    [System.Xml.Serialization.XmlEnum("1")]
    CompoeTotal = 1
}

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http: //www.portalfiscal.inf.br/nfe")]
public enum OrigemMercadoria
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_OrigemMercadoria_Nacional")]
    [System.Xml.Serialization.XmlEnum("0")]
    Nacional = 0,
    [System.ComponentModel.Description("Enum_OrigemMercadoria_EstrImpIndireta")]
    [System.Xml.Serialization.XmlEnum("1")]
    EstrangeiraImpdireta = 1,
    [System.ComponentModel.Description("Enum_OrigemMercadoria_EstrAdqMercIntEx7")]
    [System.Xml.Serialization.XmlEnum("2")]
    EstrangeiraAdqmercinterno = 2,
    [System.ComponentModel.Description("Enum_OrigemMercadoria_NacContImp40a70")]
    [System.Xml.Serialization.XmlEnum("3")]
    NAcionalConteudoImportSup40Inf70 = 3,
    [System.ComponentModel.Description("Enum_OrigemMercadoria_NacProdAjustes")]
    [System.Xml.Serialization.XmlEnum("4")]
    NaiconalProducaoAjustes = 4,
    [System.ComponentModel.Description("Enum_OrigemMercadoria_NacContImpAte40")]
    [System.Xml.Serialization.XmlEnum("5")]
    NacionalConteudoImportInf40 = 5,
    [System.ComponentModel.Description("Enum_OrigemMercadoria_EstrImpDiretaSemSimilar")]
    [System.Xml.Serialization.XmlEnum("6")]
    EstrangeiraImpDiretaSemSimilar = 6,
    [System.ComponentModel.Description("Enum_OrigemMercadoria_EstrAdqMercIntSemSimilar")]
    [System.Xml.Serialization.XmlEnum("7")]
    EstrangeiraAdqMercInternoSemSimilar = 7,
    [System.ComponentModel.Description("Enum_OrigemMercadoria_NacContImpSup70")]
    [System.Xml.Serialization.XmlEnum("8")]
    NacionalConteudoImpSup70 = 8
}
