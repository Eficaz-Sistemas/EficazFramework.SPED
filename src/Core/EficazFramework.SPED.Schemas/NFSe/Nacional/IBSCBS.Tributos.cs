using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Informações de situação e classificação dos tributos IBS/CBS (`TCRTCInfoTributosSitClas`).
/// </summary>
[XmlType("TCRTCInfoTributosSitClas", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoTributosSitClas : NFSeNacionalBase
{
    private string? _CST;
    private string? _cClassTrib;
    private string? _cCredPres;
    private TCRTCInfoTributosTribRegular? _gTribRegular;
    private TCRTCInfoTributosDif? _gDif;

    [XmlElement("CST")]
    public string? CST
    {
        get => _CST;
        set { _CST = value; OnPropertyChanged(); }
    }

    [XmlElement("cClassTrib")]
    public string? cClassTrib
    {
        get => _cClassTrib;
        set { _cClassTrib = value; OnPropertyChanged(); }
    }

    [XmlElement("cCredPres")]
    public string? cCredPres
    {
        get => _cCredPres;
        set { _cCredPres = value; OnPropertyChanged(); }
    }

    [XmlElement("gTribRegular")]
    public TCRTCInfoTributosTribRegular? gTribRegular
    {
        get => _gTribRegular;
        set { _gTribRegular = value; OnPropertyChanged(); }
    }

    [XmlElement("gDif")]
    public TCRTCInfoTributosDif? gDif
    {
        get => _gDif;
        set { _gDif = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCInfoTributosTribRegular", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoTributosTribRegular : NFSeNacionalBase
{
    private string? _CSTReg;
    private string? _cClassTribReg;

    [XmlElement("CSTReg")]
    public string? CSTReg
    {
        get => _CSTReg;
        set { _CSTReg = value; OnPropertyChanged(); }
    }

    [XmlElement("cClassTribReg")]
    public string? cClassTribReg
    {
        get => _cClassTribReg;
        set { _cClassTribReg = value; OnPropertyChanged(); }
    }
}

[XmlType("TCRTCInfoTributosDif", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoTributosDif : NFSeNacionalBase
{
    private string? _pDifUF;
    private string? _pDifMun;
    private string? _pDifCBS;

    [XmlElement("pDifUF")]
    public string? pDifUF
    {
        get => _pDifUF;
        set { _pDifUF = value; OnPropertyChanged(); }
    }

    [XmlElement("pDifMun")]
    public string? pDifMun
    {
        get => _pDifMun;
        set { _pDifMun = value; OnPropertyChanged(); }
    }

    [XmlElement("pDifCBS")]
    public string? pDifCBS
    {
        get => _pDifCBS;
        set { _pDifCBS = value; OnPropertyChanged(); }
    }
}
