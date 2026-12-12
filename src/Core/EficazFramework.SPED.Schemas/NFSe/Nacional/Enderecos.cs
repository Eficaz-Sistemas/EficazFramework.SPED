using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para endereço do emitente (`EnderecoEmitente`).
/// </summary>
[XmlType("TenderNac", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EnderecoNacional : NFSeNacionalBase
{
    private string? _xLgr;
    private string? _nro;
    private string? _xCpl;
    private string? _xBairro;
    private string? _cMun;
    private string? _uF;
    private string? _cEP;

    [XmlElement("xLgr")]
    public string? Logradouro
    {
        get => _xLgr;
        set { _xLgr = value; OnPropertyChanged(); }
    }

    [XmlElement("nro")]
    public string? Numero
    {
        get => _nro;
        set { _nro = value; OnPropertyChanged(); }
    }

    [XmlElement("xCpl")]
    public string? xCpl
    {
        get => _xCpl;
        set { _xCpl = value; OnPropertyChanged(); }
    }

    [XmlElement("xBairro")]
    public string? Bairro
    {
        get => _xBairro;
        set { _xBairro = value; OnPropertyChanged(); }
    }

    [XmlElement("cMun")]
    public string? MunicipioCodigo
    {
        get => _cMun;
        set { _cMun = value; OnPropertyChanged(); }
    }

    [XmlElement("UF")]
    public string? UF
    {
        get => _uF;
        set { _uF = value; OnPropertyChanged(); }
    }

    [XmlElement("CEP")]
    public string? CEP
    {
        get => _cEP;
        set { _cEP = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo simples de endereço (`Endereco`) utilizado em várias estruturas.
/// </summary>
[XmlType("TCEndereco", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class Endereco : NFSeNacionalBase
{
    private EnderecoNacional? _endNac;
    private EnderecoExterior? _endExt;
    private string? _xLgr;
    private string? _nro;
    private string? _xCpl;
    private string? _xBairro;

    [XmlElement("endNac")]
    public EnderecoNacional? Nacional
    {
        get => _endNac;
        set { _endNac = value; OnPropertyChanged(); }
    }

    [XmlElement("endExt")]
    public EnderecoExterior? endExt
    {
        get => _endExt;
        set { _endExt = value; OnPropertyChanged(); }
    }

    [XmlElement("xLgr")]
    public string? Logradouro
    {
        get => _xLgr;
        set { _xLgr = value; OnPropertyChanged(); }
    }

    [XmlElement("nro")]
    public string? Numero
    {
        get => _nro;
        set { _nro = value; OnPropertyChanged(); }
    }

    [XmlElement("xCpl")]
    public string? xCpl
    {
        get => _xCpl;
        set { _xCpl = value; OnPropertyChanged(); }
    }

    [XmlElement("xBairro")]
    public string? Bairro
    {
        get => _xBairro;
        set { _xBairro = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo para campos específicos de endereço no exterior (`EnderecoExterior`).
/// </summary>
[XmlType("TCEnderExt", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EnderecoExterior : NFSeNacionalBase
{
    private string? _cPais;
    private string? _cEndPost;
    private string? _xCidade;
    private string? _xEstProvReg;

    [XmlElement("cPais")]
    public string? cPais
    {
        get => _cPais;
        set { _cPais = value; OnPropertyChanged(); }
    }

    [XmlElement("cEndPost")]
    public string? cEndPost
    {
        get => _cEndPost;
        set { _cEndPost = value; OnPropertyChanged(); }
    }

    [XmlElement("xCidade")]
    public string? xCidade
    {
        get => _xCidade;
        set { _xCidade = value; OnPropertyChanged(); }
    }

    [XmlElement("xEstProvReg")]
    public string? xEstProvReg
    {
        get => _xEstProvReg;
        set { _xEstProvReg = value; OnPropertyChanged(); }
    }
}

[XmlType("TCEnderObraEvento", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCEnderObraEvento : NFSeNacionalBase
{
    private string? _CEP;
    private TCEnderExtSimples? _endExt;
    private string? _xLgr;
    private string? _nro;
    private string? _xCpl;
    private string? _xBairro;

    [XmlElement("CEP")]
    public string? CEP
    {
        get => _CEP;
        set { _CEP = value; OnPropertyChanged(); }
    }

    [XmlElement("endExt")]
    public TCEnderExtSimples? endExt
    {
        get => _endExt;
        set { _endExt = value; OnPropertyChanged(); }
    }

    [XmlElement("xLgr")]
    public string? xLgr
    {
        get => _xLgr;
        set { _xLgr = value; OnPropertyChanged(); }
    }

    [XmlElement("nro")]
    public string? nro
    {
        get => _nro;
        set { _nro = value; OnPropertyChanged(); }
    }

    [XmlElement("xCpl")]
    public string? xCpl
    {
        get => _xCpl;
        set { _xCpl = value; OnPropertyChanged(); }
    }

    [XmlElement("xBairro")]
    public string? xBairro
    {
        get => _xBairro;
        set { _xBairro = value; OnPropertyChanged(); }
    }
}

[XmlType("TCEnderecoSimples", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCEnderecoSimples : NFSeNacionalBase
{
    private string? _CEP;
    private TCEnderExtSimples? _endExt;
    private string? _xLgr;
    private string? _nro;
    private string? _xCpl;
    private string? _xBairro;

    [XmlElement("CEP")]
    public string? CEP
    {
        get => _CEP;
        set { _CEP = value; OnPropertyChanged(); }
    }

    [XmlElement("endExt")]
    public TCEnderExtSimples? endExt
    {
        get => _endExt;
        set { _endExt = value; OnPropertyChanged(); }
    }

    [XmlElement("xLgr")]
    public string? xLgr
    {
        get => _xLgr;
        set { _xLgr = value; OnPropertyChanged(); }
    }

    [XmlElement("nro")]
    public string? nro
    {
        get => _nro;
        set { _nro = value; OnPropertyChanged(); }
    }

    [XmlElement("xCpl")]
    public string? xCpl
    {
        get => _xCpl;
        set { _xCpl = value; OnPropertyChanged(); }
    }

    [XmlElement("xBairro")]
    public string? xBairro
    {
        get => _xBairro;
        set { _xBairro = value; OnPropertyChanged(); }
    }
}

[XmlType("TCEnderExtSimples", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCEnderExtSimples : NFSeNacionalBase
{
    private string? _cEndPost;
    private string? _xCidade;
    private string? _xEstProvReg;

    [XmlElement("cEndPost")]
    public string? cEndPost
    {
        get => _cEndPost;
        set { _cEndPost = value; OnPropertyChanged(); }
    }

    [XmlElement("xCidade")]
    public string? xCidade
    {
        get => _xCidade;
        set { _xCidade = value; OnPropertyChanged(); }
    }

    [XmlElement("xEstProvReg")]
    public string? xEstProvReg
    {
        get => _xEstProvReg;
        set { _xEstProvReg = value; OnPropertyChanged(); }
    }
}
