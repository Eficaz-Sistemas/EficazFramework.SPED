using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VersaoServicoConsSitNFe
{
    [System.ComponentModel.Description("1.07")] // , False)>
    [System.Xml.Serialization.XmlEnum("1.07")]
    Versao_1_07,
    [System.ComponentModel.Description("1.10")] // , False)>
    [System.Xml.Serialization.XmlEnum("1.10")]
    Versao_1_10,
    [System.ComponentModel.Description("2.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("2.00")]
    Versao_2_00,
    [System.ComponentModel.Description("2.01")] // , False)>
    [System.Xml.Serialization.XmlEnum("2.01")]
    Versao_2_01,
    [System.ComponentModel.Description("3.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("3.00")]
    Versao_3_00,
    [System.ComponentModel.Description("3.10")] // , False)>
    [System.Xml.Serialization.XmlEnum("3.10")]
    Versao_3_10,
    [System.ComponentModel.Description("4.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("4.00")]
    Versao_4_00,
    [System.ComponentModel.Description("5.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("5.00")]
    Versao_5_00
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "TVeConsNFeDest", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VersaoServicoConsCadastro
{

    /// <summary>
    /// Versao 1.01
    /// </summary>
    /// <remarks></remarks>
    [System.ComponentModel.Description("2.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("2.00")]
    Versao_2_00,
    [System.ComponentModel.Description("3.10")] // , False)>
    [System.Xml.Serialization.XmlEnum("3.10")]
    Versao_3_10,
    [System.ComponentModel.Description("4.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("4.00")]
    Versao_4_00
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "TVeConsNFeDest", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VersaoServicoConsDestinatario
{

    /// <summary>
    /// Versao 1.01
    /// </summary>
    /// <remarks></remarks>
    [System.ComponentModel.Description("1.01")]
    [System.Xml.Serialization.XmlEnum("1.01")]
    Versao_1_01
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "TRetConsNFeDestIndCont", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum IndicadorContinuacao
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("0")]
    [System.ComponentModel.Description("Enum_ConsultaDestinatario_IndCont_Fim")]
    NaoPossuiMaisDocuments = 0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Enum_ConsultaDestinatario_IndCont_Desc")]
    Desconhecido = 1
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "TVerDownloadNFe", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VersaoServicoDownload
{

    /// <summary>
    /// Versao 1.00
    /// </summary>
    /// <remarks></remarks>
    [System.ComponentModel.Description("1.00")]
    [System.Xml.Serialization.XmlEnum("1.00")]
    Versao_1_00,

    /// <summary>
    /// Versao 2.00
    /// </summary>
    /// <remarks></remarks>
    [System.ComponentModel.Description("2.00")]
    [System.Xml.Serialization.XmlEnum("2.00")]
    Versao_2_00,

    /// <summary>
    /// Versao 3.10
    /// </summary>
    /// <remarks></remarks>
    [System.ComponentModel.Description("3.10")]
    [System.Xml.Serialization.XmlEnum("3.10")]
    Versao_3_10
}

[System.CodeDom.Compiler.GeneratedCode("xsd", "4.6.1055.0")]
[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VersaoServicoDistribuicaoDF
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("1.00")]
    Versao1_00,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("1.01")]
    Versao1_01
}
