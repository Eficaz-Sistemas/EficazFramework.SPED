using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações de dedução/redução (`DeducoesReducoes`).
/// </summary>
[XmlType("TCInfoDedRed", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class DeducoesReducoes : NFSeNacionalBase
{
    private decimal? _pDR;
    private decimal? _vDR;
    private TCListaDocDedRed? _documentos;

    [XmlElement("pDR")]
    public decimal? pDR
    {
        get => _pDR;
        set { _pDR = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepDR() => pDR.HasValue;

    [XmlElement("vDR")]
    public decimal? vDR
    {
        get => _vDR;
        set { _vDR = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDR() => vDR.HasValue;

    [XmlElement("documentos")]
    public TCListaDocDedRed? documentos
    {
        get => _documentos;
        set { _documentos = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Lista de documentos usados para dedução/redução (`TCListaDocDedRed`).
/// </summary>
[XmlType("TCListaDocDedRed", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCListaDocDedRed : NFSeNacionalBase
{
    private TCDocDedRed[]? _docDedRed;

    [XmlElement("docDedRed")]
    public TCDocDedRed[]? docDedRed
    {
        get => _docDedRed;
        set { _docDedRed = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Documento usado para dedução/redução (`TCDocDedRed`).
/// </summary>
[XmlType("TCDocDedRed", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCDocDedRed : NFSeNacionalBase
{
    private string? _chNFSe;
    private string? _chNFe;
    private TCDocOutNFSe? _nFSeMun;
    private TCDocNFNFS? _nFNFS;
    private int? _nDocFisc;
    private string? _nDoc;
    private string? _tpDedRed;
    private string? _xDescOutDed;
    private DateTime? _dtEmiDoc;
    private decimal? _vDedutivelRedutivel;
    private decimal? _vDeducaoReducao;
    private InfoDpsTomadorOuIntermediario? _fornec;

    [XmlElement("chNFSe")]
    public string? chNFSe
    {
        get => _chNFSe;
        set { _chNFSe = value; OnPropertyChanged(); }
    }

    [XmlElement("chNFe")]
    public string? chNFe
    {
        get => _chNFe;
        set { _chNFe = value; OnPropertyChanged(); }
    }

    [XmlElement("NFSeMun")]
    public TCDocOutNFSe? NFSeMun
    {
        get => _nFSeMun;
        set { _nFSeMun = value; OnPropertyChanged(); }
    }

    [XmlElement("NFNFS")]
    public TCDocNFNFS? NFNFS
    {
        get => _nFNFS;
        set { _nFNFS = value; OnPropertyChanged(); }
    }

    [XmlElement("nDocFisc")]
    public int? nDocFisc
    {
        get => _nDocFisc;
        set { _nDocFisc = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializenDocFisc() => nDocFisc.HasValue;

    [XmlElement("nDoc")]
    public string? nDoc
    {
        get => _nDoc;
        set { _nDoc = value; OnPropertyChanged(); }
    }

    [XmlElement("tpDedRed")]
    public string? tpDedRed
    {
        get => _tpDedRed;
        set { _tpDedRed = value; OnPropertyChanged(); }
    }

    [XmlElement("xDescOutDed")]
    public string? xDescOutDed
    {
        get => _xDescOutDed;
        set { _xDescOutDed = value; OnPropertyChanged(); }
    }

    [XmlElement("dtEmiDoc", DataType = "date")]
    public DateTime? dtEmiDoc
    {
        get => _dtEmiDoc;
        set { _dtEmiDoc = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializedtEmiDoc() => dtEmiDoc.HasValue;

    [XmlElement("vDedutivelRedutivel")]
    public decimal? vDedutivelRedutivel
    {
        get => _vDedutivelRedutivel;
        set { _vDedutivelRedutivel = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDedutivelRedutivel() => vDedutivelRedutivel.HasValue;

    [XmlElement("vDeducaoReducao")]
    public decimal? vDeducaoReducao
    {
        get => _vDeducaoReducao;
        set { _vDeducaoReducao = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDeducaoReducao() => vDeducaoReducao.HasValue;

    [XmlElement("fornec")]
    public InfoDpsTomadorOuIntermediario? fornec
    {
        get => _fornec;
        set { _fornec = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Grupo de informações de outras NFS-e (prévia municipal) (`TCDocOutNFSe`).
/// </summary>
[XmlType("TCDocOutNFSe", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCDocOutNFSe : NFSeNacionalBase
{
    private string? _cMunNFSeMun;
    private string? _nNFSeMun;
    private string? _cVerifNFSeMun;

    [XmlElement("cMunNFSeMun")]
    public string? cMunNFSeMun
    {
        get => _cMunNFSeMun;
        set { _cMunNFSeMun = value; OnPropertyChanged(); }
    }

    [XmlElement("nNFSeMun")]
    public string? nNFSeMun
    {
        get => _nNFSeMun;
        set { _nNFSeMun = value; OnPropertyChanged(); }
    }

    [XmlElement("cVerifNFSeMun")]
    public string? cVerifNFSeMun
    {
        get => _cVerifNFSeMun;
        set { _cVerifNFSeMun = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Grupo de informações de NF ou NFS (modelo não eletrônico) (`TCDocNFNFS`).
/// </summary>
[XmlType("TCDocNFNFS", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCDocNFNFS : NFSeNacionalBase
{
    private string? _nNFS;
    private string? _modNFS;
    private string? _serieNFS;

    [XmlElement("nNFS")]
    public string? nNFS
    {
        get => _nNFS;
        set { _nNFS = value; OnPropertyChanged(); }
    }

    [XmlElement("modNFS")]
    public string? modNFS
    {
        get => _modNFS;
        set { _modNFS = value; OnPropertyChanged(); }
    }

    [XmlElement("serieNFS")]
    public string? serieNFS
    {
        get => _serieNFS;
        set { _serieNFS = value; OnPropertyChanged(); }
    }
}
