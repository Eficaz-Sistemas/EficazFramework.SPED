#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Documento fiscal referenciado (NFref).
/// </summary>
public partial class ReferenciaNFeABI : INotifyPropertyChanged
{
    private string chaveField;

    [XmlElement("refNFeABI")]
    public string Chave
    {
        get => chaveField;
        set
        {
            if (!Equals(chaveField, value))
            {
                chaveField = value;
                OnPropertyChanged(nameof(Chave));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Chaves das NFe-ABI de pagamento antecipado (gPagAntecipado).
/// </summary>
public partial class PagamentoAntecipadoABI : INotifyPropertyChanged
{
    private List<string> chavesField = [];

    [XmlElement("chNFePagAnt")]
    public List<string> Chaves
    {
        get => chavesField;
        set
        {
            chavesField = value;
            OnPropertyChanged(nameof(Chaves));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


