#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Identificação do emitente (emit).
/// </summary>
public partial class EmitenteABI : INotifyPropertyChanged
{
    private string cNPJ_CPFItemField;
    private PersonalidadeJuridicaABI cNPJ_CPFItemElementNameField;
    private string razaoSocialField;
    private string nomeFantasiaField;
    private Endereco enderecoField;
    private string tipoEmitenteField;

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("EmitentePersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => cNPJ_CPFItemField;
        set
        {
            if (!Equals(cNPJ_CPFItemField, value))
            {
                cNPJ_CPFItemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public PersonalidadeJuridicaABI EmitentePersonalidadeJuridica
    {
        get => cNPJ_CPFItemElementNameField;
        set
        {
            if (cNPJ_CPFItemElementNameField != value)
            {
                cNPJ_CPFItemElementNameField = value;
                OnPropertyChanged(nameof(EmitentePersonalidadeJuridica));
            }
        }
    }

    [XmlElement("xNome")]
    public string RazaoSocial
    {
        get => razaoSocialField;
        set
        {
            if (!Equals(razaoSocialField, value))
            {
                razaoSocialField = value;
                OnPropertyChanged(nameof(RazaoSocial));
            }
        }
    }

    [XmlElement("xFant")]
    public string NomeFantasia
    {
        get => nomeFantasiaField;
        set
        {
            if (!Equals(nomeFantasiaField, value))
            {
                nomeFantasiaField = value;
                OnPropertyChanged(nameof(NomeFantasia));
            }
        }
    }

    [XmlElement("enderEmit")]
    public Endereco Endereco
    {
        get => enderecoField;
        set
        {
            if (!Equals(enderecoField, value))
            {
                enderecoField = value;
                OnPropertyChanged(nameof(Endereco));
            }
        }
    }

    [XmlElement("tpEmit")]
    public string TipoEmitente
    {
        get => tipoEmitenteField;
        set
        {
            if (!Equals(tipoEmitenteField, value))
            {
                tipoEmitenteField = value;
                OnPropertyChanged(nameof(TipoEmitente));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Transmitente do imóvel (transmit, 0-99).
/// </summary>
public partial class TransmitenteABI : INotifyPropertyChanged
{
    private string numeroField;
    private string indicadorDeclaranteField;
    private string cNPJ_CPFItemField;
    private PersonalidadeJuridicaABI cNPJ_CPFItemElementNameField;
    private string razaoSocialField;
    private Endereco enderecoField;
    private decimal? percentualTransmitidoField;
    private string indicadorContribuinteField;

    [XmlAttribute(AttributeName = "nTransmit")]
    public string Numero
    {
        get => numeroField;
        set
        {
            if (!Equals(numeroField, value))
            {
                numeroField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    [XmlElement("indDeclarante")]
    public string IndicadorDeclarante
    {
        get => indicadorDeclaranteField;
        set
        {
            if (!Equals(indicadorDeclaranteField, value))
            {
                indicadorDeclaranteField = value;
                OnPropertyChanged(nameof(IndicadorDeclarante));
            }
        }
    }

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("TransmitentePersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => cNPJ_CPFItemField;
        set
        {
            if (!Equals(cNPJ_CPFItemField, value))
            {
                cNPJ_CPFItemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public PersonalidadeJuridicaABI TransmitentePersonalidadeJuridica
    {
        get => cNPJ_CPFItemElementNameField;
        set
        {
            if (cNPJ_CPFItemElementNameField != value)
            {
                cNPJ_CPFItemElementNameField = value;
                OnPropertyChanged(nameof(TransmitentePersonalidadeJuridica));
            }
        }
    }

    [XmlElement("xNome")]
    public string RazaoSocial
    {
        get => razaoSocialField;
        set
        {
            if (!Equals(razaoSocialField, value))
            {
                razaoSocialField = value;
                OnPropertyChanged(nameof(RazaoSocial));
            }
        }
    }

    [XmlElement("enderTransmit")]
    public Endereco Endereco
    {
        get => enderecoField;
        set
        {
            if (!Equals(enderecoField, value))
            {
                enderecoField = value;
                OnPropertyChanged(nameof(Endereco));
            }
        }
    }

    [XmlIgnore()]
    public decimal? PercentualTransmitido
    {
        get => percentualTransmitidoField;
        set
        {
            if (percentualTransmitidoField != value)
            {
                percentualTransmitidoField = value;
                OnPropertyChanged(nameof(PercentualTransmitido));
            }
        }
    }

    [XmlElement("pTransIndiv")]
    public string PercentualTransmitido_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(PercentualTransmitido, 2, 4);
        set => PercentualTransmitido = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializePercentualTransmitido_XML() => percentualTransmitidoField.HasValue;

    [XmlElement("indContrib")]
    public string IndicadorContribuinte
    {
        get => indicadorContribuinteField;
        set
        {
            if (!Equals(indicadorContribuinteField, value))
            {
                indicadorContribuinteField = value;
                OnPropertyChanged(nameof(IndicadorContribuinte));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Adquirente do imóvel (adquirente, 0-99).
/// </summary>
public partial class AdquirenteABI : INotifyPropertyChanged
{
    private string numeroField;
    private string indicadorDeclaranteField;
    private string cNPJ_CPFItemField;
    private PersonalidadeJuridicaABI cNPJ_CPFItemElementNameField;
    private string razaoSocialField;
    private Endereco enderecoField;
    private decimal? percentualAquisicaoField;
    private string indicadorContribuinteField;

    [XmlAttribute(AttributeName = "nAdquir")]
    public string Numero
    {
        get => numeroField;
        set
        {
            if (!Equals(numeroField, value))
            {
                numeroField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    [XmlElement("indDeclarante")]
    public string IndicadorDeclarante
    {
        get => indicadorDeclaranteField;
        set
        {
            if (!Equals(indicadorDeclaranteField, value))
            {
                indicadorDeclaranteField = value;
                OnPropertyChanged(nameof(IndicadorDeclarante));
            }
        }
    }

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("AdquirentePersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => cNPJ_CPFItemField;
        set
        {
            if (!Equals(cNPJ_CPFItemField, value))
            {
                cNPJ_CPFItemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public PersonalidadeJuridicaABI AdquirentePersonalidadeJuridica
    {
        get => cNPJ_CPFItemElementNameField;
        set
        {
            if (cNPJ_CPFItemElementNameField != value)
            {
                cNPJ_CPFItemElementNameField = value;
                OnPropertyChanged(nameof(AdquirentePersonalidadeJuridica));
            }
        }
    }

    [XmlElement("xNome")]
    public string RazaoSocial
    {
        get => razaoSocialField;
        set
        {
            if (!Equals(razaoSocialField, value))
            {
                razaoSocialField = value;
                OnPropertyChanged(nameof(RazaoSocial));
            }
        }
    }

    [XmlElement("enderAdquirente")]
    public Endereco Endereco
    {
        get => enderecoField;
        set
        {
            if (!Equals(enderecoField, value))
            {
                enderecoField = value;
                OnPropertyChanged(nameof(Endereco));
            }
        }
    }

    [XmlIgnore()]
    public decimal? PercentualAquisicao
    {
        get => percentualAquisicaoField;
        set
        {
            if (percentualAquisicaoField != value)
            {
                percentualAquisicaoField = value;
                OnPropertyChanged(nameof(PercentualAquisicao));
            }
        }
    }

    [XmlElement("pAquisicao")]
    public string PercentualAquisicao_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(PercentualAquisicao, 2, 4);
        set => PercentualAquisicao = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializePercentualAquisicao_XML() => percentualAquisicaoField.HasValue;

    [XmlElement("indContrib")]
    public string IndicadorContribuinte
    {
        get => indicadorContribuinteField;
        set
        {
            if (!Equals(indicadorContribuinteField, value))
            {
                indicadorContribuinteField = value;
                OnPropertyChanged(nameof(IndicadorContribuinte));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Pessoa autorizada a acessar o XML (autXML).
/// </summary>
public partial class AutorizadoXmlABI : INotifyPropertyChanged
{
    private string numeroField;
    private string cNPJ_CPFItemField;
    private PersonalidadeJuridicaABI cNPJ_CPFItemElementNameField;

    [XmlAttribute(AttributeName = "nAutXML")]
    public string Numero
    {
        get => numeroField;
        set
        {
            if (!Equals(numeroField, value))
            {
                numeroField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("AutorizadoPersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => cNPJ_CPFItemField;
        set
        {
            if (!Equals(cNPJ_CPFItemField, value))
            {
                cNPJ_CPFItemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public PersonalidadeJuridicaABI AutorizadoPersonalidadeJuridica
    {
        get => cNPJ_CPFItemElementNameField;
        set
        {
            if (cNPJ_CPFItemElementNameField != value)
            {
                cNPJ_CPFItemElementNameField = value;
                OnPropertyChanged(nameof(AutorizadoPersonalidadeJuridica));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


