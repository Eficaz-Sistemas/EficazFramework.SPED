using System;
using System.Collections.Generic;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// S-2555 - Solicitação de Consolidação das Informações de Tributos Decorrentes de Processo Trabalhista
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
/// evento.evtConsolidContProc = new S2555EvtConsolidContProc()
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
///     ideProc = new S2555IdeProc()
///     {
///         nrProcTrab = "12345678901234567890",
///         perApurPgto = "2025-02"
///     }
/// };
/// ```
/// </example>
[Serializable()]
public partial class S2555 : Evento
{
    private S2555EvtConsolidContProc evtConsolidContProcField = null!;
    private SignatureType signatureField = null!;

    public S2555EvtConsolidContProc evtConsolidContProc
    {
        get => evtConsolidContProcField;
        set
        {
            evtConsolidContProcField = value;
            RaisePropertyChanged(nameof(evtConsolidContProc));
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
        => evtConsolidContProcField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtConsolidContProcField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtConsolidContProcField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    /// <exclude/>
    public override string ContribuinteCNPJ() => evtConsolidContProcField.ideEmpregador.nrInsc;

    /// <exclude/>
    public override string TagToSign => Evento.root;

    /// <exclude/>
    public override string TagId => nameof(evtConsolidContProc);

    /// <exclude/>
    public override bool EmptyURI => true;

    /// <exclude/>
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S2555EvtConsolidContProc : ESocialBindableObject
{
    private IdentificacaoCadastro ideEventoField = null!;
    private Empregador ideEmpregadorField = null!;
    private S2555IdeProc ideProcField = null!;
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

    public S2555IdeProc ideProc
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
public partial class S2555IdeProc : ESocialBindableObject
{
    private string nrProcTrabField = null!;
    private string perApurPgtoField = null!;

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
}
