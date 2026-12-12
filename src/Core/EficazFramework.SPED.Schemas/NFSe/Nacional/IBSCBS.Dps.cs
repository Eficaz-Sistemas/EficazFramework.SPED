using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações declaradas referentes a IBS/CBS (`TotalIBsCbs`).
/// </summary>
[XmlType("TCRTCInfoIBSCBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TotalIBsCbs : NFSeNacionalBase
{
    private string? _finNFSe;
    private string? _indFinal;
    private string? _cIndOp;
    private string? _tpOper;
    private TCInfoRefNFSe? _gRefNFSe;
    private string? _tpEnteGov;
    private string? _indDest;
    private TCRTCInfoDest? _dest;
    private TCRTCInfoImovel? _imovel;
    private TCRTCInfoValoresIBSCBS? _valores;

    [XmlElement("finNFSe")]
    public string? finNFSe
    {
        get => _finNFSe;
        set { _finNFSe = value; OnPropertyChanged(); }
    }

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

    [XmlElement("indDest")]
    public string? indDest
    {
        get => _indDest;
        set { _indDest = value; OnPropertyChanged(); }
    }

    [XmlElement("dest")]
    public TCRTCInfoDest? dest
    {
        get => _dest;
        set { _dest = value; OnPropertyChanged(); }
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
    private TCRTCInfoReeRepRes? _gReeRepRes;
    private TCRTCInfoTributosIBSCBS? _trib;

    [XmlElement("gReeRepRes")]
    public TCRTCInfoReeRepRes? gReeRepRes
    {
        get => _gReeRepRes;
        set { _gReeRepRes = value; OnPropertyChanged(); }
    }

    [XmlElement("trib")]
    public TCRTCInfoTributosIBSCBS? trib
    {
        get => _trib;
        set { _trib = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Grupo de documentos referenciados em reembolso/repasse/ressarcimento (`TCRTCInfoReeRepRes`).
/// </summary>
[XmlType("TCRTCInfoReeRepRes", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoReeRepRes : NFSeNacionalBase
{
    private TCRTCListaDoc[]? _documentos;

    [XmlElement("documentos")]
    public TCRTCListaDoc[]? documentos
    {
        get => _documentos;
        set { _documentos = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Grupo de tributos IBS/CBS (`TCRTCInfoTributosIBSCBS`).
/// </summary>
[XmlType("TCRTCInfoTributosIBSCBS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoTributosIBSCBS : NFSeNacionalBase
{
    private TCRTCInfoTributosSitClas? _gIBSCBS;

    [XmlElement("gIBSCBS")]
    public TCRTCInfoTributosSitClas? gIBSCBS
    {
        get => _gIBSCBS;
        set { _gIBSCBS = value; OnPropertyChanged(); }
    }
}
