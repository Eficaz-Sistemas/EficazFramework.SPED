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

    public bool ShouldSerializevBC() => vBCField.HasValue;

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

    public bool ShouldSerializevAliq() => vAliqField.HasValue;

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

    public bool ShouldSerializevISSQN() => vISSQNField.HasValue;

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

    [XmlIgnore]
    public decimal? vDeducao { get; set; }

    [XmlElement("vDeducao")]
    public string vDeducao_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vDeducao, 1, 2);
        set => vDeducao = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevDeducao_XML() => vDeducao.HasValue;

    [XmlIgnore]
    public decimal? vOutro { get; set; }

    [XmlElement("vOutro")]
    public string vOutro_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vOutro, 1, 2);
        set => vOutro = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevOutro_XML() => vOutro.HasValue;

    [XmlIgnore]
    public decimal? vDescIncond { get; set; }

    [XmlElement("vDescIncond")]
    public string vDescIncond_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vDescIncond, 1, 2);
        set => vDescIncond = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevDescIncond_XML() => vDescIncond.HasValue;

    [XmlIgnore]
    public decimal? vDescCond { get; set; }

    [XmlElement("vDescCond")]
    public string vDescCond_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vDescCond, 1, 2);
        set => vDescCond = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevDescCond_XML() => vDescCond.HasValue;

    [XmlIgnore]
    public decimal? vISSRet { get; set; }

    [XmlElement("vISSRet")]
    public string vISSRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vISSRet, 1, 2);
        set => vISSRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevISSRet_XML() => vISSRet.HasValue;

    [XmlElement("indISS")]
    public string indISS { get; set; }

    [XmlElement("cServico")]
    public string cServico { get; set; }

    [XmlElement("cMun")]
    public string cMun { get; set; }

    [XmlElement("cPais")]
    public string cPais { get; set; }

    [XmlElement("nProcesso")]
    public string nProcesso { get; set; }

    [XmlElement("indIncentivo")]
    public string indIncentivo { get; set; }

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
