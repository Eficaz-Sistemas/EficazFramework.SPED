using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Lista genérica de documentos para reembolso/repasse (`TCRTCListaDoc`).
/// </summary>
[XmlType("TCRTCListaDoc", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCListaDoc : NFSeNacionalBase
{
    private TCRTCListaDocDFe? _dFeNacional;
    private TCRTCListaDocFiscalOutro? _docFiscalOutro;
    private TCRTCListaDocOutro? _docOutro;
    private TCRTCListaDocFornec? _fornec;
    private DateTime? _dtEmiDoc;
    private DateTime? _dtCompDoc;
    private string? _tpReeRepRes;
    private string? _xTpReeRepRes;
    private string? _vlrReeRepRes;

    [XmlElement("dFeNacional")]
    public TCRTCListaDocDFe? dFeNacional
    {
        get => _dFeNacional;
        set { _dFeNacional = value; OnPropertyChanged(); }
    }

    [XmlElement("docFiscalOutro")]
    public TCRTCListaDocFiscalOutro? docFiscalOutro
    {
        get => _docFiscalOutro;
        set { _docFiscalOutro = value; OnPropertyChanged(); }
    }

    [XmlElement("docOutro")]
    public TCRTCListaDocOutro? docOutro
    {
        get => _docOutro;
        set { _docOutro = value; OnPropertyChanged(); }
    }

    [XmlElement("fornec")]
    public TCRTCListaDocFornec? fornec
    {
        get => _fornec;
        set { _fornec = value; OnPropertyChanged(); }
    }

    [XmlElement("dtEmiDoc", DataType = "date")]
    public DateTime? dtEmiDoc
    {
        get => _dtEmiDoc;
        set { _dtEmiDoc = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializedtEmiDoc() => dtEmiDoc.HasValue;

    [XmlElement("dtCompDoc", DataType = "date")]
    public DateTime? dtCompDoc
    {
        get => _dtCompDoc;
        set { _dtCompDoc = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializedtCompDoc() => dtCompDoc.HasValue;

    [XmlElement("tpReeRepRes")]
    public string? tpReeRepRes
    {
        get => _tpReeRepRes;
        set { _tpReeRepRes = value; OnPropertyChanged(); }
    }

    [XmlElement("xTpReeRepRes")]
    public string? xTpReeRepRes
    {
        get => _xTpReeRepRes;
        set { _xTpReeRepRes = value; OnPropertyChanged(); }
    }

    [XmlElement("vlrReeRepRes")]
    public string? vlrReeRepRes
    {
        get => _vlrReeRepRes;
        set { _vlrReeRepRes = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Documento eletrônico no repositório nacional (`TCRTCListaDocDFe`).
/// </summary>
[XmlType("TCRTCListaDocDFe", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCListaDocDFe : NFSeNacionalBase
{
    private string? _tipoChaveDFe;
    private string? _xTipoChaveDFe;
    private string? _chaveDFe;

    [XmlElement("tipoChaveDFe")]
    public string? tipoChaveDFe
    {
        get => _tipoChaveDFe;
        set { _tipoChaveDFe = value; OnPropertyChanged(); }
    }

    [XmlElement("xTipoChaveDFe")]
    public string? xTipoChaveDFe
    {
        get => _xTipoChaveDFe;
        set { _xTipoChaveDFe = value; OnPropertyChanged(); }
    }

    [XmlElement("chaveDFe")]
    public string? chaveDFe
    {
        get => _chaveDFe;
        set { _chaveDFe = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Documento fiscal que não está no repositório nacional (`TCRTCListaDocFiscalOutro`).
/// </summary>
[XmlType("TCRTCListaDocFiscalOutro", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCListaDocFiscalOutro : NFSeNacionalBase
{
    private string? _cMunDocFiscal;
    private string? _nDocFiscal;
    private string? _xDocFiscal;

    [XmlElement("cMunDocFiscal")]
    public string? cMunDocFiscal
    {
        get => _cMunDocFiscal;
        set { _cMunDocFiscal = value; OnPropertyChanged(); }
    }

    [XmlElement("nDocFiscal")]
    public string? nDocFiscal
    {
        get => _nDocFiscal;
        set { _nDocFiscal = value; OnPropertyChanged(); }
    }

    [XmlElement("xDocFiscal")]
    public string? xDocFiscal
    {
        get => _xDocFiscal;
        set { _xDocFiscal = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Documento não fiscal (`TCRTCListaDocOutro`).
/// </summary>
[XmlType("TCRTCListaDocOutro", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCListaDocOutro : NFSeNacionalBase
{
    private string? _nDoc;
    private string? _xDoc;

    [XmlElement("nDoc")]
    public string? nDoc
    {
        get => _nDoc;
        set { _nDoc = value; OnPropertyChanged(); }
    }

    [XmlElement("xDoc")]
    public string? xDoc
    {
        get => _xDoc;
        set { _xDoc = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Fornecedor do documento referenciado (`TCRTCListaDocFornec`).
/// </summary>
[XmlType("TCRTCListaDocFornec", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCListaDocFornec : NFSeNacionalBase
{
    private string? _cNPJ;
    private string? _cPF;
    private string? _nIF;
    private string? _cNaoNIF;
    private string? _xNome;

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
}
