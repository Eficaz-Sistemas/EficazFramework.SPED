using System;
using System.Collections.Generic;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// S-2221 - Exame Toxicológico do Motorista Profissional Empregado
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
/// evento.evtToxic = new S2221EvtToxic()
/// {
///     ideEvento = new S2221IdeEvento()
///     {
///         indRetif = IndicadorRetificacao.Original,
///         tpAmb = Ambiente.ProducaoRestrita_DadosReais,
///         procEmi = EmissorEvento.AppEmpregador,
///         verProc = "EficazFramework"
///     },
///     ideEmpregador = new Empregador()
///     {
///         tpInsc = PersonalidadeJuridica.CNPJ,
///         nrInsc = "34785515"
///     },
///     ideVinculo = new S2221IdeVinculo()
///     {
///         cpfTrab = "12345678901",
///         matricula = "MAT123"
///     },
///     toxicologico = new S2221Toxicologico()
///     {
///         dtExame = new DateTime(2025, 2, 10),
///         cnpjLab = "34785515000166",
///         codSeqExame = "AB123456789",
///         nmMed = "Medico de Teste",
///         nrCRM = "123456",
///         ufCRM = "SP"
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S2221 : Evento
{
    private S2221EvtToxic evtToxicField = null!;
    private SignatureType signatureField = null!;

    public S2221EvtToxic evtToxic
    {
        get => evtToxicField;
        set
        {
            evtToxicField = value;
            RaisePropertyChanged(nameof(evtToxic));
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
        => evtToxicField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtToxicField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtToxicField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    /// <exclude/>
    public override string ContribuinteCNPJ() => evtToxicField.ideEmpregador.nrInsc;

    /// <exclude/>
    public override string TagToSign => Evento.root;

    /// <exclude/>
    public override string TagId => nameof(evtToxic);

    /// <exclude/>
    public override bool EmptyURI => true;

    /// <exclude/>
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S2221EvtToxic : ESocialBindableObject
{
    private S2221IdeEvento ideEventoField = null!;
    private Empregador ideEmpregadorField = null!;
    private S2221IdeVinculo ideVinculoField = null!;
    private S2221Toxicologico toxicologicoField = null!;
    private string idField = null!;

    public S2221IdeEvento ideEvento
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

    public S2221IdeVinculo ideVinculo
    {
        get => ideVinculoField;
        set
        {
            ideVinculoField = value;
            RaisePropertyChanged(nameof(ideVinculo));
        }
    }

    public S2221Toxicologico toxicologico
    {
        get => toxicologicoField;
        set
        {
            toxicologicoField = value;
            RaisePropertyChanged(nameof(toxicologico));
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
public partial class S2221IdeEvento : ESocialBindableObject
{
    private IndicadorRetificacao indRetifField;
    private string nrReciboField = null!;
    private Ambiente tpAmbField;
    private EmissorEvento procEmiField;
    private string verProcField = null!;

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
public partial class S2221IdeVinculo : ESocialBindableObject
{
    private string cpfTrabField = null!;
    private string matriculaField = null!;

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
public partial class S2221Toxicologico : ESocialBindableObject
{
    private DateTime dtExameField;
    private string cnpjLabField = null!;
    private string codSeqExameField = null!;
    private string nmMedField = null!;
    private string nrCRMField = null!;
    private string ufCRMField = null!;

    [XmlElement(DataType = "date")]
    public DateTime dtExame
    {
        get => dtExameField;
        set
        {
            dtExameField = value;
            RaisePropertyChanged(nameof(dtExame));
        }
    }

    public string cnpjLab
    {
        get => cnpjLabField;
        set
        {
            cnpjLabField = value;
            RaisePropertyChanged(nameof(cnpjLab));
        }
    }

    public string codSeqExame
    {
        get => codSeqExameField;
        set
        {
            codSeqExameField = value;
            RaisePropertyChanged(nameof(codSeqExame));
        }
    }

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
