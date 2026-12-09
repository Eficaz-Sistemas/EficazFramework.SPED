using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// Monitoramento da Saúde do Trabalhador (ASO)
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
///
/// evento.evtMonit = new S2220EvtMonit
/// {
///     ideEvento = new S2220IdeEvento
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
///     ideVinculo = new S2220IdeVinculo
///     {
///         cpfTrab = "12345678901",
///         matricula = "Exemplo matricula",
///         codCateg = "123"
///     },
///     exMedOcup = new S2220ExMedOcup
///     {
///         tpExameOcup = S2220TpExameOcup.ExameMedicoAdmissional,
///         aso = new S2220Aso
///         {
///             dtAso = new DateTime(2026, 10, 2),
///             resAso = S2220ResAso.Apto,
///             exame = new System.Collections.Generic.List<S2220Exame>
///             {
///                 new S2220Exame
///                 {
///                     dtExm = new DateTime(2026, 10, 3),
///                     procRealizado = "1234",
///                     obsProc = "X",
///                     ordExame = S2220OrdExame.Inicial,
///                     indResult = S2220IndResult.Normal
///                 }
///             },
///             medico = new S2220Medico
///             {
///                 nmMed = "ABCXDEF",
///                 nrCRM = "123",
///                 ufCRM = "AC"
///             }
///         },
///         respMonit = new S2220RespMonit
///         {
///             cpfResp = "12345678901",
///             nmResp = "ABCXDEF",
///             nrCRM = "123",
///             ufCRM = "AC"
///         }
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S2220 : Evento
{
    private S2220EvtMonit evtMonitField;
    private SignatureType signatureField;

    public S2220()
    {
        evtMonitField = new S2220EvtMonit();
    }

    [XmlElement()]
    public S2220EvtMonit evtMonit
    {
        get => evtMonitField;
        set
        {
            evtMonitField = value;
            RaisePropertyChanged(nameof(evtMonit));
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
        => evtMonitField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtMonitField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtMonitField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    public override string ContribuinteCNPJ()
        => evtMonitField.ideEmpregador.nrInsc;

    public override string TagToSign => Evento.root;
    public override string TagId => nameof(evtMonit);
    public override bool EmptyURI => true;
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S2220EvtMonit : ESocialBindableObject
{
    private string idField;
    private S2220IdeEvento ideEventoField;
    private Empregador ideEmpregadorField;
    private S2220IdeVinculo ideVinculoField;
    private S2220ExMedOcup exMedOcupField;

    public S2220EvtMonit()
    {
        ideEventoField = new S2220IdeEvento();
        ideEmpregadorField = new Empregador();
        ideVinculoField = new S2220IdeVinculo();
        exMedOcupField = new S2220ExMedOcup();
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
    public S2220IdeEvento ideEvento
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
    public S2220IdeVinculo ideVinculo
    {
        get => ideVinculoField;
        set
        {
            ideVinculoField = value;
            RaisePropertyChanged(nameof(ideVinculo));
        }
    }

    [XmlElement()]
    public S2220ExMedOcup exMedOcup
    {
        get => exMedOcupField;
        set
        {
            exMedOcupField = value;
            RaisePropertyChanged(nameof(exMedOcup));
        }
    }
}

public enum S2220TpExameOcup
{
    [XmlEnum("0")]
    [Description("Exame médico admissional")]
    ExameMedicoAdmissional = 0,

    [XmlEnum("1")]
    [Description("Exame médico periódico, conforme Norma Regulamentadora 07 - NR-07 e/ou planejamento do Programa de Controle Médico de Saúde Ocupacional - PCMSO")]
    ExameMedicoPeriodicoConformeNorma = 1,

    [XmlEnum("2")]
    [Description("Exame médico de retorno ao trabalho")]
    ExameMedicoRetornoAoTrabalho = 2,

    [XmlEnum("3")]
    [Description("Exame médico de mudança de função ou de mudança de risco ocupacional")]
    ExameMedicoMudancaFuncaoOu = 3,

    [XmlEnum("4")]
    [Description("Exame médico de monitoração pontual, não enquadrado nos demais casos")]
    ExameMedicoMonitoracaoPontualNao = 4,

    [XmlEnum("9")]
    [Description("Exame médico demissional")]
    ExameMedicoDemissional = 9
}

public enum S2220ResAso
{
    [XmlEnum("1")]
    [Description("Apto")]
    Apto = 1,

    [XmlEnum("2")]
    [Description("Inapto")]
    Inapto = 2
}

public enum S2220OrdExame
{
    [XmlEnum("1")]
    [Description("Inicial")]
    Inicial = 1,

    [XmlEnum("2")]
    [Description("Sequencial")]
    Sequencial = 2
}

public enum S2220IndResult
{
    [XmlEnum("1")]
    [Description("Normal")]
    Normal = 1,

    [XmlEnum("2")]
    [Description("Alterado")]
    Alterado = 2,

    [XmlEnum("3")]
    [Description("Estável")]
    Estavel = 3,

    [XmlEnum("4")]
    [Description("Agravamento")]
    Agravamento = 4
}

/// <exclude />
public partial class S2220IdeEvento : ESocialBindableObject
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
public partial class S2220IdeVinculo : ESocialBindableObject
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
public partial class S2220ExMedOcup : ESocialBindableObject
{
    private S2220TpExameOcup tpExameOcupField;
    private S2220Aso asoField;
    private S2220RespMonit respMonitField;

    public S2220ExMedOcup()
    {
        asoField = new S2220Aso();
    }

    public S2220TpExameOcup tpExameOcup
    {
        get => tpExameOcupField;
        set
        {
            tpExameOcupField = value;
            RaisePropertyChanged(nameof(tpExameOcup));
        }
    }

    [XmlElement()]
    public S2220Aso aso
    {
        get => asoField;
        set
        {
            asoField = value;
            RaisePropertyChanged(nameof(aso));
        }
    }

    [XmlElement()]
    public S2220RespMonit respMonit
    {
        get => respMonitField;
        set
        {
            respMonitField = value;
            RaisePropertyChanged(nameof(respMonit));
        }
    }

    public bool ShouldSerializerespMonit()
        => respMonit != null;
}

/// <exclude />
public partial class S2220Aso : ESocialBindableObject
{
    private DateTime dtAsoField;
    private S2220ResAso? resAsoField;
    private System.Collections.Generic.List<S2220Exame> exameField;
    private S2220Medico medicoField;

    public S2220Aso()
    {
        medicoField = new S2220Medico();
    }

    [XmlElement(DataType = "date")]
    public DateTime dtAso
    {
        get => dtAsoField;
        set
        {
            dtAsoField = value;
            RaisePropertyChanged(nameof(dtAso));
        }
    }

    public S2220ResAso? resAso
    {
        get => resAsoField;
        set
        {
            resAsoField = value;
            RaisePropertyChanged(nameof(resAso));
        }
    }

    public bool ShouldSerializeresAso() => resAso.HasValue;

    [XmlElement("exame")]
    public System.Collections.Generic.List<S2220Exame> exame
    {
        get => exameField;
        set
        {
            exameField = value;
            RaisePropertyChanged(nameof(exame));
        }
    }

    [XmlElement()]
    public S2220Medico medico
    {
        get => medicoField;
        set
        {
            medicoField = value;
            RaisePropertyChanged(nameof(medico));
        }
    }
}

/// <exclude />
public partial class S2220Exame : ESocialBindableObject
{
    private DateTime dtExmField;
    private string procRealizadoField;
    private string obsProcField;
    private S2220OrdExame? ordExameField;
    private S2220IndResult? indResultField;

    [XmlElement(DataType = "date")]
    public DateTime dtExm
    {
        get => dtExmField;
        set
        {
            dtExmField = value;
            RaisePropertyChanged(nameof(dtExm));
        }
    }

    public string procRealizado
    {
        get => procRealizadoField;
        set
        {
            procRealizadoField = value;
            RaisePropertyChanged(nameof(procRealizado));
        }
    }

    public string obsProc
    {
        get => obsProcField;
        set
        {
            obsProcField = value;
            RaisePropertyChanged(nameof(obsProc));
        }
    }

    public bool ShouldSerializeobsProc() => !string.IsNullOrEmpty(obsProc);

    public S2220OrdExame? ordExame
    {
        get => ordExameField;
        set
        {
            ordExameField = value;
            RaisePropertyChanged(nameof(ordExame));
        }
    }

    public bool ShouldSerializeordExame() => ordExame.HasValue;

    public S2220IndResult? indResult
    {
        get => indResultField;
        set
        {
            indResultField = value;
            RaisePropertyChanged(nameof(indResult));
        }
    }

    public bool ShouldSerializeindResult() => indResult.HasValue;
}

/// <exclude />
public partial class S2220Medico : ESocialBindableObject
{
    private string nmMedField;
    private string nrCRMField;
    private string ufCRMField;

    public string nmMed
    {
        get => nmMedField;
        set
        {
            nmMedField = value;
            RaisePropertyChanged(nameof(nmMed));
        }
    }

    public string nrCRM
    {
        get => nrCRMField;
        set
        {
            nrCRMField = value;
            RaisePropertyChanged(nameof(nrCRM));
        }
    }

    public bool ShouldSerializenrCRM() => !string.IsNullOrEmpty(nrCRM);

    public string ufCRM
    {
        get => ufCRMField;
        set
        {
            ufCRMField = value;
            RaisePropertyChanged(nameof(ufCRM));
        }
    }

    public bool ShouldSerializeufCRM() => !string.IsNullOrEmpty(ufCRM);
}

/// <exclude />
public partial class S2220RespMonit : ESocialBindableObject
{
    private string cpfRespField;
    private string nmRespField;
    private string nrCRMField;
    private string ufCRMField;

    public string cpfResp
    {
        get => cpfRespField;
        set
        {
            cpfRespField = value;
            RaisePropertyChanged(nameof(cpfResp));
        }
    }

    public bool ShouldSerializecpfResp() => !string.IsNullOrEmpty(cpfResp);

    public string nmResp
    {
        get => nmRespField;
        set
        {
            nmRespField = value;
            RaisePropertyChanged(nameof(nmResp));
        }
    }

    public string nrCRM
    {
        get => nrCRMField;
        set
        {
            nrCRMField = value;
            RaisePropertyChanged(nameof(nrCRM));
        }
    }

    public string ufCRM
    {
        get => ufCRMField;
        set
        {
            ufCRMField = value;
            RaisePropertyChanged(nameof(ufCRM));
        }
    }
}
