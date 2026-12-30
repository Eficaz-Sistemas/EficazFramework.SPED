using System;
using System.Collections.Generic;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// S-3500 - Exclusão de Eventos de Processo Trabalhista
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
/// evento.evtExcProcTrab = new S3500EvtExcProcTrab()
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
///     infoExclusao = new S3500InfoExclusao()
///     {
///         tpEvento = "S-2500",
///         nrRecEvt = "1.1.0000000000000000000",
///         ideProcTrab = new S3500IdeProcTrab()
///         {
///             nrProcTrab = "12345678901234567890",
///             cpfTrab = "12345678901",
///             ideSeqProc = 1
///         }
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S3500 : Evento
{
    private S3500EvtExcProcTrab evtExcProcTrabField = null!;
    private SignatureType signatureField = null!;

    public S3500EvtExcProcTrab evtExcProcTrab
    {
        get => evtExcProcTrabField;
        set
        {
            evtExcProcTrabField = value;
            RaisePropertyChanged(nameof(evtExcProcTrab));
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
        => evtExcProcTrabField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtExcProcTrabField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtExcProcTrabField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    /// <exclude/>
    public override string ContribuinteCNPJ() => evtExcProcTrabField.ideEmpregador.nrInsc;

    /// <exclude/>
    public override string TagToSign => Evento.root;

    /// <exclude/>
    public override string TagId => nameof(evtExcProcTrab);

    /// <exclude/>
    public override bool EmptyURI => true;

    /// <exclude/>
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S3500EvtExcProcTrab : ESocialBindableObject
{
    private IdentificacaoCadastro ideEventoField = null!;
    private Empregador ideEmpregadorField = null!;
    private S3500InfoExclusao infoExclusaoField = null!;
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

    public S3500InfoExclusao infoExclusao
    {
        get => infoExclusaoField;
        set
        {
            infoExclusaoField = value;
            RaisePropertyChanged(nameof(infoExclusao));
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
public partial class S3500InfoExclusao : ESocialBindableObject
{
    private string tpEventoField = null!;
    private string nrRecEvtField = null!;
    private S3500IdeProcTrab ideProcTrabField = null!;

    public string tpEvento
    {
        get => tpEventoField;
        set
        {
            tpEventoField = value;
            RaisePropertyChanged(nameof(tpEvento));
        }
    }

    public string nrRecEvt
    {
        get => nrRecEvtField;
        set
        {
            nrRecEvtField = value;
            RaisePropertyChanged(nameof(nrRecEvt));
        }
    }

    public S3500IdeProcTrab ideProcTrab
    {
        get => ideProcTrabField;
        set
        {
            ideProcTrabField = value;
            RaisePropertyChanged(nameof(ideProcTrab));
        }
    }
}

/// <exclude />
public partial class S3500IdeProcTrab : ESocialBindableObject
{
    private string nrProcTrabField = null!;
    private string cpfTrabField = null!;
    private string perApurPgtoField = null!;
    private int? ideSeqProcField;

    public string nrProcTrab
    {
        get => nrProcTrabField;
        set
        {
            nrProcTrabField = value;
            RaisePropertyChanged(nameof(nrProcTrab));
        }
    }

    public string cpfTrab
    {
        get => cpfTrabField;
        set
        {
            cpfTrabField = value;
            RaisePropertyChanged(nameof(cpfTrab));
        }
    }

    public bool ShouldSerializecpfTrab() => !string.IsNullOrEmpty(cpfTrab);

    public string perApurPgto
    {
        get => perApurPgtoField;
        set
        {
            perApurPgtoField = value;
            RaisePropertyChanged(nameof(perApurPgto));
        }
    }

    public bool ShouldSerializeperApurPgto() => !string.IsNullOrEmpty(perApurPgto);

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
}
