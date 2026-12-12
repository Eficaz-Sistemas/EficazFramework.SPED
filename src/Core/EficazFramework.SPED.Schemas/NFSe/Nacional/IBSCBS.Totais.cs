using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Totalizadores CIBS (`TCRTCTotalCIBS`).
/// </summary>
[XmlType("TCRTCTotalCIBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalCIBS : NFSeNacionalBase
{
    private decimal? _vTotNF;
    private TCRTCTotalIBS? _gIBS;
    private TCRTCTotalCBS? _gCBS;
    private TCRTCTotalTribRegular? _gTribRegular;
    private TCRTCTotalTribCompraGov? _gTribCompraGov;

    [XmlElement("vTotNF")]
    public decimal? vTotNF
    {
        get => _vTotNF;
        set { _vTotNF = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevTotNF() => vTotNF.HasValue;

    [XmlElement("gIBS")]
    public TCRTCTotalIBS? gIBS
    {
        get => _gIBS;
        set { _gIBS = value; OnPropertyChanged(); }
    }

    [XmlElement("gCBS")]
    public TCRTCTotalCBS? gCBS
    {
        get => _gCBS;
        set { _gCBS = value; OnPropertyChanged(); }
    }

    [XmlElement("gTribRegular")]
    public TCRTCTotalTribRegular? gTribRegular
    {
        get => _gTribRegular;
        set { _gTribRegular = value; OnPropertyChanged(); }
    }

    [XmlElement("gTribCompraGov")]
    public TCRTCTotalTribCompraGov? gTribCompraGov
    {
        get => _gTribCompraGov;
        set { _gTribCompraGov = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCTotalIBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalIBS : NFSeNacionalBase
{
    private decimal? _vIBSTot;
    private TCRTCTotalIBSCredPres? _gIBSCredPres;
    private TCRTCTotalIBSUF? _gIBSUFTot;
    private TCRTCTotalIBSMun? _gIBSMunTot;

    [XmlElement("vIBSTot")]
    public decimal? vIBSTot
    {
        get => _vIBSTot;
        set { _vIBSTot = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevIBSTot() => vIBSTot.HasValue;

    [XmlElement("gIBSCredPres")]
    public TCRTCTotalIBSCredPres? gIBSCredPres
    {
        get => _gIBSCredPres;
        set { _gIBSCredPres = value; OnPropertyChanged(); }
    }

    [XmlElement("gIBSUFTot")]
    public TCRTCTotalIBSUF? gIBSUFTot
    {
        get => _gIBSUFTot;
        set { _gIBSUFTot = value; OnPropertyChanged(); }
    }

    [XmlElement("gIBSMunTot")]
    public TCRTCTotalIBSMun? gIBSMunTot
    {
        get => _gIBSMunTot;
        set { _gIBSMunTot = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCTotalIBSCredPres", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalIBSCredPres : NFSeNacionalBase
{
    private string? _pCredPresIBS;
    private string? _vCredPresIBS;

    [XmlElement("pCredPresIBS")]
    public string? pCredPresIBS
    {
        get => _pCredPresIBS;
        set { _pCredPresIBS = value; OnPropertyChanged(); }
    }

    [XmlElement("vCredPresIBS")]
    public string? vCredPresIBS
    {
        get => _vCredPresIBS;
        set { _vCredPresIBS = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCTotalIBSUF", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalIBSUF : NFSeNacionalBase
{
    private string? _vDifUF;
    private string? _vIBSUF;

    [XmlElement("vDifUF")]
    public string? vDifUF
    {
        get => _vDifUF;
        set { _vDifUF = value; OnPropertyChanged(); }
    }

    [XmlElement("vIBSUF")]
    public string? vIBSUF
    {
        get => _vIBSUF;
        set { _vIBSUF = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCTotalIBSMun", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalIBSMun : NFSeNacionalBase
{
    private string? _vDifMun;
    private string? _vIBSMun;

    [XmlElement("vDifMun")]
    public string? vDifMun
    {
        get => _vDifMun;
        set { _vDifMun = value; OnPropertyChanged(); }
    }

    [XmlElement("vIBSMun")]
    public string? vIBSMun
    {
        get => _vIBSMun;
        set { _vIBSMun = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCTotalCBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalCBS : NFSeNacionalBase
{
    private TCRTCTotalCBSCredPres? _gCBSCredPres;
    private string? _vDifCBS;
    private string? _vCBS;

    [XmlElement("gCBSCredPres")]
    public TCRTCTotalCBSCredPres? gCBSCredPres
    {
        get => _gCBSCredPres;
        set { _gCBSCredPres = value; OnPropertyChanged(); }
    }

    [XmlElement("vDifCBS")]
    public string? vDifCBS
    {
        get => _vDifCBS;
        set { _vDifCBS = value; OnPropertyChanged(); }
    }

    [XmlElement("vCBS")]
    public string? vCBS
    {
        get => _vCBS;
        set { _vCBS = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCTotalCBSCredPres", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalCBSCredPres : NFSeNacionalBase
{
    private string? _pCredPresCBS;
    private string? _vCredPresCBS;

    [XmlElement("pCredPresCBS")]
    public string? pCredPresCBS
    {
        get => _pCredPresCBS;
        set { _pCredPresCBS = value; OnPropertyChanged(); }
    }

    [XmlElement("vCredPresCBS")]
    public string? vCredPresCBS
    {
        get => _vCredPresCBS;
        set { _vCredPresCBS = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCTotalTribRegular", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalTribRegular : NFSeNacionalBase
{
    private string? _pAliqEfeRegIBSUF;
    private string? _vTribRegIBSUF;
    private string? _pAliqEfeRegIBSMun;
    private string? _vTribRegIBSMun;
    private string? _pAliqEfeRegCBS;
    private string? _vTribRegCBS;

    [XmlElement("pAliqEfeRegIBSUF")]
    public string? pAliqEfeRegIBSUF
    {
        get => _pAliqEfeRegIBSUF;
        set { _pAliqEfeRegIBSUF = value; OnPropertyChanged(); }
    }

    [XmlElement("vTribRegIBSUF")]
    public string? vTribRegIBSUF
    {
        get => _vTribRegIBSUF;
        set { _vTribRegIBSUF = value; OnPropertyChanged(); }
    }

    [XmlElement("pAliqEfeRegIBSMun")]
    public string? pAliqEfeRegIBSMun
    {
        get => _pAliqEfeRegIBSMun;
        set { _pAliqEfeRegIBSMun = value; OnPropertyChanged(); }
    }

    [XmlElement("vTribRegIBSMun")]
    public string? vTribRegIBSMun
    {
        get => _vTribRegIBSMun;
        set { _vTribRegIBSMun = value; OnPropertyChanged(); }
    }

    [XmlElement("pAliqEfeRegCBS")]
    public string? pAliqEfeRegCBS
    {
        get => _pAliqEfeRegCBS;
        set { _pAliqEfeRegCBS = value; OnPropertyChanged(); }
    }

    [XmlElement("vTribRegCBS")]
    public string? vTribRegCBS
    {
        get => _vTribRegCBS;
        set { _vTribRegCBS = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCTotalTribCompraGov", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCTotalTribCompraGov : NFSeNacionalBase
{
    private string? _pIBSUF;
    private string? _vIBSUF;
    private string? _pIBSMun;
    private string? _vIBSMun;
    private string? _pCBS;
    private string? _vCBS;

    [XmlElement("pIBSUF")]
    public string? pIBSUF
    {
        get => _pIBSUF;
        set { _pIBSUF = value; OnPropertyChanged(); }
    }

    [XmlElement("vIBSUF")]
    public string? vIBSUF
    {
        get => _vIBSUF;
        set { _vIBSUF = value; OnPropertyChanged(); }
    }

    [XmlElement("pIBSMun")]
    public string? pIBSMun
    {
        get => _pIBSMun;
        set { _pIBSMun = value; OnPropertyChanged(); }
    }

    [XmlElement("vIBSMun")]
    public string? vIBSMun
    {
        get => _vIBSMun;
        set { _vIBSMun = value; OnPropertyChanged(); }
    }

    [XmlElement("pCBS")]
    public string? pCBS
    {
        get => _pCBS;
        set { _pCBS = value; OnPropertyChanged(); }
    }

    [XmlElement("vCBS")]
    public string? vCBS
    {
        get => _vCBS;
        set { _vCBS = value; OnPropertyChanged(); }
    }
}
