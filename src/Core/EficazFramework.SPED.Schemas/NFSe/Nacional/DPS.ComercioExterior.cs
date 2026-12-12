using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações de comércio exterior (`InfoComercioExterior`).
/// </summary>
[XmlType("TCComExterior", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InfoComercioExterior : NFSeNacionalBase
{
    private string? _mdPrestacao;
    private string? _vincPrest;
    private string? _tpMoeda;
    private string? _vServMoeda;
    private string? _mecAFComexP;
    private string? _mecAFComexT;
    private string? _movTempBens;
    private string? _nDI;
    private string? _nRE;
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

    [XmlElement("vServMoeda")]
    public string? vServMoeda
    {
        get => _vServMoeda;
        set { _vServMoeda = value; OnPropertyChanged(); }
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

    [XmlElement("nDI")]
    public string? nDI
    {
        get => _nDI;
        set { _nDI = value; OnPropertyChanged(); }
    }

    [XmlElement("nRE")]
    public string? nRE
    {
        get => _nRE;
        set { _nRE = value; OnPropertyChanged(); }
    }

    [XmlElement("mdic")]
    public string? mdic
    {
        get => _mdic;
        set { _mdic = value; OnPropertyChanged(); }
    }
}
