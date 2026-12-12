using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações do serviço prestado (`Servico`).
/// </summary>
[XmlType("TCServ", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class Servico : NFSeNacionalBase
{
    private LocalPrestacaoServico? _locPrest;
    private InfoServico? _cServ;
    private InfoComercioExterior? _comExt;
    private InfoObra? _obra;
    private InfoAtvEvento? _atvEvento;
    //private TCExploracaoRodoviaria? _explRod;
    private InformacoesComplementares? _infoCompl;

    [XmlElement("locPrest")]
    public LocalPrestacaoServico? LocalPrestacao
    {
        get => _locPrest;
        set { _locPrest = value; OnPropertyChanged(); }
    }

    [XmlElement("cServ")]
    public InfoServico? InfoServico
    {
        get => _cServ;
        set { _cServ = value; OnPropertyChanged(); }
    }

    [XmlElement("comExt")]
    public InfoComercioExterior? comExt
    {
        get => _comExt;
        set { _comExt = value; OnPropertyChanged(); }
    }

    [XmlElement("obra")]
    public InfoObra? obra
    {
        get => _obra;
        set { _obra = value; OnPropertyChanged(); }
    }

    [XmlElement("atvEvento")]
    public InfoAtvEvento? atvEvento
    {
        get => _atvEvento;
        set { _atvEvento = value; OnPropertyChanged(); }
    }

    //[XmlElement("explRod")]
    //public TCExploracaoRodoviaria? explRod
    //{
    //    get => _explRod;
    //    set { _explRod = value; OnPropertyChanged(); }
    //}

    [XmlElement("infoCompl")]
    public InformacoesComplementares? infoCompl
    {
        get => _infoCompl;
        set { _infoCompl = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para o local da prestação (`LocalPrestacaoServico`).
/// </summary>
[XmlType("TCLocPrest", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class LocalPrestacaoServico : NFSeNacionalBase
{
    private string? _cLocPrestacao;
    private string? _cPaisPrestacao;

    /// <summary>
    /// Código do município onde o serviço foi prestado (IBGE).
    /// </summary>
    [XmlElement("cLocPrestacao")]
    public string? Codigo
    {
        get => _cLocPrestacao;
        set { _cLocPrestacao = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Código do país onde o serviço foi prestado (código do país conforme a tabela do IBGE).
    /// </summary>
    [XmlElement("cPaisPrestacao")]
    public string? cPaisPrestacao
    {
        get => _cPaisPrestacao;
        set { _cPaisPrestacao = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para código do serviço (`InfoServico`).
/// </summary>
[XmlType("TCCServ", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InfoServico : NFSeNacionalBase
{
    private string? _cTribNac;
    private string? _cTribMun;
    private string? _xDescServ;
    private string? _cNBS;
    private string? _cIntContrib;

    [XmlElement("cTribNac")]
    public string? CodigoTribNacional
    {
        get => _cTribNac;
        set { _cTribNac = value; OnPropertyChanged(); }
    }

    [XmlElement("cTribMun")]
    public string? cTribMun
    {
        get => _cTribMun;
        set { _cTribMun = value; OnPropertyChanged(); }
    }

    [XmlElement("xDescServ")]
    public string? Descricao
    {
        get => _xDescServ;
        set { _xDescServ = value; OnPropertyChanged(); }
    }

    [XmlElement("cNBS")]
    public string? NBS
    {
        get => _cNBS;
        set { _cNBS = value; OnPropertyChanged(); }
    }

    [XmlElement("cIntContrib")]
    public string? cIntContrib
    {
        get => _cIntContrib;
        set { _cIntContrib = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para informações de atividade de evento (`InfoAtvEvento`).
/// </summary>
[XmlType("TCAtvEvento", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InfoAtvEvento : NFSeNacionalBase
{
    private string? _cMun;
    private string? _xNome;
    private string? _dtIni;
    private string? _dtFim;
    private string? _idAtvEvt;
    private TCEnderecoSimples? _end;

    [XmlElement("xNome")]
    public string? xNome
    {
        get => _xNome;
        set { _xNome = value; OnPropertyChanged(); }
    }

    [XmlElement("dtIni")]
    public string? dtIni
    {
        get => _dtIni;
        set { _dtIni = value; OnPropertyChanged(); }
    }

    [XmlElement("dtFim")]
    public string? dtFim
    {
        get => _dtFim;
        set { _dtFim = value; OnPropertyChanged(); }
    }

    [XmlElement("idAtvEvt")]
    public string? idAtvEvt
    {
        get => _idAtvEvt;
        set { _idAtvEvt = value; OnPropertyChanged(); }
    }

    [XmlElement("end")]
    public TCEnderecoSimples? end
    {
        get => _end;
        set { _end = value; OnPropertyChanged(); }
    }


    /// <summary>Código do município do local do evento (somente subitens 12.13 e 17.10 quando diverso do local da prestação).</summary>
    [XmlElement("cMun")]
    public string? cMun
    {
        get => _cMun;
        set { _cMun = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para informações de obra (`InfoObra`).
/// </summary>
[XmlType("TCInfoObra", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InfoObra : NFSeNacionalBase
{
    private string? _inscImobFisc;
    private string? _cObra;
    private string? _cCIB;
    private TCEnderObraEvento? _end;

    [XmlElement("inscImobFisc")]
    public string? inscImobFisc
    {
        get => _inscImobFisc;
        set { _inscImobFisc = value; OnPropertyChanged(); }
    }

    [XmlElement("cObra")]
    public string? cObra
    {
        get => _cObra;
        set { _cObra = value; OnPropertyChanged(); }
    }

    [XmlElement("cCIB")]
    public string? cCIB
    {
        get => _cCIB;
        set { _cCIB = value; OnPropertyChanged(); }
    }

    [XmlElement("end")]
    public TCEnderObraEvento? end
    {
        get => _end;
        set { _end = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para informações complementares do serviço prestado (`InformacoesComplementares`).
/// </summary>
[XmlType("TCInfoCompl", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InformacoesComplementares : NFSeNacionalBase
{
    private string? _idDocTec;
    private string? _docRef;
    private string? _xPed;
    private TCInfoItemPed? _gItemPed;
    private string? _xInfComp;

    [XmlElement("idDocTec")]
    public string? idDocTec
    {
        get => _idDocTec;
        set { _idDocTec = value; OnPropertyChanged(); }
    }

    [XmlElement("docRef")]
    public string? docRef
    {
        get => _docRef;
        set { _docRef = value; OnPropertyChanged(); }
    }

    [XmlElement("xPed")]
    public string? xPed
    {
        get => _xPed;
        set { _xPed = value; OnPropertyChanged(); }
    }

    [XmlElement("gItemPed")]
    public TCInfoItemPed? gItemPed
    {
        get => _gItemPed;
        set { _gItemPed = value; OnPropertyChanged(); }
    }

    [XmlElement("xInfComp")]
    public string? xInfComp
    {
        get => _xInfComp;
        set { _xInfComp = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para lista de itens do pedido (`TCInfoItemPed`).
/// </summary>
[XmlType("TCInfoItemPed", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCInfoItemPed : NFSeNacionalBase
{
    private string[]? _xItemPed;

    [XmlElement("xItemPed")]
    public string[]? xItemPed
    {
        get => _xItemPed;
        set { _xItemPed = value; OnPropertyChanged(); }
    }
}
