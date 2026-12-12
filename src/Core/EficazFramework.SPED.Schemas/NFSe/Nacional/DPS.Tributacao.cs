using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações de tributação (`InfoTributacao`).
/// </summary>
[XmlType("TCInfoTributacao", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InfoTributacao : NFSeNacionalBase
{
    private TributacaoMunicipal? _tribMun;
    private TributacaoFederal? _tribFed;
    private TributacaoTotal? _totTrib;

    [XmlElement("tribMun")]
    public TributacaoMunicipal? Municipais
    {
        get => _tribMun;
        set { _tribMun = value; OnPropertyChanged(); }
    }

    [XmlElement("tribFed")]
    public TributacaoFederal? tribFed
    {
        get => _tribFed;
        set { _tribFed = value; OnPropertyChanged(); }
    }

    [XmlElement("totTrib")]
    public TributacaoTotal? TotalTributos
    {
        get => _totTrib;
        set { _totTrib = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para tributação municipal (`TributacaoMunicipal`).
/// </summary>
[XmlType("TCTribMunicipal", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TributacaoMunicipal : NFSeNacionalBase
{
    private string? _tribISSQN;
    private string? _cPaisResult;
    private string? _tpImunidade;
    private TCExigSuspensa? _exigSusp;
    private TCBeneficioMunicipal? _bM;
    private string? _tpRetISSQN;
    private string? _pAliq;

    [XmlElement("tribISSQN")]
    public string? Issqn
    {
        get => _tribISSQN;
        set { _tribISSQN = value; OnPropertyChanged(); }
    }

    [XmlElement("cPaisResult")]
    public string? cPaisResult
    {
        get => _cPaisResult;
        set { _cPaisResult = value; OnPropertyChanged(); }
    }

    [XmlElement("tpImunidade")]
    public string? tpImunidade
    {
        get => _tpImunidade;
        set { _tpImunidade = value; OnPropertyChanged(); }
    }

    [XmlElement("exigSusp")]
    public TCExigSuspensa? exigSusp
    {
        get => _exigSusp;
        set { _exigSusp = value; OnPropertyChanged(); }
    }

    [XmlElement("BM")]
    public TCBeneficioMunicipal? BM
    {
        get => _bM;
        set { _bM = value; OnPropertyChanged(); }
    }

    [XmlElement("tpRetISSQN")]
    public string? TipoRetencao
    {
        get => _tpRetISSQN;
        set { _tpRetISSQN = value; OnPropertyChanged(); }
    }

    [XmlElement("pAliq")]
    public string? pAliq
    {
        get => _pAliq;
        set { _pAliq = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para benefício municipal (`TCBeneficioMunicipal`).
/// </summary>
[XmlType("TCBeneficioMunicipal", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCBeneficioMunicipal : NFSeNacionalBase
{
    private string? _nBM;
    private string? _vRedBCBM;
    private string? _pRedBCBM;

    [XmlElement("nBM")]
    public string? nBM
    {
        get => _nBM;
        set { _nBM = value; OnPropertyChanged(); }
    }

    [XmlElement("vRedBCBM")]
    public string? vRedBCBM
    {
        get => _vRedBCBM;
        set { _vRedBCBM = value; OnPropertyChanged(); }
    }

    [XmlElement("pRedBCBM")]
    public string? pRedBCBM
    {
        get => _pRedBCBM;
        set { _pRedBCBM = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para exigibilidade suspensa (`TCExigSuspensa`).
/// </summary>
[XmlType("TCExigSuspensa", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCExigSuspensa : NFSeNacionalBase
{
    private string? _tpSusp;
    private string? _nProcesso;

    [XmlElement("tpSusp")]
    public string? tpSusp
    {
        get => _tpSusp;
        set { _tpSusp = value; OnPropertyChanged(); }
    }

    [XmlElement("nProcesso")]
    public string? nProcesso
    {
        get => _nProcesso;
        set { _nProcesso = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para tributação federal (`TributacaoFederal`).
/// </summary>
[XmlType("TCTribFederal", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TributacaoFederal : NFSeNacionalBase
{
    private TributacaoFedPisCofins? _piscofins;
    private string? _vRetCP;
    private string? _vRetIRRF;
    private string? _vRetCSLL;

    [XmlElement("piscofins")]
    public TributacaoFedPisCofins? piscofins
    {
        get => _piscofins;
        set { _piscofins = value; OnPropertyChanged(); }
    }

    [XmlElement("vRetCP")]
    public string? vRetCP
    {
        get => _vRetCP;
        set { _vRetCP = value; OnPropertyChanged(); }
    }

    [XmlElement("vRetIRRF")]
    public string? vRetIRRF
    {
        get => _vRetIRRF;
        set { _vRetIRRF = value; OnPropertyChanged(); }
    }

    [XmlElement("vRetCSLL")]
    public string? vRetCSLL
    {
        get => _vRetCSLL;
        set { _vRetCSLL = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para informações do PIS/COFINS (`TributacaoFedPisCofins`).
/// </summary>
[XmlType("TCTribOutrosPisCofins", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TributacaoFedPisCofins : NFSeNacionalBase
{
    private string? _CST;
    private decimal? _vBCPisCofins;
    private decimal? _pAliqPis;
    private decimal? _pAliqCofins;
    private decimal? _vPis;
    private decimal? _vCofins;
    private string? _tpRetPisCofins;

    [XmlElement("CST")]
    public string? CST
    {
        get => _CST;
        set { _CST = value; OnPropertyChanged(); }
    }

    [XmlElement("vBCPisCofins")]
    public decimal? vBCPisCofins
    {
        get => _vBCPisCofins;
        set { _vBCPisCofins = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevBCPisCofins() => vBCPisCofins.HasValue;

    [XmlElement("pAliqPis")]
    public decimal? pAliqPis
    {
        get => _pAliqPis;
        set { _pAliqPis = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepAliqPis() => pAliqPis.HasValue;

    [XmlElement("pAliqCofins")]
    public decimal? pAliqCofins
    {
        get => _pAliqCofins;
        set { _pAliqCofins = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepAliqCofins() => pAliqCofins.HasValue;

    [XmlElement("vPis")]
    public decimal? vPis
    {
        get => _vPis;
        set { _vPis = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevPis() => vPis.HasValue;

    [XmlElement("vCofins")]
    public decimal? vCofins
    {
        get => _vCofins;
        set { _vCofins = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevCofins() => vCofins.HasValue;

    [XmlElement("tpRetPisCofins")]
    public string? tpRetPisCofins
    {
        get => _tpRetPisCofins;
        set { _tpRetPisCofins = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para total aproximado de tributos (`TributacaoTotal`).
/// </summary>
[XmlType("TCTribTotal", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TributacaoTotal : NFSeNacionalBase
{
    private TributacaoTotalMoeda? _vTotTrib;
    private TributacaoTotalPercentual? _pTotTrib;
    private string? _indTotTrib;
    private string? _pTotTribSN;

    [XmlElement("vTotTrib")]
    public TributacaoTotalMoeda? ValorTotalTributos
    {
        get => _vTotTrib;
        set { _vTotTrib = value; OnPropertyChanged(); }
    }

    [XmlElement("pTotTrib")]
    public TributacaoTotalPercentual? pTotTrib
    {
        get => _pTotTrib;
        set { _pTotTrib = value; OnPropertyChanged(); }
    }

    [XmlElement("indTotTrib")]
    public string? indTotTrib
    {
        get => _indTotTrib;
        set { _indTotTrib = value; OnPropertyChanged(); }
    }

    [XmlElement("pTotTribSN")]
    public string? pTotTribSN
    {
        get => _pTotTribSN;
        set { _pTotTribSN = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo para valores monetários totais dos tributos (`TributacaoTotalMoeda`).
/// </summary>
[XmlType("TCTribTotalMonet", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TributacaoTotalMoeda : NFSeNacionalBase
{
    private decimal? _vTotTribFed;
    private decimal? _vTotTribEst;
    private decimal? _vTotTribMun;

    [XmlElement("vTotTribFed")]
    public decimal? Federais
    {
        get => _vTotTribFed;
        set { _vTotTribFed = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeFederais() => Federais.HasValue;

    [XmlElement("vTotTribEst")]
    public decimal? Estaduais
    {
        get => _vTotTribEst;
        set { _vTotTribEst = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeEstaduais() => Estaduais.HasValue;

    [XmlElement("vTotTribMun")]
    public decimal? Municipais
    {
        get => _vTotTribMun;
        set { _vTotTribMun = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeMunicipais() => Municipais.HasValue;
}

/// <summary>
/// Tipo para valores percentuais totais dos tributos (`TributacaoTotalPercentual`).
/// </summary>
[XmlType("TCTribTotalPercent", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TributacaoTotalPercentual : NFSeNacionalBase
{
    private string? _pTotTribFed;
    private string? _pTotTribEst;
    private string? _pTotTribMun;

    [XmlElement("pTotTribFed")]
    public string? pTotTribFed
    {
        get => _pTotTribFed;
        set { _pTotTribFed = value; OnPropertyChanged(); }
    }

    [XmlElement("pTotTribEst")]
    public string? pTotTribEst
    {
        get => _pTotTribEst;
        set { _pTotTribEst = value; OnPropertyChanged(); }
    }

    [XmlElement("pTotTribMun")]
    public string? pTotTribMun
    {
        get => _pTotTribMun;
        set { _pTotTribMun = value; OnPropertyChanged(); }
    }
}
