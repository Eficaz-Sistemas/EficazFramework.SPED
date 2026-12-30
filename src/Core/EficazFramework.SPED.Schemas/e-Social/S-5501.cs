using System;
using System.Collections.Generic;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// S-5501 - Informações Consolidadas de Tributos Decorrentes de Processo Trabalhista
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
/// evento.evtTribProcTrab = new S5501EvtTribProcTrab()
/// {
///     ideEvento = new S5501IdeEvento()
///     {
///         nrRecArqBase = "1.1.0000000000000000000"
///     },
///     ideEmpregador = new Empregador()
///     {
///         tpInsc = PersonalidadeJuridica.CNPJ,
///         nrInsc = "34785515"
///     },
///     ideProc = new S5501IdeProc()
///     {
///         nrProcTrab = "12345678901234567890",
///         perApur = "2025-02",
///         infoTributos =
///         [
///             new S5501InfoTributos()
///             {
///                 perRef = "2024-12",
///                 infoCRContrib =
///                 [
///                     new S5501InfoCRContrib() { tpCR = "113851", vrCR = 200.00m }
///                 ]
///             }
///         ],
///         infoCRIRRF =
///         [
///             new S5501InfoCRIRRF() { tpCR = S5501TpCRIRRF.CcpNinter, vrCR = 100.00m }
///         ]
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S5501 : Evento
{
    private S5501EvtTribProcTrab evtTribProcTrabField = null!;
    private SignatureType signatureField = null!;

    public S5501EvtTribProcTrab evtTribProcTrab
    {
        get => evtTribProcTrabField;
        set
        {
            evtTribProcTrabField = value;
            RaisePropertyChanged(nameof(evtTribProcTrab));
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
        => evtTribProcTrabField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtTribProcTrabField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtTribProcTrabField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    /// <exclude/>
    public override string ContribuinteCNPJ() => evtTribProcTrabField.ideEmpregador.nrInsc;

    /// <exclude/>
    public override string TagToSign => Evento.root;

    /// <exclude/>
    public override string TagId => nameof(evtTribProcTrab);

    /// <exclude/>
    public override bool EmptyURI => true;

    /// <exclude/>
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S5501EvtTribProcTrab : ESocialBindableObject
{
    private S5501IdeEvento ideEventoField = null!;
    private Empregador ideEmpregadorField = null!;
    private S5501IdeProc ideProcField = null!;
    private string idField = null!;

    public S5501IdeEvento ideEvento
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

    public S5501IdeProc ideProc
    {
        get => ideProcField;
        set
        {
            ideProcField = value;
            RaisePropertyChanged(nameof(ideProc));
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
public partial class S5501IdeEvento : ESocialBindableObject
{
    private string nrRecArqBaseField = null!;

    public string nrRecArqBase
    {
        get => nrRecArqBaseField;
        set
        {
            nrRecArqBaseField = value;
            RaisePropertyChanged(nameof(nrRecArqBase));
        }
    }
}

/// <exclude />
public partial class S5501IdeProc : ESocialBindableObject
{
    private string nrProcTrabField = null!;
    private string perApurField = null!;
    private List<S5501InfoTributos> infoTributosField = new();
    private List<S5501InfoCRIRRF> infoCRIRRFField = new();

    public string nrProcTrab
    {
        get => nrProcTrabField;
        set
        {
            nrProcTrabField = value;
            RaisePropertyChanged(nameof(nrProcTrab));
        }
    }

    public string perApur
    {
        get => perApurField;
        set
        {
            perApurField = value;
            RaisePropertyChanged(nameof(perApur));
        }
    }

    [XmlElement("infoTributos")]
    public List<S5501InfoTributos> infoTributos
    {
        get => infoTributosField;
        set
        {
            infoTributosField = value;
            RaisePropertyChanged(nameof(infoTributos));
        }
    }

    [XmlElement("infoCRIRRF")]
    public List<S5501InfoCRIRRF> infoCRIRRF
    {
        get => infoCRIRRFField;
        set
        {
            infoCRIRRFField = value;
            RaisePropertyChanged(nameof(infoCRIRRF));
        }
    }
}

/// <exclude />
public partial class S5501InfoTributos : ESocialBindableObject
{
    private string perRefField = null!;
    private List<S5501InfoCRContrib> infoCRContribField = new();

    public string perRef
    {
        get => perRefField;
        set
        {
            perRefField = value;
            RaisePropertyChanged(nameof(perRef));
        }
    }

    [XmlElement("infoCRContrib")]
    public List<S5501InfoCRContrib> infoCRContrib
    {
        get => infoCRContribField;
        set
        {
            infoCRContribField = value;
            RaisePropertyChanged(nameof(infoCRContrib));
        }
    }
}

/// <exclude />
public partial class S5501InfoCRContrib : ESocialBindableObject
{
    private string tpCRField = null!;
    private decimal vrCRField;

    public string tpCR
    {
        get => tpCRField;
        set
        {
            tpCRField = value;
            RaisePropertyChanged(nameof(tpCR));
        }
    }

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
public partial class S5501InfoCRIRRF : ESocialBindableObject
{
    private S5501TpCRIRRF tpCRField;
    private decimal vrCRField;

    public S5501TpCRIRRF tpCR
    {
        get => tpCRField;
        set
        {
            tpCRField = value;
            RaisePropertyChanged(nameof(tpCR));
        }
    }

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

public enum S5501TpCRIRRF
{
    [XmlEnum("593656")]
    [Description("IRRF - Decisão da Justiça do Trabalho")]
    DecisaoJusticaTrabalho = 593656,

    [XmlEnum("056152")]
    [Description("IRRF - CCP/NINTER")]
    CcpNinter = 56152,

    [XmlEnum("188951")]
    [Description("IRRF - RRA")]
    Rra = 188951
}
