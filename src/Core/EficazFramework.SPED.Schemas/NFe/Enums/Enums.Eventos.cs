using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

// #############
// OUTROS   '
// #############

/* TODO ERROR: Skipped RegionDirectiveTrivia */

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "TEventoInfEventoDetEventoVersao", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VersaoServicoEvento
{

    /// <summary>
    /// Versao 1.00
    /// </summary>
    /// <remarks></remarks>
    [System.ComponentModel.Description("1.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("1.00")]
    Versao_1_00,
    [System.ComponentModel.Description("3.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("3.00")]
    Versao_3_00
}

[Serializable()]
[System.Xml.Serialization.XmlType(TypeName = "TEventoInfEventoTpEvento", AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum CodigoEvento
{
    [System.ComponentModel.Description("Carta de Correção")] // , False)>
    [System.Xml.Serialization.XmlEnum("110110")]
    Correcao = 110110,
    [System.ComponentModel.Description("Cancelamento")] // , False)>
    [System.Xml.Serialization.XmlEnum("110111")]
    Cancelamento = 110111,
    [System.ComponentModel.Description("Confirmação da Operação")] // , False)>
    [System.Xml.Serialization.XmlEnum("210200")]
    Confirmacao = 210200,
    [System.ComponentModel.Description("Ciência da Operação")] // , False)>
    [System.Xml.Serialization.XmlEnum("210210")]
    Ciencia = 210210,
    [System.ComponentModel.Description("Desconhecimento da Operação")] // , False)>
    [System.Xml.Serialization.XmlEnum("210220")]
    Desconhecimento = 210220,
    [System.ComponentModel.Description("Operação não Realizada")] // , False)>
    [System.Xml.Serialization.XmlEnum("210240")]
    NaoRealizada = 210240,
    [System.ComponentModel.Description("Registro Passagem NF-e")] // , False)>
    [System.Xml.Serialization.XmlEnum("610500")]
    PassagemNFe = 610500,
    [System.ComponentModel.Description("Registro Passagem NF-e Cancelado")] // , False)>
    [System.Xml.Serialization.XmlEnum("610501")]
    PassagemNFeCancelado = 610501,
    [System.ComponentModel.Description("Registro de Passagem de NFe propagado pelo MDFe")] // , False)>
    [System.Xml.Serialization.XmlEnum("610510")]
    PassagemNFePropgMDFe = 610510,
    [System.ComponentModel.Description("Registro de Passagem de NFe propagado pelo MDFe/CTe")] // , False)>
    [System.Xml.Serialization.XmlEnum("610514")]
    PassagemNFePropgMDFeCTe = 610514,
    [System.ComponentModel.Description("Registro Passagem NF-e RFID")] // , False)>
    [System.Xml.Serialization.XmlEnum("610550")]
    PassagemNFeRFID = 610550,
    [System.ComponentModel.Description("Registro de Passagem Automatico MDF-e")] // , False)>
    [System.Xml.Serialization.XmlEnum("610552")]
    PassagemAutoMDFe = 610552,
    [System.ComponentModel.Description("Registro de Passagem Automatico MDF-e com CT-e")] // , False)>
    [System.Xml.Serialization.XmlEnum("610554")]
    PassagemAutoMDFecomCTe = 610554,
    [System.ComponentModel.Description("CT-e Autorizado")] // , False)>
    [System.Xml.Serialization.XmlEnum("610600")]
    CTeAutorizado = 610600,
    [System.ComponentModel.Description("CT-e Cancelado")] // , False)>
    [System.Xml.Serialization.XmlEnum("610601")]
    CTeCancelado = 610601,
    [System.ComponentModel.Description("MDF-e Autorizado")] // , False)>
    [System.Xml.Serialization.XmlEnum("610610")]
    MDFeAutorizado = 610610,
    [System.ComponentModel.Description("MDF-e Cancelado")] // , False)>
    [System.Xml.Serialization.XmlEnum("610611")]
    MDFeCancelado = 610611,
    [System.ComponentModel.Description("MDF-e Autorizado com CT-e")] // , False)>
    [System.Xml.Serialization.XmlEnum("610614")]
    MDFeAutorizadoComCTe = 610614,
    [System.ComponentModel.Description("Cancelamento de MDF-e Autorizado com CT-e")] // , False)>
    [System.Xml.Serialization.XmlEnum("610615")]
    MDFeCanceladoComCTe = 610615,
    [System.ComponentModel.Description("Vistoria Suframa")] // , False)>
    [System.Xml.Serialization.XmlEnum("990900")]
    VistoriaSuframa = 990900,
    [System.ComponentModel.Description("Internalização Suframa")] // , False)>
    [System.Xml.Serialization.XmlEnum("990910")]
    IntarnalizacaoSuframa = 990910,

    //RTC:
    [System.ComponentModel.Description("Informação de efetivo pagamento integral para liberar crédito presumido do adquirente")]
    [System.Xml.Serialization.XmlEnum("112110")]
    EfetivoPgLiberacaoCredPresAdq = 112110,
    [System.ComponentModel.Description("Importação em ALC/ZFM não convertida em isenção")]
    [System.Xml.Serialization.XmlEnum("112120")]
    ImportacaoALCZFMNaoConvertidaIsencao = 112120,
    [System.ComponentModel.Description("Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor")]
    [System.Xml.Serialization.XmlEnum("112130")]
    PerecimentoPerdaRouboFurtoTransporteFornecedor = 112130,
    [System.ComponentModel.Description("Fornecimento não realizado com pagamento antecipado")]
    [System.Xml.Serialization.XmlEnum("112140")]
    FornecimentoNaoRealizadoPagamentoAntecipado = 112140,
    [System.ComponentModel.Description("Atualização da Data de Previsão de Entrega")]
    [System.Xml.Serialization.XmlEnum("112150")]
    AtualizacaoDataPrevisaoEntrega = 112150,
    [System.ComponentModel.Description("Solicitação de Apropriação de crédito presumido")]
    [System.Xml.Serialization.XmlEnum("211110")]
    SolicitacaoApropriacaoCreditoPresumido = 211110,
    [System.ComponentModel.Description("Destinação de item para consumo pessoal")]
    [System.Xml.Serialization.XmlEnum("211120")]
    DestinacaoItemConsumoPessoal = 211120,
    [System.ComponentModel.Description("Perecimento, perda, roubo ou furto durante o transporte contratado pelo adquirente")]
    [System.Xml.Serialization.XmlEnum("211124")]
    PerecimentoPerdaRouboFurtoTransporteAdquirente = 211124,
    [System.ComponentModel.Description("Aceite de débito na apuração por emissão de nota de crédito")]
    [System.Xml.Serialization.XmlEnum("211128")]
    AceiteDebitoApuracaoNotaCredito = 211128,
    [System.ComponentModel.Description("Imobilização de Item")]
    [System.Xml.Serialization.XmlEnum("211130")]
    ImobilizacaoItem = 211130,

    [System.ComponentModel.Description("Solicitação de Apropriação de Crédito de Combustível")]
    [System.Xml.Serialization.XmlEnum("211140")]
    SolicitacaoApropriacaoCreditoCombustivel = 211140,
    [System.ComponentModel.Description("Solicitação de Apropriação de Crédito para bens e serviços que dependem de atividade do adquirente")]
    [System.Xml.Serialization.XmlEnum("211150")]
    SolicitacaoApropriacaoCreditoBensServicosAtividadeAdquirente = 211150,
    [System.ComponentModel.Description("Manifestação sobre Pedido de Transferência de Crédito de IBS em Operações de Sucessão")]
    [System.Xml.Serialization.XmlEnum("212110")]
    ManifestacaoTransferenciaCreditoIBSSucessao = 212110,
    [System.ComponentModel.Description("Manifestação sobre Pedido de Transferência de Crédito de CBS em Operações de Sucessão")]
    [System.Xml.Serialization.XmlEnum("212120")]
    ManifestacaoTransferenciaCreditoCBSSucessao = 212120,
    [System.ComponentModel.Description("Manifestação do Fisco sobre Pedido de Transferência de Crédito de IBS em Operações de Sucessão")]
    [System.Xml.Serialization.XmlEnum("412120")]
    ManifestacaoFiscoTransferenciaCreditoIBSSucessao = 412120,
    [System.ComponentModel.Description("Manifestação do Fisco sobre Pedido de Transferência de Crédito de CBS em Operações de Sucessão")]
    [System.Xml.Serialization.XmlEnum("412130")]
    ManifestacaoFiscoTransferenciaCreditoCBSSucessao = 412130,
    [System.ComponentModel.Description("Cancelamento de Evento")]
    [System.Xml.Serialization.XmlEnum("110001")]
    CancelamentoEvento = 110001
}

[Serializable()]
[System.Xml.Serialization.XmlType(Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VersaoCancelamento
{
    [System.ComponentModel.Description("3.10")] // , False)>
    [System.Xml.Serialization.XmlEnum("3.10")]
    Versao_3_10,
    [System.ComponentModel.Description("2.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("2.00")]
    Versao_2_00,
    [System.ComponentModel.Description("1.07")] // , False)>
    [System.Xml.Serialization.XmlEnum("1.07")]
    Versao_1_07,
    [System.ComponentModel.Description("1.00")] // , False)>
    [System.Xml.Serialization.XmlEnum("1.00")]
    Versao_1_00
}
