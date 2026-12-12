using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Operações relacionadas a bens imóveis, exceto obras (v1.02).
/// </summary>
[XmlType("TCRTCInfoImovel", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoImovel : NFSeNacionalBase
{
    private string? _cMun;
    private TCRTCLocacaoImovel? _gLocacao;
    private TCRTCUnidadesImobiliarias[]? _gUnidImob;


    /// <summary>Código do município do endereço do imóvel (tabela do IBGE).</summary>
    [XmlElement("cMun")]
    public string? cMun
    {
        get => _cMun;
        set { _cMun = value; OnPropertyChanged(); }
    }

    /// <summary>Operações de locação, cessão onerosa ou arrendamento de bens imóveis.</summary>
    [XmlElement("gLocacao")]
    public TCRTCLocacaoImovel? gLocacao
    {
        get => _gLocacao;
        set { _gLocacao = value; OnPropertyChanged(); }
    }

    /// <summary>Unidades imobiliárias objeto da operação (1 a 99).</summary>
    [XmlElement("gUnidImob")]
    public TCRTCUnidadesImobiliarias[]? gUnidImob
    {
        get => _gUnidImob;
        set { _gUnidImob = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Endereço do imóvel (v1.02).
/// </summary>
[XmlType("TCEnderImovel", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCEnderImovel : NFSeNacionalBase
{
    private string? _CEP;
    private string? _xLgr;
    private string? _nro;
    private string? _xCpl;
    private string? _xBairro;


    /// <summary>CEP do imóvel.</summary>
    [XmlElement("CEP")]
    public string? CEP
    {
        get => _CEP;
        set { _CEP = value; OnPropertyChanged(); }
    }

    /// <summary>Logradouro do imóvel.</summary>
    [XmlElement("xLgr")]
    public string? xLgr
    {
        get => _xLgr;
        set { _xLgr = value; OnPropertyChanged(); }
    }

    /// <summary>Número no logradouro.</summary>
    [XmlElement("nro")]
    public string? nro
    {
        get => _nro;
        set { _nro = value; OnPropertyChanged(); }
    }

    /// <summary>Complemento.</summary>
    [XmlElement("xCpl")]
    public string? xCpl
    {
        get => _xCpl;
        set { _xCpl = value; OnPropertyChanged(); }
    }

    /// <summary>Bairro.</summary>
    [XmlElement("xBairro")]
    public string? xBairro
    {
        get => _xBairro;
        set { _xBairro = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Locação, cessão onerosa ou arrendamento de bens imóveis (v1.02).
/// </summary>
[XmlType("TCRTCLocacaoImovel", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCLocacaoImovel : NFSeNacionalBase
{
    private decimal? _pCopropriedade;
    private decimal? _vTotOper;
    private decimal? _vDescIncondTot;
    private decimal? _vDescCondTot;
    private DateTime? _dVencOrig;


    /// <summary>Percentual de copropriedade (100 quando houver um único locador/cedente/arrendador).</summary>
    [XmlElement("pCopropriedade")]
    public decimal? pCopropriedade
    {
        get => _pCopropriedade;
        set { _pCopropriedade = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepCopropriedade() => pCopropriedade.HasValue;

    /// <summary>Valor total da operação com bem imóvel (não o valor proporcional do coproprietário).</summary>
    [XmlElement("vTotOper")]
    public decimal? vTotOper
    {
        get => _vTotOper;
        set { _vTotOper = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevTotOper() => vTotOper.HasValue;

    /// <summary>Valor total do desconto incondicionado.</summary>
    [XmlElement("vDescIncondTot")]
    public decimal? vDescIncondTot
    {
        get => _vDescIncondTot;
        set { _vDescIncondTot = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDescIncondTot() => vDescIncondTot.HasValue;

    /// <summary>Valor total do desconto condicionado.</summary>
    [XmlElement("vDescCondTot")]
    public decimal? vDescCondTot
    {
        get => _vDescCondTot;
        set { _vDescCondTot = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDescCondTot() => vDescCondTot.HasValue;

    /// <summary>Data de vencimento original do aluguel, renda ou equivalente.</summary>
    [XmlElement("dVencOrig", DataType = "date")]
    public DateTime? dVencOrig
    {
        get => _dVencOrig;
        set { _dVencOrig = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializedVencOrig() => dVencOrig.HasValue;
}

/// <summary>
/// Unidade imobiliária objeto da operação (v1.02).
/// </summary>
[XmlType("TCRTCUnidadesImobiliarias", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCUnidadesImobiliarias : NFSeNacionalBase
{
    private string? _inscImobFisc;
    private string? _cCIB;
    private TCEnderImovel? _end;
    private TCRTCValoresBCImoveis[]? _gAjusteBCLocImoveis;


    /// <summary>Inscrição imobiliária fiscal.</summary>
    [XmlElement("inscImobFisc")]
    public string? inscImobFisc
    {
        get => _inscImobFisc;
        set { _inscImobFisc = value; OnPropertyChanged(); }
    }

    /// <summary>Código do Cadastro Imobiliário Brasileiro (CIB); alternativo a end.</summary>
    [XmlElement("cCIB")]
    public string? cCIB
    {
        get => _cCIB;
        set { _cCIB = value; OnPropertyChanged(); }
    }

    /// <summary>Endereço do imóvel; alternativo a cCIB.</summary>
    [XmlElement("end")]
    public TCEnderImovel? end
    {
        get => _end;
        set { _end = value; OnPropertyChanged(); }
    }

    /// <summary>Ajustes (deduções/reduções) da base de cálculo do IBS/CBS na locação de imóveis (até 10).</summary>
    [XmlElement("gAjusteBCLocImoveis")]
    public TCRTCValoresBCImoveis[]? gAjusteBCLocImoveis
    {
        get => _gAjusteBCLocImoveis;
        set { _gAjusteBCLocImoveis = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Ajuste da base de cálculo do IBS/CBS em operações com imóveis (v1.02).
/// </summary>
[XmlType("TCRTCValoresBCImoveis", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCValoresBCImoveis : NFSeNacionalBase
{
    private string? _tpAjusteBCLocImoveis;
    private string? _xTpAjusteBCLocImoveis;
    private decimal? _vAjusteBCLocImoveis;


    /// <summary>Tipo de parcela não integrante da base de cálculo (01, 02, 03, 04 ou 99).</summary>
    [XmlElement("tpAjusteBCLocImoveis")]
    public string? tpAjusteBCLocImoveis
    {
        get => _tpAjusteBCLocImoveis;
        set { _tpAjusteBCLocImoveis = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição quando tpAjusteBCLocImoveis = 99.</summary>
    [XmlElement("xTpAjusteBCLocImoveis")]
    public string? xTpAjusteBCLocImoveis
    {
        get => _xTpAjusteBCLocImoveis;
        set { _xTpAjusteBCLocImoveis = value; OnPropertyChanged(); }
    }

    /// <summary>Valor da parcela não integrante da base de cálculo.</summary>
    [XmlElement("vAjusteBCLocImoveis")]
    public decimal? vAjusteBCLocImoveis
    {
        get => _vAjusteBCLocImoveis;
        set { _vAjusteBCLocImoveis = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevAjusteBCLocImoveis() => vAjusteBCLocImoveis.HasValue;
}

/// <summary>
/// Bem móvel objeto de locação (v1.02).
/// </summary>
[XmlType("TCRTCInfoBensMoveis", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoBensMoveis : NFSeNacionalBase
{
    private string? _cNCMBemMovel;
    private string? _xNCMBemMovel;
    private int? _qtdNCMBemMovel;


    /// <summary>NCM do bem móvel objeto da locação.</summary>
    [XmlElement("cNCMBemMovel")]
    public string? cNCMBemMovel
    {
        get => _cNCMBemMovel;
        set { _cNCMBemMovel = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do bem móvel.</summary>
    [XmlElement("xNCMBemMovel")]
    public string? xNCMBemMovel
    {
        get => _xNCMBemMovel;
        set { _xNCMBemMovel = value; OnPropertyChanged(); }
    }

    /// <summary>Quantidade do bem móvel.</summary>
    [XmlElement("qtdNCMBemMovel")]
    public int? qtdNCMBemMovel
    {
        get => _qtdNCMBemMovel;
        set { _qtdNCMBemMovel = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeqtdNCMBemMovel() => qtdNCMBemMovel.HasValue;
}
