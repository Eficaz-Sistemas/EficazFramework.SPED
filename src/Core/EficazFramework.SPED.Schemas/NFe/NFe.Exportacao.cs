using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Exportacao : INotifyPropertyChanged
{
    private Estado uFEmbarqField;
    private string xLocEmbarqField;

    public Estado UFEmbarq
    {
        get => uFEmbarqField;
        set
        {
            if (uFEmbarqField.Equals(value) != true)
            {
                uFEmbarqField = value;
                OnPropertyChanged(nameof(UFEmbarq));
            }
        }
    }

    public string xLocEmbarq
    {
        get => xLocEmbarqField;
        set
        {
            if (xLocEmbarqField is null || xLocEmbarqField.Equals(value) != true)
            {
                xLocEmbarqField = value;
                OnPropertyChanged(nameof(xLocEmbarq));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
