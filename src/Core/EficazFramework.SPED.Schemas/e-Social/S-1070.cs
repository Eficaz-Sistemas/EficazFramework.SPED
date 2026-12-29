using System;
using System.Collections.Generic;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// S-1070 - Tabela de Processos Administrativos/Judiciais
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
/// evento.evtTabProcesso = new S1070TabelaProcesso()
/// {
///     ideEvento = new IdentificacaoCadastro()
///     {
///         tpAmb = Ambiente.ProducaoRestrita_DadosReais,
///         procEmi = EmissorEvento.AppEmpregador,
///         verProc = "EficazFramework"
///     },
///     ideEmpregador = new Empregador()
///     {
///         tpInsc = PersonalidadeJuridica.CNPJ,
///         nrInsc = "34785515"
///     },
///     infoProcesso = new S1070InfoProcesso()
///     {
///         Item = new S1070Inclusao()
///         {
///             ideProcesso = new S1070IdeProcesso()
///             {
///                 tpProc = S1070TpProc.ProcessoFap,
///                 nrProc = "12345678901234567890",
///                 iniValid = "2025-01",
///                 fimValid = "2025-12"
///             },
///             dadosProc = new S1070DadosProc()
///             {
///                 indAutoria = S1070IndAutoria.ProprioContribuinte,
///                 indMatProc = S1070IndMatProc.Tributaria,
///                 observacao = "Processo de teste",
///                 dadosProcJud = new S1070DadosProcJud()
///                 {
///                     ufVara = "SP",
///                     codMunic = "3550308",
///                     idVara = "12"
///                 },
///                 infoSusp =
///                 [
///                     new S1070InfoSusp()
///                     {
///                         codSusp = "12345678901234",
///                         indSusp = S1070IndSusp.LiminarMandadoSeguranca,
///                         dtDecisao = new DateTime(2025, 1, 15),
///                         indDeposito = SimNaoString.Nao
///                     }
///                 ]
///             }
///         }
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S1070 : Evento
{
    private S1070TabelaProcesso evtTabProcessoField = null!;
    private SignatureType signatureField = null!;

    public S1070TabelaProcesso evtTabProcesso
    {
        get => evtTabProcessoField;
        set
        {
            evtTabProcessoField = value;
            RaisePropertyChanged(nameof(evtTabProcesso));
        }
    }

    [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public SignatureType Signature
    {
        get => signatureField;
        set
        {
            signatureField = value;
            RaisePropertyChanged(nameof(Signature));
        }
    }

    /// <exclude/>
    public override void GeraEventoID()
        => evtTabProcessoField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtTabProcessoField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtTabProcessoField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    /// <exclude/>
    public override string ContribuinteCNPJ() => evtTabProcessoField.ideEmpregador.nrInsc;

    /// <exclude/>
    public override string TagToSign => Evento.root;

    /// <exclude/>
    public override string TagId => nameof(evtTabProcesso);

    /// <exclude/>
    public override bool EmptyURI => true;

    /// <exclude/>
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S1070TabelaProcesso : ESocialBindableObject
{
    private IdentificacaoCadastro ideEventoField = null!;
    private Empregador ideEmpregadorField = null!;
    private S1070InfoProcesso infoProcessoField = null!;
    private string idField = null!;

    public IdentificacaoCadastro ideEvento
    {
        get => ideEventoField;
        set
        {
            ideEventoField = value;
            RaisePropertyChanged(nameof(ideEvento));
        }
    }

    public Empregador ideEmpregador
    {
        get => ideEmpregadorField;
        set
        {
            ideEmpregadorField = value;
            RaisePropertyChanged(nameof(ideEmpregador));
        }
    }

    public S1070InfoProcesso infoProcesso
    {
        get => infoProcessoField;
        set
        {
            infoProcessoField = value;
            RaisePropertyChanged(nameof(infoProcesso));
        }
    }

    [XmlAttribute(DataType = "ID")]
    public string Id
    {
        get => idField;
        set
        {
            idField = value;
            RaisePropertyChanged(nameof(Id));
        }
    }
}

/// <exclude />
public partial class S1070InfoProcesso : ESocialBindableObject
{
    private object itemField = null!;

    [XmlElement("alteracao", typeof(S1070Alteracao))]
    [XmlElement("exclusao", typeof(S1070Exclusao))]
    [XmlElement("inclusao", typeof(S1070Inclusao))]
    public object Item
    {
        get => itemField;
        set
        {
            itemField = value;
            RaisePropertyChanged(nameof(Item));
        }
    }
}

/// <exclude />
public partial class S1070Inclusao : ESocialBindableObject
{
    private S1070IdeProcesso ideProcessoField = null!;
    private S1070DadosProc dadosProcField = null!;

    public S1070IdeProcesso ideProcesso
    {
        get => ideProcessoField;
        set
        {
            ideProcessoField = value;
            RaisePropertyChanged(nameof(ideProcesso));
        }
    }

    public S1070DadosProc dadosProc
    {
        get => dadosProcField;
        set
        {
            dadosProcField = value;
            RaisePropertyChanged(nameof(dadosProc));
        }
    }
}

/// <exclude />
public partial class S1070Alteracao : ESocialBindableObject
{
    private S1070IdeProcesso ideProcessoField = null!;
    private S1070DadosProc dadosProcField = null!;
    private IdePeriodo novaValidadeField = null!;

    public S1070IdeProcesso ideProcesso
    {
        get => ideProcessoField;
        set
        {
            ideProcessoField = value;
            RaisePropertyChanged(nameof(ideProcesso));
        }
    }

    public S1070DadosProc dadosProc
    {
        get => dadosProcField;
        set
        {
            dadosProcField = value;
            RaisePropertyChanged(nameof(dadosProc));
        }
    }

    public IdePeriodo novaValidade
    {
        get => novaValidadeField;
        set
        {
            novaValidadeField = value;
            RaisePropertyChanged(nameof(novaValidade));
        }
    }
}

/// <exclude />
public partial class S1070Exclusao : ESocialBindableObject
{
    private S1070IdeProcesso ideProcessoField = null!;

    public S1070IdeProcesso ideProcesso
    {
        get => ideProcessoField;
        set
        {
            ideProcessoField = value;
            RaisePropertyChanged(nameof(ideProcesso));
        }
    }
}

/// <exclude />
public partial class S1070IdeProcesso : ESocialBindableObject
{
    private S1070TpProc tpProcField;
    private string nrProcField = null!;
    private string iniValidField = null!;
    private string fimValidField = null!;

    public S1070TpProc tpProc
    {
        get => tpProcField;
        set
        {
            tpProcField = value;
            RaisePropertyChanged(nameof(tpProc));
        }
    }

    public string nrProc
    {
        get => nrProcField;
        set
        {
            nrProcField = value;
            RaisePropertyChanged(nameof(nrProc));
        }
    }

    public string iniValid
    {
        get => iniValidField;
        set
        {
            iniValidField = value;
            RaisePropertyChanged(nameof(iniValid));
        }
    }

    public string fimValid
    {
        get => fimValidField;
        set
        {
            fimValidField = value;
            RaisePropertyChanged(nameof(fimValid));
        }
    }

    public bool ShouldSerializefimValid() => !string.IsNullOrEmpty(fimValid);
}

/// <exclude />
public partial class S1070DadosProc : ESocialBindableObject
{
    private S1070IndAutoria? indAutoriaField;
    private S1070IndMatProc indMatProcField;
    private string observacaoField = null!;
    private S1070DadosProcJud dadosProcJudField = null!;
    private List<S1070InfoSusp> infoSuspField = new();

    public S1070IndAutoria? indAutoria
    {
        get => indAutoriaField;
        set
        {
            indAutoriaField = value;
            RaisePropertyChanged(nameof(indAutoria));
        }
    }

    public bool ShouldSerializeindAutoria() => indAutoria.HasValue;

    public S1070IndMatProc indMatProc
    {
        get => indMatProcField;
        set
        {
            indMatProcField = value;
            RaisePropertyChanged(nameof(indMatProc));
        }
    }

    public string observacao
    {
        get => observacaoField;
        set
        {
            observacaoField = value;
            RaisePropertyChanged(nameof(observacao));
        }
    }

    public bool ShouldSerializeobservacao() => !string.IsNullOrEmpty(observacao);

    public S1070DadosProcJud dadosProcJud
    {
        get => dadosProcJudField;
        set
        {
            dadosProcJudField = value;
            RaisePropertyChanged(nameof(dadosProcJud));
        }
    }

    [XmlElement("infoSusp")]
    public List<S1070InfoSusp> infoSusp
    {
        get => infoSuspField;
        set
        {
            infoSuspField = value;
            RaisePropertyChanged(nameof(infoSusp));
        }
    }
}

/// <exclude />
public partial class S1070DadosProcJud : ESocialBindableObject
{
    private string ufVaraField = null!;
    private string codMunicField = null!;
    private string idVaraField = null!;

    public string ufVara
    {
        get => ufVaraField;
        set
        {
            ufVaraField = value;
            RaisePropertyChanged(nameof(ufVara));
        }
    }

    public string codMunic
    {
        get => codMunicField;
        set
        {
            codMunicField = value;
            RaisePropertyChanged(nameof(codMunic));
        }
    }

    public string idVara
    {
        get => idVaraField;
        set
        {
            idVaraField = value;
            RaisePropertyChanged(nameof(idVara));
        }
    }
}

/// <exclude />
public partial class S1070InfoSusp : ESocialBindableObject
{
    private string codSuspField = null!;
    private S1070IndSusp indSuspField;
    private DateTime dtDecisaoField;
    private SimNaoString? indDepositoField;

    [XmlElement(DataType = "integer")]
    public string codSusp
    {
        get => codSuspField;
        set
        {
            codSuspField = value;
            RaisePropertyChanged(nameof(codSusp));
        }
    }

    public S1070IndSusp indSusp
    {
        get => indSuspField;
        set
        {
            indSuspField = value;
            RaisePropertyChanged(nameof(indSusp));
        }
    }

    [XmlElement(DataType = "date")]
    public DateTime dtDecisao
    {
        get => dtDecisaoField;
        set
        {
            dtDecisaoField = value;
            RaisePropertyChanged(nameof(dtDecisao));
        }
    }

    public SimNaoString? indDeposito
    {
        get => indDepositoField;
        set
        {
            indDepositoField = value;
            RaisePropertyChanged(nameof(indDeposito));
        }
    }

    public bool ShouldSerializeindDeposito() => indDeposito.HasValue;
}

public enum S1070TpProc
{
    [XmlEnum("1")]
    [Description("Administrativo")]
    Administrativo = 1,

    [XmlEnum("2")]
    [Description("Judicial")]
    Judicial = 2,

    [XmlEnum("4")]
    [Description("Processo FAP de exercício anterior a 2019")]
    ProcessoFap = 4
}

public enum S1070IndAutoria
{
    [XmlEnum("1")]
    [Description("Próprio contribuinte")]
    ProprioContribuinte = 1,

    [XmlEnum("2")]
    [Description("Outra entidade, empresa ou empregado")]
    OutraEntidadeEmpresaOuEmpregado = 2
}

public enum S1070IndMatProc
{
    [XmlEnum("1")]
    [Description("Exclusivamente tributária ou tributária e FGTS")]
    Tributaria = 1,

    [XmlEnum("7")]
    [Description("Exclusivamente FGTS e/ou Contribuição Social Rescisória (Lei Complementar 110/2001)")]
    FgtsOuContribuicaoRescisoria = 7
}

public enum S1070IndSusp
{
    [XmlEnum("01")]
    [Description("Liminar em mandado de segurança")]
    LiminarMandadoSeguranca = 1,

    [XmlEnum("02")]
    [Description("Depósito judicial do montante integral")]
    DepositoJudicialIntegral = 2,

    [XmlEnum("03")]
    [Description("Depósito administrativo do montante integral")]
    DepositoAdministrativoIntegral = 3,

    [XmlEnum("04")]
    [Description("Antecipação de tutela")]
    AntecipacaoTutela = 4,

    [XmlEnum("05")]
    [Description("Liminar em medida cautelar")]
    LiminarMedidaCautelar = 5,

    [XmlEnum("08")]
    [Description("Sentença em mandado de segurança favorável ao contribuinte")]
    SentencaMandadoSeguranca = 8,

    [XmlEnum("09")]
    [Description("Sentença em ação ordinária favorável ao contribuinte e confirmada pelo TRF")]
    SentencaAcaoOrdinariaConfirmadaTrf = 9,

    [XmlEnum("10")]
    [Description("Acórdão do TRF favorável ao contribuinte")]
    AcordaoTrf = 10,

    [XmlEnum("11")]
    [Description("Acórdão do STJ em recurso especial favorável ao contribuinte")]
    AcordaoStj = 11,

    [XmlEnum("12")]
    [Description("Acórdão do STF em recurso extraordinário favorável ao contribuinte")]
    AcordaoStf = 12,

    [XmlEnum("13")]
    [Description("Sentença 1ª instância não transitada em julgado com efeito suspensivo")]
    SentencaPrimeiraInstancia = 13,

    [XmlEnum("14")]
    [Description("Contestação administrativa FAP")]
    ContestacaoAdministrativaFap = 14,

    [XmlEnum("90")]
    [Description("Decisão definitiva a favor do contribuinte")]
    DecisaoDefinitiva = 90,

    [XmlEnum("92")]
    [Description("Sem suspensão da exigibilidade")]
    SemSuspensao = 92
}
