using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo IBSCBS (IbsCbs).
/// </summary>
[XmlType("TCRTCIBSCBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class IbsCbs : NFSeNacionalBase
{
    private string? _cLocalidadeIncid;
    private string? _xLocalidadeIncid;
    private string? _pRedutor;
    private TCRTCValoresIBSCBS? _valores;
    private TCRTCTotalCIBS? _totCIBS;

    [XmlElement("cLocalidadeIncid")]
    public string? cLocalidadeIncid
    {
        get => _cLocalidadeIncid;
        set { _cLocalidadeIncid = value; OnPropertyChanged(); }
    }

    [XmlElement("xLocalidadeIncid")]
    public string? xLocalidadeIncid
    {
        get => _xLocalidadeIncid;
        set { _xLocalidadeIncid = value; OnPropertyChanged(); }
    }

    [XmlElement("pRedutor")]
    public string? pRedutor
    {
        get => _pRedutor;
        set { _pRedutor = value; OnPropertyChanged(); }
    }

    [XmlElement("valores")]
    public TCRTCValoresIBSCBS? valores
    {
        get => _valores;
        set { _valores = value; OnPropertyChanged(); }
    }

    [XmlElement("totCIBS")]
    public TCRTCTotalCIBS? totCIBS
    {
        get => _totCIBS;
        set { _totCIBS = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Valores brutos IBSCBS (TCRTCValoresIBSCBS).
/// </summary>
[XmlType("TCRTCValoresIBSCBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCValoresIBSCBS : NFSeNacionalBase
{
    private decimal? _vCalcAjusteBCLocImoveis;
    private decimal? _vBC;
    private decimal? _vCalcAjusteBCIBSCBS;
    private TCRTCValoresIBSCBSUF? _uf;
    private TCRTCValoresIBSCBSMun? _mun;
    private TCRTCValoresIBSCBSFed? _fed;

    [XmlElement("vBC")]
    public decimal? vBC
    {
        get => _vBC;
        set { _vBC = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevBC() => vBC.HasValue;

    [XmlElement("vCalcAjusteBCIBSCBS")]
    public decimal? vCalcAjusteBCIBSCBS
    {
        get => _vCalcAjusteBCIBSCBS;
        set { _vCalcAjusteBCIBSCBS = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevCalcAjusteBCIBSCBS() => vCalcAjusteBCIBSCBS.HasValue;

    [XmlElement("uf")]
    public TCRTCValoresIBSCBSUF? uf
    {
        get => _uf;
        set { _uf = value; OnPropertyChanged(); }
    }

    [XmlElement("mun")]
    public TCRTCValoresIBSCBSMun? mun
    {
        get => _mun;
        set { _mun = value; OnPropertyChanged(); }
    }

    [XmlElement("fed")]
    public TCRTCValoresIBSCBSFed? fed
    {
        get => _fed;
        set { _fed = value; OnPropertyChanged(); }
    }


    /// <summary>Total dos ajustes da base de cálculo do IBS/CBS em locação, cessão onerosa ou arrendamento de imóveis (subitem 99.03; v1.02).</summary>
    [XmlElement("vCalcAjusteBCLocImoveis")]
    public decimal? vCalcAjusteBCLocImoveis
    {
        get => _vCalcAjusteBCLocImoveis;
        set { _vCalcAjusteBCLocImoveis = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevCalcAjusteBCLocImoveis() => vCalcAjusteBCLocImoveis.HasValue;
}

[XmlType("TCRTCValoresIBSCBSUF", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCValoresIBSCBSUF : NFSeNacionalBase
{
    private decimal? _pIBSUF;
    private decimal? _pRedAliqUF;
    private decimal? _pAliqEfetUF;

    [XmlElement("pIBSUF")]
    public decimal? pIBSUF
    {
        get => _pIBSUF;
        set { _pIBSUF = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepIBSUF() => pIBSUF.HasValue;

    [XmlElement("pRedAliqUF")]
    public decimal? pRedAliqUF
    {
        get => _pRedAliqUF;
        set { _pRedAliqUF = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepRedAliqUF() => pRedAliqUF.HasValue;

    [XmlElement("pAliqEfetUF")]
    public decimal? pAliqEfetUF
    {
        get => _pAliqEfetUF;
        set { _pAliqEfetUF = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepAliqEfetUF() => pAliqEfetUF.HasValue;
}

[XmlType("TCRTCValoresIBSCBSMun", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCValoresIBSCBSMun : NFSeNacionalBase
{
    private decimal? _pIBSMun;
    private decimal? _pRedAliqMun;
    private decimal? _pAliqEfetMun;

    [XmlElement("pIBSMun")]
    public decimal? pIBSMun
    {
        get => _pIBSMun;
        set { _pIBSMun = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepIBSMun() => pIBSMun.HasValue;

    [XmlElement("pRedAliqMun")]
    public decimal? pRedAliqMun
    {
        get => _pRedAliqMun;
        set { _pRedAliqMun = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepRedAliqMun() => pRedAliqMun.HasValue;

    [XmlElement("pAliqEfetMun")]
    public decimal? pAliqEfetMun
    {
        get => _pAliqEfetMun;
        set { _pAliqEfetMun = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepAliqEfetMun() => pAliqEfetMun.HasValue;
}

[XmlType("TCRTCValoresIBSCBSFed", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCValoresIBSCBSFed : NFSeNacionalBase
{
    private decimal? _pCBS;
    private decimal? _pRedAliqCBS;
    private decimal? _pAliqEfetCBS;

    [XmlElement("pCBS")]
    public decimal? pCBS
    {
        get => _pCBS;
        set { _pCBS = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepCBS() => pCBS.HasValue;

    [XmlElement("pRedAliqCBS")]
    public decimal? pRedAliqCBS
    {
        get => _pRedAliqCBS;
        set { _pRedAliqCBS = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepRedAliqCBS() => pRedAliqCBS.HasValue;

    [XmlElement("pAliqEfetCBS")]
    public decimal? pAliqEfetCBS
    {
        get => _pAliqEfetCBS;
        set { _pAliqEfetCBS = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepAliqEfetCBS() => pAliqEfetCBS.HasValue;
}
