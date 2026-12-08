using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoCOFINS : INotifyPropertyChanged
{

    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private DetalhamentoCOFINS_Tributacao itemField;
    private Tributacao_COFINS_Identifier itemElementNameField;


    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    [XmlElement("COFINSAliq", typeof(DetalhamentoCOFINS_Tributacao))]
    [XmlElement("COFINSNT", typeof(DetalhamentoCOFINS_Tributacao))]
    [XmlElement("COFINSOutr", typeof(DetalhamentoCOFINS_Tributacao))]
    [XmlElement("COFINSQtde", typeof(DetalhamentoCOFINS_Tributacao))]
    [XmlChoiceIdentifier("TributacaoIndentifier")]
    public DetalhamentoCOFINS_Tributacao Tributacao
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
    public Tributacao_COFINS_Identifier TributacaoIndentifier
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
/// Clase genérica para tratamento das tributações de COFINS (sem ST).
/// </summary>
/// <remarks></remarks>
public partial class DetalhamentoCOFINS_Tributacao : INotifyPropertyChanged
{
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private CST_COFINS cSTField;

    private double? vBCField;

    private double? pCOFINSField;

    private double? vCOFINSField;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia *//* TODO ERROR: Skipped RegionDirectiveTrivia */
    private double? qBCProdField;

    private double? vAliqProdField;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */


    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public CST_COFINS CST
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

    public double? pCOFINS
    {
        get => pCOFINSField;
        set
        {
            if (pCOFINSField is null || pCOFINSField.Equals(value) != true)
            {
                pCOFINSField = value;
                OnPropertyChanged(nameof(pCOFINS));
            }
        }
    }

    public bool ShouldSerializepCOFINS() => pCOFINS.HasValue;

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

    public double? vCOFINS
    {
        get => vCOFINSField;
        set
        {
            if (vCOFINSField is null || vCOFINSField.Equals(value) != true)
            {
                vCOFINSField = value;
                OnPropertyChanged(nameof(vCOFINS));
            }
        }
    }

    public bool ShouldSerializevCOFINS() => vCOFINS.HasValue;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */


}

public partial class DetalhamentoCOFINSST : INotifyPropertyChanged
{
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public DetalhamentoCOFINSST() : base()
    {
        itemsElementNameField = new List<DetalhamentoCOFINSST_ModoCalculo>();
        itemsField = new List<double>();
    }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private List<double> itemsField;

    private List<DetalhamentoCOFINSST_ModoCalculo> itemsElementNameField;

    private double? vCOFINSField;

    private double? _pCOFINS;

    private double? _qBCProd;

    private double? _vAliqProd;

    private double? _vBC;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    // // AUTO GENERATED AND NOT WORKED... Will be mapped manually:

    // <System.Xml.Serialization.XmlElementAttribute("pCOFINS", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("qBCProd", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("vAliqProd", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("vBC", GetType(Double)), _
    // System.Xml.Serialization.XmlChoiceIdentifierAttribute("CamposCOFINSST_PorAliquota")> _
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

    // <System.Xml.Serialization.XmlElementAttribute("CamposCOFINSST_PorAliquota"), _
    // System.Xml.Serialization.XmlIgnoreAttribute()> _
    // Public Property CamposCOFINSST_PorAliquota() As DetalhamentoCOFINSST_ModoCalculo() 'List(Of DetalhamentoCOFINSST_ModoCalculo)
    // Get
    // Return Me.itemsElementNameField.ToArray
    // End Get
    // Set(value As DetalhamentoCOFINSST_ModoCalculo())
    // If ((Me.itemsElementNameField Is Nothing) _
    // OrElse (itemsElementNameField.Equals(value) <> True)) Then
    // Me.itemsElementNameField = value.ToList
    // Me.OnPropertyChanged("CamposCOFINSST_PorAliquota")
    // End If
    // End Set
    // End Property

    // // Fixed Values:

    /// <summary>
    /// Alíquota do COFINS, em percentual (%).
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("pCOFINS")]
    public double? Aliquota
    {
        get => _pCOFINS;
        set
        {
            if (itemsElementNameField is null || itemsElementNameField.Equals(value) != true)
            {
                _pCOFINS = value;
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
    /// Alíquota do COFINS, em moeda (R$).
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

    [XmlElement("vCOFINS")]
    public double? ValorCOFINS
    {
        get => vCOFINSField;
        set
        {
            if (vCOFINSField is null || vCOFINSField.Equals(value) != true)
            {
                vCOFINSField = value;
                OnPropertyChanged(nameof(ValorCOFINS));
            }
        }
    }

    public bool ShouldSerializeValorCOFINS() => ValorCOFINS.HasValue;

    [XmlElement("indSomaCOFINSST")]
    public string indSomaCOFINSST { get; set; }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */

}
