using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoISSQN : INotifyPropertyChanged
{

    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private double? vBCField;
    private double? vAliqField;
    private double? vISSQNField;
    private string cMunFGField;
    private string cListServField;
    private CST_ISSQN cSitTribField;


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

    public double? vAliq
    {
        get => vAliqField;
        set
        {
            if (vAliqField is null || vAliqField.Equals(value) != true)
            {
                vAliqField = value;
                OnPropertyChanged(nameof(vAliq));
            }
        }
    }

    public double? vISSQN
    {
        get => vISSQNField;
        set
        {
            if (vISSQNField is null || vISSQNField.Equals(value) != true)
            {
                vISSQNField = value;
                OnPropertyChanged(nameof(vISSQN));
            }
        }
    }

    public string cMunFG
    {
        get => cMunFGField;
        set
        {
            if (cMunFGField is null || cMunFGField.Equals(value) != true)
            {
                cMunFGField = value;
                OnPropertyChanged(nameof(cMunFG));
            }
        }
    }

    public string cListServ
    {
        get => cListServField;
        set
        {
            if (cListServField is null || cListServField.Equals(value) != true)
            {
                cListServField = value;
                OnPropertyChanged(nameof(cListServ));
            }
        }
    }

    public CST_ISSQN cSitTrib
    {
        get => cSitTribField;
        set
        {
            if (cSitTribField.Equals(value) != true)
            {
                cSitTribField = value;
                OnPropertyChanged(nameof(cSitTrib));
            }
        }
    }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
}
