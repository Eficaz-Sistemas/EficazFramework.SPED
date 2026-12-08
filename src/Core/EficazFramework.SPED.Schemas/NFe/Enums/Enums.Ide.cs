using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

[System.Xml.Serialization.XmlType(TypeName = "TConsNFeDestXServ", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum IndicadorAutorizacao
{
    [System.Xml.Serialization.XmlEnum("0")]
    [System.ComponentModel.Description("Processamento Assíncrono")]
    Assincrono = 0,
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Processamento Síncrono")]
    Sincrono = 1
}

[System.Xml.Serialization.XmlType(TypeName = "TConsNFeDestXServ", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum IndicadorConsumidorFinal
{
    [System.Xml.Serialization.XmlEnum("0")]
    [System.ComponentModel.Description("Não")]
    Nao = 0,
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Sim")]
    Sim = 1
}

[System.Xml.Serialization.XmlType(TypeName = "TConsNFeDestIndNFe", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum IndicadorTipoNFe
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("0")]
    [System.ComponentModel.Description("Enum_IndicadorTipoNFe_Todas")]
    Todas = 0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Enum_IndicadorTipoNFe_NaoManifestadas")]
    NaoManifestadasDesconhecidas = 1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("2")]
    [System.ComponentModel.Description("Enum_IndicadorTipoNFe_NaoCientes")]
    NaoManifestasNaoCientes = 2
}

[System.Xml.Serialization.XmlType(TypeName = "TConsNFeDestIndEmi", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum IndicadorEmissorNFe
{

    /// <summary>
    /// Não aplica nenhum filtro baseano no CNPJ do emitente.
    /// </summary>
    /// <remarks></remarks>
    [System.Xml.Serialization.XmlEnum("0")]
    [System.ComponentModel.Description("Enum_IndicadorEmissorNFe_Todos")]
    Todos = 0,

    /// <summary>
    /// Evita que NF-e's emitidas por filiais ou pela matriz do CNPJ destinatário sejam incluídas nos resultados.
    /// </summary>
    /// <remarks></remarks>
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Enum_IndicadorEmissorNFe_NaoFilial")]
    NaoFinalMatrizCNPJ = 1
}

[System.Xml.Serialization.XmlType(TypeName = "TRetConsNFeDestRetResCCeTpNF", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum OperacaoNFe
{
    [System.Xml.Serialization.XmlEnum("0")]
    [System.ComponentModel.Description("Entrada")]
    Entrada = 0,
    [System.Xml.Serialization.XmlEnum("1")]
    [System.ComponentModel.Description("Saída")]
    Saida = 1
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum TipoImpressao
{
    [System.Xml.Serialization.XmlEnum("0")]
    SemDanfe = 0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("1")]
    Retrato = 1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("2")]
    Paisagem = 2,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("3")]
    Simplificado = 3,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("4")]
    DanfeNFCe = 4,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnum("5")]
    DanfeNFCeMensagemEletronica = 5
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum FormaEmissao
{
    [System.ComponentModel.Description("Enum_FormaEmissao_Normal")]
    [System.Xml.Serialization.XmlEnum("1")]
    Normal = 1,
    [System.ComponentModel.Description("Enum_FormaEmissao_ContingenciaFS")]
    [System.Xml.Serialization.XmlEnum("2")]
    ContingenciaFS = 2,
    [System.ComponentModel.Description("Enum_FormaEmissao_ContingenciaSCAN")]
    [System.Xml.Serialization.XmlEnum("3")]
    ContingenciaSCAN = 3,
    [System.ComponentModel.Description("Enum_FormaEmissao_ContingenciaDPEC")]
    [System.Xml.Serialization.XmlEnum("4")]
    ContingenciaDPEC = 4,
    [System.ComponentModel.Description("Enum_FormaEmissao_ContingenciaFS_DA")]
    [System.Xml.Serialization.XmlEnum("5")]
    ContingenciaFS_DA = 5,
    [System.ComponentModel.Description("Enum_FormaEmissao_ContingenciaSVAN")]
    [System.Xml.Serialization.XmlEnum("6")]
    ContingenciaSVC_AN = 6,
    [System.ComponentModel.Description("Enum_FormaEmissao_ContingenciaSefaz_RS")]
    [System.Xml.Serialization.XmlEnum("7")]
    ContingenciaSVC_RS = 7,
    [System.ComponentModel.Description("Enum_FormaEmissao_ContingenciaOffLine_NFCe")]
    [System.Xml.Serialization.XmlEnum("9")]
    ContingenciaOffLine_NFCe = 9
}

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum FinalidadeEmissao
{
    [System.ComponentModel.Description("Enum_FinalidadeEmissao_Normal")]
    [System.Xml.Serialization.XmlEnum("1")]
    Normal = 1,
    [System.ComponentModel.Description("Enum_FinalidadeEmissao_Complementar")]
    [System.Xml.Serialization.XmlEnum("2")]
    Complementar = 2,
    [System.ComponentModel.Description("Enum_FinalidadeEmissao_Ajuste")]
    [System.Xml.Serialization.XmlEnum("3")]
    Ajuste = 3,
    [System.ComponentModel.Description("Enum_FinalidadeEmissao_Devolucao")]
    [System.Xml.Serialization.XmlEnum("4")]
    Devolucao = 4,
    [System.ComponentModel.Description("Enum_FinalidadeEmissao_NFCredito")]
    [System.Xml.Serialization.XmlEnum("5")]
    NotaCredito = 5,
    [System.ComponentModel.Description("Enum_FinalidadeEmissao_NFDebito")]
    [System.Xml.Serialization.XmlEnum("6")]
    NotaDebito = 6
}

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum ProcessoEmissao
{
    [System.ComponentModel.Description("Enum_ProcessoEmissao_AppContrib")]
    [System.Xml.Serialization.XmlEnum("0")]
    AplicativoContribuinte = 0,
    [System.ComponentModel.Description("Enum_ProcessoEmissao_AvulsaFisco")]
    [System.Xml.Serialization.XmlEnum("1")]
    Avulsa_Fisco = 1,
    [System.ComponentModel.Description("Enum_ProcessoEmissao_AvulsaContrib")]
    [System.Xml.Serialization.XmlEnum("2")]
    Avulsa_Contribuinte = 2,
    [System.ComponentModel.Description("Enum_ProcessoEmissao_AppFisco")]
    [System.Xml.Serialization.XmlEnum("3")]
    AplicativoFisco = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum IndicadorProcessoReferenciado
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_IndicadorProcessoReferenciado_SEFAZ")]
    [System.Xml.Serialization.XmlEnum("0")]
    SEFAZ = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_IndicadorProcessoReferenciado_JustFederal")]
    [System.Xml.Serialization.XmlEnum("1")]
    JusticaFederal = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_IndicadorProcessoReferenciado_JustEstadual")]
    [System.Xml.Serialization.XmlEnum("2")]
    JusticaEstadual = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_IndicadorProcessoReferenciado_Secex_RFB")]
    [System.Xml.Serialization.XmlEnum("3")]
    SecexRFB = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_IndicadorProcessoReferenciado_Outros")]
    [System.Xml.Serialization.XmlEnum("9")]
    Outros = 9
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum TipoAtendimento
{
    [System.ComponentModel.Description("Enum_TipoAtendimento_NaoSeAplica")]
    [System.Xml.Serialization.XmlEnum("0")]
    NaoSeAplica = 0,
    [System.ComponentModel.Description("Enum_TipoAtendimento_Presencial")]
    [System.Xml.Serialization.XmlEnum("1")]
    Presencial = 1,
    [System.ComponentModel.Description("Enum_TipoAtendimento_NaoPresencial_Internet")]
    [System.Xml.Serialization.XmlEnum("2")]
    NaoPresencial_Internet = 2,
    [System.ComponentModel.Description("Enum_TipoAtendimento_NaoPresencial_Tele")]
    [System.Xml.Serialization.XmlEnum("3")]
    NaoPresencial_Tele = 3,
    [System.ComponentModel.Description("Enum_TipoAtendimento_NFCeDomicilio")]
    [System.Xml.Serialization.XmlEnum("4")]
    NFCeEntregaDomicicio = 4,
    [System.ComponentModel.Description("Enum_TipoAtendimento_PresencialForaEstab")]
    [System.Xml.Serialization.XmlEnum("5")]
    Presencial_ForaEstabelecimento = 5,
    [System.ComponentModel.Description("Enum_TipoAtendimento_NaoPresencial_Outros")]
    [System.Xml.Serialization.XmlEnum("9")]
    NaoPresencial_Outros = 9
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum DestinoOperacao
{
    [System.ComponentModel.Description("Enum_DestinoOperacao_Interna")]
    [System.Xml.Serialization.XmlEnum("1")]
    Interna = 1,
    [System.ComponentModel.Description("Enum_DestinoOperacao_Interestadual")]
    [System.Xml.Serialization.XmlEnum("2")]
    Interestadual = 2,
    [System.ComponentModel.Description("Enum_DestinoOperacao_Exterior")]
    [System.Xml.Serialization.XmlEnum("3")]
    Exterior = 3
}

/// <summary>
/// Tipo de Nota de Débito
/// </summary>
public enum TipoNfDebito
{
    [EnumMember(Value = "01")]
    [System.Xml.Serialization.XmlEnum("01")]
    [System.ComponentModel.Description("01 - Transferência de créditos para Cooperativas")]
    TransfCredCooperativas = 1,

    [EnumMember(Value = "02")]
    [System.Xml.Serialization.XmlEnum("02")]
    [System.ComponentModel.Description("02 - Anulação de Crédito por Saídas Imunes/Isentas")]
    AnulacaoCredSaidasImuneIsentas = 2,

    [EnumMember(Value = "03")]
    [System.Xml.Serialization.XmlEnum("03")]
    [System.ComponentModel.Description("03 - Débitos de notas fiscais não processadas na apuração")]
    DebitoNfNaoProcessadasApuracao = 3,

    [EnumMember(Value = "04")]
    [System.Xml.Serialization.XmlEnum("04")]
    [System.ComponentModel.Description("04 - Multa e juros")]
    MultasJuros = 4,

    [EnumMember(Value = "05")]
    [System.Xml.Serialization.XmlEnum("05")]
    [System.ComponentModel.Description("05 - Transferência de crédito de sucessão")]
    TransfCredSucessao = 5,

    [EnumMember(Value = "06")]
    [System.Xml.Serialization.XmlEnum("06")]
    [System.ComponentModel.Description("06 - Pagamento antecipado")]
    PagamentoAntecipado = 6,

    [EnumMember(Value = "07")]
    [System.Xml.Serialization.XmlEnum("07")]
    [System.ComponentModel.Description("07 - Perda em estoques")]
    PerdaEstoque = 7,

    [EnumMember(Value = "08")]
    [System.Xml.Serialization.XmlEnum("08")]
    [System.ComponentModel.Description("08 - Desenquadramento do SN")]
    DesenquadramentoSN = 8
}

/// <summary>
/// Tipo de Nota de Crédito
/// </summary>
public enum TipoNfCredito
{
    [EnumMember(Value = "01")]
    [System.Xml.Serialization.XmlEnum("01")]
    [System.ComponentModel.Description("01 - Multa e juros")]
    MultasJuros = 1,

    [EnumMember(Value = "02")]
    [System.Xml.Serialization.XmlEnum("02")]
    [System.ComponentModel.Description("02 - Apropriação de crédito presumido de IBS sobre o saldo devedor na ZFM (art. 450, § 1º, LC 214/25)")]
    CredPresumidoIbsZFM = 2,

    [EnumMember(Value = "03")]
    [System.Xml.Serialization.XmlEnum("03")]
    [System.ComponentModel.Description("03 - Retorno")]
    Retorno = 3,

    [EnumMember(Value = "04")]
    [System.Xml.Serialization.XmlEnum("04")]
    [System.ComponentModel.Description("04 - Redução de Valores")]
    ReducaoValores = 4,

    [EnumMember(Value = "05")]
    [System.Xml.Serialization.XmlEnum("05")]
    [System.ComponentModel.Description("05 - Transferência de crédito de sucessão")]
    TransfCredSucessao = 5
}
