using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// Condições Ambientais do Trabalho - Fatores de Risco
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
///
/// evento.evtExpRisco = new S2240EvtExpRisco
/// {
///     ideEvento = new S2240IdeEvento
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
///     ideVinculo = new S2240IdeVinculo
///     {
///         cpfTrab = "12345678901",
///         matricula = "Exemplo matricula",
///         codCateg = "123"
///     },
///     infoExpRisco = new S2240InfoExpRisco
///     {
///         dtIniCondicao = new DateTime(2026, 10, 2),
///         dtFimCondicao = new DateTime(2026, 10, 3),
///         infoAmb = new System.Collections.Generic.List<S2240InfoAmb>
///         {
///             new S2240InfoAmb
///             {
///                 localAmb = S2240LocalAmb.EstabelecimentoProprioEmpregador,
///                 dscSetor = "X",
///                 tpInsc = TipoInscricao.CNPJ,
///                 nrInsc = "98765432000110"
///             }
///         },
///         infoAtiv = new S2240InfoAtiv
///         {
///             dscAtivDes = "X"
///         },
///         agNoc = new System.Collections.Generic.List<S2240AgNoc>
///         {
///             new S2240AgNoc
///             {
///                 codAgNoc = "12.34.567",
///                 dscAgNoc = "X",
///                 tpAval = S2240TpAval.CriterioQuantitativo,
///                 intConc = 2026m,
///                 limTol = 2026m,
///                 unMed = 1,
///                 tecMedicao = "X",
///                 nrProcJud = "12345678901234567",
///                 epcEpi = new S2240EpcEpi
///                 {
///                     utilizEPC = S2240UtilizEPC.NaoSeAplica,
///                     eficEpc = SimNaoString.Sim,
///                     utilizEPI = S2240UtilizEPI.NaoSeAplica,
///                     eficEpi = SimNaoString.Sim,
///                     epi = new System.Collections.Generic.List<S2240Epi>
///                     {
///                         new S2240Epi
///                         {
///                             docAval = "X"
///                         }
///                     },
///                     epiCompl = new S2240EpiCompl
///                     {
///                         medProtecao = SimNaoString.Sim,
///                         condFuncto = SimNaoString.Sim,
///                         usoInint = SimNaoString.Sim,
///                         przValid = SimNaoString.Sim,
///                         periodicTroca = SimNaoString.Sim,
///                         higienizacao = SimNaoString.Sim
///                     }
///                 }
///             }
///         },
///         respReg = new System.Collections.Generic.List<S2240RespReg>
///         {
///             new S2240RespReg
///             {
///                 cpfResp = "12345678901",
///                 ideOC = S2240IdeOC.ConselhoRegionalMedicinaCrm,
///                 dscOC = "X",
///                 nrOC = "123",
///                 ufOC = "AC"
///             }
///         },
///         obs = new S2240Obs
///         {
///             obsCompl = "2026-10"
///         }
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S2240 : Evento
{
    private S2240EvtExpRisco evtExpRiscoField;
    private SignatureType signatureField;

    public S2240()
    {
        evtExpRiscoField = new S2240EvtExpRisco();
    }

    [XmlElement()]
    public S2240EvtExpRisco evtExpRisco
    {
        get => evtExpRiscoField;
        set
        {
            evtExpRiscoField = value;
            RaisePropertyChanged(nameof(evtExpRisco));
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
        => evtExpRiscoField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtExpRiscoField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtExpRiscoField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    public override string ContribuinteCNPJ()
        => evtExpRiscoField.ideEmpregador.nrInsc;

    public override string TagToSign => Evento.root;
    public override string TagId => nameof(evtExpRisco);
    public override bool EmptyURI => true;
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S2240EvtExpRisco : ESocialBindableObject
{
    private string idField;
    private S2240IdeEvento ideEventoField;
    private Empregador ideEmpregadorField;
    private S2240IdeVinculo ideVinculoField;
    private S2240InfoExpRisco infoExpRiscoField;

    public S2240EvtExpRisco()
    {
        ideEventoField = new S2240IdeEvento();
        ideEmpregadorField = new Empregador();
        ideVinculoField = new S2240IdeVinculo();
        infoExpRiscoField = new S2240InfoExpRisco();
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
    public S2240IdeEvento ideEvento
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
    public S2240IdeVinculo ideVinculo
    {
        get => ideVinculoField;
        set
        {
            ideVinculoField = value;
            RaisePropertyChanged(nameof(ideVinculo));
        }
    }

    [XmlElement()]
    public S2240InfoExpRisco infoExpRisco
    {
        get => infoExpRiscoField;
        set
        {
            infoExpRiscoField = value;
            RaisePropertyChanged(nameof(infoExpRisco));
        }
    }
}

public enum S2240LocalAmb
{
    [XmlEnum("1")]
    [Description("Estabelecimento do próprio empregador")]
    EstabelecimentoProprioEmpregador = 1,

    [XmlEnum("2")]
    [Description("Estabelecimento de terceiros")]
    EstabelecimentoTerceiros = 2
}

public enum S2240TpAval
{
    [XmlEnum("1")]
    [Description("Critério quantitativo")]
    CriterioQuantitativo = 1,

    [XmlEnum("2")]
    [Description("Critério qualitativo")]
    CriterioQualitativo = 2
}

public enum S2240UtilizEPC
{
    [XmlEnum("0")]
    [Description("Não se aplica")]
    NaoSeAplica = 0,

    [XmlEnum("1")]
    [Description("Não implementa")]
    NaoImplementa = 1,

    [XmlEnum("2")]
    [Description("Implementa")]
    Implementa = 2
}

public enum S2240UtilizEPI
{
    [XmlEnum("0")]
    [Description("Não se aplica")]
    NaoSeAplica = 0,

    [XmlEnum("1")]
    [Description("Não utilizado")]
    NaoUtilizado = 1,

    [XmlEnum("2")]
    [Description("Utilizado")]
    Utilizado = 2
}

public enum S2240IdeOC
{
    [XmlEnum("1")]
    [Description("Conselho Regional de Medicina - CRM")]
    ConselhoRegionalMedicinaCrm = 1,

    [XmlEnum("4")]
    [Description("Conselho Regional de Engenharia e Agronomia - CREA")]
    ConselhoRegionalEngenhariaAgronomiaCrea = 4,

    [XmlEnum("9")]
    [Description("Outros")]
    Outros = 9
}

/// <exclude />
public partial class S2240IdeEvento : ESocialBindableObject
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
public partial class S2240IdeVinculo : ESocialBindableObject
{
    private string cpfTrabField;
    private string matriculaField;
    private string codCategField;

    public string cpfTrab
    {
        get => cpfTrabField;
        set
        {
            cpfTrabField = value;
            RaisePropertyChanged(nameof(cpfTrab));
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
}

/// <exclude />
public partial class S2240InfoExpRisco : ESocialBindableObject
{
    private DateTime dtIniCondicaoField;
    private DateTime? dtFimCondicaoField;
    private System.Collections.Generic.List<S2240InfoAmb> infoAmbField;
    private S2240InfoAtiv infoAtivField;
    private System.Collections.Generic.List<S2240AgNoc> agNocField;
    private System.Collections.Generic.List<S2240RespReg> respRegField;
    private S2240Obs obsField;

    public S2240InfoExpRisco()
    {
        infoAtivField = new S2240InfoAtiv();
    }

    [XmlElement(DataType = "date")]
    public DateTime dtIniCondicao
    {
        get => dtIniCondicaoField;
        set
        {
            dtIniCondicaoField = value;
            RaisePropertyChanged(nameof(dtIniCondicao));
        }
    }

    [XmlElement(DataType = "date")]
    public DateTime? dtFimCondicao
    {
        get => dtFimCondicaoField;
        set
        {
            dtFimCondicaoField = value;
            RaisePropertyChanged(nameof(dtFimCondicao));
        }
    }

    public bool ShouldSerializedtFimCondicao() => dtFimCondicao.HasValue;

    [XmlElement("infoAmb")]
    public System.Collections.Generic.List<S2240InfoAmb> infoAmb
    {
        get => infoAmbField;
        set
        {
            infoAmbField = value;
            RaisePropertyChanged(nameof(infoAmb));
        }
    }

    [XmlElement()]
    public S2240InfoAtiv infoAtiv
    {
        get => infoAtivField;
        set
        {
            infoAtivField = value;
            RaisePropertyChanged(nameof(infoAtiv));
        }
    }

    [XmlElement("agNoc")]
    public System.Collections.Generic.List<S2240AgNoc> agNoc
    {
        get => agNocField;
        set
        {
            agNocField = value;
            RaisePropertyChanged(nameof(agNoc));
        }
    }

    [XmlElement("respReg")]
    public System.Collections.Generic.List<S2240RespReg> respReg
    {
        get => respRegField;
        set
        {
            respRegField = value;
            RaisePropertyChanged(nameof(respReg));
        }
    }

    [XmlElement()]
    public S2240Obs obs
    {
        get => obsField;
        set
        {
            obsField = value;
            RaisePropertyChanged(nameof(obs));
        }
    }

    public bool ShouldSerializeobs()
        => obs != null;
}

/// <exclude />
public partial class S2240InfoAmb : ESocialBindableObject
{
    private S2240LocalAmb localAmbField;
    private string dscSetorField;
    private TipoInscricao tpInscField;
    private string nrInscField;

    public S2240LocalAmb localAmb
    {
        get => localAmbField;
        set
        {
            localAmbField = value;
            RaisePropertyChanged(nameof(localAmb));
        }
    }

    public string dscSetor
    {
        get => dscSetorField;
        set
        {
            dscSetorField = value;
            RaisePropertyChanged(nameof(dscSetor));
        }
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
}

/// <exclude />
public partial class S2240InfoAtiv : ESocialBindableObject
{
    private string dscAtivDesField;

    public string dscAtivDes
    {
        get => dscAtivDesField;
        set
        {
            dscAtivDesField = value;
            RaisePropertyChanged(nameof(dscAtivDes));
        }
    }
}

/// <exclude />
public partial class S2240AgNoc : ESocialBindableObject
{
    private string codAgNocField;
    private string dscAgNocField;
    private S2240TpAval? tpAvalField;
    private decimal? intConcField;
    private decimal? limTolField;
    private int? unMedField;
    private string tecMedicaoField;
    private string nrProcJudField;
    private S2240EpcEpi epcEpiField;

    public string codAgNoc
    {
        get => codAgNocField;
        set
        {
            codAgNocField = value;
            RaisePropertyChanged(nameof(codAgNoc));
        }
    }

    public string dscAgNoc
    {
        get => dscAgNocField;
        set
        {
            dscAgNocField = value;
            RaisePropertyChanged(nameof(dscAgNoc));
        }
    }

    public bool ShouldSerializedscAgNoc() => !string.IsNullOrEmpty(dscAgNoc);

    public S2240TpAval? tpAval
    {
        get => tpAvalField;
        set
        {
            tpAvalField = value;
            RaisePropertyChanged(nameof(tpAval));
        }
    }

    public bool ShouldSerializetpAval() => tpAval.HasValue;

    public decimal? intConc
    {
        get => intConcField;
        set
        {
            intConcField = value;
            RaisePropertyChanged(nameof(intConc));
        }
    }

    public bool ShouldSerializeintConc() => intConc.HasValue;

    public decimal? limTol
    {
        get => limTolField;
        set
        {
            limTolField = value;
            RaisePropertyChanged(nameof(limTol));
        }
    }

    public bool ShouldSerializelimTol() => limTol.HasValue;

    public int? unMed
    {
        get => unMedField;
        set
        {
            unMedField = value;
            RaisePropertyChanged(nameof(unMed));
        }
    }

    public bool ShouldSerializeunMed() => unMed.HasValue;

    public string tecMedicao
    {
        get => tecMedicaoField;
        set
        {
            tecMedicaoField = value;
            RaisePropertyChanged(nameof(tecMedicao));
        }
    }

    public bool ShouldSerializetecMedicao() => !string.IsNullOrEmpty(tecMedicao);

    public string nrProcJud
    {
        get => nrProcJudField;
        set
        {
            nrProcJudField = value;
            RaisePropertyChanged(nameof(nrProcJud));
        }
    }

    public bool ShouldSerializenrProcJud() => !string.IsNullOrEmpty(nrProcJud);

    [XmlElement()]
    public S2240EpcEpi epcEpi
    {
        get => epcEpiField;
        set
        {
            epcEpiField = value;
            RaisePropertyChanged(nameof(epcEpi));
        }
    }

    public bool ShouldSerializeepcEpi()
        => epcEpi != null;
}

/// <exclude />
public partial class S2240EpcEpi : ESocialBindableObject
{
    private S2240UtilizEPC utilizEPCField;
    private SimNaoString? eficEpcField;
    private S2240UtilizEPI utilizEPIField;
    private SimNaoString? eficEpiField;
    private System.Collections.Generic.List<S2240Epi> epiField;
    private S2240EpiCompl epiComplField;

    public S2240UtilizEPC utilizEPC
    {
        get => utilizEPCField;
        set
        {
            utilizEPCField = value;
            RaisePropertyChanged(nameof(utilizEPC));
        }
    }

    public SimNaoString? eficEpc
    {
        get => eficEpcField;
        set
        {
            eficEpcField = value;
            RaisePropertyChanged(nameof(eficEpc));
        }
    }

    public bool ShouldSerializeeficEpc() => eficEpc.HasValue;

    public S2240UtilizEPI utilizEPI
    {
        get => utilizEPIField;
        set
        {
            utilizEPIField = value;
            RaisePropertyChanged(nameof(utilizEPI));
        }
    }

    public SimNaoString? eficEpi
    {
        get => eficEpiField;
        set
        {
            eficEpiField = value;
            RaisePropertyChanged(nameof(eficEpi));
        }
    }

    public bool ShouldSerializeeficEpi() => eficEpi.HasValue;

    [XmlElement("epi")]
    public System.Collections.Generic.List<S2240Epi> epi
    {
        get => epiField;
        set
        {
            epiField = value;
            RaisePropertyChanged(nameof(epi));
        }
    }

    [XmlElement()]
    public S2240EpiCompl epiCompl
    {
        get => epiComplField;
        set
        {
            epiComplField = value;
            RaisePropertyChanged(nameof(epiCompl));
        }
    }

    public bool ShouldSerializeepiCompl()
        => epiCompl != null;
}

/// <exclude />
public partial class S2240Epi : ESocialBindableObject
{
    private string docAvalField;

    public string docAval
    {
        get => docAvalField;
        set
        {
            docAvalField = value;
            RaisePropertyChanged(nameof(docAval));
        }
    }
}

/// <exclude />
public partial class S2240EpiCompl : ESocialBindableObject
{
    private SimNaoString medProtecaoField;
    private SimNaoString condFunctoField;
    private SimNaoString usoInintField;
    private SimNaoString przValidField;
    private SimNaoString periodicTrocaField;
    private SimNaoString higienizacaoField;

    public SimNaoString medProtecao
    {
        get => medProtecaoField;
        set
        {
            medProtecaoField = value;
            RaisePropertyChanged(nameof(medProtecao));
        }
    }

    public SimNaoString condFuncto
    {
        get => condFunctoField;
        set
        {
            condFunctoField = value;
            RaisePropertyChanged(nameof(condFuncto));
        }
    }

    public SimNaoString usoInint
    {
        get => usoInintField;
        set
        {
            usoInintField = value;
            RaisePropertyChanged(nameof(usoInint));
        }
    }

    public SimNaoString przValid
    {
        get => przValidField;
        set
        {
            przValidField = value;
            RaisePropertyChanged(nameof(przValid));
        }
    }

    public SimNaoString periodicTroca
    {
        get => periodicTrocaField;
        set
        {
            periodicTrocaField = value;
            RaisePropertyChanged(nameof(periodicTroca));
        }
    }

    public SimNaoString higienizacao
    {
        get => higienizacaoField;
        set
        {
            higienizacaoField = value;
            RaisePropertyChanged(nameof(higienizacao));
        }
    }
}

/// <exclude />
public partial class S2240RespReg : ESocialBindableObject
{
    private string cpfRespField;
    private S2240IdeOC? ideOCField;
    private string dscOCField;
    private string nrOCField;
    private string ufOCField;

    public string cpfResp
    {
        get => cpfRespField;
        set
        {
            cpfRespField = value;
            RaisePropertyChanged(nameof(cpfResp));
        }
    }

    public S2240IdeOC? ideOC
    {
        get => ideOCField;
        set
        {
            ideOCField = value;
            RaisePropertyChanged(nameof(ideOC));
        }
    }

    public bool ShouldSerializeideOC() => ideOC.HasValue;

    public string dscOC
    {
        get => dscOCField;
        set
        {
            dscOCField = value;
            RaisePropertyChanged(nameof(dscOC));
        }
    }

    public bool ShouldSerializedscOC() => !string.IsNullOrEmpty(dscOC);

    public string nrOC
    {
        get => nrOCField;
        set
        {
            nrOCField = value;
            RaisePropertyChanged(nameof(nrOC));
        }
    }

    public bool ShouldSerializenrOC() => !string.IsNullOrEmpty(nrOC);

    public string ufOC
    {
        get => ufOCField;
        set
        {
            ufOCField = value;
            RaisePropertyChanged(nameof(ufOC));
        }
    }

    public bool ShouldSerializeufOC() => !string.IsNullOrEmpty(ufOC);
}

/// <exclude />
public partial class S2240Obs : ESocialBindableObject
{
    private string obsComplField;

    public string obsCompl
    {
        get => obsComplField;
        set
        {
            obsComplField = value;
            RaisePropertyChanged(nameof(obsCompl));
        }
    }
}
