using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações de comércio exterior (`InfoComercioExterior`).
/// </summary>
[XmlType("TCComExterior", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InfoComercioExterior : NFSeNacionalBase
{
    private string? _nFatura;
    private string? _nContCambio;
    private string? _mdPrestacao;
    private string? _vincPrest;
    private string? _tpMoeda;
    private string? _vFatura;
    private string? _mecAFComexP;
    private string? _mecAFComexT;
    private string? _movTempBens;
    private string? _nDUIMP;
    private string? _nDUE;
    private string? _mdic;

    [XmlElement("mdPrestacao")]
    public string? mdPrestacao
    {
        get => _mdPrestacao;
        set { _mdPrestacao = value; OnPropertyChanged(); }
    }

    [XmlElement("vincPrest")]
    public string? vincPrest
    {
        get => _vincPrest;
        set { _vincPrest = value; OnPropertyChanged(); }
    }

    [XmlElement("tpMoeda")]
    public string? tpMoeda
    {
        get => _tpMoeda;
        set { _tpMoeda = value; OnPropertyChanged(); }
    }

    [XmlElement("vFatura")]
    public string? vFatura
    {
        get => _vFatura;
        set { _vFatura = value; OnPropertyChanged(); }
    }

    [XmlElement("mecAFComexP")]
    public string? mecAFComexP
    {
        get => _mecAFComexP;
        set { _mecAFComexP = value; OnPropertyChanged(); }
    }

    [XmlElement("mecAFComexT")]
    public string? mecAFComexT
    {
        get => _mecAFComexT;
        set { _mecAFComexT = value; OnPropertyChanged(); }
    }

    [XmlElement("movTempBens")]
    public string? movTempBens
    {
        get => _movTempBens;
        set { _movTempBens = value; OnPropertyChanged(); }
    }

    [XmlElement("nDUIMP")]
    public string? nDUIMP
    {
        get => _nDUIMP;
        set { _nDUIMP = value; OnPropertyChanged(); }
    }

    [XmlElement("nDUE")]
    public string? nDUE
    {
        get => _nDUE;
        set { _nDUE = value; OnPropertyChanged(); }
    }

    [XmlElement("mdic")]
    public string? mdic
    {
        get => _mdic;
        set { _mdic = value; OnPropertyChanged(); }
    }


    /// <summary>Número da fatura de serviços ou do documento que comprove a transação (v1.02).</summary>
    [XmlElement("nFatura")]
    public string? nFatura
    {
        get => _nFatura;
        set { _nFatura = value; OnPropertyChanged(); }
    }

    /// <summary>Número do contrato de câmbio ou do documento que comprove o pagamento (v1.02).</summary>
    [XmlElement("nContCambio")]
    public string? nContCambio
    {
        get => _nContCambio;
        set { _nContCambio = value; OnPropertyChanged(); }
    }
}
