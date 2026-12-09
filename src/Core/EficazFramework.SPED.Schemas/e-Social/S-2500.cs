using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// Processo Trabalhista
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
///
/// evento.evtProcTrab = new S2500EvtProcTrab
/// {
///     ideEvento = new S2500IdeEvento
///     {
///         indRetif = IndicadorRetificacao.Original,
///         nrRecibo = null,
///         tpAmb = Ambiente.ProducaoRestrita_DadosReais,
///         procEmi = EmissorEvento.AppEmpregador,
///         verProc = "EficazFramework"
///     },
///     ideEmpregador = new S2500IdeEmpregador
///     {
///         tpInsc = PersonalidadeJuridica.CNPJ,
///         nrInsc = "12345678000199",
///         ideResp = new S2500IdeResp
///         {
///             tpInsc = PersonalidadeJuridica.CNPJ,
///             nrInsc = "98765432000110",
///             dtAdmRespDir = new DateTime(2026, 10, 2),
///             matRespDir = "Exemplo matRespDir"
///         }
///     },
///     infoProcesso = new S2500InfoProcesso
///     {
///         origem = S2500Origem.ProcessoJudicialTrabalhista,
///         nrProcTrab = "123456789012345",
///         obsProcTrab = "X",
///         dadosCompl = new S2500DadosCompl
///         {
///             infoProcJud = new S2500InfoProcJud
///             {
///                 dtSent = new DateTime(2026, 10, 3),
///                 ufVara = "AC",
///                 codMunic = "1234567",
///                 idVara = 1,
///                 infoPatPrec = 2026m
///             }
///         }
///     },
///     ideTrab = new S2500IdeTrab
///     {
///         cpfTrab = "12345678901",
///         nmTrab = "ABCXDEF",
///         dtNascto = new DateTime(2026, 10, 4),
///         nmSoc = "ABCXDEF",
///         ideSeqTrab = 1,
///         infoContr = new System.Collections.Generic.List<S2500InfoContr>
///         {
///             new S2500InfoContr
///             {
///                 tpContr = S2500TpContr.TrabalhadorComVinculoFormalizadoEsocial,
///                 indContr = SimNaoString.Sim,
///                 dtAdmOrig = new DateTime(2026, 10, 5),
///                 indReint = SimNaoString.Sim,
///                 indCateg = SimNaoString.Sim,
///                 indNatAtiv = SimNaoString.Sim,
///                 indMotDeslig = SimNaoString.Sim,
///                 matricula = "Exemplo matricula",
///                 codCateg = "123",
///                 dtInicio = new DateTime(2026, 10, 6),
///                 infoCompl = new S2500InfoCompl
///                 {
///                     nmCargo = "X",
///                     codCBO = "123456",
///                     nmFuncao = "X",
///                     CBOFuncao = "123456",
///                     natAtividade = NaturezaAtividade.Urbano,
///                     remuneracao = new System.Collections.Generic.List<S2500Remuneracao>
///                     {
///                         new S2500Remuneracao
///                         {
///                             dtRemun = new DateTime(2026, 10, 7),
///                             vrSalFx = 2026m,
///                             undSalFixo = UnidadeSalarial.Hora,
///                             dscSalVar = "X"
///                         }
///                     },
///                     infoVinc = new S2500InfoVinc
///                     {
///                         tpRegTrab = S2500TpRegTrab.CltConsolidacaoLeisTrabalhoLegislacoes,
///                         tpRegPrev = S2500TpRegPrev.RegimeGeralPrevidenciaSocialRgps,
///                         dtAdm = new DateTime(2026, 10, 8),
///                         tmpParc = TempoParcial.NaoETempoParcial,
///                         duracao = new S2500Duracao
///                         {
///                             tpContr = TipoContrato.Indeterminado,
///                             dtTerm = new DateTime(2026, 10, 9),
///                             clauAssec = SimNaoString.Sim,
///                             objDet = "X"
///                         },
///                         observacoes = new System.Collections.Generic.List<S2500Observacoes>
///                         {
///                             new S2500Observacoes
///                             {
///                                 observacao = "X"
///                             }
///                         },
///                         sucessaoVinc = new S2500SucessaoVinc
///                         {
///                             tpInsc = S2500TpInsc.Cnpj,
///                             nrInsc = "98765432000110",
///                             matricAnt = "Exemplo matricAnt",
///                             dtTransf = new DateTime(2026, 10, 10)
///                         },
///                         infoDeslig = new S2500InfoDeslig
///                         {
///                             dtDeslig = new DateTime(2026, 10, 11),
///                             mtvDeslig = "12",
///                             dtProjFimAPI = new DateTime(2026, 10, 12),
///                             pensAlim = S2500PensAlim.NaoExistePensaoAlimenticia,
///                             percAliment = 100.00m,
///                             vrAlim = 2026m
///                         }
///                     },
///                     infoTerm = new S2500InfoTerm
///                     {
///                         dtTerm = new DateTime(2026, 10, 13),
///                         mtvDesligTSV = S2500MtvDesligTSV.ExoneracaoDiretorNaoEmpregadoSem
///                     },
///                     localTrabalho = new S2500LocalTrabalho
///                     {
///                         localTrabGeral = new S2500LocalTrabGeral
///                         {
///                             tpInsc = TipoInscricao.CNPJ,
///                             nrInsc = "98765432000110",
///                             descComp = "2026-10"
///                         },
///                         localTempDom = new S2500LocalTempDom
///                         {
///                             tpLograd = "1",
///                             dscLograd = "X",
///                             nrLograd = "123",
///                             complemento = "2026-10",
///                             bairro = "X",
///                             cep = "12345678",
///                             codMunic = "1234567",
///                             uf = "AC"
///                         }
///                     }
///                 },
///                 mudCategAtiv = new System.Collections.Generic.List<S2500MudCategAtiv>
///                 {
///                     new S2500MudCategAtiv
///                     {
///                         codCateg = "123",
///                         natAtividade = NaturezaAtividade.Urbano,
///                         dtMudCategAtiv = new DateTime(2026, 10, 14)
///                     }
///                 },
///                 unicContr = new System.Collections.Generic.List<S2500UnicContr>
///                 {
///                     new S2500UnicContr
///                     {
///                         matUnic = "Exemplo matUnic",
///                         codCateg = "123",
///                         dtInicio = new DateTime(2026, 10, 15)
///                     }
///                 },
///                 ideEstab = new S2500IdeEstab
///                 {
///                     tpInsc = TipoInscricao.CNPJ,
///                     nrInsc = "98765432000110",
///                     infoVlr = new S2500InfoVlr
///                     {
///                         compIni = "2026-10",
///                         compFim = "2026-10",
///                         indReperc = S2500IndReperc.DecisaoComRepercussaoTributariaOu,
///                         indenSD = SimNaoString.Sim,
///                         indenAbono = SimNaoString.Sim,
///                         abono = new System.Collections.Generic.List<S2500Abono>
///                         {
///                             new S2500Abono
///                             {
///                                 anoBase = 2026
///                             }
///                         },
///                         idePeriodo = new System.Collections.Generic.List<S2500IdePeriodo>
///                         {
///                             new S2500IdePeriodo
///                             {
///                                 perRef = "2026-10",
///                                 baseCalculo = new S2500BaseCalculo
///                                 {
///                                     vrBcCpMensal = 2026m,
///                                     vrBcCp13 = 2026m,
///                                     infoAgNocivo = new S2500InfoAgNocivo
///                                     {
///                                         grauExp = S2500GrauExp.NaoEnsejadorAposentadoriaEspecial
///                                     }
///                                 },
///                                 infoFGTS = new S2500InfoFGTS
///                                 {
///                                     vrBcFGTSProcTrab = 2026m,
///                                     vrBcFGTSSefip = 2026m,
///                                     vrBcFGTSDecAnt = 2026m
///                                 },
///                                 baseMudCateg = new S2500BaseMudCateg
///                                 {
///                                     codCateg = "123",
///                                     vrBcCPrev = 2026m
///                                 },
///                                 infoInterm = new System.Collections.Generic.List<S2500InfoInterm>
///                                 {
///                                     new S2500InfoInterm
///                                     {
///                                         dia = 1,
///                                         hrsTrab = "1212"
///                                     }
///                                 }
///                             }
///                         }
///                     }
///                 }
///             }
///         }
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S2500 : Evento
{
    private S2500EvtProcTrab evtProcTrabField;
    private SignatureType signatureField;

    public S2500()
    {
        evtProcTrabField = new S2500EvtProcTrab();
    }

    [XmlElement()]
    public S2500EvtProcTrab evtProcTrab
    {
        get => evtProcTrabField;
        set
        {
            evtProcTrabField = value;
            RaisePropertyChanged(nameof(evtProcTrab));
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

    public override void GeraEventoID()
        => evtProcTrabField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtProcTrabField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtProcTrabField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    public override string ContribuinteCNPJ()
        => evtProcTrabField.ideEmpregador.nrInsc;

    public override string TagToSign => Evento.root;
    public override string TagId => nameof(evtProcTrab);
    public override bool EmptyURI => true;
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S2500EvtProcTrab : ESocialBindableObject
{
    private string idField;
    private S2500IdeEvento ideEventoField;
    private S2500IdeEmpregador ideEmpregadorField;
    private S2500InfoProcesso infoProcessoField;
    private S2500IdeTrab ideTrabField;

    public S2500EvtProcTrab()
    {
        ideEventoField = new S2500IdeEvento();
        ideEmpregadorField = new S2500IdeEmpregador();
        infoProcessoField = new S2500InfoProcesso();
        ideTrabField = new S2500IdeTrab();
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

    [XmlElement()]
    public S2500IdeEvento ideEvento
    {
        get => ideEventoField;
        set
        {
            ideEventoField = value;
            RaisePropertyChanged(nameof(ideEvento));
        }
    }

    [XmlElement()]
    public S2500IdeEmpregador ideEmpregador
    {
        get => ideEmpregadorField;
        set
        {
            ideEmpregadorField = value;
            RaisePropertyChanged(nameof(ideEmpregador));
        }
    }

    [XmlElement()]
    public S2500InfoProcesso infoProcesso
    {
        get => infoProcessoField;
        set
        {
            infoProcessoField = value;
            RaisePropertyChanged(nameof(infoProcesso));
        }
    }

    [XmlElement()]
    public S2500IdeTrab ideTrab
    {
        get => ideTrabField;
        set
        {
            ideTrabField = value;
            RaisePropertyChanged(nameof(ideTrab));
        }
    }
}

public enum S2500Origem
{
    [XmlEnum("1")]
    [Description("Processo judicial trabalhista")]
    ProcessoJudicialTrabalhista = 1,

    [XmlEnum("2")]
    [Description("Demanda submetida à CCP ou ao NINTER")]
    DemandaSubmetidaCcpOuAo = 2,

    [XmlEnum("3")]
    [Description("Processo da Justiça Comum")]
    ProcessoJusticaComum = 3
}

public enum S2500TpCCP
{
    [XmlEnum("1")]
    [Description("CCP no âmbito de empresa")]
    CcpAmbitoEmpresa = 1,

    [XmlEnum("2")]
    [Description("CCP no âmbito de sindicato")]
    CcpAmbitoSindicato = 2,

    [XmlEnum("3")]
    [Description("NINTER")]
    Ninter = 3
}

public enum S2500TpContr
{
    [XmlEnum("1")]
    [Description("Trabalhador com vínculo formalizado no eSocial, sem alteração nas datas de admissão e de desligamento")]
    TrabalhadorComVinculoFormalizadoEsocial = 1,

    [XmlEnum("2")]
    [Description("Trabalhador com vínculo formalizado no eSocial, com alteração na data de admissão")]
    TrabalhadorComVinculoFormalizadoEsocial2 = 2,

    [XmlEnum("3")]
    [Description("Trabalhador com vínculo formalizado no eSocial, com inclusão ou alteração de data de desligamento")]
    TrabalhadorComVinculoFormalizadoEsocial3 = 3,

    [XmlEnum("4")]
    [Description("Trabalhador com vínculo formalizado no eSocial, com alteração na data de admissão e inclusão ou alteração de data de desligamento")]
    TrabalhadorComVinculoFormalizadoEsocial4 = 4,

    [XmlEnum("5")]
    [Description("Empregado com reconhecimento de vínculo")]
    EmpregadoComReconhecimentoVinculo = 5,

    [XmlEnum("6")]
    [Description("Trabalhador sem vínculo de emprego/estatutário (TSVE), sem reconhecimento de vínculo empregatício")]
    TrabalhadorSemVinculoEmpregoEstatutario = 6,

    [XmlEnum("7")]
    [Description("Trabalhador com vínculo de emprego formalizado em período anterior ao eSocial")]
    TrabalhadorComVinculoEmpregoFormalizado = 7,

    [XmlEnum("8")]
    [Description("Responsabilidade indireta")]
    ResponsabilidadeIndireta = 8,

    [XmlEnum("9")]
    [Description("Trabalhador cujos contratos foram unificados (unicidade contratual)")]
    TrabalhadorCujosContratosForamUnificados = 9
}

public enum S2500TpRegTrab
{
    [XmlEnum("1")]
    [Description("CLT - Consolidação das Leis de Trabalho e legislações trabalhistas específicas")]
    CltConsolidacaoLeisTrabalhoLegislacoes = 1,

    [XmlEnum("2")]
    [Description("Estatutário/legislações específicas (servidor temporário, militar, agente político, etc.)")]
    EstatutarioLegislacoesEspecificas = 2,

    [XmlEnum("3")]
    [Description("Contrato de servidor público declarado nulo")]
    ContratoServidorPublicoDeclaradoNulo = 3
}

public enum S2500TpRegPrev
{
    [XmlEnum("1")]
    [Description("Regime Geral de Previdência Social - RGPS")]
    RegimeGeralPrevidenciaSocialRgps = 1,

    [XmlEnum("2")]
    [Description("Regime Próprio de Previdência Social - RPPS, Regime dos Parlamentares e Sistema de Proteção dos Militares dos Estados/DF")]
    RegimeProprioPrevidenciaSocialRpps = 2,

    [XmlEnum("3")]
    [Description("Regime de Previdência Social no exterior")]
    RegimePrevidenciaSocialExterior = 3
}

public enum S2500TpInsc
{
    [XmlEnum("1")]
    [Description("CNPJ")]
    Cnpj = 1,

    [XmlEnum("2")]
    [Description("CPF")]
    Cpf = 2,

    [XmlEnum("5")]
    [Description("CGC")]
    Cgc = 5,

    [XmlEnum("6")]
    [Description("CEI")]
    Cei = 6
}

public enum S2500PensAlim
{
    [XmlEnum("0")]
    [Description("Não existe pensão alimentícia")]
    NaoExistePensaoAlimenticia = 0,

    [XmlEnum("1")]
    [Description("Percentual de pensão alimentícia")]
    PercentualPensaoAlimenticia = 1,

    [XmlEnum("2")]
    [Description("Valor de pensão alimentícia")]
    ValorPensaoAlimenticia = 2,

    [XmlEnum("3")]
    [Description("Percentual e valor de pensão alimentícia")]
    PercentualValorPensaoAlimenticia = 3
}

public enum S2500MtvDesligTSV
{
    [XmlEnum("01")]
    [Description("Exoneração do diretor não empregado sem justa causa, por deliberação da assembleia, dos sócios cotistas ou da autoridade competente")]
    ExoneracaoDiretorNaoEmpregadoSem,

    [XmlEnum("02")]
    [Description("Término de mandato do diretor não empregado que não tenha sido reconduzido ao cargo")]
    TerminoMandatoDiretorNaoEmpregado,

    [XmlEnum("03")]
    [Description("Exoneração a pedido de diretor não empregado")]
    ExoneracaoPedidoDiretorNaoEmpregado,

    [XmlEnum("04")]
    [Description("Exoneração do diretor não empregado por culpa recíproca ou força maior")]
    ExoneracaoDiretorNaoEmpregadoCulpa,

    [XmlEnum("05")]
    [Description("Morte do diretor não empregado")]
    MorteDiretorNaoEmpregado,

    [XmlEnum("06")]
    [Description("Exoneração do diretor não empregado por falência, encerramento ou supressão de parte da empresa")]
    ExoneracaoDiretorNaoEmpregadoFalencia,

    [XmlEnum("99")]
    [Description("Outros")]
    Outros
}

public enum S2500IndReperc
{
    [XmlEnum("1")]
    [Description("Decisão com repercussão tributária e/ou FGTS com rendimentos informados em S-2501")]
    DecisaoComRepercussaoTributariaOu = 1,

    [XmlEnum("2")]
    [Description("Decisão sem repercussão tributária ou FGTS")]
    DecisaoSemRepercussaoTributariaOu = 2,

    [XmlEnum("3")]
    [Description("Decisão com repercussão exclusiva para declaração de rendimentos para fins de Imposto de Renda com rendimentos informados em S-2501")]
    DecisaoComRepercussaoExclusivaDeclaracao = 3,

    [XmlEnum("4")]
    [Description("Decisão com repercussão exclusiva para declaração de rendimentos para fins de Imposto de Renda com pagamento através de depósito judicial")]
    DecisaoComRepercussaoExclusivaDeclaracao2 = 4,

    [XmlEnum("5")]
    [Description("Decisão com repercussão tributária e/ou FGTS com pagamento através de depósito judicial")]
    DecisaoComRepercussaoTributariaOu2 = 5
}

public enum S2500GrauExp
{
    [XmlEnum("1")]
    [Description("Não ensejador de aposentadoria especial")]
    NaoEnsejadorAposentadoriaEspecial = 1,

    [XmlEnum("2")]
    [Description("Ensejador de aposentadoria especial - FAE15_12% (15 anos de contribuição e alíquota de 12%)")]
    EnsejadorAposentadoriaEspecialFae1512 = 2,

    [XmlEnum("3")]
    [Description("Ensejador de aposentadoria especial - FAE20_09% (20 anos de contribuição e alíquota de 9%)")]
    EnsejadorAposentadoriaEspecialFae2009 = 3,

    [XmlEnum("4")]
    [Description("Ensejador de aposentadoria especial - FAE25_06% (25 anos de contribuição e alíquota de 6%)")]
    EnsejadorAposentadoriaEspecialFae2506 = 4
}

/// <exclude />
public partial class S2500IdeEvento : ESocialBindableObject
{
    private IndicadorRetificacao indRetifField = IndicadorRetificacao.Original;
    private string nrReciboField;
    private Ambiente tpAmbField = Ambiente.Producao;
    private EmissorEvento procEmiField = EmissorEvento.AppEmpregador;
    private string verProcField;

    public IndicadorRetificacao indRetif
    {
        get => indRetifField;
        set
        {
            indRetifField = value;
            RaisePropertyChanged(nameof(indRetif));
        }
    }

    public string nrRecibo
    {
        get => nrReciboField;
        set
        {
            nrReciboField = value;
            RaisePropertyChanged(nameof(nrRecibo));
        }
    }

    public bool ShouldSerializenrRecibo() => !string.IsNullOrEmpty(nrRecibo);

    public Ambiente tpAmb
    {
        get => tpAmbField;
        set
        {
            tpAmbField = value;
            RaisePropertyChanged(nameof(tpAmb));
        }
    }

    public EmissorEvento procEmi
    {
        get => procEmiField;
        set
        {
            procEmiField = value;
            RaisePropertyChanged(nameof(procEmi));
        }
    }

    public string verProc
    {
        get => verProcField;
        set
        {
            verProcField = value;
            RaisePropertyChanged(nameof(verProc));
        }
    }
}

/// <exclude />
public partial class S2500IdeEmpregador : Empregador
{
    private S2500IdeResp ideRespField;

    [XmlElement(Order = 2)]
    public S2500IdeResp ideResp
    {
        get => ideRespField;
        set
        {
            ideRespField = value;
            RaisePropertyChanged(nameof(ideResp));
        }
    }

    public bool ShouldSerializeideResp()
        => ideResp != null;
}

/// <exclude />
public partial class S2500IdeResp : ESocialBindableObject
{
    private PersonalidadeJuridica tpInscField;
    private string nrInscField;
    private DateTime? dtAdmRespDirField;
    private string matRespDirField;

    public PersonalidadeJuridica tpInsc
    {
        get => tpInscField;
        set
        {
            tpInscField = value;
            RaisePropertyChanged(nameof(tpInsc));
        }
    }

    public string nrInsc
    {
        get => nrInscField;
        set
        {
            nrInscField = value;
            RaisePropertyChanged(nameof(nrInsc));
        }
    }

    [XmlElement(DataType = "date")]
    public DateTime? dtAdmRespDir
    {
        get => dtAdmRespDirField;
        set
        {
            dtAdmRespDirField = value;
            RaisePropertyChanged(nameof(dtAdmRespDir));
        }
    }

    public bool ShouldSerializedtAdmRespDir() => dtAdmRespDir.HasValue;

    public string matRespDir
    {
        get => matRespDirField;
        set
        {
            matRespDirField = value;
            RaisePropertyChanged(nameof(matRespDir));
        }
    }

    public bool ShouldSerializematRespDir() => !string.IsNullOrEmpty(matRespDir);
}

/// <exclude />
public partial class S2500InfoProcesso : ESocialBindableObject
{
    private S2500Origem origemField;
    private string nrProcTrabField;
    private string obsProcTrabField;
    private S2500DadosCompl dadosComplField;

    public S2500InfoProcesso()
    {
        dadosComplField = new S2500DadosCompl();
    }

    public S2500Origem origem
    {
        get => origemField;
        set
        {
            origemField = value;
            RaisePropertyChanged(nameof(origem));
        }
    }

    public string nrProcTrab
    {
        get => nrProcTrabField;
        set
        {
            nrProcTrabField = value;
            RaisePropertyChanged(nameof(nrProcTrab));
        }
    }

    public string obsProcTrab
    {
        get => obsProcTrabField;
        set
        {
            obsProcTrabField = value;
            RaisePropertyChanged(nameof(obsProcTrab));
        }
    }

    public bool ShouldSerializeobsProcTrab() => !string.IsNullOrEmpty(obsProcTrab);

    [XmlElement()]
    public S2500DadosCompl dadosCompl
    {
        get => dadosComplField;
        set
        {
            dadosComplField = value;
            RaisePropertyChanged(nameof(dadosCompl));
        }
    }
}

/// <exclude />
public partial class S2500DadosCompl : ESocialBindableObject
{
    private S2500InfoProcJud infoProcJudField;
    private S2500InfoCCP infoCCPField;

    [XmlElement()]
    public S2500InfoProcJud infoProcJud
    {
        get => infoProcJudField;
        set
        {
            infoProcJudField = value;
            RaisePropertyChanged(nameof(infoProcJud));
        }
    }

    public bool ShouldSerializeinfoProcJud()
        => infoProcJud != null;

    [XmlElement()]
    public S2500InfoCCP infoCCP
    {
        get => infoCCPField;
        set
        {
            infoCCPField = value;
            RaisePropertyChanged(nameof(infoCCP));
        }
    }

    public bool ShouldSerializeinfoCCP()
        => infoCCP != null;
}

/// <exclude />
public partial class S2500InfoProcJud : ESocialBindableObject
{
    private DateTime dtSentField;
    private string ufVaraField;
    private string codMunicField;
    private int idVaraField;
    private decimal? infoPatPrecField;

    [XmlElement(DataType = "date")]
    public DateTime dtSent
    {
        get => dtSentField;
        set
        {
            dtSentField = value;
            RaisePropertyChanged(nameof(dtSent));
        }
    }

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

    public int idVara
    {
        get => idVaraField;
        set
        {
            idVaraField = value;
            RaisePropertyChanged(nameof(idVara));
        }
    }

    public decimal? infoPatPrec
    {
        get => infoPatPrecField;
        set
        {
            infoPatPrecField = value;
            RaisePropertyChanged(nameof(infoPatPrec));
        }
    }

    public bool ShouldSerializeinfoPatPrec() => infoPatPrec.HasValue;
}

/// <exclude />
public partial class S2500InfoCCP : ESocialBindableObject
{
    private DateTime dtCCPField;
    private S2500TpCCP tpCCPField;
    private string cnpjCCPField;

    [XmlElement(DataType = "date")]
    public DateTime dtCCP
    {
        get => dtCCPField;
        set
        {
            dtCCPField = value;
            RaisePropertyChanged(nameof(dtCCP));
        }
    }

    public S2500TpCCP tpCCP
    {
        get => tpCCPField;
        set
        {
            tpCCPField = value;
            RaisePropertyChanged(nameof(tpCCP));
        }
    }

    public string cnpjCCP
    {
        get => cnpjCCPField;
        set
        {
            cnpjCCPField = value;
            RaisePropertyChanged(nameof(cnpjCCP));
        }
    }

    public bool ShouldSerializecnpjCCP() => !string.IsNullOrEmpty(cnpjCCP);
}

/// <exclude />
public partial class S2500IdeTrab : ESocialBindableObject
{
    private string cpfTrabField;
    private string nmTrabField;
    private DateTime? dtNasctoField;
    private string nmSocField;
    private int? ideSeqTrabField;
    private System.Collections.Generic.List<S2500InfoContr> infoContrField;

    public string cpfTrab
    {
        get => cpfTrabField;
        set
        {
            cpfTrabField = value;
            RaisePropertyChanged(nameof(cpfTrab));
        }
    }

    public string nmTrab
    {
        get => nmTrabField;
        set
        {
            nmTrabField = value;
            RaisePropertyChanged(nameof(nmTrab));
        }
    }

    public bool ShouldSerializenmTrab() => !string.IsNullOrEmpty(nmTrab);

    [XmlElement(DataType = "date")]
    public DateTime? dtNascto
    {
        get => dtNasctoField;
        set
        {
            dtNasctoField = value;
            RaisePropertyChanged(nameof(dtNascto));
        }
    }

    public bool ShouldSerializedtNascto() => dtNascto.HasValue;

    public string nmSoc
    {
        get => nmSocField;
        set
        {
            nmSocField = value;
            RaisePropertyChanged(nameof(nmSoc));
        }
    }

    public bool ShouldSerializenmSoc() => !string.IsNullOrEmpty(nmSoc);

    public int? ideSeqTrab
    {
        get => ideSeqTrabField;
        set
        {
            ideSeqTrabField = value;
            RaisePropertyChanged(nameof(ideSeqTrab));
        }
    }

    public bool ShouldSerializeideSeqTrab() => ideSeqTrab.HasValue;

    [XmlElement("infoContr")]
    public System.Collections.Generic.List<S2500InfoContr> infoContr
    {
        get => infoContrField;
        set
        {
            infoContrField = value;
            RaisePropertyChanged(nameof(infoContr));
        }
    }
}

/// <exclude />
public partial class S2500InfoContr : ESocialBindableObject
{
    private S2500TpContr tpContrField;
    private SimNaoString indContrField;
    private DateTime? dtAdmOrigField;
    private SimNaoString? indReintField;
    private SimNaoString indCategField;
    private SimNaoString indNatAtivField;
    private SimNaoString indMotDesligField;
    private string matriculaField;
    private string codCategField;
    private DateTime? dtInicioField;
    private S2500InfoCompl infoComplField;
    private System.Collections.Generic.List<S2500MudCategAtiv> mudCategAtivField;
    private System.Collections.Generic.List<S2500UnicContr> unicContrField;
    private S2500IdeEstab ideEstabField;

    public S2500InfoContr()
    {
        ideEstabField = new S2500IdeEstab();
    }

    public S2500TpContr tpContr
    {
        get => tpContrField;
        set
        {
            tpContrField = value;
            RaisePropertyChanged(nameof(tpContr));
        }
    }

    public SimNaoString indContr
    {
        get => indContrField;
        set
        {
            indContrField = value;
            RaisePropertyChanged(nameof(indContr));
        }
    }

    [XmlElement(DataType = "date")]
    public DateTime? dtAdmOrig
    {
        get => dtAdmOrigField;
        set
        {
            dtAdmOrigField = value;
            RaisePropertyChanged(nameof(dtAdmOrig));
        }
    }

    public bool ShouldSerializedtAdmOrig() => dtAdmOrig.HasValue;

    public SimNaoString? indReint
    {
        get => indReintField;
        set
        {
            indReintField = value;
            RaisePropertyChanged(nameof(indReint));
        }
    }

    public bool ShouldSerializeindReint() => indReint.HasValue;

    public SimNaoString indCateg
    {
        get => indCategField;
        set
        {
            indCategField = value;
            RaisePropertyChanged(nameof(indCateg));
        }
    }

    public SimNaoString indNatAtiv
    {
        get => indNatAtivField;
        set
        {
            indNatAtivField = value;
            RaisePropertyChanged(nameof(indNatAtiv));
        }
    }

    public SimNaoString indMotDeslig
    {
        get => indMotDesligField;
        set
        {
            indMotDesligField = value;
            RaisePropertyChanged(nameof(indMotDeslig));
        }
    }

    public string matricula
    {
        get => matriculaField;
        set
        {
            matriculaField = value;
            RaisePropertyChanged(nameof(matricula));
        }
    }

    public bool ShouldSerializematricula() => !string.IsNullOrEmpty(matricula);

    public string codCateg
    {
        get => codCategField;
        set
        {
            codCategField = value;
            RaisePropertyChanged(nameof(codCateg));
        }
    }

    public bool ShouldSerializecodCateg() => !string.IsNullOrEmpty(codCateg);

    [XmlElement(DataType = "date")]
    public DateTime? dtInicio
    {
        get => dtInicioField;
        set
        {
            dtInicioField = value;
            RaisePropertyChanged(nameof(dtInicio));
        }
    }

    public bool ShouldSerializedtInicio() => dtInicio.HasValue;

    [XmlElement()]
    public S2500InfoCompl infoCompl
    {
        get => infoComplField;
        set
        {
            infoComplField = value;
            RaisePropertyChanged(nameof(infoCompl));
        }
    }

    public bool ShouldSerializeinfoCompl()
        => infoCompl != null;

    [XmlElement("mudCategAtiv")]
    public System.Collections.Generic.List<S2500MudCategAtiv> mudCategAtiv
    {
        get => mudCategAtivField;
        set
        {
            mudCategAtivField = value;
            RaisePropertyChanged(nameof(mudCategAtiv));
        }
    }

    [XmlElement("unicContr")]
    public System.Collections.Generic.List<S2500UnicContr> unicContr
    {
        get => unicContrField;
        set
        {
            unicContrField = value;
            RaisePropertyChanged(nameof(unicContr));
        }
    }

    [XmlElement()]
    public S2500IdeEstab ideEstab
    {
        get => ideEstabField;
        set
        {
            ideEstabField = value;
            RaisePropertyChanged(nameof(ideEstab));
        }
    }
}

/// <exclude />
public partial class S2500InfoCompl : ESocialBindableObject
{
    private string nmCargoField;
    private string codCBOField;
    private string nmFuncaoField;
    private string CBOFuncaoField;
    private NaturezaAtividade? natAtividadeField;
    private System.Collections.Generic.List<S2500Remuneracao> remuneracaoField;
    private S2500InfoVinc infoVincField;
    private S2500InfoTerm infoTermField;
    private S2500LocalTrabalho localTrabalhoField;

    public string nmCargo
    {
        get => nmCargoField;
        set
        {
            nmCargoField = value;
            RaisePropertyChanged(nameof(nmCargo));
        }
    }

    public bool ShouldSerializenmCargo() => !string.IsNullOrEmpty(nmCargo);

    public string codCBO
    {
        get => codCBOField;
        set
        {
            codCBOField = value;
            RaisePropertyChanged(nameof(codCBO));
        }
    }

    public bool ShouldSerializecodCBO() => !string.IsNullOrEmpty(codCBO);

    public string nmFuncao
    {
        get => nmFuncaoField;
        set
        {
            nmFuncaoField = value;
            RaisePropertyChanged(nameof(nmFuncao));
        }
    }

    public bool ShouldSerializenmFuncao() => !string.IsNullOrEmpty(nmFuncao);

    public string CBOFuncao
    {
        get => CBOFuncaoField;
        set
        {
            CBOFuncaoField = value;
            RaisePropertyChanged(nameof(CBOFuncao));
        }
    }

    public bool ShouldSerializeCBOFuncao() => !string.IsNullOrEmpty(CBOFuncao);

    public NaturezaAtividade? natAtividade
    {
        get => natAtividadeField;
        set
        {
            natAtividadeField = value;
            RaisePropertyChanged(nameof(natAtividade));
        }
    }

    public bool ShouldSerializenatAtividade() => natAtividade.HasValue;

    [XmlElement("remuneracao")]
    public System.Collections.Generic.List<S2500Remuneracao> remuneracao
    {
        get => remuneracaoField;
        set
        {
            remuneracaoField = value;
            RaisePropertyChanged(nameof(remuneracao));
        }
    }

    [XmlElement()]
    public S2500InfoVinc infoVinc
    {
        get => infoVincField;
        set
        {
            infoVincField = value;
            RaisePropertyChanged(nameof(infoVinc));
        }
    }

    public bool ShouldSerializeinfoVinc()
        => infoVinc != null;

    [XmlElement()]
    public S2500InfoTerm infoTerm
    {
        get => infoTermField;
        set
        {
            infoTermField = value;
            RaisePropertyChanged(nameof(infoTerm));
        }
    }

    public bool ShouldSerializeinfoTerm()
        => infoTerm != null;

    [XmlElement()]
    public S2500LocalTrabalho localTrabalho
    {
        get => localTrabalhoField;
        set
        {
            localTrabalhoField = value;
            RaisePropertyChanged(nameof(localTrabalho));
        }
    }

    public bool ShouldSerializelocalTrabalho()
        => localTrabalho != null;
}

/// <exclude />
public partial class S2500Remuneracao : ESocialBindableObject
{
    private DateTime dtRemunField;
    private decimal vrSalFxField;
    private UnidadeSalarial undSalFixoField;
    private string dscSalVarField;

    [XmlElement(DataType = "date")]
    public DateTime dtRemun
    {
        get => dtRemunField;
        set
        {
            dtRemunField = value;
            RaisePropertyChanged(nameof(dtRemun));
        }
    }

    public decimal vrSalFx
    {
        get => vrSalFxField;
        set
        {
            vrSalFxField = value;
            RaisePropertyChanged(nameof(vrSalFx));
        }
    }

    public UnidadeSalarial undSalFixo
    {
        get => undSalFixoField;
        set
        {
            undSalFixoField = value;
            RaisePropertyChanged(nameof(undSalFixo));
        }
    }

    public string dscSalVar
    {
        get => dscSalVarField;
        set
        {
            dscSalVarField = value;
            RaisePropertyChanged(nameof(dscSalVar));
        }
    }

    public bool ShouldSerializedscSalVar() => !string.IsNullOrEmpty(dscSalVar);
}

/// <exclude />
public partial class S2500InfoVinc : ESocialBindableObject
{
    private S2500TpRegTrab tpRegTrabField;
    private S2500TpRegPrev tpRegPrevField;
    private DateTime dtAdmField;
    private TempoParcial? tmpParcField;
    private S2500Duracao duracaoField;
    private System.Collections.Generic.List<S2500Observacoes> observacoesField;
    private S2500SucessaoVinc sucessaoVincField;
    private S2500InfoDeslig infoDesligField;

    public S2500TpRegTrab tpRegTrab
    {
        get => tpRegTrabField;
        set
        {
            tpRegTrabField = value;
            RaisePropertyChanged(nameof(tpRegTrab));
        }
    }

    public S2500TpRegPrev tpRegPrev
    {
        get => tpRegPrevField;
        set
        {
            tpRegPrevField = value;
            RaisePropertyChanged(nameof(tpRegPrev));
        }
    }

    [XmlElement(DataType = "date")]
    public DateTime dtAdm
    {
        get => dtAdmField;
        set
        {
            dtAdmField = value;
            RaisePropertyChanged(nameof(dtAdm));
        }
    }

    public TempoParcial? tmpParc
    {
        get => tmpParcField;
        set
        {
            tmpParcField = value;
            RaisePropertyChanged(nameof(tmpParc));
        }
    }

    public bool ShouldSerializetmpParc() => tmpParc.HasValue;

    [XmlElement()]
    public S2500Duracao duracao
    {
        get => duracaoField;
        set
        {
            duracaoField = value;
            RaisePropertyChanged(nameof(duracao));
        }
    }

    public bool ShouldSerializeduracao()
        => duracao != null;

    [XmlElement("observacoes")]
    public System.Collections.Generic.List<S2500Observacoes> observacoes
    {
        get => observacoesField;
        set
        {
            observacoesField = value;
            RaisePropertyChanged(nameof(observacoes));
        }
    }

    [XmlElement()]
    public S2500SucessaoVinc sucessaoVinc
    {
        get => sucessaoVincField;
        set
        {
            sucessaoVincField = value;
            RaisePropertyChanged(nameof(sucessaoVinc));
        }
    }

    public bool ShouldSerializesucessaoVinc()
        => sucessaoVinc != null;

    [XmlElement()]
    public S2500InfoDeslig infoDeslig
    {
        get => infoDesligField;
        set
        {
            infoDesligField = value;
            RaisePropertyChanged(nameof(infoDeslig));
        }
    }

    public bool ShouldSerializeinfoDeslig()
        => infoDeslig != null;
}

/// <exclude />
public partial class S2500Duracao : ESocialBindableObject
{
    private TipoContrato tpContrField;
    private DateTime? dtTermField;
    private SimNaoString? clauAssecField;
    private string objDetField;

    public TipoContrato tpContr
    {
        get => tpContrField;
        set
        {
            tpContrField = value;
            RaisePropertyChanged(nameof(tpContr));
        }
    }

    [XmlElement(DataType = "date")]
    public DateTime? dtTerm
    {
        get => dtTermField;
        set
        {
            dtTermField = value;
            RaisePropertyChanged(nameof(dtTerm));
        }
    }

    public bool ShouldSerializedtTerm() => dtTerm.HasValue;

    public SimNaoString? clauAssec
    {
        get => clauAssecField;
        set
        {
            clauAssecField = value;
            RaisePropertyChanged(nameof(clauAssec));
        }
    }

    public bool ShouldSerializeclauAssec() => clauAssec.HasValue;

    public string objDet
    {
        get => objDetField;
        set
        {
            objDetField = value;
            RaisePropertyChanged(nameof(objDet));
        }
    }

    public bool ShouldSerializeobjDet() => !string.IsNullOrEmpty(objDet);
}

/// <exclude />
public partial class S2500Observacoes : ESocialBindableObject
{
    private string observacaoField;

    public string observacao
    {
        get => observacaoField;
        set
        {
            observacaoField = value;
            RaisePropertyChanged(nameof(observacao));
        }
    }
}

/// <exclude />
public partial class S2500SucessaoVinc : ESocialBindableObject
{
    private S2500TpInsc tpInscField;
    private string nrInscField;
    private string matricAntField;
    private DateTime dtTransfField;

    public S2500TpInsc tpInsc
    {
        get => tpInscField;
        set
        {
            tpInscField = value;
            RaisePropertyChanged(nameof(tpInsc));
        }
    }

    public string nrInsc
    {
        get => nrInscField;
        set
        {
            nrInscField = value;
            RaisePropertyChanged(nameof(nrInsc));
        }
    }

    public string matricAnt
    {
        get => matricAntField;
        set
        {
            matricAntField = value;
            RaisePropertyChanged(nameof(matricAnt));
        }
    }

    public bool ShouldSerializematricAnt() => !string.IsNullOrEmpty(matricAnt);

    [XmlElement(DataType = "date")]
    public DateTime dtTransf
    {
        get => dtTransfField;
        set
        {
            dtTransfField = value;
            RaisePropertyChanged(nameof(dtTransf));
        }
    }
}

/// <exclude />
public partial class S2500InfoDeslig : ESocialBindableObject
{
    private DateTime dtDesligField;
    private string mtvDesligField;
    private DateTime? dtProjFimAPIField;
    private S2500PensAlim? pensAlimField;
    private decimal? percAlimentField;
    private decimal? vrAlimField;

    [XmlElement(DataType = "date")]
    public DateTime dtDeslig
    {
        get => dtDesligField;
        set
        {
            dtDesligField = value;
            RaisePropertyChanged(nameof(dtDeslig));
        }
    }

    public string mtvDeslig
    {
        get => mtvDesligField;
        set
        {
            mtvDesligField = value;
            RaisePropertyChanged(nameof(mtvDeslig));
        }
    }

    [XmlElement(DataType = "date")]
    public DateTime? dtProjFimAPI
    {
        get => dtProjFimAPIField;
        set
        {
            dtProjFimAPIField = value;
            RaisePropertyChanged(nameof(dtProjFimAPI));
        }
    }

    public bool ShouldSerializedtProjFimAPI() => dtProjFimAPI.HasValue;

    public S2500PensAlim? pensAlim
    {
        get => pensAlimField;
        set
        {
            pensAlimField = value;
            RaisePropertyChanged(nameof(pensAlim));
        }
    }

    public bool ShouldSerializepensAlim() => pensAlim.HasValue;

    public decimal? percAliment
    {
        get => percAlimentField;
        set
        {
            percAlimentField = value;
            RaisePropertyChanged(nameof(percAliment));
        }
    }

    public bool ShouldSerializepercAliment() => percAliment.HasValue;

    public decimal? vrAlim
    {
        get => vrAlimField;
        set
        {
            vrAlimField = value;
            RaisePropertyChanged(nameof(vrAlim));
        }
    }

    public bool ShouldSerializevrAlim() => vrAlim.HasValue;
}

/// <exclude />
public partial class S2500InfoTerm : ESocialBindableObject
{
    private DateTime dtTermField;
    private S2500MtvDesligTSV? mtvDesligTSVField;

    [XmlElement(DataType = "date")]
    public DateTime dtTerm
    {
        get => dtTermField;
        set
        {
            dtTermField = value;
            RaisePropertyChanged(nameof(dtTerm));
        }
    }

    public S2500MtvDesligTSV? mtvDesligTSV
    {
        get => mtvDesligTSVField;
        set
        {
            mtvDesligTSVField = value;
            RaisePropertyChanged(nameof(mtvDesligTSV));
        }
    }

    public bool ShouldSerializemtvDesligTSV() => mtvDesligTSV.HasValue;
}

/// <exclude />
public partial class S2500LocalTrabalho : ESocialBindableObject
{
    private S2500LocalTrabGeral localTrabGeralField;
    private S2500LocalTempDom localTempDomField;

    [XmlElement()]
    public S2500LocalTrabGeral localTrabGeral
    {
        get => localTrabGeralField;
        set
        {
            localTrabGeralField = value;
            RaisePropertyChanged(nameof(localTrabGeral));
        }
    }

    public bool ShouldSerializelocalTrabGeral()
        => localTrabGeral != null;

    [XmlElement()]
    public S2500LocalTempDom localTempDom
    {
        get => localTempDomField;
        set
        {
            localTempDomField = value;
            RaisePropertyChanged(nameof(localTempDom));
        }
    }

    public bool ShouldSerializelocalTempDom()
        => localTempDom != null;
}

/// <exclude />
public partial class S2500LocalTrabGeral : ESocialBindableObject
{
    private TipoInscricao tpInscField;
    private string nrInscField;
    private string descCompField;

    public TipoInscricao tpInsc
    {
        get => tpInscField;
        set
        {
            tpInscField = value;
            RaisePropertyChanged(nameof(tpInsc));
        }
    }

    public string nrInsc
    {
        get => nrInscField;
        set
        {
            nrInscField = value;
            RaisePropertyChanged(nameof(nrInsc));
        }
    }

    public string descComp
    {
        get => descCompField;
        set
        {
            descCompField = value;
            RaisePropertyChanged(nameof(descComp));
        }
    }

    public bool ShouldSerializedescComp() => !string.IsNullOrEmpty(descComp);
}

/// <exclude />
public partial class S2500LocalTempDom : ESocialBindableObject
{
    private string tpLogradField;
    private string dscLogradField;
    private string nrLogradField;
    private string complementoField;
    private string bairroField;
    private string cepField;
    private string codMunicField;
    private string ufField;

    public string tpLograd
    {
        get => tpLogradField;
        set
        {
            tpLogradField = value;
            RaisePropertyChanged(nameof(tpLograd));
        }
    }

    public bool ShouldSerializetpLograd() => !string.IsNullOrEmpty(tpLograd);

    public string dscLograd
    {
        get => dscLogradField;
        set
        {
            dscLogradField = value;
            RaisePropertyChanged(nameof(dscLograd));
        }
    }

    public string nrLograd
    {
        get => nrLogradField;
        set
        {
            nrLogradField = value;
            RaisePropertyChanged(nameof(nrLograd));
        }
    }

    public string complemento
    {
        get => complementoField;
        set
        {
            complementoField = value;
            RaisePropertyChanged(nameof(complemento));
        }
    }

    public bool ShouldSerializecomplemento() => !string.IsNullOrEmpty(complemento);

    public string bairro
    {
        get => bairroField;
        set
        {
            bairroField = value;
            RaisePropertyChanged(nameof(bairro));
        }
    }

    public bool ShouldSerializebairro() => !string.IsNullOrEmpty(bairro);

    public string cep
    {
        get => cepField;
        set
        {
            cepField = value;
            RaisePropertyChanged(nameof(cep));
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

    public string uf
    {
        get => ufField;
        set
        {
            ufField = value;
            RaisePropertyChanged(nameof(uf));
        }
    }
}

/// <exclude />
public partial class S2500MudCategAtiv : ESocialBindableObject
{
    private string codCategField;
    private NaturezaAtividade? natAtividadeField;
    private DateTime dtMudCategAtivField;

    public string codCateg
    {
        get => codCategField;
        set
        {
            codCategField = value;
            RaisePropertyChanged(nameof(codCateg));
        }
    }

    public NaturezaAtividade? natAtividade
    {
        get => natAtividadeField;
        set
        {
            natAtividadeField = value;
            RaisePropertyChanged(nameof(natAtividade));
        }
    }

    public bool ShouldSerializenatAtividade() => natAtividade.HasValue;

    [XmlElement(DataType = "date")]
    public DateTime dtMudCategAtiv
    {
        get => dtMudCategAtivField;
        set
        {
            dtMudCategAtivField = value;
            RaisePropertyChanged(nameof(dtMudCategAtiv));
        }
    }
}

/// <exclude />
public partial class S2500UnicContr : ESocialBindableObject
{
    private string matUnicField;
    private string codCategField;
    private DateTime? dtInicioField;

    public string matUnic
    {
        get => matUnicField;
        set
        {
            matUnicField = value;
            RaisePropertyChanged(nameof(matUnic));
        }
    }

    public bool ShouldSerializematUnic() => !string.IsNullOrEmpty(matUnic);

    public string codCateg
    {
        get => codCategField;
        set
        {
            codCategField = value;
            RaisePropertyChanged(nameof(codCateg));
        }
    }

    public bool ShouldSerializecodCateg() => !string.IsNullOrEmpty(codCateg);

    [XmlElement(DataType = "date")]
    public DateTime? dtInicio
    {
        get => dtInicioField;
        set
        {
            dtInicioField = value;
            RaisePropertyChanged(nameof(dtInicio));
        }
    }

    public bool ShouldSerializedtInicio() => dtInicio.HasValue;
}

/// <exclude />
public partial class S2500IdeEstab : ESocialBindableObject
{
    private TipoInscricao tpInscField;
    private string nrInscField;
    private S2500InfoVlr infoVlrField;

    public S2500IdeEstab()
    {
        infoVlrField = new S2500InfoVlr();
    }

    public TipoInscricao tpInsc
    {
        get => tpInscField;
        set
        {
            tpInscField = value;
            RaisePropertyChanged(nameof(tpInsc));
        }
    }

    public string nrInsc
    {
        get => nrInscField;
        set
        {
            nrInscField = value;
            RaisePropertyChanged(nameof(nrInsc));
        }
    }

    [XmlElement()]
    public S2500InfoVlr infoVlr
    {
        get => infoVlrField;
        set
        {
            infoVlrField = value;
            RaisePropertyChanged(nameof(infoVlr));
        }
    }
}

/// <exclude />
public partial class S2500InfoVlr : ESocialBindableObject
{
    private string compIniField;
    private string compFimField;
    private S2500IndReperc indRepercField;
    private SimNaoString? indenSDField;
    private SimNaoString? indenAbonoField;
    private System.Collections.Generic.List<S2500Abono> abonoField;
    private System.Collections.Generic.List<S2500IdePeriodo> idePeriodoField;

    public string compIni
    {
        get => compIniField;
        set
        {
            compIniField = value;
            RaisePropertyChanged(nameof(compIni));
        }
    }

    public string compFim
    {
        get => compFimField;
        set
        {
            compFimField = value;
            RaisePropertyChanged(nameof(compFim));
        }
    }

    public S2500IndReperc indReperc
    {
        get => indRepercField;
        set
        {
            indRepercField = value;
            RaisePropertyChanged(nameof(indReperc));
        }
    }

    public SimNaoString? indenSD
    {
        get => indenSDField;
        set
        {
            indenSDField = value;
            RaisePropertyChanged(nameof(indenSD));
        }
    }

    public bool ShouldSerializeindenSD() => indenSD.HasValue;

    public SimNaoString? indenAbono
    {
        get => indenAbonoField;
        set
        {
            indenAbonoField = value;
            RaisePropertyChanged(nameof(indenAbono));
        }
    }

    public bool ShouldSerializeindenAbono() => indenAbono.HasValue;

    [XmlElement("abono")]
    public System.Collections.Generic.List<S2500Abono> abono
    {
        get => abonoField;
        set
        {
            abonoField = value;
            RaisePropertyChanged(nameof(abono));
        }
    }

    [XmlElement("idePeriodo")]
    public System.Collections.Generic.List<S2500IdePeriodo> idePeriodo
    {
        get => idePeriodoField;
        set
        {
            idePeriodoField = value;
            RaisePropertyChanged(nameof(idePeriodo));
        }
    }
}

/// <exclude />
public partial class S2500Abono : ESocialBindableObject
{
    private int anoBaseField;

    public int anoBase
    {
        get => anoBaseField;
        set
        {
            anoBaseField = value;
            RaisePropertyChanged(nameof(anoBase));
        }
    }
}

/// <exclude />
public partial class S2500IdePeriodo : ESocialBindableObject
{
    private string perRefField;
    private S2500BaseCalculo baseCalculoField;
    private S2500InfoFGTS infoFGTSField;
    private S2500BaseMudCateg baseMudCategField;
    private System.Collections.Generic.List<S2500InfoInterm> infoIntermField;

    public string perRef
    {
        get => perRefField;
        set
        {
            perRefField = value;
            RaisePropertyChanged(nameof(perRef));
        }
    }

    [XmlElement()]
    public S2500BaseCalculo baseCalculo
    {
        get => baseCalculoField;
        set
        {
            baseCalculoField = value;
            RaisePropertyChanged(nameof(baseCalculo));
        }
    }

    public bool ShouldSerializebaseCalculo()
        => baseCalculo != null;

    [XmlElement()]
    public S2500InfoFGTS infoFGTS
    {
        get => infoFGTSField;
        set
        {
            infoFGTSField = value;
            RaisePropertyChanged(nameof(infoFGTS));
        }
    }

    public bool ShouldSerializeinfoFGTS()
        => infoFGTS != null;

    [XmlElement()]
    public S2500BaseMudCateg baseMudCateg
    {
        get => baseMudCategField;
        set
        {
            baseMudCategField = value;
            RaisePropertyChanged(nameof(baseMudCateg));
        }
    }

    public bool ShouldSerializebaseMudCateg()
        => baseMudCateg != null;

    [XmlElement("infoInterm")]
    public System.Collections.Generic.List<S2500InfoInterm> infoInterm
    {
        get => infoIntermField;
        set
        {
            infoIntermField = value;
            RaisePropertyChanged(nameof(infoInterm));
        }
    }
}

/// <exclude />
public partial class S2500BaseCalculo : ESocialBindableObject
{
    private decimal vrBcCpMensalField;
    private decimal? vrBcCp13Field;
    private S2500InfoAgNocivo infoAgNocivoField;

    public decimal vrBcCpMensal
    {
        get => vrBcCpMensalField;
        set
        {
            vrBcCpMensalField = value;
            RaisePropertyChanged(nameof(vrBcCpMensal));
        }
    }

    public decimal? vrBcCp13
    {
        get => vrBcCp13Field;
        set
        {
            vrBcCp13Field = value;
            RaisePropertyChanged(nameof(vrBcCp13));
        }
    }

    public bool ShouldSerializevrBcCp13() => vrBcCp13.HasValue;

    [XmlElement()]
    public S2500InfoAgNocivo infoAgNocivo
    {
        get => infoAgNocivoField;
        set
        {
            infoAgNocivoField = value;
            RaisePropertyChanged(nameof(infoAgNocivo));
        }
    }

    public bool ShouldSerializeinfoAgNocivo()
        => infoAgNocivo != null;
}

/// <exclude />
public partial class S2500InfoAgNocivo : ESocialBindableObject
{
    private S2500GrauExp grauExpField;

    public S2500GrauExp grauExp
    {
        get => grauExpField;
        set
        {
            grauExpField = value;
            RaisePropertyChanged(nameof(grauExp));
        }
    }
}

/// <exclude />
public partial class S2500InfoFGTS : ESocialBindableObject
{
    private decimal vrBcFGTSProcTrabField;
    private decimal? vrBcFGTSSefipField;
    private decimal? vrBcFGTSDecAntField;

    public decimal vrBcFGTSProcTrab
    {
        get => vrBcFGTSProcTrabField;
        set
        {
            vrBcFGTSProcTrabField = value;
            RaisePropertyChanged(nameof(vrBcFGTSProcTrab));
        }
    }

    public decimal? vrBcFGTSSefip
    {
        get => vrBcFGTSSefipField;
        set
        {
            vrBcFGTSSefipField = value;
            RaisePropertyChanged(nameof(vrBcFGTSSefip));
        }
    }

    public bool ShouldSerializevrBcFGTSSefip() => vrBcFGTSSefip.HasValue;

    public decimal? vrBcFGTSDecAnt
    {
        get => vrBcFGTSDecAntField;
        set
        {
            vrBcFGTSDecAntField = value;
            RaisePropertyChanged(nameof(vrBcFGTSDecAnt));
        }
    }

    public bool ShouldSerializevrBcFGTSDecAnt() => vrBcFGTSDecAnt.HasValue;
}

/// <exclude />
public partial class S2500BaseMudCateg : ESocialBindableObject
{
    private string codCategField;
    private decimal vrBcCPrevField;

    public string codCateg
    {
        get => codCategField;
        set
        {
            codCategField = value;
            RaisePropertyChanged(nameof(codCateg));
        }
    }

    public decimal vrBcCPrev
    {
        get => vrBcCPrevField;
        set
        {
            vrBcCPrevField = value;
            RaisePropertyChanged(nameof(vrBcCPrev));
        }
    }
}

/// <exclude />
public partial class S2500InfoInterm : ESocialBindableObject
{
    private int diaField;
    private string hrsTrabField;

    public int dia
    {
        get => diaField;
        set
        {
            diaField = value;
            RaisePropertyChanged(nameof(dia));
        }
    }

    public string hrsTrab
    {
        get => hrsTrabField;
        set
        {
            hrsTrabField = value;
            RaisePropertyChanged(nameof(hrsTrab));
        }
    }

    public bool ShouldSerializehrsTrab() => !string.IsNullOrEmpty(hrsTrab);
}
