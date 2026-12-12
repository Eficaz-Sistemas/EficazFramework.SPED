using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo dos valores da NFS-e (`Valores`).
/// </summary>
[XmlType("TCValoresNFSe", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class Valores : NFSeNacionalBase
{
    private decimal? _vCalcAjusteBCISSQN;
    private string? _tpBM;
    private decimal? _vCalcBM;
    private decimal? _vBC;
    private decimal? _pAliqAplic;
    private decimal? _vISSQN;
    private decimal? _vTotalRet;
    private decimal? _vLiq;

    /// <summary>
    /// Valor monetário (R$) de dedução/redução da base de cálculo (BC) do ISSQN - opcional.
    /// </summary>
    [XmlElement("vCalcAjusteBCISSQN")]
    public decimal? vCalcAjusteBCISSQN
    {
        get => _vCalcAjusteBCISSQN;
        set { _vCalcAjusteBCISSQN = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevCalcAjusteBCISSQN() => vCalcAjusteBCISSQN.HasValue;

    /// <summary>
    /// Tipo Benefício Municipal (BM) - opcional.
    /// </summary>
    [XmlElement("tpBM")]
    public string? tpBM
    {
        get => _tpBM;
        set { _tpBM = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Valor monetário do percentual de redução da base de cálculo (BC) do ISSQN devido a um benefício municipal (BM) - opcional.
    /// </summary>
    [XmlElement("vCalcBM")]
    public decimal? vCalcBM
    {
        get => _vCalcBM;
        set { _vCalcBM = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevCalcBM() => vCalcBM.HasValue;

    /// <summary>
    /// Valor da Base de Cálculo do ISSQN (R$) - opcional.
    /// </summary>
    [XmlElement("vBC")]
    public decimal? IssqnBaseCalculo
    {
        get => _vBC;
        set { _vBC = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeIssqnBaseCalculo() => IssqnBaseCalculo.HasValue;

    /// <summary>
    /// Alíquota aplicada sobre a base de cálculo para apuração do ISSQN - opcional.
    /// </summary>
    [XmlElement("pAliqAplic")]
    public decimal? IssqnAliquota
    {
        get => _pAliqAplic;
        set { _pAliqAplic = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeIssqnAliquota() => IssqnAliquota.HasValue;

    /// <summary>
    /// Valor do ISSQN (R$) - opcional.
    /// </summary>
    [XmlElement("vISSQN")]
    public decimal? IssqnValor
    {
        get => _vISSQN;
        set { _vISSQN = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeIssqnValor() => IssqnValor.HasValue;

    /// <summary>
    /// Valor total de retenções - opcional.
    /// </summary>
    [XmlElement("vTotalRet")]
    public decimal? ValorTotalRetencoes
    {
        get => _vTotalRet;
        set { _vTotalRet = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeValorTotalRetencoes() => ValorTotalRetencoes.HasValue;

    /// <summary>
    /// Valor líquido = Valor do serviço - Desconto condicionado - Desconto incondicionado - Valores retidos.
    /// </summary>
    [XmlElement("vLiq")]
    public decimal? ValorTotalLiquido
    {
        get => _vLiq;
        set { _vLiq = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeValorTotalLiquido() => ValorTotalLiquido.HasValue;
}
