using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoItemArma : INotifyPropertyChanged
{
    private TipoArma tpArmaField;
    private string nSerieField;
    private string nCanoField;
    private string descrField;

    public TipoArma tpArma
    {
        get => tpArmaField;
        set
        {
            if (tpArmaField.Equals(value) != true)
            {
                tpArmaField = value;
                OnPropertyChanged(nameof(tpArma));
            }
        }
    }

    public string nSerie
    {
        get => nSerieField;
        set
        {
            if (nSerieField is null || nSerieField.Equals(value) != true)
            {
                nSerieField = value;
                OnPropertyChanged(nameof(nSerie));
            }
        }
    }

    public string nCano
    {
        get => nCanoField;
        set
        {
            if (nCanoField is null || nCanoField.Equals(value) != true)
            {
                nCanoField = value;
                OnPropertyChanged(nameof(nCano));
            }
        }
    }

    public string descr
    {
        get => descrField;
        set
        {
            if (descrField is null || descrField.Equals(value) != true)
            {
                descrField = value;
                OnPropertyChanged(nameof(descr));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
