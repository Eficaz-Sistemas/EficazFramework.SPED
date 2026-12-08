using EficazFramework.SPED.Extensions;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Pessoa autorizada a acessar o XML da NF-e (<c>autXML</c>): CNPJ (14 dígitos) ou CPF (11 dígitos). Ao informar o documento, o tipo
/// (elemento CNPJ ou CPF) é definido pela quantidade de dígitos.
/// </summary>
public partial class AutorizadoDownloadXml : INotifyPropertyChanged
{
    private string itemField;
    private PersonalidadeJuridica itemElementNameField;

    public AutorizadoDownloadXml() : base()
    {
    }

    /// <param name="cnpjCpf">CNPJ ou CPF (com ou sem máscara).</param>
    public AutorizadoDownloadXml(string cnpjCpf) : this()
    {
        CNPJ_CPF = cnpjCpf;
    }

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("AutorizadoPersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => itemField;
        set
        {
            string digitos = value is null ? null : new string([.. value.Where(char.IsDigit)]);
            if (itemField is null || itemField.Equals(digitos) != true)
            {
                itemField = digitos;
                AutorizadoPersonalidadeJuridica = digitos?.Length == 11 ? PersonalidadeJuridica.CPF : PersonalidadeJuridica.CNPJ;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public string CNPJ_CPFFormatado => CNPJ_CPF?.FormatRFBDocument() ?? null;

    /// <summary>Elemento do documento no XML (CNPJ ou CPF).</summary>
    [XmlIgnore()]
    public PersonalidadeJuridica AutorizadoPersonalidadeJuridica
    {
        get => itemElementNameField;
        set
        {
            if (itemElementNameField.Equals(value) != true)
            {
                itemElementNameField = value;
                OnPropertyChanged(nameof(AutorizadoPersonalidadeJuridica));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
