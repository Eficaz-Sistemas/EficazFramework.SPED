using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>Tipo de documento fiscal (ide/tpNF).</summary>
public enum TipoDocumentoABI
{
    [EnumMember(Value = "0")]
    [XmlEnum("0")]
    [Description("Simplificado")]
    Simplificado = 0,
    [EnumMember(Value = "1")]
    [XmlEnum("1")]
    [Description("Completo")]
    Completo = 1,
    [EnumMember(Value = "2")]
    [XmlEnum("2")]
    [Description("Transição")]
    Transicao = 2
}

/// <summary>Formato de impressão do DANFE-ABI (ide/tpImp).</summary>
public enum TipoImpressaoABI
{
    [EnumMember(Value = "0")]
    [XmlEnum("0")]
    [Description("Sem geração de DANFE")]
    SemDanfe = 0,
    [EnumMember(Value = "1")]
    [XmlEnum("1")]
    [Description("DANFE-ABI normal, Retrato")]
    DanfeRetrato = 1,
    [EnumMember(Value = "2")]
    [XmlEnum("2")]
    [Description("DANFE-ABI normal, Paisagem")]
    DanfePaisagem = 2
}

/// <summary>Tipo de emissão (ide/tpEmis).</summary>
public enum FormaEmissaoABI
{
    [EnumMember(Value = "1")]
    [XmlEnum("1")]
    [Description("Emissão normal")]
    Normal = 1,
    [EnumMember(Value = "9")]
    [XmlEnum("9")]
    [Description("Contingência off-line")]
    ContingenciaOffline = 9
}

/// <summary>Finalidade de emissão (ide/finNFe).</summary>
public enum FinalidadeEmissaoABI
{
    [EnumMember(Value = "1")]
    [XmlEnum("1")]
    [Description("NFe-ABI normal")]
    Normal = 1,
    [EnumMember(Value = "2")]
    [XmlEnum("2")]
    [Description("NFe-ABI de substituição")]
    Substituicao = 2
}

/// <summary>Processo de emissão (ide/procEmi).</summary>
public enum ProcessoEmissaoABI
{
    [EnumMember(Value = "0")]
    [XmlEnum("0")]
    [Description("Aplicativo do contribuinte (assinatura com certificado do emitente)")]
    AplicativoContribuinte = 0,
    [EnumMember(Value = "1")]
    [XmlEnum("1")]
    [Description("Aplicativo fornecido pelo Fisco (assinatura com certificado do fisco)")]
    AplicativoFisco = 1
}

/// <summary>Tipo do imóvel (imovel/tipo).</summary>
public enum TipoImovelABI
{
    [EnumMember(Value = "1")]
    [XmlEnum("1")]
    [Description("Urbano")]
    Urbano = 1,
    [EnumMember(Value = "2")]
    [XmlEnum("2")]
    [Description("Rural")]
    Rural = 2
}

/// <summary>Código do evento da NFe-ABI (NT 2026.001).</summary>
public enum CodigoEventoABI
{
    [EnumMember(Value = "110111")]
    [XmlEnum("110111")]
    [Description("Cancelamento")]
    Cancelamento = 110111,
    [EnumMember(Value = "112310")]
    [XmlEnum("112310")]
    [Description("Pagamento de Parcela")]
    PagamentoParcela = 112310,
    [EnumMember(Value = "112320")]
    [XmlEnum("112320")]
    [Description("Desfazimento da Alienação")]
    DesfazimentoAlienacao = 112320,
    [EnumMember(Value = "211310")]
    [Description("Apropriação de Créditos Individuais")]
    [XmlEnum("211310")]
    ApropriacaoCreditosIndividuais = 211310
}

/// <summary>
/// Identificador do tipo de documento (CNPJ ou CPF) nos grupos com escolha <c>CNPJ</c>/<c>CPF</c> da NFe-ABI
/// (equivalente ao <c>PersonalidadeJuridica</c> da NF-e, porém no namespace da NFe-ABI, exigido pelo XmlSerializer).
/// </summary>
[XmlType(Namespace = "http://www.portalfiscal.inf.br/nfeabi", IncludeInSchema = false)]
public enum PersonalidadeJuridicaABI
{
    /// <summary>CNPJ</summary>
    CNPJ,
    /// <summary>CPF</summary>
    CPF
}
