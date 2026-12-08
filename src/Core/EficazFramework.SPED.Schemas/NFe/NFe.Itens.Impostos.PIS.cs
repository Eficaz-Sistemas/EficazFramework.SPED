using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoPIS : INotifyPropertyChanged
{

    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private DetalhamentoPIS_Tributacao itemField;
    private Tributacao_PIS_Identifier itemElementNameField;


    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    [XmlElement("PISAliq", typeof(DetalhamentoPIS_Tributacao))]
    [XmlElement("PISNT", typeof(DetalhamentoPIS_Tributacao))]
    [XmlElement("PISOutr", typeof(DetalhamentoPIS_Tributacao))]
    [XmlElement("PISQtde", typeof(DetalhamentoPIS_Tributacao))]
    [XmlChoiceIdentifier("TributacaoIndentifier")]
    public DetalhamentoPIS_Tributacao Tributacao
    {
        get => itemField;
        set
        {
            if (itemField is null || itemField.Equals(value) != true)
            {
                itemField = value;
                OnPropertyChanged(nameof(Tributacao));
            }
        }
    }

    [XmlIgnore()]
    public Tributacao_PIS_Identifier TributacaoIndentifier
    {
        get => itemElementNameField;
        set
        {
            if (itemElementNameField.Equals(value) != true)
            {
                itemElementNameField = value;
                OnPropertyChanged(nameof(TributacaoIndentifier));
            }
        }
    }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
}

/// <summary>
/// Clase genérica para tratamento das tributações de PIS (sem ST).
/// </summary>
public partial class DetalhamentoPIS_Tributacao : INotifyPropertyChanged
{
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private CST_PIS cSTField;

    private double? vBCField;

    private double? pPISField;

    private double? vPISField;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia *//* TODO ERROR: Skipped RegionDirectiveTrivia */
    private double? qBCProdField;

    private double? vAliqProdField;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */


    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public CST_PIS CST
    {
        get => cSTField;
        set
        {
            if (cSTField.Equals(value) != true)
            {
                cSTField = value;
                OnPropertyChanged(nameof(CST));
            }
        }
    }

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

    public double? pPIS
    {
        get => pPISField;
        set
        {
            if (pPISField is null || pPISField.Equals(value) != true)
            {
                pPISField = value;
                OnPropertyChanged(nameof(pPIS));
            }
        }
    }

    public bool ShouldSerializepPIS() => pPIS.HasValue;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public double? qBCProd
    {
        get => qBCProdField;
        set
        {
            if (qBCProdField is null || qBCProdField.Equals(value) != true)
            {
                qBCProdField = value;
                OnPropertyChanged(nameof(qBCProd));
            }
        }
    }

    public bool ShouldSerializeqBCProd() => qBCProd.HasValue;

    public double? vAliqProd
    {
        get => vAliqProdField;
        set
        {
            if (vAliqProdField is null || vAliqProdField.Equals(value) != true)
            {
                vAliqProdField = value;
                OnPropertyChanged(nameof(vAliqProd));
            }
        }
    }

    public bool ShouldSerializevAliqProd() => vAliqProd.HasValue;

    public double? vPIS
    {
        get => vPISField;
        set
        {
            if (vPISField is null || vPISField.Equals(value) != true)
            {
                vPISField = value;
                OnPropertyChanged(nameof(vPIS));
            }
        }
    }

    public bool ShouldSerializevPIS() => vPIS.HasValue;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */


    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */


}

public partial class DetalhamentoPISST : INotifyPropertyChanged
{
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public DetalhamentoPISST() : base()
    {
        itemsElementNameField = new List<DetalhamentoPISST_ModoCalculo>();
        itemsField = new List<double>();
    }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private List<double> itemsField;

    private List<DetalhamentoPISST_ModoCalculo> itemsElementNameField;

    private double? vPISField;

    private double? _pPIS;

    private double? _qBCProd;

    private double? _vAliqProd;

    private double? _vBC;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    // // AUTO GENERATED AND NOT WORKED... Will be mapped manually:

    // <System.Xml.Serialization.XmlElementAttribute("pPIS", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("qBCProd", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("vAliqProd", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("vBC", GetType(Double)), _
    // System.Xml.Serialization.XmlChoiceIdentifierAttribute("CamposPISST_PorAliquota")> _
    // Public Property CamposPorAliquota() As List(Of Double)
    // Get
    // Return Me.itemsField
    // End Get
    // Set(value As List(Of Double))
    // If ((Me.itemsField Is Nothing) _
    // OrElse (itemsField.Equals(value) <> True)) Then
    // Me.itemsField = value
    // Me.OnPropertyChanged("CamposPorAliquota")
    // End If
    // End Set
    // End Property

    // <System.Xml.Serialization.XmlElementAttribute("CamposPISST_PorAliquota"), _
    // System.Xml.Serialization.XmlIgnoreAttribute()> _
    // Public Property CamposPISST_PorAliquota() As DetalhamentoPISST_ModoCalculo() 'List (Of ItemsChoiceType2)
    // Get
    // Return Me.itemsElementNameField.ToArray
    // End Get
    // Set(value As DetalhamentoPISST_ModoCalculo())
    // If ((Me.itemsElementNameField Is Nothing) _
    // OrElse (itemsElementNameField.Equals(value) <> True)) Then
    // Me.itemsElementNameField = value.ToList
    // Me.OnPropertyChanged("CamposPISST_PorAliquota")
    // End If
    // End Set
    // End Property

    // // Fixed Values:

    /// <summary>
    /// Alíquota do PIS, em percentual (%).
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("pPIS")]
    public double? Aliquota
    {
        get => _pPIS;
        set
        {
            if (itemsElementNameField is null || itemsElementNameField.Equals(value) != true)
            {
                _pPIS = value;
                OnPropertyChanged(nameof(Aliquota));
            }
        }
    }

    public bool ShouldSerializeAliquota() => Aliquota.HasValue;

    [XmlElement("vBC")]
    public double? BaseDeCalculo
    {
        get => _vBC;
        set
        {
            if (itemsElementNameField is null || itemsElementNameField.Equals(value) != true)
            {
                _vBC = value;
                OnPropertyChanged(nameof(BaseDeCalculo));
            }
        }
    }

    public bool ShouldSerializeBaseDeCalculo() => BaseDeCalculo.HasValue;

    [XmlElement("qBCProd")]
    public double? QuantidadeVendida
    {
        get => _qBCProd;
        set
        {
            if (itemsElementNameField is null || itemsElementNameField.Equals(value) != true)
            {
                _qBCProd = value;
                OnPropertyChanged(nameof(QuantidadeVendida));
            }
        }
    }

    public bool ShouldSerializeQuantidadeVendida() => QuantidadeVendida.HasValue;

    /// <summary>
    /// Alíquota do PIS, em moeda (R$).
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vAliqProd")]
    public double? AliquotaMoeda
    {
        get => _vAliqProd;
        set
        {
            if (itemsElementNameField is null || itemsElementNameField.Equals(value) != true)
            {
                _vAliqProd = value;
                OnPropertyChanged(nameof(AliquotaMoeda));
            }
        }
    }

    public bool ShouldSerializeAliquotaMoeda() => AliquotaMoeda.HasValue;

    [XmlElement("vPIS")]
    public double? ValorPISST
    {
        get => vPISField;
        set
        {
            if (vPISField is null || vPISField.Equals(value) != true)
            {
                vPISField = value;
                OnPropertyChanged(nameof(ValorPISST));
            }
        }
    }

    public bool ShouldSerializeValorPISST() => ValorPISST.HasValue;

    [XmlElement("indSomaPISST")]
    public string indSomaPISST { get; set; }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */

}
