using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Operações de condomínios - subitem 99.05 (v1.02).
/// </summary>
[XmlType("TCRTCInfoCondominios", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoCondominios : NFSeNacionalBase
{
    private DateTime? _dVencOrig;
    private TCRTCCobrancaCondominio[]? _gCobranca;
    private TCRTCDescontoCondominio[]? _gDesconto;


    /// <summary>Data de vencimento original das taxas e valores condominiais.</summary>
    [XmlElement("dVencOrig", DataType = "date")]
    public DateTime? dVencOrig
    {
        get => _dVencOrig;
        set { _dVencOrig = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializedVencOrig() => dVencOrig.HasValue;

    /// <summary>Cobranças das taxas e valores condominiais (1 a 20).</summary>
    [XmlElement("gCobranca")]
    public TCRTCCobrancaCondominio[]? gCobranca
    {
        get => _gCobranca;
        set { _gCobranca = value; OnPropertyChanged(); }
    }

    /// <summary>Descontos concedidos (até 10).</summary>
    [XmlElement("gDesconto")]
    public TCRTCDescontoCondominio[]? gDesconto
    {
        get => _gDesconto;
        set { _gDesconto = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Cobrança condominial (v1.02).
/// </summary>
[XmlType("TCRTCCobrancaCondominio", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCCobrancaCondominio : NFSeNacionalBase
{
    private string? _tpCobranca;
    private string? _xTpCobranca;
    private decimal? _vCobranca;
    private TCRTCDetCobrancaCondominio[]? _gDetCobranca;


    /// <summary>Tipo da cobrança (01 a 05 ou 99).</summary>
    [XmlElement("tpCobranca")]
    public string? tpCobranca
    {
        get => _tpCobranca;
        set { _tpCobranca = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição quando tpCobranca = 99.</summary>
    [XmlElement("xTpCobranca")]
    public string? xTpCobranca
    {
        get => _xTpCobranca;
        set { _xTpCobranca = value; OnPropertyChanged(); }
    }

    /// <summary>Valor da cobrança.</summary>
    [XmlElement("vCobranca")]
    public decimal? vCobranca
    {
        get => _vCobranca;
        set { _vCobranca = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevCobranca() => vCobranca.HasValue;

    /// <summary>Detalhamento da cobrança (até 20).</summary>
    [XmlElement("gDetCobranca")]
    public TCRTCDetCobrancaCondominio[]? gDetCobranca
    {
        get => _gDetCobranca;
        set { _gDetCobranca = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Detalhamento da cobrança condominial (v1.02).
/// </summary>
[XmlType("TCRTCDetCobrancaCondominio", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCDetCobrancaCondominio : NFSeNacionalBase
{
    private string? _tpDetCobranca;
    private string? _xTpDetCobranca;
    private decimal? _vDetCobranca;


    /// <summary>Tipo de detalhamento (001 a 036 ou 999).</summary>
    [XmlElement("tpDetCobranca")]
    public string? tpDetCobranca
    {
        get => _tpDetCobranca;
        set { _tpDetCobranca = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição quando tpDetCobranca = 999.</summary>
    [XmlElement("xTpDetCobranca")]
    public string? xTpDetCobranca
    {
        get => _xTpDetCobranca;
        set { _xTpDetCobranca = value; OnPropertyChanged(); }
    }

    /// <summary>Valor detalhado que compõe vCobranca.</summary>
    [XmlElement("vDetCobranca")]
    public decimal? vDetCobranca
    {
        get => _vDetCobranca;
        set { _vDetCobranca = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDetCobranca() => vDetCobranca.HasValue;
}

/// <summary>
/// Desconto condominial (v1.02).
/// </summary>
[XmlType("TCRTCDescontoCondominio", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCDescontoCondominio : NFSeNacionalBase
{
    private string? _tpDesconto;
    private string? _xTpDesconto;
    private decimal? _vDesconto;


    /// <summary>Tipo do desconto (1 - incondicionado; 2 - condicionado).</summary>
    [XmlElement("tpDesconto")]
    public string? tpDesconto
    {
        get => _tpDesconto;
        set { _tpDesconto = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do desconto.</summary>
    [XmlElement("xTpDesconto")]
    public string? xTpDesconto
    {
        get => _xTpDesconto;
        set { _xTpDesconto = value; OnPropertyChanged(); }
    }

    /// <summary>Valor do desconto.</summary>
    [XmlElement("vDesconto")]
    public decimal? vDesconto
    {
        get => _vDesconto;
        set { _vDesconto = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDesconto() => vDesconto.HasValue;
}
