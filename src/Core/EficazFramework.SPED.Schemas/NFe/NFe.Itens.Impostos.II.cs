using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoII : INotifyPropertyChanged
{

    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private double? vBCField;
    private double? vDespAduField;
    private double? vIIField;
    private double? vIOFField;


    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public double? vBC
    {
        get => vBCField;
        set
        {
            if (vBCField is null || vBCField.Equals(value) != true)
            {
                vBCField = value;
                OnPropertyChanged(nameof(vBC));
            }
        }
    }

    public bool ShouldSerializevBC() => vBC.HasValue;

    public double? vDespAdu
    {
        get => vDespAduField;
        set
        {
            if (vDespAduField is null || vDespAduField.Equals(value) != true)
            {
                vDespAduField = value;
                OnPropertyChanged(nameof(vDespAdu));
            }
        }
    }

    public bool ShouldSerializevDespAdu() => vDespAdu.HasValue;

    public double? vII
    {
        get => vIIField;
        set
        {
            if (vIIField is null || vIIField.Equals(value) != true)
            {
                vIIField = value;
                OnPropertyChanged(nameof(vII));
            }
        }
    }

    public bool ShouldSerializevII() => vII.HasValue;

    public double? vIOF
    {
        get => vIOFField;
        set
        {
            if (vIOFField is null || vIOFField.Equals(value) != true)
            {
                vIOFField = value;
                OnPropertyChanged(nameof(vIOF));
            }
        }
    }

    public bool ShouldSerializevIOF() => vIOF.HasValue;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
}
