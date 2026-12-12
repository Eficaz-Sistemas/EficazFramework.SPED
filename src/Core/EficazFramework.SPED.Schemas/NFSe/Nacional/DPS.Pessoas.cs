using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Tipo complexo para informações do Prestador da NFS-e (InfoDpsPrestador).
/// </summary>
[XmlType("TCInfoPrestador", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InfoDpsPrestador : NFSeNacionalBase
{
    private string? _cNPJ;
    private string? _cPF;
    private string? _nIF;
    private string? _cNaoNIF;
    private string? _cAEPF;
    private string? _iM;
    private string? _xNome;
    private Endereco? _end;
    private string? _fone;
    private string? _email;
    private RegimeTributario? _regTrib;

    [XmlElement("CNPJ")]
    public string? Cnpj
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

    [XmlElement("CAEPF")]
    public string? CAEPF
    {
        get => _cAEPF;
        set { _cAEPF = value; OnPropertyChanged(); }
    }

    [XmlElement("IM")]
    public string? InscricaoMunicipal
    {
        get => _iM;
        set { _iM = value; OnPropertyChanged(); }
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
    public string? Telefone
    {
        get => _fone;
        set { _fone = value; OnPropertyChanged(); }
    }

    [XmlElement("email")]
    public string? Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    [XmlElement("regTrib")]
    public RegimeTributario? RegimeTributario
    {
        get => _regTrib;
        set { _regTrib = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo para informações de regimes de tributação (`RegimeTributario`).
/// </summary>
[XmlType("TCRegTrib", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class RegimeTributario : NFSeNacionalBase
{
    private int? _opSimpNac;
    private int? _regApTribSN;
    private int? _regEspTrib;

    [XmlElement("opSimpNac")]
    public int? OptanteSimplesNacional
    {
        get => _opSimpNac;
        set { _opSimpNac = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeOptanteSimplesNacional() => OptanteSimplesNacional.HasValue;

    [XmlElement("regApTribSN")]
    public int? regApTribSN
    {
        get => _regApTribSN;
        set { _regApTribSN = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeregApTribSN() => regApTribSN.HasValue;

    [XmlElement("regEspTrib")]
    public int? RegimeEspecial
    {
        get => _regEspTrib;
        set { _regEspTrib = value; OnPropertyChanged(); }
    }

    public bool ShouldSerializeRegimeEspecial() => RegimeEspecial.HasValue;
}

/// <summary>
/// Tipo complexo para informações de pessoa (`InfoDpsTomadorOuIntermediario`).
/// (Utilizado para tomador/intermediário)
/// </summary>
[XmlType("TCInfoPessoa", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InfoDpsTomadorOuIntermediario : NFSeNacionalBase
{
    private string? _cNPJ;
    private string? _cPF;
    private string? _nIF;
    private string? _cNaoNIF;
    private string? _cAEPF;
    private string? _iM;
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

    [XmlElement("CAEPF")]
    public string? CAEPF
    {
        get => _cAEPF;
        set { _cAEPF = value; OnPropertyChanged(); }
    }

    [XmlElement("IM")]
    public string? IM
    {
        get => _iM;
        set { _iM = value; OnPropertyChanged(); }
    }

    [XmlElement("xNome")]
    public string? xNome
    {
        get => _xNome;
        set { _xNome = value; OnPropertyChanged(); }
    }

    [XmlElement("end")]
    public Endereco? Endereco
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
