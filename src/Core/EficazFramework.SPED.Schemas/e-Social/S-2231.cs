using System;
using System.Xml.Serialization;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// Cessão/Exercício em Outro Órgão
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
///
/// evento.evtCessao = new S2231EvtCessao
/// {
///     ideEvento = new S2231IdeEvento
///     {
///         indRetif = IndicadorRetificacao.Original,
///         nrRecibo = null,
///         tpAmb = Ambiente.ProducaoRestrita_DadosReais,
///         procEmi = EmissorEvento.AppEmpregador,
///         verProc = "EficazFramework"
///     },
///
///     ideEmpregador = new Empregador
///     {
///         tpInsc = PersonalidadeJuridica.CNPJ,
///         nrInsc = "12345678000199"
///     },
///
///     ideVinculo = new S2231IdeVinculo
///     {
///         cpfTrab = "12345678901",
///         matricula = "123"
///     },
///
///     infoCessao = new S2231InfoCessao
///     {
///         iniCessao = new S2231IniCessao
///         {
///             dtIniCessao = new DateTime(2026, 10, 1),
///             cnpjCess = "98765432000110",
///             respRemun = SimNaoString.Sim
///         }
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S2231 : Evento
{
    private S2231EvtCessao evtCessaoField;
    private SignatureType signatureField;

    public S2231()
    {
        evtCessaoField = new S2231EvtCessao();
    }

    [XmlElement()]
    public S2231EvtCessao evtCessao
    {
        get => evtCessaoField;
        set
        {
            evtCessaoField = value;
            RaisePropertyChanged(nameof(evtCessao));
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
        => evtCessaoField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtCessaoField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtCessaoField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    public override string ContribuinteCNPJ()
        => evtCessaoField.ideEmpregador.nrInsc;

    public override string TagToSign => Evento.root;
    public override string TagId => nameof(evtCessao);
    public override bool EmptyURI => true;
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S2231EvtCessao : ESocialBindableObject
{
    private string idField;
    private S2231IdeEvento ideEventoField;
    private Empregador ideEmpregadorField;
    private S2231IdeVinculo ideVinculoField;
    private S2231InfoCessao infoCessaoField;

    public S2231EvtCessao()
    {
        ideEventoField = new S2231IdeEvento();
        ideEmpregadorField = new Empregador();
        ideVinculoField = new S2231IdeVinculo();
        infoCessaoField = new S2231InfoCessao();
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
    public S2231IdeEvento ideEvento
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
    public S2231IdeVinculo ideVinculo
    {
        get => ideVinculoField;
        set
        {
            ideVinculoField = value;
            RaisePropertyChanged(nameof(ideVinculo));
        }
    }

    [XmlElement()]
    public S2231InfoCessao infoCessao
    {
        get => infoCessaoField;
        set
        {
            infoCessaoField = value;
            RaisePropertyChanged(nameof(infoCessao));
        }
    }
}

/// <exclude />
public partial class S2231IdeEvento : ESocialBindableObject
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
public partial class S2231IdeVinculo : ESocialBindableObject
{
    private string cpfTrabField;
    private string matriculaField;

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
}

/// <exclude />
public partial class S2231InfoCessao : ESocialBindableObject
{
    private S2231IniCessao iniCessaoField;
    private S2231FimCessao fimCessaoField;

    [XmlElement()]
    public S2231IniCessao iniCessao
    {
        get => iniCessaoField;
        set
        {
            iniCessaoField = value;
            RaisePropertyChanged(nameof(iniCessao));
        }
    }

    public bool ShouldSerializeiniCessao()
        => iniCessao != null;

    [XmlElement()]
    public S2231FimCessao fimCessao
    {
        get => fimCessaoField;
        set
        {
            fimCessaoField = value;
            RaisePropertyChanged(nameof(fimCessao));
        }
    }

    public bool ShouldSerializefimCessao()
        => fimCessao != null;
}

/// <exclude />
public partial class S2231IniCessao : ESocialBindableObject
{
    private DateTime dtIniCessaoField;
    private string cnpjCessField;
    private SimNaoString respRemunField;

    [XmlElement(DataType = "date")]
    public DateTime dtIniCessao
    {
        get => dtIniCessaoField;
        set
        {
            dtIniCessaoField = value;
            RaisePropertyChanged(nameof(dtIniCessao));
        }
    }

    public string cnpjCess
    {
        get => cnpjCessField;
        set
        {
            cnpjCessField = value;
            RaisePropertyChanged(nameof(cnpjCess));
        }
    }

    public SimNaoString respRemun
    {
        get => respRemunField;
        set
        {
            respRemunField = value;
            RaisePropertyChanged(nameof(respRemun));
        }
    }
}

/// <exclude />
public partial class S2231FimCessao : ESocialBindableObject
{
    private DateTime dtTermCessaoField;

    [XmlElement(DataType = "date")]
    public DateTime dtTermCessao
    {
        get => dtTermCessaoField;
        set
        {
            dtTermCessaoField = value;
            RaisePropertyChanged(nameof(dtTermCessao));
        }
    }
}
