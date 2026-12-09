using System;
using System.Xml.Serialization;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// Remuneração de Trabalhadores Avulsos Não Portuários
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
///
/// evento.evtContratAvNP = new S1270EvtContratAvNP
/// {
///     ideEvento = new S1270IdeEvento
///     {
///         indRetif = IndicadorRetificacao.Original,
///         nrRecibo = null,
///         perApur = "2026-10",
///         indGuia = IndicadorGuia.DAE,
///         tpAmb = Ambiente.ProducaoRestrita_DadosReais,
///         procEmi = EmissorEvento.AppEmpregador,
///         verProc = "EficazFramework"
///     },
///     ideEmpregador = new Empregador
///     {
///         tpInsc = PersonalidadeJuridica.CNPJ,
///         nrInsc = "12345678000199"
///     },
///     remunAvNP = new System.Collections.Generic.List<S1270RemunAvNP>
///     {
///         new S1270RemunAvNP
///         {
///             tpInsc = TipoInscricao.CNPJ,
///             nrInsc = "98765432000110",
///             codLotacao = "123",
///             vrBcCp00 = 2026m,
///             vrBcCp15 = 2026m,
///             vrBcCp20 = 2026m,
///             vrBcCp25 = 2026m,
///             vrBcCp13 = 2026m,
///             vrBcFgts = 2026m,
///             vrDescCP = 2026m
///         }
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S1270 : Evento
{
    private S1270EvtContratAvNP evtContratAvNPField;
    private SignatureType signatureField;

    public S1270()
    {
        evtContratAvNPField = new S1270EvtContratAvNP();
    }

    [XmlElement()]
    public S1270EvtContratAvNP evtContratAvNP
    {
        get => evtContratAvNPField;
        set
        {
            evtContratAvNPField = value;
            RaisePropertyChanged(nameof(evtContratAvNP));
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
        => evtContratAvNPField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtContratAvNPField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtContratAvNPField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    public override string ContribuinteCNPJ()
        => evtContratAvNPField.ideEmpregador.nrInsc;

    public override string TagToSign => Evento.root;
    public override string TagId => nameof(evtContratAvNP);
    public override bool EmptyURI => true;
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S1270EvtContratAvNP : ESocialBindableObject
{
    private string idField;
    private S1270IdeEvento ideEventoField;
    private Empregador ideEmpregadorField;
    private System.Collections.Generic.List<S1270RemunAvNP> remunAvNPField;

    public S1270EvtContratAvNP()
    {
        ideEventoField = new S1270IdeEvento();
        ideEmpregadorField = new Empregador();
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
    public S1270IdeEvento ideEvento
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
    public System.Collections.Generic.List<S1270RemunAvNP> remunAvNP
    {
        get => remunAvNPField;
        set
        {
            remunAvNPField = value;
            RaisePropertyChanged(nameof(remunAvNP));
        }
    }
}

/// <exclude />
public partial class S1270IdeEvento : ESocialBindableObject
{
    private IndicadorRetificacao indRetifField = IndicadorRetificacao.Original;
    private string nrReciboField;
    private string perApurField;
    private IndicadorGuia? indGuiaField;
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

    public string perApur
    {
        get => perApurField;
        set
        {
            perApurField = value;
            RaisePropertyChanged(nameof(perApur));
        }
    }

    public IndicadorGuia? indGuia
    {
        get => indGuiaField;
        set
        {
            indGuiaField = value;
            RaisePropertyChanged(nameof(indGuia));
        }
    }

    public bool ShouldSerializeindGuia() => indGuia.HasValue;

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
public partial class S1270RemunAvNP : ESocialBindableObject
{
    private TipoInscricao tpInscField;
    private string nrInscField;
    private string codLotacaoField;
    private decimal vrBcCp00Field;
    private decimal vrBcCp15Field;
    private decimal vrBcCp20Field;
    private decimal vrBcCp25Field;
    private decimal vrBcCp13Field;
    private decimal vrBcFgtsField;
    private decimal vrDescCPField;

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

    public string codLotacao
    {
        get => codLotacaoField;
        set
        {
            codLotacaoField = value;
            RaisePropertyChanged(nameof(codLotacao));
        }
    }

    public decimal vrBcCp00
    {
        get => vrBcCp00Field;
        set
        {
            vrBcCp00Field = value;
            RaisePropertyChanged(nameof(vrBcCp00));
        }
    }

    public decimal vrBcCp15
    {
        get => vrBcCp15Field;
        set
        {
            vrBcCp15Field = value;
            RaisePropertyChanged(nameof(vrBcCp15));
        }
    }

    public decimal vrBcCp20
    {
        get => vrBcCp20Field;
        set
        {
            vrBcCp20Field = value;
            RaisePropertyChanged(nameof(vrBcCp20));
        }
    }

    public decimal vrBcCp25
    {
        get => vrBcCp25Field;
        set
        {
            vrBcCp25Field = value;
            RaisePropertyChanged(nameof(vrBcCp25));
        }
    }

    public decimal vrBcCp13
    {
        get => vrBcCp13Field;
        set
        {
            vrBcCp13Field = value;
            RaisePropertyChanged(nameof(vrBcCp13));
        }
    }

    public decimal vrBcFgts
    {
        get => vrBcFgtsField;
        set
        {
            vrBcFgtsField = value;
            RaisePropertyChanged(nameof(vrBcFgts));
        }
    }

    public decimal vrDescCP
    {
        get => vrDescCPField;
        set
        {
            vrDescCPField = value;
            RaisePropertyChanged(nameof(vrDescCP));
        }
    }
}
