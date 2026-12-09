using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// Informações de Contribuições Decorrentes de Processo Trabalhista
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
///
/// evento.evtContProc = new S2501EvtContProc
/// {
///     ideEvento = new S2501IdeEvento
///     {
///         indRetif = IndicadorRetificacao.Original,
///         nrRecibo = null,
///         tpAmb = Ambiente.ProducaoRestrita_DadosReais,
///         procEmi = EmissorEvento.AppEmpregador,
///         verProc = "EficazFramework"
///     },
///     ideEmpregador = new Empregador
///     {
///         tpInsc = PersonalidadeJuridica.CNPJ,
///         nrInsc = "12345678000199"
///     },
///     ideProc = new S2501IdeProc
///     {
///         nrProcTrab = "123456789012345",
///         perApurPgto = "2026-10",
///         ideSeqProc = 1,
///         obs = "X"
///     },
///     ideTrab = new System.Collections.Generic.List<S2501IdeTrab>
///     {
///         new S2501IdeTrab
///         {
///             calcTrib = new System.Collections.Generic.List<S2501CalcTrib>
///             {
///                 new S2501CalcTrib
///                 {
///                     infoCRContrib = new System.Collections.Generic.List<S2501InfoCRContrib>
///                     {
///                         new S2501InfoCRContrib
///                         {
///                             tpCR = "123456",
///                             vrCR = 2026m
///                         }
///                     },
///                     perRef = "2026-10",
///                     vrBcCpMensal = 2026m,
///                     vrBcCp13 = 2026m
///                 }
///             },
///             infoCRIRRF = new System.Collections.Generic.List<S2501InfoCRIRRF>
///             {
///                 new S2501InfoCRIRRF
///                 {
///                     infoIR = new S2501InfoIR
///                     {
///                         rendIsen0561 = new S2501RendIsen0561
///                         {
///                             vlrDiarias = 2026m,
///                             vlrDiariasSpecified = true,
///                             vlrAjudaCusto = 2026m,
///                             vlrAjudaCustoSpecified = true,
///                             vlrIndResContrato = 2026m,
///                             vlrIndResContratoSpecified = true,
///                             vlrAbonoPec = 2026m,
///                             vlrAbonoPecSpecified = true,
///                             vlrAuxMoradia = 2026m,
///                             vlrAuxMoradiaSpecified = true
///                         },
///                         vrRendTrib = 2026m,
///                         vrRendTribSpecified = true,
///                         vrRendTrib13 = 2026m,
///                         vrRendTrib13Specified = true,
///                         vrRendMoleGrave = 2026m,
///                         vrRendMoleGraveSpecified = true,
///                         vrRendMoleGrave13 = 2026m,
///                         vrRendMoleGrave13Specified = true,
///                         vrRendIsen65 = 2026m,
///                         vrRendIsen65Specified = true,
///                         vrRendIsen65Dec = 2026m,
///                         vrRendIsen65DecSpecified = true,
///                         vrJurosMora = 2026m,
///                         vrJurosMoraSpecified = true,
///                         vrJurosMora13 = 2026m,
///                         vrJurosMora13Specified = true,
///                         vrRendIsenNTrib = 2026m,
///                         vrRendIsenNTribSpecified = true,
///                         descIsenNTrib = "X",
///                         vrPrevOficial = 2026m,
///                         vrPrevOficialSpecified = true,
///                         vrPrevOficial13 = 2026m,
///                         vrPrevOficial13Specified = true
///                     },
///                     infoRRA = new S2501InfoRRA
///                     {
///                         despProcJud = new S2501DespProcJud
///                         {
///                             vlrDespCustas = 2026m,
///                             vlrDespCustasSpecified = true,
///                             vlrDespAdvogados = 2026m,
///                             vlrDespAdvogadosSpecified = true
///                         },
///                         ideAdv = new System.Collections.Generic.List<S2501IdeAdv>
///                         {
///                             new S2501IdeAdv
///                             {
///                                 tpInsc = PersonalidadeJuridica.CNPJ,
///                                 tpInscSpecified = true,
///                                 nrInsc = "98765432000110",
///                                 vlrAdv = 2026m,
///                                 vlrAdvSpecified = true
///                             }
///                         },
///                         descRRA = "X",
///                         qtdMesesRRA = 10m,
///                         qtdMesesRRASpecified = true
///                     },
///                     dedDepen = new System.Collections.Generic.List<S2501DedDepen>
///                     {
///                         new S2501DedDepen
///                         {
///                             tpRend = S2501TpRend.RemuneracaoMensal,
///                             tpRendSpecified = true,
///                             cpfDep = "12345678901",
///                             vlrDeducao = 2026m,
///                             vlrDeducaoSpecified = true
///                         }
///                     },
///                     penAlim = new System.Collections.Generic.List<S2501PenAlim>
///                     {
///                         new S2501PenAlim
///                         {
///                             tpRend = S2501PenAlimTpRend.RemuneracaoMensal,
///                             tpRendSpecified = true,
///                             cpfDep = "12345678901",
///                             vlrPensao = 2026m,
///                             vlrPensaoSpecified = true
///                         }
///                     },
///                     infoProcRet = new System.Collections.Generic.List<S2501InfoProcRet>
///                     {
///                         new S2501InfoProcRet
///                         {
///                             infoValores = new System.Collections.Generic.List<S2501InfoValores>
///                             {
///                                 new S2501InfoValores
///                                 {
///                                     dedSusp = new System.Collections.Generic.List<S2501DedSusp>
///                                     {
///                                         new S2501DedSusp
///                                         {
///                                             benefPen = new System.Collections.Generic.List<S2501BenefPen>
///                                             {
///                                                 new S2501BenefPen
///                                                 {
///                                                     cpfDep = "12345678901",
///                                                     vlrDepenSusp = 2026m,
///                                                     vlrDepenSuspSpecified = true
///                                                 }
///                                             },
///                                             indTpDeducao = S2501IndTpDeducao.PrevidenciaOficial,
///                                             indTpDeducaoSpecified = true,
///                                             vlrDedSusp = 2026m,
///                                             vlrDedSuspSpecified = true
///                                         }
///                                     },
///                                     indApuracao = IndicadorApuracao.Mensal,
///                                     indApuracaoSpecified = true,
///                                     vlrNRetido = 2026m,
///                                     vlrNRetidoSpecified = true,
///                                     vlrDepJud = 2026m,
///                                     vlrDepJudSpecified = true,
///                                     vlrCmpAnoCal = 2026m,
///                                     vlrCmpAnoCalSpecified = true,
///                                     vlrCmpAnoAnt = 2026m,
///                                     vlrCmpAnoAntSpecified = true,
///                                     vlrRendSusp = 2026m,
///                                     vlrRendSuspSpecified = true
///                                 }
///                             },
///                             tpProcRet = S2501TpProcRet.Administrativo,
///                             tpProcRetSpecified = true,
///                             nrProcRet = "12345678901234567",
///                             codSusp = "1"
///                         }
///                     },
///                     tpCR = S2501TpCR.IrrfDecisaoJusticaTrabalho,
///                     vrCR = 2026m,
///                     vrCR13 = 2026m,
///                     vrCR13Specified = true
///                 }
///             },
///             infoIRComplem = new S2501InfoIRComplem
///             {
///                 infoDep = new System.Collections.Generic.List<S2501InfoDep>
///                 {
///                     new S2501InfoDep
///                     {
///                         cpfDep = "12345678901",
///                         dtNascto = new DateTime(2026, 10, 2),
///                         dtNasctoSpecified = true,
///                         nome = "ABCXDEF",
///                         depIRRF = SimNaoString.Sim,
///                         depIRRFSpecified = true,
///                         tpDep = "12",
///                         descrDep = "X"
///                     }
///                 },
///                 dtLaudo = new DateTime(2026, 10, 3),
///                 dtLaudoSpecified = true
///             },
///             cpfTrab = "12345678901"
///         }
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S2501 : Evento
{
    private S2501EvtContProc evtContProcField;
    private SignatureType signatureField;

    public S2501()
    {
        evtContProcField = new S2501EvtContProc();
    }

    [XmlElement()]
    public S2501EvtContProc evtContProc
    {
        get => evtContProcField;
        set
        {
            evtContProcField = value;
            RaisePropertyChanged(nameof(evtContProc));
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
        => evtContProcField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtContProcField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtContProcField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    public override string ContribuinteCNPJ()
        => evtContProcField.ideEmpregador.nrInsc;

    public override string TagToSign => Evento.root;
    public override string TagId => nameof(evtContProc);
    public override bool EmptyURI => true;
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S2501EvtContProc : ESocialBindableObject
{
    private string idField;
    private S2501IdeEvento ideEventoField;
    private Empregador ideEmpregadorField;
    private S2501IdeProc ideProcField;
    private System.Collections.Generic.List<S2501IdeTrab> ideTrabField;

    public S2501EvtContProc()
    {
        ideEventoField = new S2501IdeEvento();
        ideEmpregadorField = new Empregador();
        ideProcField = new S2501IdeProc();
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
    public S2501IdeEvento ideEvento
    {
        get => ideEventoField;
        set
        {
            ideEventoField = value;
            RaisePropertyChanged(nameof(ideEvento));
        }
    }

    [XmlElement()]
    public Empregador ideEmpregador
    {
        get => ideEmpregadorField;
        set
        {
            ideEmpregadorField = value;
            RaisePropertyChanged(nameof(ideEmpregador));
        }
    }

    [XmlElement()]
    public S2501IdeProc ideProc
    {
        get => ideProcField;
        set
        {
            ideProcField = value;
            RaisePropertyChanged(nameof(ideProc));
        }
    }

    [XmlElement()]
    public System.Collections.Generic.List<S2501IdeTrab> ideTrab
    {
        get => ideTrabField;
        set
        {
            ideTrabField = value;
            RaisePropertyChanged(nameof(ideTrab));
        }
    }
}

public enum S2501TpRend
{
    [XmlEnum("11")]
    [Description("Remuneração mensal")]
    RemuneracaoMensal = 11,

    [XmlEnum("12")]
    [Description("13º salário")]
    Valor12 = 12
}

public enum S2501PenAlimTpRend
{
    [XmlEnum("11")]
    [Description("Remuneração mensal")]
    RemuneracaoMensal = 11,

    [XmlEnum("12")]
    [Description("13º salário")]
    Valor12 = 12,

    [XmlEnum("18")]
    [Description("RRA")]
    Rra = 18,

    [XmlEnum("79")]
    [Description("Rendimento isento ou não tributável")]
    RendimentoIsentoOuNaoTributavel = 79
}

public enum S2501IndTpDeducao
{
    [XmlEnum("1")]
    [Description("Previdência oficial")]
    PrevidenciaOficial = 1,

    [XmlEnum("5")]
    [Description("Pensão alimentícia")]
    PensaoAlimenticia = 5,

    [XmlEnum("7")]
    [Description("Dependentes")]
    Dependentes = 7
}

public enum S2501TpProcRet
{
    [XmlEnum("1")]
    [Description("Administrativo")]
    Administrativo = 1,

    [XmlEnum("2")]
    [Description("Judicial")]
    Judicial = 2
}

public enum S2501TpCR
{
    [XmlEnum("593656")]
    [Description("IRRF - Decisão da Justiça do Trabalho")]
    IrrfDecisaoJusticaTrabalho = 593656,

    [XmlEnum("056152")]
    [Description("IRRF - CCP/NINTER")]
    IrrfCcpNinter = 056152,

    [XmlEnum("188951")]
    [Description("IRRF - RRA")]
    IrrfRra = 188951
}

/// <exclude />
public partial class S2501IdeEvento : ESocialBindableObject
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
public partial class S2501IdeProc : ESocialBindableObject
{
    private string nrProcTrabField;
    private string perApurPgtoField;
    private int? ideSeqProcField;
    private string obsField;

    public string nrProcTrab
    {
        get => nrProcTrabField;
        set
        {
            nrProcTrabField = value;
            RaisePropertyChanged(nameof(nrProcTrab));
        }
    }

    public string perApurPgto
    {
        get => perApurPgtoField;
        set
        {
            perApurPgtoField = value;
            RaisePropertyChanged(nameof(perApurPgto));
        }
    }

    public int? ideSeqProc
    {
        get => ideSeqProcField;
        set
        {
            ideSeqProcField = value;
            RaisePropertyChanged(nameof(ideSeqProc));
        }
    }

    public bool ShouldSerializeideSeqProc() => ideSeqProc.HasValue;

    public string obs
    {
        get => obsField;
        set
        {
            obsField = value;
            RaisePropertyChanged(nameof(obs));
        }
    }

    public bool ShouldSerializeobs() => !string.IsNullOrEmpty(obs);
}

/// <exclude />
public partial class S2501IdeTrab : ESocialBindableObject
{
    private System.Collections.Generic.List<S2501CalcTrib> calcTribField;
    private System.Collections.Generic.List<S2501InfoCRIRRF> infoCRIRRFField;
    private S2501InfoIRComplem infoIRComplemField;
    private string cpfTrabField;

    [XmlElement("calcTrib")]
    public System.Collections.Generic.List<S2501CalcTrib> calcTrib
    {
        get => calcTribField;
        set
        {
            calcTribField = value;
            RaisePropertyChanged(nameof(calcTrib));
        }
    }

    [XmlElement("infoCRIRRF")]
    public System.Collections.Generic.List<S2501InfoCRIRRF> infoCRIRRF
    {
        get => infoCRIRRFField;
        set
        {
            infoCRIRRFField = value;
            RaisePropertyChanged(nameof(infoCRIRRF));
        }
    }

    [XmlElement()]
    public S2501InfoIRComplem infoIRComplem
    {
        get => infoIRComplemField;
        set
        {
            infoIRComplemField = value;
            RaisePropertyChanged(nameof(infoIRComplem));
        }
    }

    public bool ShouldSerializeinfoIRComplem()
        => infoIRComplem != null;

    [XmlAttribute()]
    public string cpfTrab
    {
        get => cpfTrabField;
        set
        {
            cpfTrabField = value;
            RaisePropertyChanged(nameof(cpfTrab));
        }
    }
}

/// <exclude />
public partial class S2501CalcTrib : ESocialBindableObject
{
    private System.Collections.Generic.List<S2501InfoCRContrib> infoCRContribField;
    private string perRefField;
    private decimal vrBcCpMensalField;
    private decimal vrBcCp13Field;

    [XmlElement("infoCRContrib")]
    public System.Collections.Generic.List<S2501InfoCRContrib> infoCRContrib
    {
        get => infoCRContribField;
        set
        {
            infoCRContribField = value;
            RaisePropertyChanged(nameof(infoCRContrib));
        }
    }

    [XmlAttribute()]
    public string perRef
    {
        get => perRefField;
        set
        {
            perRefField = value;
            RaisePropertyChanged(nameof(perRef));
        }
    }

    [XmlAttribute()]
    public decimal vrBcCpMensal
    {
        get => vrBcCpMensalField;
        set
        {
            vrBcCpMensalField = value;
            RaisePropertyChanged(nameof(vrBcCpMensal));
        }
    }

    [XmlAttribute()]
    public decimal vrBcCp13
    {
        get => vrBcCp13Field;
        set
        {
            vrBcCp13Field = value;
            RaisePropertyChanged(nameof(vrBcCp13));
        }
    }
}

/// <exclude />
public partial class S2501InfoCRContrib : ESocialBindableObject
{
    private string tpCRField;
    private decimal vrCRField;

    [XmlAttribute()]
    public string tpCR
    {
        get => tpCRField;
        set
        {
            tpCRField = value;
            RaisePropertyChanged(nameof(tpCR));
        }
    }

    [XmlAttribute()]
    public decimal vrCR
    {
        get => vrCRField;
        set
        {
            vrCRField = value;
            RaisePropertyChanged(nameof(vrCR));
        }
    }
}

/// <exclude />
public partial class S2501InfoCRIRRF : ESocialBindableObject
{
    private S2501InfoIR infoIRField;
    private S2501InfoRRA infoRRAField;
    private System.Collections.Generic.List<S2501DedDepen> dedDepenField;
    private System.Collections.Generic.List<S2501PenAlim> penAlimField;
    private System.Collections.Generic.List<S2501InfoProcRet> infoProcRetField;
    private S2501TpCR tpCRField;
    private decimal vrCRField;
    private decimal vrCR13Field;
    private bool vrCR13SpecifiedField;

    [XmlElement()]
    public S2501InfoIR infoIR
    {
        get => infoIRField;
        set
        {
            infoIRField = value;
            RaisePropertyChanged(nameof(infoIR));
        }
    }

    public bool ShouldSerializeinfoIR()
        => infoIR != null;

    [XmlElement()]
    public S2501InfoRRA infoRRA
    {
        get => infoRRAField;
        set
        {
            infoRRAField = value;
            RaisePropertyChanged(nameof(infoRRA));
        }
    }

    public bool ShouldSerializeinfoRRA()
        => infoRRA != null;

    [XmlElement("dedDepen")]
    public System.Collections.Generic.List<S2501DedDepen> dedDepen
    {
        get => dedDepenField;
        set
        {
            dedDepenField = value;
            RaisePropertyChanged(nameof(dedDepen));
        }
    }

    [XmlElement("penAlim")]
    public System.Collections.Generic.List<S2501PenAlim> penAlim
    {
        get => penAlimField;
        set
        {
            penAlimField = value;
            RaisePropertyChanged(nameof(penAlim));
        }
    }

    [XmlElement("infoProcRet")]
    public System.Collections.Generic.List<S2501InfoProcRet> infoProcRet
    {
        get => infoProcRetField;
        set
        {
            infoProcRetField = value;
            RaisePropertyChanged(nameof(infoProcRet));
        }
    }

    [XmlAttribute()]
    public S2501TpCR tpCR
    {
        get => tpCRField;
        set
        {
            tpCRField = value;
            RaisePropertyChanged(nameof(tpCR));
        }
    }

    [XmlAttribute()]
    public decimal vrCR
    {
        get => vrCRField;
        set
        {
            vrCRField = value;
            RaisePropertyChanged(nameof(vrCR));
        }
    }

    [XmlAttribute()]
    public decimal vrCR13
    {
        get => vrCR13Field;
        set
        {
            vrCR13Field = value;
            RaisePropertyChanged(nameof(vrCR13));
        }
    }

    [XmlIgnore()]
    public bool vrCR13Specified
    {
        get => vrCR13SpecifiedField;
        set
        {
            vrCR13SpecifiedField = value;
            RaisePropertyChanged(nameof(vrCR13Specified));
        }
    }
}

/// <exclude />
public partial class S2501InfoIR : ESocialBindableObject
{
    private S2501RendIsen0561 rendIsen0561Field;
    private decimal vrRendTribField;
    private bool vrRendTribSpecifiedField;
    private decimal vrRendTrib13Field;
    private bool vrRendTrib13SpecifiedField;
    private decimal vrRendMoleGraveField;
    private bool vrRendMoleGraveSpecifiedField;
    private decimal vrRendMoleGrave13Field;
    private bool vrRendMoleGrave13SpecifiedField;
    private decimal vrRendIsen65Field;
    private bool vrRendIsen65SpecifiedField;
    private decimal vrRendIsen65DecField;
    private bool vrRendIsen65DecSpecifiedField;
    private decimal vrJurosMoraField;
    private bool vrJurosMoraSpecifiedField;
    private decimal vrJurosMora13Field;
    private bool vrJurosMora13SpecifiedField;
    private decimal vrRendIsenNTribField;
    private bool vrRendIsenNTribSpecifiedField;
    private string descIsenNTribField;
    private decimal vrPrevOficialField;
    private bool vrPrevOficialSpecifiedField;
    private decimal vrPrevOficial13Field;
    private bool vrPrevOficial13SpecifiedField;

    [XmlElement()]
    public S2501RendIsen0561 rendIsen0561
    {
        get => rendIsen0561Field;
        set
        {
            rendIsen0561Field = value;
            RaisePropertyChanged(nameof(rendIsen0561));
        }
    }

    public bool ShouldSerializerendIsen0561()
        => rendIsen0561 != null;

    [XmlAttribute()]
    public decimal vrRendTrib
    {
        get => vrRendTribField;
        set
        {
            vrRendTribField = value;
            RaisePropertyChanged(nameof(vrRendTrib));
        }
    }

    [XmlIgnore()]
    public bool vrRendTribSpecified
    {
        get => vrRendTribSpecifiedField;
        set
        {
            vrRendTribSpecifiedField = value;
            RaisePropertyChanged(nameof(vrRendTribSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vrRendTrib13
    {
        get => vrRendTrib13Field;
        set
        {
            vrRendTrib13Field = value;
            RaisePropertyChanged(nameof(vrRendTrib13));
        }
    }

    [XmlIgnore()]
    public bool vrRendTrib13Specified
    {
        get => vrRendTrib13SpecifiedField;
        set
        {
            vrRendTrib13SpecifiedField = value;
            RaisePropertyChanged(nameof(vrRendTrib13Specified));
        }
    }

    [XmlAttribute()]
    public decimal vrRendMoleGrave
    {
        get => vrRendMoleGraveField;
        set
        {
            vrRendMoleGraveField = value;
            RaisePropertyChanged(nameof(vrRendMoleGrave));
        }
    }

    [XmlIgnore()]
    public bool vrRendMoleGraveSpecified
    {
        get => vrRendMoleGraveSpecifiedField;
        set
        {
            vrRendMoleGraveSpecifiedField = value;
            RaisePropertyChanged(nameof(vrRendMoleGraveSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vrRendMoleGrave13
    {
        get => vrRendMoleGrave13Field;
        set
        {
            vrRendMoleGrave13Field = value;
            RaisePropertyChanged(nameof(vrRendMoleGrave13));
        }
    }

    [XmlIgnore()]
    public bool vrRendMoleGrave13Specified
    {
        get => vrRendMoleGrave13SpecifiedField;
        set
        {
            vrRendMoleGrave13SpecifiedField = value;
            RaisePropertyChanged(nameof(vrRendMoleGrave13Specified));
        }
    }

    [XmlAttribute()]
    public decimal vrRendIsen65
    {
        get => vrRendIsen65Field;
        set
        {
            vrRendIsen65Field = value;
            RaisePropertyChanged(nameof(vrRendIsen65));
        }
    }

    [XmlIgnore()]
    public bool vrRendIsen65Specified
    {
        get => vrRendIsen65SpecifiedField;
        set
        {
            vrRendIsen65SpecifiedField = value;
            RaisePropertyChanged(nameof(vrRendIsen65Specified));
        }
    }

    [XmlAttribute()]
    public decimal vrRendIsen65Dec
    {
        get => vrRendIsen65DecField;
        set
        {
            vrRendIsen65DecField = value;
            RaisePropertyChanged(nameof(vrRendIsen65Dec));
        }
    }

    [XmlIgnore()]
    public bool vrRendIsen65DecSpecified
    {
        get => vrRendIsen65DecSpecifiedField;
        set
        {
            vrRendIsen65DecSpecifiedField = value;
            RaisePropertyChanged(nameof(vrRendIsen65DecSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vrJurosMora
    {
        get => vrJurosMoraField;
        set
        {
            vrJurosMoraField = value;
            RaisePropertyChanged(nameof(vrJurosMora));
        }
    }

    [XmlIgnore()]
    public bool vrJurosMoraSpecified
    {
        get => vrJurosMoraSpecifiedField;
        set
        {
            vrJurosMoraSpecifiedField = value;
            RaisePropertyChanged(nameof(vrJurosMoraSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vrJurosMora13
    {
        get => vrJurosMora13Field;
        set
        {
            vrJurosMora13Field = value;
            RaisePropertyChanged(nameof(vrJurosMora13));
        }
    }

    [XmlIgnore()]
    public bool vrJurosMora13Specified
    {
        get => vrJurosMora13SpecifiedField;
        set
        {
            vrJurosMora13SpecifiedField = value;
            RaisePropertyChanged(nameof(vrJurosMora13Specified));
        }
    }

    [XmlAttribute()]
    public decimal vrRendIsenNTrib
    {
        get => vrRendIsenNTribField;
        set
        {
            vrRendIsenNTribField = value;
            RaisePropertyChanged(nameof(vrRendIsenNTrib));
        }
    }

    [XmlIgnore()]
    public bool vrRendIsenNTribSpecified
    {
        get => vrRendIsenNTribSpecifiedField;
        set
        {
            vrRendIsenNTribSpecifiedField = value;
            RaisePropertyChanged(nameof(vrRendIsenNTribSpecified));
        }
    }

    [XmlAttribute()]
    public string descIsenNTrib
    {
        get => descIsenNTribField;
        set
        {
            descIsenNTribField = value;
            RaisePropertyChanged(nameof(descIsenNTrib));
        }
    }

    public bool ShouldSerializedescIsenNTrib() => !string.IsNullOrEmpty(descIsenNTrib);

    [XmlAttribute()]
    public decimal vrPrevOficial
    {
        get => vrPrevOficialField;
        set
        {
            vrPrevOficialField = value;
            RaisePropertyChanged(nameof(vrPrevOficial));
        }
    }

    [XmlIgnore()]
    public bool vrPrevOficialSpecified
    {
        get => vrPrevOficialSpecifiedField;
        set
        {
            vrPrevOficialSpecifiedField = value;
            RaisePropertyChanged(nameof(vrPrevOficialSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vrPrevOficial13
    {
        get => vrPrevOficial13Field;
        set
        {
            vrPrevOficial13Field = value;
            RaisePropertyChanged(nameof(vrPrevOficial13));
        }
    }

    [XmlIgnore()]
    public bool vrPrevOficial13Specified
    {
        get => vrPrevOficial13SpecifiedField;
        set
        {
            vrPrevOficial13SpecifiedField = value;
            RaisePropertyChanged(nameof(vrPrevOficial13Specified));
        }
    }
}

/// <exclude />
public partial class S2501RendIsen0561 : ESocialBindableObject
{
    private decimal vlrDiariasField;
    private bool vlrDiariasSpecifiedField;
    private decimal vlrAjudaCustoField;
    private bool vlrAjudaCustoSpecifiedField;
    private decimal vlrIndResContratoField;
    private bool vlrIndResContratoSpecifiedField;
    private decimal vlrAbonoPecField;
    private bool vlrAbonoPecSpecifiedField;
    private decimal vlrAuxMoradiaField;
    private bool vlrAuxMoradiaSpecifiedField;

    [XmlAttribute()]
    public decimal vlrDiarias
    {
        get => vlrDiariasField;
        set
        {
            vlrDiariasField = value;
            RaisePropertyChanged(nameof(vlrDiarias));
        }
    }

    [XmlIgnore()]
    public bool vlrDiariasSpecified
    {
        get => vlrDiariasSpecifiedField;
        set
        {
            vlrDiariasSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrDiariasSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrAjudaCusto
    {
        get => vlrAjudaCustoField;
        set
        {
            vlrAjudaCustoField = value;
            RaisePropertyChanged(nameof(vlrAjudaCusto));
        }
    }

    [XmlIgnore()]
    public bool vlrAjudaCustoSpecified
    {
        get => vlrAjudaCustoSpecifiedField;
        set
        {
            vlrAjudaCustoSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrAjudaCustoSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrIndResContrato
    {
        get => vlrIndResContratoField;
        set
        {
            vlrIndResContratoField = value;
            RaisePropertyChanged(nameof(vlrIndResContrato));
        }
    }

    [XmlIgnore()]
    public bool vlrIndResContratoSpecified
    {
        get => vlrIndResContratoSpecifiedField;
        set
        {
            vlrIndResContratoSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrIndResContratoSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrAbonoPec
    {
        get => vlrAbonoPecField;
        set
        {
            vlrAbonoPecField = value;
            RaisePropertyChanged(nameof(vlrAbonoPec));
        }
    }

    [XmlIgnore()]
    public bool vlrAbonoPecSpecified
    {
        get => vlrAbonoPecSpecifiedField;
        set
        {
            vlrAbonoPecSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrAbonoPecSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrAuxMoradia
    {
        get => vlrAuxMoradiaField;
        set
        {
            vlrAuxMoradiaField = value;
            RaisePropertyChanged(nameof(vlrAuxMoradia));
        }
    }

    [XmlIgnore()]
    public bool vlrAuxMoradiaSpecified
    {
        get => vlrAuxMoradiaSpecifiedField;
        set
        {
            vlrAuxMoradiaSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrAuxMoradiaSpecified));
        }
    }
}

/// <exclude />
public partial class S2501InfoRRA : ESocialBindableObject
{
    private S2501DespProcJud despProcJudField;
    private System.Collections.Generic.List<S2501IdeAdv> ideAdvField;
    private string descRRAField;
    private decimal qtdMesesRRAField;
    private bool qtdMesesRRASpecifiedField;

    [XmlElement()]
    public S2501DespProcJud despProcJud
    {
        get => despProcJudField;
        set
        {
            despProcJudField = value;
            RaisePropertyChanged(nameof(despProcJud));
        }
    }

    public bool ShouldSerializedespProcJud()
        => despProcJud != null;

    [XmlElement("ideAdv")]
    public System.Collections.Generic.List<S2501IdeAdv> ideAdv
    {
        get => ideAdvField;
        set
        {
            ideAdvField = value;
            RaisePropertyChanged(nameof(ideAdv));
        }
    }

    [XmlAttribute()]
    public string descRRA
    {
        get => descRRAField;
        set
        {
            descRRAField = value;
            RaisePropertyChanged(nameof(descRRA));
        }
    }

    public bool ShouldSerializedescRRA() => !string.IsNullOrEmpty(descRRA);

    [XmlAttribute()]
    public decimal qtdMesesRRA
    {
        get => qtdMesesRRAField;
        set
        {
            qtdMesesRRAField = value;
            RaisePropertyChanged(nameof(qtdMesesRRA));
        }
    }

    [XmlIgnore()]
    public bool qtdMesesRRASpecified
    {
        get => qtdMesesRRASpecifiedField;
        set
        {
            qtdMesesRRASpecifiedField = value;
            RaisePropertyChanged(nameof(qtdMesesRRASpecified));
        }
    }
}

/// <exclude />
public partial class S2501DespProcJud : ESocialBindableObject
{
    private decimal vlrDespCustasField;
    private bool vlrDespCustasSpecifiedField;
    private decimal vlrDespAdvogadosField;
    private bool vlrDespAdvogadosSpecifiedField;

    [XmlAttribute()]
    public decimal vlrDespCustas
    {
        get => vlrDespCustasField;
        set
        {
            vlrDespCustasField = value;
            RaisePropertyChanged(nameof(vlrDespCustas));
        }
    }

    [XmlIgnore()]
    public bool vlrDespCustasSpecified
    {
        get => vlrDespCustasSpecifiedField;
        set
        {
            vlrDespCustasSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrDespCustasSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrDespAdvogados
    {
        get => vlrDespAdvogadosField;
        set
        {
            vlrDespAdvogadosField = value;
            RaisePropertyChanged(nameof(vlrDespAdvogados));
        }
    }

    [XmlIgnore()]
    public bool vlrDespAdvogadosSpecified
    {
        get => vlrDespAdvogadosSpecifiedField;
        set
        {
            vlrDespAdvogadosSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrDespAdvogadosSpecified));
        }
    }
}

/// <exclude />
public partial class S2501IdeAdv : ESocialBindableObject
{
    private PersonalidadeJuridica tpInscField;
    private bool tpInscSpecifiedField;
    private string nrInscField;
    private decimal vlrAdvField;
    private bool vlrAdvSpecifiedField;

    [XmlAttribute()]
    public PersonalidadeJuridica tpInsc
    {
        get => tpInscField;
        set
        {
            tpInscField = value;
            RaisePropertyChanged(nameof(tpInsc));
        }
    }

    [XmlIgnore()]
    public bool tpInscSpecified
    {
        get => tpInscSpecifiedField;
        set
        {
            tpInscSpecifiedField = value;
            RaisePropertyChanged(nameof(tpInscSpecified));
        }
    }

    [XmlAttribute()]
    public string nrInsc
    {
        get => nrInscField;
        set
        {
            nrInscField = value;
            RaisePropertyChanged(nameof(nrInsc));
        }
    }

    public bool ShouldSerializenrInsc() => !string.IsNullOrEmpty(nrInsc);

    [XmlAttribute()]
    public decimal vlrAdv
    {
        get => vlrAdvField;
        set
        {
            vlrAdvField = value;
            RaisePropertyChanged(nameof(vlrAdv));
        }
    }

    [XmlIgnore()]
    public bool vlrAdvSpecified
    {
        get => vlrAdvSpecifiedField;
        set
        {
            vlrAdvSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrAdvSpecified));
        }
    }
}

/// <exclude />
public partial class S2501DedDepen : ESocialBindableObject
{
    private S2501TpRend tpRendField;
    private bool tpRendSpecifiedField;
    private string cpfDepField;
    private decimal vlrDeducaoField;
    private bool vlrDeducaoSpecifiedField;

    [XmlAttribute()]
    public S2501TpRend tpRend
    {
        get => tpRendField;
        set
        {
            tpRendField = value;
            RaisePropertyChanged(nameof(tpRend));
        }
    }

    [XmlIgnore()]
    public bool tpRendSpecified
    {
        get => tpRendSpecifiedField;
        set
        {
            tpRendSpecifiedField = value;
            RaisePropertyChanged(nameof(tpRendSpecified));
        }
    }

    [XmlAttribute()]
    public string cpfDep
    {
        get => cpfDepField;
        set
        {
            cpfDepField = value;
            RaisePropertyChanged(nameof(cpfDep));
        }
    }

    public bool ShouldSerializecpfDep() => !string.IsNullOrEmpty(cpfDep);

    [XmlAttribute()]
    public decimal vlrDeducao
    {
        get => vlrDeducaoField;
        set
        {
            vlrDeducaoField = value;
            RaisePropertyChanged(nameof(vlrDeducao));
        }
    }

    [XmlIgnore()]
    public bool vlrDeducaoSpecified
    {
        get => vlrDeducaoSpecifiedField;
        set
        {
            vlrDeducaoSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrDeducaoSpecified));
        }
    }
}

/// <exclude />
public partial class S2501PenAlim : ESocialBindableObject
{
    private S2501PenAlimTpRend tpRendField;
    private bool tpRendSpecifiedField;
    private string cpfDepField;
    private decimal vlrPensaoField;
    private bool vlrPensaoSpecifiedField;

    [XmlAttribute()]
    public S2501PenAlimTpRend tpRend
    {
        get => tpRendField;
        set
        {
            tpRendField = value;
            RaisePropertyChanged(nameof(tpRend));
        }
    }

    [XmlIgnore()]
    public bool tpRendSpecified
    {
        get => tpRendSpecifiedField;
        set
        {
            tpRendSpecifiedField = value;
            RaisePropertyChanged(nameof(tpRendSpecified));
        }
    }

    [XmlAttribute()]
    public string cpfDep
    {
        get => cpfDepField;
        set
        {
            cpfDepField = value;
            RaisePropertyChanged(nameof(cpfDep));
        }
    }

    public bool ShouldSerializecpfDep() => !string.IsNullOrEmpty(cpfDep);

    [XmlAttribute()]
    public decimal vlrPensao
    {
        get => vlrPensaoField;
        set
        {
            vlrPensaoField = value;
            RaisePropertyChanged(nameof(vlrPensao));
        }
    }

    [XmlIgnore()]
    public bool vlrPensaoSpecified
    {
        get => vlrPensaoSpecifiedField;
        set
        {
            vlrPensaoSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrPensaoSpecified));
        }
    }
}

/// <exclude />
public partial class S2501InfoProcRet : ESocialBindableObject
{
    private System.Collections.Generic.List<S2501InfoValores> infoValoresField;
    private S2501TpProcRet tpProcRetField;
    private bool tpProcRetSpecifiedField;
    private string nrProcRetField;
    private string codSuspField;

    [XmlElement("infoValores")]
    public System.Collections.Generic.List<S2501InfoValores> infoValores
    {
        get => infoValoresField;
        set
        {
            infoValoresField = value;
            RaisePropertyChanged(nameof(infoValores));
        }
    }

    [XmlAttribute()]
    public S2501TpProcRet tpProcRet
    {
        get => tpProcRetField;
        set
        {
            tpProcRetField = value;
            RaisePropertyChanged(nameof(tpProcRet));
        }
    }

    [XmlIgnore()]
    public bool tpProcRetSpecified
    {
        get => tpProcRetSpecifiedField;
        set
        {
            tpProcRetSpecifiedField = value;
            RaisePropertyChanged(nameof(tpProcRetSpecified));
        }
    }

    [XmlAttribute()]
    public string nrProcRet
    {
        get => nrProcRetField;
        set
        {
            nrProcRetField = value;
            RaisePropertyChanged(nameof(nrProcRet));
        }
    }

    public bool ShouldSerializenrProcRet() => !string.IsNullOrEmpty(nrProcRet);

    [XmlAttribute()]
    public string codSusp
    {
        get => codSuspField;
        set
        {
            codSuspField = value;
            RaisePropertyChanged(nameof(codSusp));
        }
    }

    public bool ShouldSerializecodSusp() => !string.IsNullOrEmpty(codSusp);
}

/// <exclude />
public partial class S2501InfoValores : ESocialBindableObject
{
    private System.Collections.Generic.List<S2501DedSusp> dedSuspField;
    private IndicadorApuracao indApuracaoField;
    private bool indApuracaoSpecifiedField;
    private decimal vlrNRetidoField;
    private bool vlrNRetidoSpecifiedField;
    private decimal vlrDepJudField;
    private bool vlrDepJudSpecifiedField;
    private decimal vlrCmpAnoCalField;
    private bool vlrCmpAnoCalSpecifiedField;
    private decimal vlrCmpAnoAntField;
    private bool vlrCmpAnoAntSpecifiedField;
    private decimal vlrRendSuspField;
    private bool vlrRendSuspSpecifiedField;

    [XmlElement("dedSusp")]
    public System.Collections.Generic.List<S2501DedSusp> dedSusp
    {
        get => dedSuspField;
        set
        {
            dedSuspField = value;
            RaisePropertyChanged(nameof(dedSusp));
        }
    }

    [XmlAttribute()]
    public IndicadorApuracao indApuracao
    {
        get => indApuracaoField;
        set
        {
            indApuracaoField = value;
            RaisePropertyChanged(nameof(indApuracao));
        }
    }

    [XmlIgnore()]
    public bool indApuracaoSpecified
    {
        get => indApuracaoSpecifiedField;
        set
        {
            indApuracaoSpecifiedField = value;
            RaisePropertyChanged(nameof(indApuracaoSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrNRetido
    {
        get => vlrNRetidoField;
        set
        {
            vlrNRetidoField = value;
            RaisePropertyChanged(nameof(vlrNRetido));
        }
    }

    [XmlIgnore()]
    public bool vlrNRetidoSpecified
    {
        get => vlrNRetidoSpecifiedField;
        set
        {
            vlrNRetidoSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrNRetidoSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrDepJud
    {
        get => vlrDepJudField;
        set
        {
            vlrDepJudField = value;
            RaisePropertyChanged(nameof(vlrDepJud));
        }
    }

    [XmlIgnore()]
    public bool vlrDepJudSpecified
    {
        get => vlrDepJudSpecifiedField;
        set
        {
            vlrDepJudSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrDepJudSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrCmpAnoCal
    {
        get => vlrCmpAnoCalField;
        set
        {
            vlrCmpAnoCalField = value;
            RaisePropertyChanged(nameof(vlrCmpAnoCal));
        }
    }

    [XmlIgnore()]
    public bool vlrCmpAnoCalSpecified
    {
        get => vlrCmpAnoCalSpecifiedField;
        set
        {
            vlrCmpAnoCalSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrCmpAnoCalSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrCmpAnoAnt
    {
        get => vlrCmpAnoAntField;
        set
        {
            vlrCmpAnoAntField = value;
            RaisePropertyChanged(nameof(vlrCmpAnoAnt));
        }
    }

    [XmlIgnore()]
    public bool vlrCmpAnoAntSpecified
    {
        get => vlrCmpAnoAntSpecifiedField;
        set
        {
            vlrCmpAnoAntSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrCmpAnoAntSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrRendSusp
    {
        get => vlrRendSuspField;
        set
        {
            vlrRendSuspField = value;
            RaisePropertyChanged(nameof(vlrRendSusp));
        }
    }

    [XmlIgnore()]
    public bool vlrRendSuspSpecified
    {
        get => vlrRendSuspSpecifiedField;
        set
        {
            vlrRendSuspSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrRendSuspSpecified));
        }
    }
}

/// <exclude />
public partial class S2501DedSusp : ESocialBindableObject
{
    private System.Collections.Generic.List<S2501BenefPen> benefPenField;
    private S2501IndTpDeducao indTpDeducaoField;
    private bool indTpDeducaoSpecifiedField;
    private decimal vlrDedSuspField;
    private bool vlrDedSuspSpecifiedField;

    [XmlElement("benefPen")]
    public System.Collections.Generic.List<S2501BenefPen> benefPen
    {
        get => benefPenField;
        set
        {
            benefPenField = value;
            RaisePropertyChanged(nameof(benefPen));
        }
    }

    [XmlAttribute()]
    public S2501IndTpDeducao indTpDeducao
    {
        get => indTpDeducaoField;
        set
        {
            indTpDeducaoField = value;
            RaisePropertyChanged(nameof(indTpDeducao));
        }
    }

    [XmlIgnore()]
    public bool indTpDeducaoSpecified
    {
        get => indTpDeducaoSpecifiedField;
        set
        {
            indTpDeducaoSpecifiedField = value;
            RaisePropertyChanged(nameof(indTpDeducaoSpecified));
        }
    }

    [XmlAttribute()]
    public decimal vlrDedSusp
    {
        get => vlrDedSuspField;
        set
        {
            vlrDedSuspField = value;
            RaisePropertyChanged(nameof(vlrDedSusp));
        }
    }

    [XmlIgnore()]
    public bool vlrDedSuspSpecified
    {
        get => vlrDedSuspSpecifiedField;
        set
        {
            vlrDedSuspSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrDedSuspSpecified));
        }
    }
}

/// <exclude />
public partial class S2501BenefPen : ESocialBindableObject
{
    private string cpfDepField;
    private decimal vlrDepenSuspField;
    private bool vlrDepenSuspSpecifiedField;

    [XmlAttribute()]
    public string cpfDep
    {
        get => cpfDepField;
        set
        {
            cpfDepField = value;
            RaisePropertyChanged(nameof(cpfDep));
        }
    }

    public bool ShouldSerializecpfDep() => !string.IsNullOrEmpty(cpfDep);

    [XmlAttribute()]
    public decimal vlrDepenSusp
    {
        get => vlrDepenSuspField;
        set
        {
            vlrDepenSuspField = value;
            RaisePropertyChanged(nameof(vlrDepenSusp));
        }
    }

    [XmlIgnore()]
    public bool vlrDepenSuspSpecified
    {
        get => vlrDepenSuspSpecifiedField;
        set
        {
            vlrDepenSuspSpecifiedField = value;
            RaisePropertyChanged(nameof(vlrDepenSuspSpecified));
        }
    }
}

/// <exclude />
public partial class S2501InfoIRComplem : ESocialBindableObject
{
    private System.Collections.Generic.List<S2501InfoDep> infoDepField;
    private DateTime dtLaudoField;
    private bool dtLaudoSpecifiedField;

    [XmlElement("infoDep")]
    public System.Collections.Generic.List<S2501InfoDep> infoDep
    {
        get => infoDepField;
        set
        {
            infoDepField = value;
            RaisePropertyChanged(nameof(infoDep));
        }
    }

    [XmlAttribute(DataType = "date")]
    public DateTime dtLaudo
    {
        get => dtLaudoField;
        set
        {
            dtLaudoField = value;
            RaisePropertyChanged(nameof(dtLaudo));
        }
    }

    [XmlIgnore()]
    public bool dtLaudoSpecified
    {
        get => dtLaudoSpecifiedField;
        set
        {
            dtLaudoSpecifiedField = value;
            RaisePropertyChanged(nameof(dtLaudoSpecified));
        }
    }
}

/// <exclude />
public partial class S2501InfoDep : ESocialBindableObject
{
    private string cpfDepField;
    private DateTime dtNasctoField;
    private bool dtNasctoSpecifiedField;
    private string nomeField;
    private SimNaoString depIRRFField;
    private bool depIRRFSpecifiedField;
    private string tpDepField;
    private string descrDepField;

    [XmlAttribute()]
    public string cpfDep
    {
        get => cpfDepField;
        set
        {
            cpfDepField = value;
            RaisePropertyChanged(nameof(cpfDep));
        }
    }

    public bool ShouldSerializecpfDep() => !string.IsNullOrEmpty(cpfDep);

    [XmlAttribute(DataType = "date")]
    public DateTime dtNascto
    {
        get => dtNasctoField;
        set
        {
            dtNasctoField = value;
            RaisePropertyChanged(nameof(dtNascto));
        }
    }

    [XmlIgnore()]
    public bool dtNasctoSpecified
    {
        get => dtNasctoSpecifiedField;
        set
        {
            dtNasctoSpecifiedField = value;
            RaisePropertyChanged(nameof(dtNasctoSpecified));
        }
    }

    [XmlAttribute()]
    public string nome
    {
        get => nomeField;
        set
        {
            nomeField = value;
            RaisePropertyChanged(nameof(nome));
        }
    }

    public bool ShouldSerializenome() => !string.IsNullOrEmpty(nome);

    [XmlAttribute()]
    public SimNaoString depIRRF
    {
        get => depIRRFField;
        set
        {
            depIRRFField = value;
            RaisePropertyChanged(nameof(depIRRF));
        }
    }

    [XmlIgnore()]
    public bool depIRRFSpecified
    {
        get => depIRRFSpecifiedField;
        set
        {
            depIRRFSpecifiedField = value;
            RaisePropertyChanged(nameof(depIRRFSpecified));
        }
    }

    [XmlAttribute()]
    public string tpDep
    {
        get => tpDepField;
        set
        {
            tpDepField = value;
            RaisePropertyChanged(nameof(tpDep));
        }
    }

    public bool ShouldSerializetpDep() => !string.IsNullOrEmpty(tpDep);

    [XmlAttribute()]
    public string descrDep
    {
        get => descrDepField;
        set
        {
            descrDepField = value;
            RaisePropertyChanged(nameof(descrDep));
        }
    }

    public bool ShouldSerializedescrDep() => !string.IsNullOrEmpty(descrDep);
}
