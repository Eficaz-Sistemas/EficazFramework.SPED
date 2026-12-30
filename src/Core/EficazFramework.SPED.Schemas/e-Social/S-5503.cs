using System;
using System.Collections.Generic;

namespace EficazFramework.SPED.Schemas.eSocial;

/// <summary>
/// S-5503 - Informações do FGTS por Trabalhador em Processo Trabalhista
/// </summary>
/// <example>
/// ```csharp
/// evento.Versao = Versao.v_S_01_03_00;
/// evento.evtFGTSProcTrab = new S5503EvtFGTSProcTrab()
/// {
///     ideEvento = new S5503IdeEvento()
///     {
///         nrRecArqBase = "1.1.0000000000000000000",
///         perApur = "2025-02"
///     },
///     ideEmpregador = new Empregador()
///     {
///         tpInsc = PersonalidadeJuridica.CNPJ,
///         nrInsc = "34785515"
///     },
///     ideProc = new S5503IdeProc()
///     {
///         origem = S2500Origem.ProcessoJudicialTrabalhista,
///         nrProcTrab = "12345678901234567890"
///     },
///     ideTrabalhador = new S5503IdeTrabalhador()
///     {
///         cpfTrab = "12345678901"
///     },
///     infoTrabFGTS =
///     [
///         new S5503InfoTrabFGTS()
///         {
///             matricula = "MAT123",
///             codCateg = "101",
///             categOrig = "101",
///             infoFGTSProcTrab = new S5503InfoFGTSProcTrab()
///             {
///                 totalFGTS = 80.00m,
///                 ideEstab = new S5503IdeEstab()
///                 {
///                     tpInsc = PersonalidadeJuridica.CNPJ,
///                     nrInsc = "34785515000166",
///                     basePerRef =
///                     [
///                         new S5503BasePerRef()
///                         {
///                             perRef = "2024-12",
///                             codCateg = "101",
///                             tpValorProcTrab = S5503TpValorProcTrab.FgtsProcesso,
///                             remFGTSProcTrab = 1000.00m,
///                             dpsFGTSProcTrab = 80.00m,
///                             remFGTSSefip = 900.00m,
///                             dpsFGTSSefip = 72.00m,
///                             remFGTSDecAnt = 800.00m,
///                             dpsFGTSDecAnt = 64.00m
///                         }
///                     ]
///                 }
///             }
///         }
///     ]
/// };
/// ```
/// </example>
[Serializable()]
public partial class S5503 : Evento
{
    private S5503EvtFGTSProcTrab evtFGTSProcTrabField = null!;
    private SignatureType signatureField = null!;

    public S5503EvtFGTSProcTrab evtFGTSProcTrab
    {
        get => evtFGTSProcTrabField;
        set
        {
            evtFGTSProcTrabField = value;
            RaisePropertyChanged(nameof(evtFGTSProcTrab));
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
        => evtFGTSProcTrabField.Id = string.Format("ID{0}{1}{2}",
            (int)(evtFGTSProcTrabField?.ideEmpregador?.tpInsc ?? PersonalidadeJuridica.CNPJ),
            evtFGTSProcTrabField?.ideEmpregador?.NumeroInscricaoTag() ?? "00000000000000",
            eSocialTimeStampUtils.GetTimeStampIDForEvent());

    /// <exclude/>
    public override string ContribuinteCNPJ() => evtFGTSProcTrabField.ideEmpregador.nrInsc;

    /// <exclude/>
    public override string TagToSign => Evento.root;

    /// <exclude/>
    public override string TagId => nameof(evtFGTSProcTrab);

    /// <exclude/>
    public override bool EmptyURI => true;

    /// <exclude/>
    public override bool SignAsSHA256 => true;
}

/// <exclude />
public partial class S5503EvtFGTSProcTrab : ESocialBindableObject
{
    private S5503IdeEvento ideEventoField = null!;
    private Empregador ideEmpregadorField = null!;
    private S5503IdeProc ideProcField = null!;
    private S5503IdeTrabalhador ideTrabalhadorField = null!;
    private List<S5503InfoTrabFGTS> infoTrabFGTSField = new();
    private string idField = null!;

    public S5503IdeEvento ideEvento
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

    public S5503IdeProc ideProc
    {
        get => ideProcField;
        set
        {
            ideProcField = value;
            RaisePropertyChanged(nameof(ideProc));
        }
    }

    public S5503IdeTrabalhador ideTrabalhador
    {
        get => ideTrabalhadorField;
        set
        {
            ideTrabalhadorField = value;
            RaisePropertyChanged(nameof(ideTrabalhador));
        }
    }

    [XmlElement("infoTrabFGTS")]
    public List<S5503InfoTrabFGTS> infoTrabFGTS
    {
        get => infoTrabFGTSField;
        set
        {
            infoTrabFGTSField = value;
            RaisePropertyChanged(nameof(infoTrabFGTS));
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
public partial class S5503IdeEvento : ESocialBindableObject
{
    private string nrRecArqBaseField = null!;
    private string perApurField = null!;

    public string nrRecArqBase
    {
        get => nrRecArqBaseField;
        set
        {
            nrRecArqBaseField = value;
            RaisePropertyChanged(nameof(nrRecArqBase));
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
}

/// <exclude />
public partial class S5503IdeProc : ESocialBindableObject
{
    private S2500Origem origemField;
    private string nrProcTrabField = null!;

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
}

/// <exclude />
public partial class S5503IdeTrabalhador : ESocialBindableObject
{
    private string cpfTrabField = null!;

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
public partial class S5503InfoTrabFGTS : ESocialBindableObject
{
    private string matriculaField = null!;
    private string codCategField = null!;
    private string categOrigField = null!;
    private S5503InfoFGTSProcTrab infoFGTSProcTrabField = null!;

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

    public string categOrig
    {
        get => categOrigField;
        set
        {
            categOrigField = value;
            RaisePropertyChanged(nameof(categOrig));
        }
    }

    public bool ShouldSerializecategOrig() => !string.IsNullOrEmpty(categOrig);

    public S5503InfoFGTSProcTrab infoFGTSProcTrab
    {
        get => infoFGTSProcTrabField;
        set
        {
            infoFGTSProcTrabField = value;
            RaisePropertyChanged(nameof(infoFGTSProcTrab));
        }
    }
}

/// <exclude />
public partial class S5503InfoFGTSProcTrab : ESocialBindableObject
{
    private decimal totalFGTSField;
    private S5503IdeEstab ideEstabField = null!;

    public decimal totalFGTS
    {
        get => totalFGTSField;
        set
        {
            totalFGTSField = value;
            RaisePropertyChanged(nameof(totalFGTS));
        }
    }

    public S5503IdeEstab ideEstab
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
public partial class S5503IdeEstab : ESocialBindableObject
{
    private PersonalidadeJuridica tpInscField;
    private string nrInscField = null!;
    private List<S5503BasePerRef> basePerRefField = new();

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

    [XmlElement("basePerRef")]
    public List<S5503BasePerRef> basePerRef
    {
        get => basePerRefField;
        set
        {
            basePerRefField = value;
            RaisePropertyChanged(nameof(basePerRef));
        }
    }
}

/// <exclude />
public partial class S5503BasePerRef : ESocialBindableObject
{
    private string perRefField = null!;
    private string codCategField = null!;
    private S5503TpValorProcTrab tpValorProcTrabField;
    private decimal remFGTSProcTrabField;
    private decimal? dpsFGTSProcTrabField;
    private decimal? remFGTSSefipField;
    private decimal? dpsFGTSSefipField;
    private decimal? remFGTSDecAntField;
    private decimal? dpsFGTSDecAntField;

    public string perRef
    {
        get => perRefField;
        set
        {
            perRefField = value;
            RaisePropertyChanged(nameof(perRef));
        }
    }

    public string codCateg
    {
        get => codCategField;
        set
        {
            codCategField = value;
            RaisePropertyChanged(nameof(codCateg));
        }
    }

    public S5503TpValorProcTrab tpValorProcTrab
    {
        get => tpValorProcTrabField;
        set
        {
            tpValorProcTrabField = value;
            RaisePropertyChanged(nameof(tpValorProcTrab));
        }
    }

    public decimal remFGTSProcTrab
    {
        get => remFGTSProcTrabField;
        set
        {
            remFGTSProcTrabField = value;
            RaisePropertyChanged(nameof(remFGTSProcTrab));
        }
    }

    public decimal? dpsFGTSProcTrab
    {
        get => dpsFGTSProcTrabField;
        set
        {
            dpsFGTSProcTrabField = value;
            RaisePropertyChanged(nameof(dpsFGTSProcTrab));
        }
    }

    public bool ShouldSerializedpsFGTSProcTrab() => dpsFGTSProcTrab.HasValue;

    public decimal? remFGTSSefip
    {
        get => remFGTSSefipField;
        set
        {
            remFGTSSefipField = value;
            RaisePropertyChanged(nameof(remFGTSSefip));
        }
    }

    public bool ShouldSerializeremFGTSSefip() => remFGTSSefip.HasValue;

    public decimal? dpsFGTSSefip
    {
        get => dpsFGTSSefipField;
        set
        {
            dpsFGTSSefipField = value;
            RaisePropertyChanged(nameof(dpsFGTSSefip));
        }
    }

    public bool ShouldSerializedpsFGTSSefip() => dpsFGTSSefip.HasValue;

    public decimal? remFGTSDecAnt
    {
        get => remFGTSDecAntField;
        set
        {
            remFGTSDecAntField = value;
            RaisePropertyChanged(nameof(remFGTSDecAnt));
        }
    }

    public bool ShouldSerializeremFGTSDecAnt() => remFGTSDecAnt.HasValue;

    public decimal? dpsFGTSDecAnt
    {
        get => dpsFGTSDecAntField;
        set
        {
            dpsFGTSDecAntField = value;
            RaisePropertyChanged(nameof(dpsFGTSDecAnt));
        }
    }

    public bool ShouldSerializedpsFGTSDecAnt() => dpsFGTSDecAnt.HasValue;
}

public enum S5503TpValorProcTrab
{
    [XmlEnum("71")]
    [Description("FGTS origem processo trabalhista")]
    FgtsProcesso = 71,

    [XmlEnum("72")]
    [Description("FGTS origem processo trabalhista - Aprendiz/Contrato Verde e Amarelo")]
    FgtsProcessoAprendizVerdeAmarelo = 72,

    [XmlEnum("73")]
    [Description("FGTS origem processo trabalhista - Indenização compensatória do empregado doméstico")]
    IndenizacaoCompensatoriaDomestico = 73
}
