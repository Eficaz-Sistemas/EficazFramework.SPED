namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipos de evento da NFS-e Nacional. O valor é o código de 6 dígitos do evento (grupo <c>eNNNNNN</c>).
/// </summary>
public enum TipoEventoNfse
{
    /// <summary>e101101 - Cancelamento de NFS-e (emitente).</summary>
    Cancelamento = 101101,
    /// <summary>e105102 - Cancelamento de NFS-e por Substituição.</summary>
    CancelamentoPorSubstituicao = 105102,
    /// <summary>e101103 - Solicitação de Análise Fiscal para Cancelamento de NFS-e.</summary>
    SolicitacaoAnaliseFiscalCancelamento = 101103,
    /// <summary>e105104 - Cancelamento de NFS-e Deferido por Análise Fiscal.</summary>
    CancelamentoDeferido = 105104,
    /// <summary>e105105 - Cancelamento de NFS-e Indeferido por Análise Fiscal.</summary>
    CancelamentoIndeferido = 105105,
    /// <summary>e202201 - Manifestação: Confirmação do Prestador.</summary>
    ConfirmacaoPrestador = 202201,
    /// <summary>e203202 - Manifestação: Confirmação do Tomador.</summary>
    ConfirmacaoTomador = 203202,
    /// <summary>e204203 - Manifestação: Confirmação do Intermediário.</summary>
    ConfirmacaoIntermediario = 204203,
    /// <summary>e205204 - Manifestação: Confirmação Tácita.</summary>
    ConfirmacaoTacita = 205204,
    /// <summary>e202205 - Manifestação: Rejeição do Prestador.</summary>
    RejeicaoPrestador = 202205,
    /// <summary>e203206 - Manifestação: Rejeição do Tomador.</summary>
    RejeicaoTomador = 203206,
    /// <summary>e204207 - Manifestação: Rejeição do Intermediário.</summary>
    RejeicaoIntermediario = 204207,
    /// <summary>e205208 - Manifestação: Anulação da Rejeição.</summary>
    AnulacaoRejeicao = 205208,
    /// <summary>e305101 - Cancelamento de NFS-e por Ofício.</summary>
    CancelamentoPorOficio = 305101,
    /// <summary>e305102 - Bloqueio de NFS-e por Ofício.</summary>
    BloqueioPorOficio = 305102,
    /// <summary>e305103 - Desbloqueio de NFS-e por Ofício.</summary>
    DesbloqueioPorOficio = 305103
}

/// <summary>
/// Código de justificativa de cancelamento (TSCodJustCanc) — também usado na solicitação de análise fiscal (TSCodJustAnaliseFiscalCanc).
/// </summary>
public enum MotivoCancelamentoNfse
{
    /// <summary>1 - Erro na Emissão.</summary>
    [XmlEnum("1")]
    ErroNaEmissao = 1,
    /// <summary>2 - Serviço não Prestado.</summary>
    [XmlEnum("2")]
    ServicoNaoPrestado = 2,
    /// <summary>9 - Outros.</summary>
    [XmlEnum("9")]
    Outros = 9
}

/// <summary>
/// Ambiente gerador do evento (TSAmbGeradorEvt).
/// </summary>
public enum AmbienteGeradorEvento
{
    /// <summary>1 - Sistema próprio do município (Prefeitura).</summary>
    [XmlEnum("1")]
    Prefeitura = 1,
    /// <summary>2 - Sefin Nacional NFS-e.</summary>
    [XmlEnum("2")]
    SefinNacional = 2,
    /// <summary>3 - Ambiente de Dados Nacional (ADN) NFS-e.</summary>
    [XmlEnum("3")]
    AmbienteNacional = 3
}
