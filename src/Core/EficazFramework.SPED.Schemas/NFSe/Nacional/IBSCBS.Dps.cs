using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações declaradas referentes a IBS/CBS (`TotalIBsCbs`).
/// </summary>
[XmlType("TCRTCInfoIBSCBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TotalIBsCbs : NFSeNacionalBase
{
    private TCRTCInfoBensMoveis[]? _bensMoveis;
    private TCRTCInfoCondominios? _condominios;
    private string? _indFinal;
    private string? _cIndOp;
    private string? _tpOper;
    private TCInfoRefNFSe? _gRefNFSe;
    private string? _tpEnteGov;
    private TCRTCInfoImovel? _imovel;
    private TCRTCInfoValoresIBSCBS? _valores;

    [XmlElement("indFinal")]
    public string? indFinal
    {
        get => _indFinal;
        set { _indFinal = value; OnPropertyChanged(); }
    }

    [XmlElement("cIndOp")]
    public string? cIndOp
    {
        get => _cIndOp;
        set { _cIndOp = value; OnPropertyChanged(); }
    }

    [XmlElement("tpOper")]
    public string? tpOper
    {
        get => _tpOper;
        set { _tpOper = value; OnPropertyChanged(); }
    }

    [XmlElement("gRefNFSe")]
    public TCInfoRefNFSe? gRefNFSe
    {
        get => _gRefNFSe;
        set { _gRefNFSe = value; OnPropertyChanged(); }
    }

    [XmlElement("tpEnteGov")]
    public string? tpEnteGov
    {
        get => _tpEnteGov;
        set { _tpEnteGov = value; OnPropertyChanged(); }
    }

    [XmlElement("imovel")]
    public TCRTCInfoImovel? imovel
    {
        get => _imovel;
        set { _imovel = value; OnPropertyChanged(); }
    }

    [XmlElement("valores")]
    public TCRTCInfoValoresIBSCBS? valores
    {
        get => _valores;
        set { _valores = value; OnPropertyChanged(); }
    }

    /// <summary>Bens móveis objeto de locação (até 1000; v1.02).</summary>
    [XmlElement("bensMoveis")]
    public TCRTCInfoBensMoveis[]? bensMoveis
    {
        get => _bensMoveis;
        set { _bensMoveis = value; OnPropertyChanged(); }
    }

    /// <summary>Operações de condomínios - subitem 99.05 (v1.02).</summary>
    [XmlElement("condominios")]
    public TCRTCInfoCondominios? condominios
    {
        get => _condominios;
        set { _condominios = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Grupo de NFS-e referenciadas (`TCInfoRefNFSe`).
/// </summary>
[XmlType("TCInfoRefNFSe", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCInfoRefNFSe : NFSeNacionalBase
{
    private string[]? _refNFSe;

    [XmlElement("refNFSe")]
    public string[]? refNFSe
    {
        get => _refNFSe;
        set { _refNFSe = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Informações relativas ao destinatário do IBS/CBS (`TCRTCInfoDest`).
/// </summary>
[XmlType("TCRTCInfoDest", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoDest : NFSeNacionalBase
{
    private string? _cNPJ;
    private string? _cPF;
    private string? _nIF;
    private string? _cNaoNIF;
    private string? _xNome;
    private Endereco? _end;
    private string? _fone;
    private string? _email;

    [XmlElement("CNPJ")]
    public string? CNPJ
    {
        get => _cNPJ;
        set { _cNPJ = value; OnPropertyChanged(); }
    }

    [XmlElement("CPF")]
    public string? CPF
    {
        get => _cPF;
        set { _cPF = value; OnPropertyChanged(); }
    }

    [XmlElement("NIF")]
    public string? NIF
    {
        get => _nIF;
        set { _nIF = value; OnPropertyChanged(); }
    }

    [XmlElement("cNaoNIF")]
    public string? cNaoNIF
    {
        get => _cNaoNIF;
        set { _cNaoNIF = value; OnPropertyChanged(); }
    }

    [XmlElement("xNome")]
    public string? xNome
    {
        get => _xNome;
        set { _xNome = value; OnPropertyChanged(); }
    }

    [XmlElement("end")]
    public Endereco? end
    {
        get => _end;
        set { _end = value; OnPropertyChanged(); }
    }

    [XmlElement("fone")]
    public string? fone
    {
        get => _fone;
        set { _fone = value; OnPropertyChanged(); }
    }

    [XmlElement("email")]
    public string? email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Grupo de valores do IBS/CBS (`TCRTCInfoValoresIBSCBS`).
/// </summary>
[XmlType("TCRTCInfoValoresIBSCBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoValoresIBSCBS : NFSeNacionalBase
{
    private TCRTCInfoTribIBSCBS? _trib;

    [XmlElement("trib")]
    public TCRTCInfoTribIBSCBS? trib
    {
        get => _trib;
        set { _trib = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Grupo de tributos IBS/CBS (`TCRTCInfoTribIBSCBS`).
/// </summary>
[XmlType("TCRTCInfoTribIBSCBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoTribIBSCBS : NFSeNacionalBase
{
    private string? _CST;
    private string? _cClassTrib;
    private TCRTCInfoTributosSitClas? _gIBSCBS;

    [XmlElement("gIBSCBS")]
    public TCRTCInfoTributosSitClas? gIBSCBS
    {
        get => _gIBSCBS;
        set { _gIBSCBS = value; OnPropertyChanged(); }
    }


    /// <summary>Código de Situação Tributária do IBS e da CBS.</summary>
    [XmlElement("CST")]
    public string? CST
    {
        get => _CST;
        set { _CST = value; OnPropertyChanged(); }
    }

    /// <summary>Código de Classificação Tributária do IBS e da CBS.</summary>
    [XmlElement("cClassTrib")]
    public string? cClassTrib
    {
        get => _cClassTrib;
        set { _cClassTrib = value; OnPropertyChanged(); }
    }
}
