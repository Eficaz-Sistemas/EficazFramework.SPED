namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Base dos grupos específicos de evento (<c>eNNNNNN</c>): todos começam pela descrição fixa (<c>xDesc</c>).
/// </summary>
[XmlType("DetalheEventoNfse", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public abstract class DetalheEventoNfse : NFSeNacionalBase
{
    private string? _xDesc;

    /// <summary>Tipo do evento representado pelo grupo.</summary>
    [XmlIgnore]
    public abstract TipoEventoNfse Tipo { get; }

    /// <summary>Descrição fixa do evento definida no leiaute.</summary>
    [XmlIgnore]
    public abstract string DescricaoPadrao { get; }

    /// <summary>Descrição do evento (<c>xDesc</c>); padrão: <see cref="DescricaoPadrao"/>.</summary>
    [XmlElement("xDesc")]
    public string? Descricao
    {
        get => _xDesc ?? DescricaoPadrao;
        set { _xDesc = value; OnPropertyChanged(); }
    }
}

/// <summary>e101101 - Cancelamento de NFS-e (TE101101).</summary>
[XmlType("TE101101", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoCancelamento : DetalheEventoNfse
{
    private MotivoCancelamentoNfse _cMotivo;
    private string? _xMotivo;

    public override TipoEventoNfse Tipo => TipoEventoNfse.Cancelamento;
    public override string DescricaoPadrao => "Cancelamento de NFS-e";

    /// <summary>Código de justificativa do cancelamento.</summary>
    [XmlElement("cMotivo")]
    public MotivoCancelamentoNfse Motivo
    {
        get => _cMotivo;
        set { _cMotivo = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do motivo (15 a 255 caracteres).</summary>
    [XmlElement("xMotivo")]
    public string? DescricaoMotivo
    {
        get => _xMotivo;
        set { _xMotivo = value; OnPropertyChanged(); }
    }
}

/// <summary>e105102 - Cancelamento de NFS-e por Substituição (TE105102).</summary>
[XmlType("TE105102", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoCancelamentoSubstituicao : DetalheEventoNfse
{
    private string? _cMotivo;
    private string? _xMotivo;
    private string? _chSubstituta;

    public override TipoEventoNfse Tipo => TipoEventoNfse.CancelamentoPorSubstituicao;
    public override string DescricaoPadrao => "Cancelamento de NFS-e por Substituição";

    /// <summary>Código de justificativa da substituição (01, 02, 03, 04, 05 ou 99), da DPS substituta.</summary>
    [XmlElement("cMotivo")]
    public string? Motivo
    {
        get => _cMotivo;
        set { _cMotivo = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do motivo (opcional).</summary>
    [XmlElement("xMotivo")]
    public string? DescricaoMotivo
    {
        get => _xMotivo;
        set { _xMotivo = value; OnPropertyChanged(); }
    }

    /// <summary>Chave de acesso da NFS-e substituta.</summary>
    [XmlElement("chSubstituta")]
    public string? ChaveSubstituta
    {
        get => _chSubstituta;
        set { _chSubstituta = value; OnPropertyChanged(); }
    }
}

/// <summary>e101103 - Solicitação de Análise Fiscal para Cancelamento de NFS-e (TE101103).</summary>
[XmlType("TE101103", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoSolicitacaoAnaliseFiscal : DetalheEventoNfse
{
    private MotivoCancelamentoNfse _cMotivo;
    private string? _xMotivo;

    public override TipoEventoNfse Tipo => TipoEventoNfse.SolicitacaoAnaliseFiscalCancelamento;
    public override string DescricaoPadrao => "Solicitação de Análise Fiscal para Cancelamento de NFS-e";

    /// <summary>Código do motivo da solicitação.</summary>
    [XmlElement("cMotivo")]
    public MotivoCancelamentoNfse Motivo
    {
        get => _cMotivo;
        set { _cMotivo = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do motivo (15 a 255 caracteres).</summary>
    [XmlElement("xMotivo")]
    public string? DescricaoMotivo
    {
        get => _xMotivo;
        set { _xMotivo = value; OnPropertyChanged(); }
    }
}

/// <summary>Base das respostas à análise fiscal (deferimento/indeferimento) registradas pelo município.</summary>
[XmlType("EventoRespostaAnaliseFiscal", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public abstract class EventoRespostaAnaliseFiscal : DetalheEventoNfse
{
    private string? _cpfAgTrib;
    private string? _nProcAdm;
    private string? _cMotivo;
    private string? _xMotivo;

    /// <summary>CPF do agente da administração tributária municipal.</summary>
    [XmlElement("CPFAgTrib")]
    public string? CPFAgenteTributario
    {
        get => _cpfAgTrib;
        set { _cpfAgTrib = value; OnPropertyChanged(); }
    }

    /// <summary>Número do processo administrativo municipal (opcional).</summary>
    [XmlElement("nProcAdm")]
    public string? NumeroProcessoAdministrativo
    {
        get => _nProcAdm;
        set { _nProcAdm = value; OnPropertyChanged(); }
    }

    /// <summary>Código da resposta da análise fiscal.</summary>
    [XmlElement("cMotivo")]
    public string? Motivo
    {
        get => _cMotivo;
        set { _cMotivo = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do motivo.</summary>
    [XmlElement("xMotivo")]
    public string? DescricaoMotivo
    {
        get => _xMotivo;
        set { _xMotivo = value; OnPropertyChanged(); }
    }
}

/// <summary>e105104 - Cancelamento de NFS-e Deferido por Análise Fiscal (TE105104).</summary>
[XmlType("TE105104", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoCancelamentoDeferido : EventoRespostaAnaliseFiscal
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.CancelamentoDeferido;
    public override string DescricaoPadrao => "Cancelamento de NFS-e Deferido por Análise Fiscal";
}

/// <summary>e105105 - Cancelamento de NFS-e Indeferido por Análise Fiscal (TE105105).</summary>
[XmlType("TE105105", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoCancelamentoIndeferido : EventoRespostaAnaliseFiscal
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.CancelamentoIndeferido;
    public override string DescricaoPadrao => "Cancelamento de NFS-e Indeferido por Análise Fiscal";
}

/// <summary>e202201 - Manifestação de NFS-e: Confirmação do Prestador (TE202201).</summary>
[XmlType("TE202201", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoConfirmacaoPrestador : DetalheEventoNfse
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.ConfirmacaoPrestador;
    public override string DescricaoPadrao => "Manifestação de NFS-e - Confirmação do Prestador";
}

/// <summary>e203202 - Manifestação de NFS-e: Confirmação do Tomador (TE203202).</summary>
[XmlType("TE203202", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoConfirmacaoTomador : DetalheEventoNfse
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.ConfirmacaoTomador;
    public override string DescricaoPadrao => "Manifestação de NFS-e - Confirmação do Tomador";
}

/// <summary>e204203 - Manifestação de NFS-e: Confirmação do Intermediário (TE204203).</summary>
[XmlType("TE204203", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoConfirmacaoIntermediario : DetalheEventoNfse
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.ConfirmacaoIntermediario;
    public override string DescricaoPadrao => "Manifestação de NFS-e - Confirmação do Intermediário";
}

/// <summary>e205204 - Manifestação de NFS-e: Confirmação Tácita (TE205204).</summary>
[XmlType("TE205204", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoConfirmacaoTacita : DetalheEventoNfse
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.ConfirmacaoTacita;
    public override string DescricaoPadrao => "Manifestação de NFS-e - Confirmação Tácita";
}

/// <summary>Base das rejeições (prestador, tomador, intermediário).</summary>
[XmlType("EventoRejeicao", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public abstract class EventoRejeicao : DetalheEventoNfse
{
    private string? _cMotivo;
    private string? _xMotivo;

    /// <summary>Motivo da rejeição (1, 2, 3, 4, 5 ou 9 — TSCodMotivoRejeicao).</summary>
    [XmlElement("cMotivo")]
    public string? Motivo
    {
        get => _cMotivo;
        set { _cMotivo = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do motivo (opcional).</summary>
    [XmlElement("xMotivo")]
    public string? DescricaoMotivo
    {
        get => _xMotivo;
        set { _xMotivo = value; OnPropertyChanged(); }
    }
}

/// <summary>e202205 - Manifestação de NFS-e: Rejeição do Prestador (TE202205).</summary>
[XmlType("TE202205", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoRejeicaoPrestador : EventoRejeicao
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.RejeicaoPrestador;
    public override string DescricaoPadrao => "Manifestação de NFS-e - Rejeição do Prestador";
}

/// <summary>e203206 - Manifestação de NFS-e: Rejeição do Tomador (TE203206).</summary>
[XmlType("TE203206", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoRejeicaoTomador : EventoRejeicao
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.RejeicaoTomador;
    public override string DescricaoPadrao => "Manifestação de NFS-e - Rejeição do Tomador";
}

/// <summary>e204207 - Manifestação de NFS-e: Rejeição do Intermediário (TE204207).</summary>
[XmlType("TE204207", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoRejeicaoIntermediario : EventoRejeicao
{
    public override TipoEventoNfse Tipo => TipoEventoNfse.RejeicaoIntermediario;
    public override string DescricaoPadrao => "Manifestação de NFS-e - Rejeição do Intermediário";
}

/// <summary>e205208 - Manifestação de NFS-e: Anulação da Rejeição (TE205208).</summary>
[XmlType("TE205208", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoAnulacaoRejeicao : DetalheEventoNfse
{
    private string? _cpfAgTrib;
    private string? _idEvManifRej;
    private string? _xMotivo;

    public override TipoEventoNfse Tipo => TipoEventoNfse.AnulacaoRejeicao;
    public override string DescricaoPadrao => "Manifestação de NFS-e - Anulação da Rejeição";

    /// <summary>CPF do agente da administração tributária municipal.</summary>
    [XmlElement("CPFAgTrib")]
    public string? CPFAgenteTributario
    {
        get => _cpfAgTrib;
        set { _cpfAgTrib = value; OnPropertyChanged(); }
    }

    /// <summary>Referência ao Id (59 dígitos) do evento de rejeição anulado.</summary>
    [XmlElement("idEvManifRej")]
    public string? IdEventoRejeicao
    {
        get => _idEvManifRej;
        set { _idEvManifRej = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do motivo.</summary>
    [XmlElement("xMotivo")]
    public string? DescricaoMotivo
    {
        get => _xMotivo;
        set { _xMotivo = value; OnPropertyChanged(); }
    }
}

/// <summary>e305101 - Cancelamento de NFS-e por Ofício (TE305101).</summary>
[XmlType("TE305101", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoCancelamentoOficio : DetalheEventoNfse
{
    private string? _cpfAgTrib;
    private string? _nProcAdm;
    private string? _xProcAdm;

    public override TipoEventoNfse Tipo => TipoEventoNfse.CancelamentoPorOficio;
    public override string DescricaoPadrao => "Cancelamento de NFS-e por Ofício";

    /// <summary>CPF do agente da administração tributária municipal.</summary>
    [XmlElement("CPFAgTrib")]
    public string? CPFAgenteTributario
    {
        get => _cpfAgTrib;
        set { _cpfAgTrib = value; OnPropertyChanged(); }
    }

    /// <summary>Número do processo administrativo municipal.</summary>
    [XmlElement("nProcAdm")]
    public string? NumeroProcessoAdministrativo
    {
        get => _nProcAdm;
        set { _nProcAdm = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do motivo do processo administrativo.</summary>
    [XmlElement("xProcAdm")]
    public string? DescricaoProcessoAdministrativo
    {
        get => _xProcAdm;
        set { _xProcAdm = value; OnPropertyChanged(); }
    }
}

/// <summary>e305102 - Bloqueio de NFS-e por Ofício (TE305102).</summary>
[XmlType("TE305102", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoBloqueioOficio : DetalheEventoNfse
{
    private string? _cpfAgTrib;
    private string? _codEvento;
    private string? _xMotivo;

    public override TipoEventoNfse Tipo => TipoEventoNfse.BloqueioPorOficio;
    public override string DescricaoPadrao => "Bloqueio de NFS-e por Ofício";

    /// <summary>CPF do agente da administração tributária municipal.</summary>
    [XmlElement("CPFAgTrib")]
    public string? CPFAgenteTributario
    {
        get => _cpfAgTrib;
        set { _cpfAgTrib = value; OnPropertyChanged(); }
    }

    /// <summary>Evento bloqueado (e101101, e105102, e105104, e105105 ou e305101).</summary>
    [XmlElement("codEvento")]
    public string? CodigoEventoBloqueado
    {
        get => _codEvento;
        set { _codEvento = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do motivo.</summary>
    [XmlElement("xMotivo")]
    public string? DescricaoMotivo
    {
        get => _xMotivo;
        set { _xMotivo = value; OnPropertyChanged(); }
    }
}

/// <summary>e305103 - Desbloqueio de NFS-e por Ofício (TE305103).</summary>
[XmlType("TE305103", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EventoDesbloqueioOficio : DetalheEventoNfse
{
    private string? _cpfAgTrib;
    private string? _idBloqOfic;

    public override TipoEventoNfse Tipo => TipoEventoNfse.DesbloqueioPorOficio;
    public override string DescricaoPadrao => "Desbloqueio de NFS-e por Ofício";

    /// <summary>CPF do agente da administração tributária municipal.</summary>
    [XmlElement("CPFAgTrib")]
    public string? CPFAgenteTributario
    {
        get => _cpfAgTrib;
        set { _cpfAgTrib = value; OnPropertyChanged(); }
    }

    /// <summary>Referência ao Id (59 dígitos) do bloqueio de ofício.</summary>
    [XmlElement("idBloqOfic")]
    public string? IdBloqueio
    {
        get => _idBloqOfic;
        set { _idBloqOfic = value; OnPropertyChanged(); }
    }
}
