using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoIPI : INotifyPropertyChanged
{

    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private string clEnqField;
    private string cNPJProdField;
    private string cSeloField;
    private int? qSeloField;
    private string cEnqField;
    private DetalhamentoIPI_Tributacao itemField;
    private Tributacao_IPI_Identifier itemElementNameField;
    private double? vIPIDevolField;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    [XmlElement("clEnq")]
    public string Classe
    {
        get => clEnqField;
        set
        {
            if (clEnqField is null || clEnqField.Equals(value) != true)
            {
                clEnqField = value;
                OnPropertyChanged(nameof(Classe));
            }
        }
    }

    /// <summary>
    /// CNPJ do produtor da mercadoria, quando diferente do emitente.
    /// Somente para os casos de exportação direta ou indireta.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("CNPJProd")]
    public string CNPJProdutor
    {
        get => cNPJProdField;
        set
        {
            if (cNPJProdField is null || cNPJProdField.Equals(value) != true)
            {
                cNPJProdField = value;
                OnPropertyChanged(nameof(CNPJProdutor));
            }
        }
    }

    [XmlElement("cSelo")]
    public string SeloControle
    {
        get => cSeloField;
        set
        {
            if (cSeloField is null || cSeloField.Equals(value) != true)
            {
                cSeloField = value;
                OnPropertyChanged(nameof(SeloControle));
            }
        }
    }

    [XmlElement("qSelo")]
    public int? SeloQuantidade
    {
        get => qSeloField;
        set
        {
            if (qSeloField is null || qSeloField.Equals(value) != true)
            {
                qSeloField = value;
                OnPropertyChanged("qSelo");
            }
        }
    }

    public bool ShouldSerializeSeloQuantidade() => qSeloField.HasValue;

    [XmlElement("cEnq")]
    public string CodigoEnquadramento
    {
        get => cEnqField;
        set
        {
            if (cEnqField is null || cEnqField.Equals(value) != true)
            {
                cEnqField = value;
                OnPropertyChanged(nameof(CodigoEnquadramento));
            }
        }
    }

    [XmlElement("IPINT", typeof(DetalhamentoIPI_Tributacao))]
    [XmlElement("IPITrib", typeof(DetalhamentoIPI_Tributacao))]
    [XmlChoiceIdentifier("TributacaoIndentifier")]
    public DetalhamentoIPI_Tributacao Tributacao
    {
        get => itemField;
        set
        {
            if (itemField is null || itemField.Equals(value) != true)
            {
                itemField = value;
                OnPropertyChanged("Item");
            }
        }
    }

    [XmlIgnore()]
    public Tributacao_IPI_Identifier TributacaoIndentifier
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

    [XmlElement("vIPIDevol")]
    public double? vIPIDevol
    {
        get => vIPIDevolField;
        set
        {
            if (vIPIDevolField is null || vIPIDevolField.Equals(value) != true)
            {
                vIPIDevolField = value;
                OnPropertyChanged(nameof(vIPIDevol));
            }
        }
    }

    public bool ShouldSerializevIPIDevol() => vIPIDevolField.HasValue;


    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
}

public partial class DetalhamentoIPI_Tributacao : INotifyPropertyChanged
{
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public DetalhamentoIPI_Tributacao() : base()
    {
        // Me.itemsElementNameField = New List(Of DetalhamentoIPI_Tributado_ModoCalculo)()
        // Me.itemsField = New List(Of Double)()
    }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private CST_IPI cSTField;

    // Private itemsField As List(Of Double)
    // Private itemsElementNameField As List(Of DetalhamentoIPI_Tributado_ModoCalculo)
    private double? vIPIField;

    private double? _pIPI;

    private double? _qUnid;

    private double? _vBC;

    private double? _vUnid;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    /// <summary>
    /// Valores válidos: 00, 49, 50 e 99
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public CST_IPI CST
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

    // // AUTO GENERATED AND NOT WORKED... Will be mapped manually:

    // <System.Xml.Serialization.XmlElementAttribute("pIPI", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("qUnid", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("vBC", GetType(Double)), _
    // System.Xml.Serialization.XmlElementAttribute("vUnid", GetType(Double)), _
    // System.Xml.Serialization.XmlChoiceIdentifierAttribute("CamposIPI_PorAliquota")> _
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

    // <System.Xml.Serialization.XmlIgnoreAttribute()>
    // Public Property CamposIPI_PorAliquota() As DetalhamentoIPI_Tributado_ModoCalculo() 'List(Of DetalhamentoIPITributadoModoCalculo)
    // Get
    // Return Me.itemsElementNameField.ToArray
    // End Get
    // Set(value As DetalhamentoIPI_Tributado_ModoCalculo())
    // Me.itemsElementNameField = value.ToList
    // Me.OnPropertyChanged("CamposIPI_PorAliquota")
    // End Set
    // End Property

    // // Fixed Values:

    /// <summary>
    /// Informar apenas para IPI calculado por alíquota.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("pIPI")]
    public double? Aliquota
    {
        get => _pIPI;
        set
        {
            if (_pIPI is null || _pIPI.Equals(value) != true)
            {
                _pIPI = value;
                OnPropertyChanged(nameof(Aliquota));
            }
        }
    }

    public bool ShouldSerializeAliquota() => Aliquota.HasValue;

    /// <summary>
    /// Informar apenas para IPI calculado por alíquota.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vBC")]
    public double? BaseDeCalculo
    {
        get => _vBC;
        set
        {
            if (_vBC is null || _vBC.Equals(value) != true)
            {
                _vBC = value;
                OnPropertyChanged(nameof(BaseDeCalculo));
            }
        }
    }

    public bool ShouldSerializeBaseDeCalculo() => BaseDeCalculo.HasValue;

    /// <summary>
    /// Informar apenas para IPI calculado por unidade.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("qUnid")]
    public double? Quantidade
    {
        get => _qUnid;
        set
        {
            if (_qUnid is null || _qUnid.Equals(value) != true)
            {
                _qUnid = value;
                OnPropertyChanged(nameof(Quantidade));
            }
        }
    }

    public bool ShouldSerializeQuantidade() => Quantidade.HasValue;

    /// <summary>
    /// Informar apenas para IPI calculado por unidade.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vUnid")]
    public double? ValorPorUnidade
    {
        get => _vUnid;
        set
        {
            if (_vUnid is null || _vUnid.Equals(value) != true)
            {
                _vUnid = value;
                OnPropertyChanged(nameof(ValorPorUnidade));
            }
        }
    }

    public bool ShouldSerializeValorPorUnidade() => ValorPorUnidade.HasValue;

    [XmlElement("vIPI")]
    public double? ValorIPI
    {
        get => vIPIField;
        set
        {
            if (vIPIField is null || vIPIField.Equals(value) != true)
            {
                vIPIField = value;
                OnPropertyChanged(nameof(ValorIPI));
            }
        }
    }

    public bool ShouldSerializeValorIPI() => ValorIPI.HasValue;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */

}
