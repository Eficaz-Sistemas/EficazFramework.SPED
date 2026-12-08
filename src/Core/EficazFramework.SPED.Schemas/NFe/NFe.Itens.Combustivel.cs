using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoItemCombustivel : INotifyPropertyChanged
{
    private string cProdANPField;

    private string descANPField;

    private string cODIFField;

    private string qTempField;

    private Estado uFConsField;

    private DetalhamentoItemCombustivelCIDE cIDEField;

    private DetalhamentoItemCombustivelEncerrante encerranteField;

    public DetalhamentoItemCombustivel() : base()
    {
        // Me.cIDEField = New TNFeInfNFeDetProdCombCIDE()
    }

    [XmlElement("cProdANP")]
    public string cProdANP
    {
        get => cProdANPField;
        set
        {
            if (cProdANPField is null || cProdANPField.Equals(value) != true)
            {
                cProdANPField = value;
                OnPropertyChanged(nameof(cProdANP));
            }
        }
    }

    [XmlElement("descANP")]
    public string descANP
    {
        get => descANPField;
        set
        {
            if (descANPField is null || descANPField.Equals(value) != true)
            {
                descANPField = value;
                OnPropertyChanged(nameof(descANP));
            }
        }
    }

    [XmlIgnore]
    public decimal? pGLP { get; set; }

    [XmlElement("pGLP")]
    public string pGLP_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pGLP, 2, 4);
        set => pGLP = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepGLP_XML() => pGLP.HasValue;

    [XmlIgnore]
    public decimal? pGNn { get; set; }

    [XmlElement("pGNn")]
    public string pGNn_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pGNn, 2, 4);
        set => pGNn = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepGNn_XML() => pGNn.HasValue;

    [XmlIgnore]
    public decimal? pGNi { get; set; }

    [XmlElement("pGNi")]
    public string pGNi_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pGNi, 2, 4);
        set => pGNi = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepGNi_XML() => pGNi.HasValue;

    [XmlIgnore]
    public decimal? vPart { get; set; }

    [XmlElement("vPart")]
    public string vPart_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vPart, 2, 2);
        set => vPart = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevPart_XML() => vPart.HasValue;

    [XmlElement("CODIF")]
    public string CODIF
    {
        get => cODIFField;
        set
        {
            if (cODIFField is null || cODIFField.Equals(value) != true)
            {
                cODIFField = value;
                OnPropertyChanged(nameof(CODIF));
            }
        }
    }

    [XmlElement("qTemp")]
    public string qTemp
    {
        get => qTempField;
        set
        {
            if (qTempField is null || qTempField.Equals(value) != true)
            {
                qTempField = value;
                OnPropertyChanged(nameof(qTemp));
            }
        }
    }

    [XmlElement("UFCons")]
    public Estado UFCons
    {
        get => uFConsField;
        set
        {
            if (uFConsField.Equals(value) != true)
            {
                uFConsField = value;
                OnPropertyChanged(nameof(UFCons));
            }
        }
    }

    [XmlElement("CIDE")]
    public DetalhamentoItemCombustivelCIDE CIDE
    {
        get => cIDEField;
        set
        {
            if (cIDEField is null || cIDEField.Equals(value) != true)
            {
                cIDEField = value;
                OnPropertyChanged(nameof(CIDE));
            }
        }
    }

    [XmlElement("encerrante")]
    public DetalhamentoItemCombustivelEncerrante encerrante
    {
        get => encerranteField;
        set
        {
            if (encerranteField is null || encerranteField.Equals(value) != true)
            {
                encerranteField = value;
                OnPropertyChanged(nameof(encerrante));
            }
        }
    }

    [XmlIgnore]
    public decimal? pBio { get; set; }

    [XmlElement("pBio")]
    public string pBio_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pBio, 1, 4);
        set => pBio = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepBio_XML() => pBio.HasValue;

    [XmlElement("origComb")]
    public List<DetalhamentoItemCombustivel_origComb> origComb { get; set; } = [];

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class DetalhamentoItemCombustivelCIDE : INotifyPropertyChanged
{
    private double? qBCProdField;
    private double? vAliqProdField;
    private double? vCIDEField;

    public string qBCProd
    {
        get => Convert.ToString(qBCProdField);
        set
        {
            if (qBCProdField is null || qBCProdField.Equals(value) != true)
            {
                qBCProdField = Convert.ToDouble(value);
                OnPropertyChanged(nameof(qBCProd));
            }
        }
    }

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

    public double? vCIDE
    {
        get => vCIDEField;
        set
        {
            if (vCIDEField is null || vCIDEField.Equals(value) != true)
            {
                vCIDEField = value;
                OnPropertyChanged(nameof(vCIDE));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class DetalhamentoItemCombustivelEncerrante : INotifyPropertyChanged
{
    private string nBicoField;
    private string nBombaField;
    private string nTanqueField;
    private double? vEncIniField;
    private double? vEncFinField;

    public string nBico
    {
        get => nBicoField;
        set
        {
            if (nBicoField is null || nBicoField.Equals(value) != true)
            {
                nBicoField = value;
                OnPropertyChanged(nameof(nBico));
            }
        }
    }

    public string nBomba
    {
        get => nBombaField;
        set
        {
            if (nBombaField is null || nBombaField.Equals(value) != true)
            {
                nBombaField = value;
                OnPropertyChanged(nameof(nBomba));
            }
        }
    }

    public string nTanque
    {
        get => nTanqueField;
        set
        {
            if (nTanqueField is null || nTanqueField.Equals(value) != true)
            {
                nTanqueField = value;
                OnPropertyChanged(nameof(nTanque));
            }
        }
    }

    public double? vEncIni
    {
        get => vEncIniField;
        set
        {
            if (vEncIniField is null || vEncIniField.Equals(value) != true)
            {
                vEncIniField = value;
                OnPropertyChanged(nameof(vEncIni));
            }
        }
    }

    public double? vEncFin
    {
        get => vEncFinField;
        set
        {
            if (vEncFinField is null || vEncFinField.Equals(value) != true)
            {
                vEncFinField = value;
                OnPropertyChanged(nameof(vEncFin));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
