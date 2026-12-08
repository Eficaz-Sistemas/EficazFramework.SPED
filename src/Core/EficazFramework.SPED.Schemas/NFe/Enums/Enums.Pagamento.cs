using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

public enum FormaDePagamento
{
    [System.Xml.Serialization.XmlEnum("0")]
    [System.ComponentModel.Description("Enum_FormaDePagamento_AVista")]
    Vista = 0,
    [System.ComponentModel.Description("Enum_FormaDePagamento_APrazo")]
    [System.Xml.Serialization.XmlEnum("1")]
    Prazo = 1,
    [System.ComponentModel.Description("Enum_FormaDePagamento_Outros")]
    [System.Xml.Serialization.XmlEnum("2")]
    Outros = 2,
    [System.ComponentModel.Description("Sem Pagamento")]
    [System.Xml.Serialization.XmlEnum("9")]
    SemPagto = 9
}

/* TODO ERROR: Skipped EndRegionDirectiveTrivia */
/* TODO ERROR: Skipped EndRegionDirectiveTrivia */
// ################
// PAGAMENTO   '
// ################


[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum FormaPagamento
{
    [System.ComponentModel.Description("Dinheiro")]
    [System.Xml.Serialization.XmlEnum("01")]
    Dinheiro = 1,
    [System.ComponentModel.Description("Cheque")]
    [System.Xml.Serialization.XmlEnum("02")]
    Cheque = 2,
    [System.ComponentModel.Description("Cartão de Crédito")]
    [System.Xml.Serialization.XmlEnum("03")]
    CartaoCredito = 3,
    [System.ComponentModel.Description("Cartão de Débito")]
    [System.Xml.Serialization.XmlEnum("04")]
    CartaoDebito = 4,
    [System.ComponentModel.Description("Crédito Loja")]
    [System.Xml.Serialization.XmlEnum("05")]
    CreditoLoja = 5,
    [System.ComponentModel.Description("Vale Alimentação")]
    [System.Xml.Serialization.XmlEnum("10")]
    ValeAlimentacao = 10,
    [System.ComponentModel.Description("Vale Refeição")]
    [System.Xml.Serialization.XmlEnum("11")]
    ValeRefeicao = 11,
    [System.ComponentModel.Description("Vale Presente")]
    [System.Xml.Serialization.XmlEnum("12")]
    ValePresente = 12,
    [System.ComponentModel.Description("Vale Combustível")]
    [System.Xml.Serialization.XmlEnum("13")]
    ValeCombustivel = 13,
    [System.ComponentModel.Description("Duplicata Mercantil")]
    [System.Xml.Serialization.XmlEnum("14")]
    DuplicataMercantil = 14,
    [System.ComponentModel.Description("Boleto Bancário")]
    [System.Xml.Serialization.XmlEnum("15")]
    BoletoBancario = 15,
    [System.ComponentModel.Description("Depósito Bancário")]
    [System.Xml.Serialization.XmlEnum("16")]
    DepositoBancario = 16,
    [System.ComponentModel.Description("Pagamento Instantâneo (PIX) - Dinâmico")]
    [System.Xml.Serialization.XmlEnum("17")]
    PixDinamico = 17,
    [System.ComponentModel.Description("Transferência bancária, Carteira Digital")]
    [System.Xml.Serialization.XmlEnum("18")]
    CarteiraDigital = 18,
    [System.ComponentModel.Description("Programa de fidelidade, Cashback, Crédito Virtual")]
    [System.Xml.Serialization.XmlEnum("19")]
    Fidelidade_Cashback_CredVirtual = 19,
    [System.ComponentModel.Description("Pagamento Instantâneo (PIX) - Estático")]
    [System.Xml.Serialization.XmlEnum("20")]
    PixEstatico = 20,
    [System.ComponentModel.Description("Crédito em Loja decorrente de valor pago anteriormente. Ex: Por devolução")]
    [System.Xml.Serialization.XmlEnum("21")]
    CreditoLojaDevolucao = 21,
    [System.ComponentModel.Description("Pagamento Eletrônico Não Informado - falha de hardware do sistema emissor")]
    [System.Xml.Serialization.XmlEnum("22")]
    PagtoEletronicoNaoInformado = 22,
    [System.ComponentModel.Description("Sem Pagamento")]
    [System.Xml.Serialization.XmlEnum("90")]
    SemPagto = 90,
    [System.ComponentModel.Description("Pagamento Posterior")]
    [System.Xml.Serialization.XmlEnum("91")]
    Posterior = 91,
    [System.ComponentModel.Description("Outros")]
    [System.Xml.Serialization.XmlEnum("99")]
    Outros = 99
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum TipoIntegracaoPgCartao
{
    [System.ComponentModel.Description("Integrado (TEF / e-Commerce)")]
    [System.Xml.Serialization.XmlEnum("1")]
    TEF_eCommerce = 1,
    [System.ComponentModel.Description("Não Integrado (POS)")]
    [System.Xml.Serialization.XmlEnum("2")]
    POS = 2
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum BandeiraCartaoCredito
{
    [System.ComponentModel.Description("Visa")]
    [System.Xml.Serialization.XmlEnum("01")]
    Visa = 1,
    [System.ComponentModel.Description("Mastercard")]
    [System.Xml.Serialization.XmlEnum("02")]
    Mastercard = 2,
    [System.ComponentModel.Description("American Express")]
    [System.Xml.Serialization.XmlEnum("03")]
    AmericanExpress = 3,
    [System.ComponentModel.Description("Sorocred")]
    [System.Xml.Serialization.XmlEnum("04")]
    Sorocred = 4,
    [System.ComponentModel.Description("Diners Club")]
    [System.Xml.Serialization.XmlEnum("05")]
    DinersClub = 5,
    [System.ComponentModel.Description("Elo")]
    [System.Xml.Serialization.XmlEnum("06")]
    Elo = 6,
    [System.ComponentModel.Description("Hipercard")]
    [System.Xml.Serialization.XmlEnum("07")]
    Hipercard = 7,
    [System.ComponentModel.Description("Aura")]
    [System.Xml.Serialization.XmlEnum("08")]
    Aura = 8,
    [System.ComponentModel.Description("Cabal")]
    [System.Xml.Serialization.XmlEnum("09")]
    Cabal = 9,
    [System.ComponentModel.Description("Outros")]
    [System.Xml.Serialization.XmlEnum("99")]
    Outros = 99
}
