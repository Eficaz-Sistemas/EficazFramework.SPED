using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Destinatario : INotifyPropertyChanged
{
    public Destinatario() : base()
    {
        enderDestField = new Endereco();
    }

    private string itemField;

    private PersonalidadeJuridica itemElementNameField;

    private string _idEstrangeiroField;

    private string xNomeField;

    private Endereco enderDestField;

    private string ieField;

    private string iSUFField;

    private string emailField;

    private IndicadorIeDestinatario _indicadorInscricaoEstDestinatorioField = IndicadorIeDestinatario.NaoContribuinte;

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("DestinatarioPersonalidadeJuridica")]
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

    [XmlIgnore()]
    public string CNPJ_CPFFormatado => CNPJ_CPF?.FormatRFBDocument() ?? null;

    [XmlIgnore()]
    public PersonalidadeJuridica DestinatarioPersonalidadeJuridica
    {
        get => itemElementNameField;
        set
        {
            if (itemElementNameField.Equals(value) != true)
            {
                itemElementNameField = value;
                OnPropertyChanged(nameof(DestinatarioPersonalidadeJuridica));
            }
        }
    }

    [XmlElement("idEstrangeiro")]
    public string idEstrangeiro
    {
        get => _idEstrangeiroField;
        set
        {
            if (_idEstrangeiroField is null || _idEstrangeiroField.Equals(value) != true)
            {
                _idEstrangeiroField = value;
                OnPropertyChanged(nameof(idEstrangeiro));
            }
        }
    }

    [XmlElement("xNome")]
    public string RazaoSocial
    {
        get => xNomeField;
        set
        {
            if (xNomeField is null || xNomeField.Equals(value) != true)
            {
                xNomeField = value;
                OnPropertyChanged(nameof(RazaoSocial));
            }
        }
    }

    [XmlElement("enderDest")]
    public Endereco Endereco
    {
        get => enderDestField;
        set
        {
            if (enderDestField is null || enderDestField.Equals(value) != true)
            {
                enderDestField = value;
                OnPropertyChanged(nameof(Endereco));
            }
        }
    }

    [XmlElement("indIEDest")]
    public IndicadorIeDestinatario IndicadorInscricaoEstDestinatorio
    {
        get => _indicadorInscricaoEstDestinatorioField;
        set
        {
            if (_indicadorInscricaoEstDestinatorioField.Equals(value) != true)
            {
                _indicadorInscricaoEstDestinatorioField = value;
                OnPropertyChanged(nameof(IndicadorInscricaoEstDestinatorio));
            }
        }
    }

    [XmlElement("IE")]
    public string InscricaoEstadual
    {
        get => ieField;
        set
        {
            if (ieField is null || ieField.Equals(value) != true)
            {
                ieField = value;
                OnPropertyChanged(nameof(InscricaoEstadual));
            }
        }
    }

    [XmlIgnore()]
    public string IEFormatado => InscricaoEstadual?.FormatIE(Endereco.UF.ToString()) ?? null;

    [XmlElement("ISUF")]
    public string InscricaoSuframa
    {
        get => iSUFField;
        set
        {
            if (iSUFField is null || iSUFField.Equals(value) != true)
            {
                iSUFField = value;
                OnPropertyChanged(nameof(InscricaoSuframa));
            }
        }
    }

    [XmlElement("IM")]
    public string IM { get; set; }

    [XmlElement("email")]
    public string eMail
    {
        get => emailField;
        set
        {
            if (emailField is null || emailField.Equals(value) != true)
            {
                emailField = value;
                OnPropertyChanged(nameof(eMail));
            }
        }
    }

    [XmlElement("cCIBObra")]
    public string cCIBObra { get; set; }

    [XmlElement("gIdentificacaoAdicional")]
    public TIdentificacaoAdicional gIdentificacaoAdicional { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
