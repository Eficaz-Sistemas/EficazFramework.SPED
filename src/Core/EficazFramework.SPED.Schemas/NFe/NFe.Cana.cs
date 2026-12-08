using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Cana : INotifyPropertyChanged
{
    private string safraField;
    private string refField;
    private List<CanaDiario> forDiaField;
    private string qTotMesField;
    private string qTotAntField;
    private string qTotGerField;
    private List<CanaDeducao> deducField;
    private string vForField;
    private string vTotDedField;
    private string vLiqForField;

    public Cana() : base()
    {
        deducField = new List<CanaDeducao>();
        forDiaField = new List<CanaDiario>();
    }

    public string safra
    {
        get => safraField;
        set
        {
            if (safraField is null || safraField.Equals(value) != true)
            {
                safraField = value;
                OnPropertyChanged(nameof(safra));
            }
        }
    }

    public string @ref
    {
        get => refField;
        set
        {
            if (refField is null || refField.Equals(value) != true)
            {
                refField = value;
                OnPropertyChanged(nameof(@ref));
            }
        }
    }

    [XmlElement("forDia")]
    public List<CanaDiario> forDia
    {
        get => forDiaField;
        set
        {
            if (forDiaField is null || forDiaField.Equals(value) != true)
            {
                forDiaField = value;
                OnPropertyChanged(nameof(forDia));
            }
        }
    }

    public string qTotMes
    {
        get => qTotMesField;
        set
        {
            if (qTotMesField is null || qTotMesField.Equals(value) != true)
            {
                qTotMesField = value;
                OnPropertyChanged(nameof(qTotMes));
            }
        }
    }

    public string qTotAnt
    {
        get => qTotAntField;
        set
        {
            if (qTotAntField is null || qTotAntField.Equals(value) != true)
            {
                qTotAntField = value;
                OnPropertyChanged(nameof(qTotAnt));
            }
        }
    }

    public string qTotGer
    {
        get => qTotGerField;
        set
        {
            if (qTotGerField is null || qTotGerField.Equals(value) != true)
            {
                qTotGerField = value;
                OnPropertyChanged(nameof(qTotGer));
            }
        }
    }

    [XmlElement("deduc")]
    public List<CanaDeducao> deduc
    {
        get => deducField;
        set
        {
            if (deducField is null || deducField.Equals(value) != true)
            {
                deducField = value;
                OnPropertyChanged(nameof(deduc));
            }
        }
    }

    public string vFor
    {
        get => vForField;
        set
        {
            if (vForField is null || vForField.Equals(value) != true)
            {
                vForField = value;
                OnPropertyChanged(nameof(vFor));
            }
        }
    }

    public string vTotDed
    {
        get => vTotDedField;
        set
        {
            if (vTotDedField is null || vTotDedField.Equals(value) != true)
            {
                vTotDedField = value;
                OnPropertyChanged(nameof(vTotDed));
            }
        }
    }

    public string vLiqFor
    {
        get => vLiqForField;
        set
        {
            if (vLiqForField is null || vLiqForField.Equals(value) != true)
            {
                vLiqForField = value;
                OnPropertyChanged(nameof(vLiqFor));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class CanaDiario : INotifyPropertyChanged
{
    private string qtdeField;
    private string diaField;

    public string qtde
    {
        get => qtdeField;
        set
        {
            if (qtdeField is null || qtdeField.Equals(value) != true)
            {
                qtdeField = value;
                OnPropertyChanged(nameof(qtde));
            }
        }
    }

    [XmlAttribute()]
    public string dia
    {
        get => diaField;
        set
        {
            if (diaField is null || diaField.Equals(value) != true)
            {
                diaField = value;
                OnPropertyChanged(nameof(dia));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class CanaDeducao : INotifyPropertyChanged
{
    private string xDedField;
    private string vDedField;

    public string xDed
    {
        get => xDedField;
        set
        {
            if (xDedField is null || xDedField.Equals(value) != true)
            {
                xDedField = value;
                OnPropertyChanged(nameof(xDed));
            }
        }
    }

    public string vDed
    {
        get => vDedField;
        set
        {
            if (vDedField is null || vDedField.Equals(value) != true)
            {
                vDedField = value;
                OnPropertyChanged(nameof(vDed));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
