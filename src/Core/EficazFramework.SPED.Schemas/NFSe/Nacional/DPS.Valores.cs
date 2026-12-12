using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações relativas aos valores do serviço prestado (`TotalValores`).
/// </summary>
[XmlType("TCInfoValores", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TotalValores : NFSeNacionalBase
{
    private ValorServicoPrestado? _vServPrest;
    private DescontosIncondicionais? _vDescCondIncond;
    private AjusteBaseCalculo? _vAjusteBC;
    private InfoTributacao? _trib;

    [XmlElement("vServPrest")]
    public ValorServicoPrestado? ValoresPrestacao
    {
        get => _vServPrest;
        set { _vServPrest = value; OnPropertyChanged(); }
    }

    [XmlElement("vDescCondIncond")]
    public DescontosIncondicionais? vDescCondIncond
    {
        get => _vDescCondIncond;
        set { _vDescCondIncond = value; OnPropertyChanged(); }
    }

    [XmlElement("vAjusteBC")]
    public AjusteBaseCalculo? vAjusteBC
    {
        get => _vAjusteBC;
        set { _vAjusteBC = value; OnPropertyChanged(); }
    }

    [XmlElement("trib")]
    public InfoTributacao? Tributos
    {
        get => _trib;
        set { _trib = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Grupo de informações relativas aos valores do serviço prestado (`ValorServicoPrestado`).
/// </summary>
[XmlType("TCVServPrest", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class ValorServicoPrestado : NFSeNacionalBase
{
    private decimal? _vReceb;
    private decimal? _vServ;

    [XmlElement("vReceb")]
    public decimal? vReceb
    {
        get => _vReceb;
        set { _vReceb = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevReceb() =>
        vReceb.HasValue;

    [XmlElement("vServ")]
    public decimal? ValorServico
    {
        get => _vServ;
        set { _vServ = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeValorServico() =>
        ValorServico.HasValue;

}

/// <summary>
/// Grupo de informações relativas aos descontos (`DescontosIncondicionais`).
/// </summary>
[XmlType("TCVDescCondIncond", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class DescontosIncondicionais : NFSeNacionalBase
{
    private decimal? _vDescIncond;
    private decimal? _vDescCond;

    [XmlElement("vDescIncond")]
    public decimal? vDescIncond
    {
        get => _vDescIncond;
        set { _vDescIncond = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDescIncond() => vDescIncond.HasValue;

    [XmlElement("vDescCond")]
    public decimal? vDescCond
    {
        get => _vDescCond;
        set { _vDescCond = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializevDescCond() => vDescCond.HasValue;
}
