using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Local : INotifyPropertyChanged
{
    private string itemField;

    private PersonalidadeJuridica itemElementNameField;

    private string xLgrField;

    private string nroField;

    private string xCplField;

    private string xBairroField;

    private string cMunField;

    private string xMunField;

    private Estado ufField;

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("PersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => itemField;
        set
        {
            if (itemField is null || itemField.Equals(value) != true)
            {
                itemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlElement("xNome")]
    public string xNome { get; set; }

    [XmlIgnore()]
    public PersonalidadeJuridica PersonalidadeJuridica
    {
        get => itemElementNameField;
        set
        {
            if (itemElementNameField.Equals(value) != true)
            {
                itemElementNameField = value;
                OnPropertyChanged(nameof(PersonalidadeJuridica));
            }
        }
    }

    [XmlElement("xLgr")]
    public string Logradouro
    {
        get => xLgrField;
        set
        {
            if (xLgrField is null || xLgrField.Equals(value) != true)
            {
                xLgrField = value;
                OnPropertyChanged(nameof(Logradouro));
            }
        }
    }

    [XmlElement("nro")]
    public string Numero
    {
        get => nroField;
        set
        {
            if (nroField is null || nroField.Equals(value) != true)
            {
                nroField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    [XmlElement("xCpl")]
    public string Complemento
    {
        get => xCplField;
        set
        {
            if (xCplField is null || xCplField.Equals(value) != true)
            {
                xCplField = value;
                OnPropertyChanged(nameof(Complemento));
            }
        }
    }

    [XmlElement("xBairro")]
    public string Bairro
    {
        get => xBairroField;
        set
        {
            if (xBairroField is null || xBairroField.Equals(value) != true)
            {
                xBairroField = value;
                OnPropertyChanged(nameof(Bairro));
            }
        }
    }

    [XmlElement("cMun")]
    public string MunicipioCodigo
    {
        get => cMunField;
        set
        {
            if (cMunField is null || cMunField.Equals(value) != true)
            {
                cMunField = value;
                OnPropertyChanged(nameof(MunicipioCodigo));
            }
        }
    }

    [XmlElement("xMun")]
    public string MunicipioNome
    {
        get => xMunField;
        set
        {
            if (xMunField is null || xMunField.Equals(value) != true)
            {
                xMunField = value;
                OnPropertyChanged(nameof(MunicipioNome));
            }
        }
    }

    [XmlElement("UF")]
    public Estado UF
    {
        get => ufField;
        set
        {
            if (ufField.Equals(value) != true)
            {
                ufField = value;
                OnPropertyChanged(nameof(UF));
            }
        }
    }

    [XmlElement("CEP")]
    public string CEP { get; set; }

    [XmlElement("cPais")]
    public string cPais { get; set; }

    [XmlElement("xPais")]
    public string xPais { get; set; }

    [XmlElement("fone")]
    public string fone { get; set; }

    [XmlElement("email")]
    public string email { get; set; }

    [XmlElement("IE")]
    public string IE { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class Endereco : INotifyPropertyChanged
{
    private string xLgrField;
    private string nroField;
    private string xCplField;
    private string xBairroField;
    private string cMunField;
    private string xMunField;
    private Estado ufField;
    private string cEPField;
    private string cPaisField;
    private string xPaisField;
    private string foneField;

    [XmlElement("xLgr")]
    public string Logradouro
    {
        get => xLgrField;
        set
        {
            if (xLgrField is null || xLgrField.Equals(value) != true)
            {
                xLgrField = value;
                OnPropertyChanged(nameof(Logradouro));
            }
        }
    }

    [XmlElement("nro")]
    public string Numero
    {
        get => nroField;
        set
        {
            if (nroField is null || nroField.Equals(value) != true)
            {
                nroField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    [XmlElement("xCpl")]
    public string Complemento
    {
        get => xCplField;
        set
        {
            if (xCplField is null || xCplField.Equals(value) != true)
            {
                xCplField = value;
                OnPropertyChanged(nameof(Complemento));
            }
        }
    }

    [XmlElement("xBairro")]
    public string Bairro
    {
        get => xBairroField;
        set
        {
            if (xBairroField is null || xBairroField.Equals(value) != true)
            {
                xBairroField = value;
                OnPropertyChanged(nameof(Bairro));
            }
        }
    }

    [XmlElement("cMun")]
    public string MunicipioCodigo
    {
        get => cMunField;
        set
        {
            if (cMunField is null || cMunField.Equals(value) != true)
            {
                cMunField = value;
                OnPropertyChanged(nameof(MunicipioCodigo));
            }
        }
    }

    [XmlElement("xMun")]
    public string MunicipioNome
    {
        get => xMunField;
        set
        {
            if (xMunField is null || xMunField.Equals(value) != true)
            {
                xMunField = value;
                OnPropertyChanged(nameof(MunicipioNome));
            }
        }
    }

    public Estado UF
    {
        get => ufField;
        set
        {
            if (ufField.Equals(value) != true)
            {
                ufField = value;
                OnPropertyChanged(nameof(UF));
            }
        }
    }

    public string CEP
    {
        get => cEPField;
        set
        {
            if (cEPField is null || cEPField.Equals(value) != true)
            {
                cEPField = value;
                OnPropertyChanged(nameof(CEP));
            }
        }
    }

    [XmlIgnore()]
    public string CEPFormatado
    => CEP?.FormatCEP() ?? null;

    [XmlElement("cPais")]
    public string PaisCodigo
    {
        get => cPaisField;
        set
        {
            if (cPaisField is null || cPaisField.Equals(value) != true)
            {
                cPaisField = value;
                OnPropertyChanged(nameof(PaisCodigo));
            }
        }
    }

    [XmlElement("xPais")]
    public string PaisNome
    {
        get => xPaisField;
        set
        {
            if (xPaisField is null || xPaisField.Equals(value) != true)
            {
                xPaisField = value;
                OnPropertyChanged(nameof(PaisNome));
            }
        }
    }

    [XmlElement("fone")]
    public string Fone
    {
        get => foneField;
        set
        {
            if (foneField is null || foneField.Equals(value) != true)
            {
                foneField = value;
                OnPropertyChanged(nameof(Fone));
            }
        }
    }

    public string FoneFormatado
    {
        get
        {
            try
            {
                long @int = Conversions.ToLong(Fone);
                return string.Format("{0:(00)0000-0000}", @int);
            }
            catch (Exception)
            {
                return Fone;
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
