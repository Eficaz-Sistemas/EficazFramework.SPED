using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Compra : INotifyPropertyChanged
{
    private string xNEmpField;
    private string xPedField;
    private string xContField;

    public string xNEmp
    {
        get => xNEmpField;
        set
        {
            if (xNEmpField is null || xNEmpField.Equals(value) != true)
            {
                xNEmpField = value;
                OnPropertyChanged(nameof(xNEmp));
            }
        }
    }

    public string xPed
    {
        get => xPedField;
        set
        {
            if (xPedField is null || xPedField.Equals(value) != true)
            {
                xPedField = value;
                OnPropertyChanged(nameof(xPed));
            }
        }
    }

    public string xCont
    {
        get => xContField;
        set
        {
            if (xContField is null || xContField.Equals(value) != true)
            {
                xContField = value;
                OnPropertyChanged(nameof(xCont));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
