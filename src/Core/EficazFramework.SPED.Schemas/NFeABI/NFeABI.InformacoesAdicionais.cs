#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Informações adicionais (infAdic).
/// </summary>
public partial class InformacoesAdicionaisABI : INotifyPropertyChanged
{
    private string interesseFiscoField;
    private string interesseContribuinteField;
    private List<ObservacaoABI> observacoesContribuinteField = [];
    private List<ObservacaoABI> observacoesFiscoField = [];

    [XmlElement("infAdFisco")]
    public string InteresseFisco
    {
        get => interesseFiscoField;
        set
        {
            if (!Equals(interesseFiscoField, value))
            {
                interesseFiscoField = value;
                OnPropertyChanged(nameof(InteresseFisco));
            }
        }
    }

    [XmlElement("infCpl")]
    public string InteresseContribuinte
    {
        get => interesseContribuinteField;
        set
        {
            if (!Equals(interesseContribuinteField, value))
            {
                interesseContribuinteField = value;
                OnPropertyChanged(nameof(InteresseContribuinte));
            }
        }
    }

    [XmlElement("obsCont")]
    public List<ObservacaoABI> ObservacoesContribuinte
    {
        get => observacoesContribuinteField;
        set
        {
            observacoesContribuinteField = value;
            OnPropertyChanged(nameof(ObservacoesContribuinte));
        }
    }

    [XmlElement("obsFisco")]
    public List<ObservacaoABI> ObservacoesFisco
    {
        get => observacoesFiscoField;
        set
        {
            observacoesFiscoField = value;
            OnPropertyChanged(nameof(ObservacoesFisco));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Campo de uso livre (obsCont/obsFisco).
/// </summary>
public partial class ObservacaoABI : INotifyPropertyChanged
{
    private string campoField;
    private string textoField;

    [XmlAttribute(AttributeName = "xCampo")]
    public string Campo
    {
        get => campoField;
        set
        {
            if (!Equals(campoField, value))
            {
                campoField = value;
                OnPropertyChanged(nameof(Campo));
            }
        }
    }

    [XmlElement("xTexto")]
    public string Texto
    {
        get => textoField;
        set
        {
            if (!Equals(textoField, value))
            {
                textoField = value;
                OnPropertyChanged(nameof(Texto));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Responsável técnico (infRespTec).
/// </summary>
public partial class ResponsavelTecnicoABI : INotifyPropertyChanged
{
    private string cNPJField;
    private string contatoField;
    private string emailField;
    private string telefoneField;

    [XmlElement("CNPJ")]
    public string CNPJ
    {
        get => cNPJField;
        set
        {
            if (!Equals(cNPJField, value))
            {
                cNPJField = value;
                OnPropertyChanged(nameof(CNPJ));
            }
        }
    }

    [XmlElement("xContato")]
    public string Contato
    {
        get => contatoField;
        set
        {
            if (!Equals(contatoField, value))
            {
                contatoField = value;
                OnPropertyChanged(nameof(Contato));
            }
        }
    }

    [XmlElement("email")]
    public string Email
    {
        get => emailField;
        set
        {
            if (!Equals(emailField, value))
            {
                emailField = value;
                OnPropertyChanged(nameof(Email));
            }
        }
    }

    [XmlElement("fone")]
    public string Telefone
    {
        get => telefoneField;
        set
        {
            if (!Equals(telefoneField, value))
            {
                telefoneField = value;
                OnPropertyChanged(nameof(Telefone));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Informações suplementares (infNFeSupl).
/// </summary>
public partial class InformacoesSuplementaresABI : INotifyPropertyChanged
{
    private string qrCodeField;
    private string urlChaveField;

    [XmlElement("qrCode")]
    public string QrCode
    {
        get => qrCodeField;
        set
        {
            if (!Equals(qrCodeField, value))
            {
                qrCodeField = value;
                OnPropertyChanged(nameof(QrCode));
            }
        }
    }

    [XmlElement("urlChave")]
    public string UrlChave
    {
        get => urlChaveField;
        set
        {
            if (!Equals(urlChaveField, value))
            {
                urlChaveField = value;
                OnPropertyChanged(nameof(UrlChave));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


