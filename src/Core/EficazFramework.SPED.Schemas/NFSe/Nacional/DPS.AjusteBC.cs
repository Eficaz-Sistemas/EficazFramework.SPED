using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Informações de ajuste (dedução/redução) das bases de cálculo (v1.02; substitui vDedRed).
/// </summary>
[XmlType("TCInfoAjusteBC", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class AjusteBaseCalculo : NFSeNacionalBase
{
    private decimal? _pAjusteBCISSQN;
    private decimal? _vAjusteBCISSQN;
    private TCListaDocAjusteBC? _documentos;
    private decimal? _vAjusteBCIBSCBSComExt;


    /// <summary>Percentual padrão para ajuste (dedução/redução) da base de cálculo do ISSQN.</summary>
    [XmlElement("pAjusteBCISSQN")]
    public decimal? pAjusteBCISSQN
    {
        get => _pAjusteBCISSQN;
        set { _pAjusteBCISSQN = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializepAjusteBCISSQN() => pAjusteBCISSQN.HasValue;

    /// <summary>Valor monetário padrão para ajuste da base de cálculo do ISSQN.</summary>
    [XmlElement("vAjusteBCISSQN")]
    public decimal? vAjusteBCISSQN
    {
        get => _vAjusteBCISSQN;
        set { _vAjusteBCISSQN = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevAjusteBCISSQN() => vAjusteBCISSQN.HasValue;

    /// <summary>Documentos utilizados para ajuste dos valores de base de cálculo (ISSQN e/ou IBS/CBS).</summary>
    [XmlElement("documentos")]
    public TCListaDocAjusteBC? documentos
    {
        get => _documentos;
        set { _documentos = value; OnPropertyChanged(); }
    }

    /// <summary>Valor de ajuste da base de cálculo do IBS/CBS nos casos de comércio exterior (aceita valor negativo).</summary>
    [XmlElement("vAjusteBCIBSCBSComExt")]
    public decimal? vAjusteBCIBSCBSComExt
    {
        get => _vAjusteBCIBSCBSComExt;
        set { _vAjusteBCIBSCBSComExt = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevAjusteBCIBSCBSComExt() => vAjusteBCIBSCBSComExt.HasValue;
}

/// <summary>
/// Lista de documentos de ajuste de base de cálculo.
/// </summary>
[XmlType("TCListaDocAjusteBC", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCListaDocAjusteBC : NFSeNacionalBase
{
    private TCDocAjusteBC[]? _docAjusteBC;


    /// <summary>Documentos de ajuste de base de cálculo (1 a 1000).</summary>
    [XmlElement("docAjusteBC")]
    public TCDocAjusteBC[]? docAjusteBC
    {
        get => _docAjusteBC;
        set { _docAjusteBC = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Documento utilizado para ajuste da base de cálculo (v1.02; substitui TCDocDedRed).
/// </summary>
[XmlType("TCDocAjusteBC", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCDocAjusteBC : NFSeNacionalBase
{
    private string? _tpAjusteBC;
    private string? _xTpAjusteBC;
    private decimal? _vTotDoc;
    private decimal? _vAjusteAplic;
    private DateTime? _dtEmiDoc;
    private DateTime? _dtCompDoc;
    private TCRTCListaDocDFe? _dFeNacional;
    private TCRTCListaDocFiscalOutro? _docFiscalOutro;
    private TCRTCListaDocOutro? _docOutro;
    private TCRTCListaDocFornec? _fornec;


    /// <summary>Tipo de ajuste: 99, 101-105 ou 199 (ver TSRTCTpAjusteBC).</summary>
    [XmlElement("tpAjusteBC")]
    public string? tpAjusteBC
    {
        get => _tpAjusteBC;
        set { _tpAjusteBC = value; OnPropertyChanged(); }
    }

    /// <summary>Descrição do ajuste quando o tipo exige detalhamento.</summary>
    [XmlElement("xTpAjusteBC")]
    public string? xTpAjusteBC
    {
        get => _xTpAjusteBC;
        set { _xTpAjusteBC = value; OnPropertyChanged(); }
    }

    /// <summary>Valor total do documento informado.</summary>
    [XmlElement("vTotDoc")]
    public decimal? vTotDoc
    {
        get => _vTotDoc;
        set { _vTotDoc = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevTotDoc() => vTotDoc.HasValue;

    /// <summary>Valor efetivamente utilizado para ajuste da base de cálculo.</summary>
    [XmlElement("vAjusteAplic")]
    public decimal? vAjusteAplic
    {
        get => _vAjusteAplic;
        set { _vAjusteAplic = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevAjusteAplic() => vAjusteAplic.HasValue;

    /// <summary>Data de emissão do documento.</summary>
    [XmlElement("dtEmiDoc", DataType = "date")]
    public DateTime? dtEmiDoc
    {
        get => _dtEmiDoc;
        set { _dtEmiDoc = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializedtEmiDoc() => dtEmiDoc.HasValue;

    /// <summary>Data de competência do documento.</summary>
    [XmlElement("dtCompDoc", DataType = "date")]
    public DateTime? dtCompDoc
    {
        get => _dtCompDoc;
        set { _dtCompDoc = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializedtCompDoc() => dtCompDoc.HasValue;

    /// <summary>Documento fiscal eletrônico do repositório nacional.</summary>
    [XmlElement("dFeNacional")]
    public TCRTCListaDocDFe? dFeNacional
    {
        get => _dFeNacional;
        set { _dFeNacional = value; OnPropertyChanged(); }
    }

    /// <summary>Documento fiscal (eletrônico ou não) fora do repositório nacional.</summary>
    [XmlElement("docFiscalOutro")]
    public TCRTCListaDocFiscalOutro? docFiscalOutro
    {
        get => _docFiscalOutro;
        set { _docFiscalOutro = value; OnPropertyChanged(); }
    }

    /// <summary>Documento não fiscal.</summary>
    [XmlElement("docOutro")]
    public TCRTCListaDocOutro? docOutro
    {
        get => _docOutro;
        set { _docOutro = value; OnPropertyChanged(); }
    }

    /// <summary>Fornecedor do serviço prestado.</summary>
    [XmlElement("fornec")]
    public TCRTCListaDocFornec? fornec
    {
        get => _fornec;
        set { _fornec = value; OnPropertyChanged(); }
    }
}
