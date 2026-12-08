using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// NF-e 4.00
/// </summary>
public partial class Pagamento : INotifyPropertyChanged
{
    private List<DetalhamentoPagamento> detPagField;

    public Pagamento() : base()
    {
        detPagField = new List<DetalhamentoPagamento>();
        // Me.fatField = New TNFeInfNFeCobrFat()
    }

    [XmlElement("detPag")]
    public List<DetalhamentoPagamento> DetalhamentoPagamentos
    {
        get => detPagField;
        set
        {
            if (detPagField is null || detPagField.Equals(value) != true)
            {
                detPagField = value;
                OnPropertyChanged("detPag");
            }
        }
    }

    [XmlIgnore]
    public decimal? vTroco { get; set; }

    [XmlElement("vTroco")]
    public string vTroco_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vTroco, 2, 2);
        set => vTroco = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevTroco_XML() => vTroco.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class DetalhamentoPagamento : INotifyPropertyChanged
{
    private FormaDePagamento? indPagField; // = FormaDePagamento.Vista
    private FormaPagamento tPagField = FormaPagamento.SemPagto;

    private double? vPagField;

    private double? vTrocoField;

    private DetalhamentoPagamentoCartao card;

    public FormaDePagamento? indPag
    {
        get => indPagField;
        set
        {
            if (indPagField.Equals(value) != true)
            {
                indPagField = value;
                OnPropertyChanged(nameof(indPag));
            }
        }
    }

    public bool ShouldSerializeindPag() => indPag.HasValue;

    public FormaPagamento tPag
    {
        get => tPagField;
        set
        {
            if (tPagField.Equals(value) != true)
            {
                tPagField = value;
                OnPropertyChanged(nameof(tPag));
            }
        }
    }

    [XmlElement("xPag")]
    public string xPag { get; set; }

    public double? vPag
    {
        get => vPagField;
        set
        {
            if (vPagField is null || vPagField.Equals(value) != true)
            {
                vPagField = value;
                OnPropertyChanged(nameof(vPag));
            }
        }
    }

    public bool ShouldSerializevPag() => vPagField.HasValue;

    [XmlIgnore]
    public DateTime? dPag { get; set; }

    [XmlElement("dPag")]
    public string dPag_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Date(dPag);
        set => dPag = EficazFramework.SPED.Schemas.DfeFormat.ParseDate(value);
    }

    public bool ShouldSerializedPag_XML() => dPag.HasValue;

    [XmlElement("CNPJPag")]
    public string CNPJPag { get; set; }

    [XmlElement("UFPag")]
    public string UFPag { get; set; }

    [XmlElement("card")]
    public DetalhamentoPagamentoCartao DetalhamentoCartao
    {
        get => card;
        set
        {
            if (card is null || card.Equals(value) != true)
            {
                card = value;
                OnPropertyChanged(nameof(DetalhamentoCartao));
            }
        }
    }

    public double? vTroco
    {
        get => vTrocoField;
        set
        {
            if (vTrocoField is null || vTrocoField.Equals(value) != true)
            {
                vTrocoField = value;
                OnPropertyChanged(nameof(vTroco));
            }
        }
    }

    public bool ShouldSerializevTroco() => vTrocoField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public override string ToString() => string.Format("Indicador {0}, Forma: {1}, valor: {2:c2}", indPag, tPag, vPag);

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class DetalhamentoPagamentoCartao : INotifyPropertyChanged
{
    private TipoIntegracaoPgCartao tpIntegraField = TipoIntegracaoPgCartao.TEF_eCommerce;

    private string cnpjField;

    private BandeiraCartaoCredito tBandField = BandeiraCartaoCredito.Outros;

    private string cAutField;

    public TipoIntegracaoPgCartao tpIntegra
    {
        get => tpIntegraField;
        set
        {
            if (tpIntegraField.Equals(value) != true)
            {
                tpIntegraField = value;
                OnPropertyChanged(nameof(tpIntegra));
            }
        }
    }

    public string CNPJ
    {
        get => cnpjField;
        set
        {
            if (cnpjField is null || cnpjField.Equals(value) != true)
            {
                cnpjField = value;
                OnPropertyChanged(nameof(CNPJ));
            }
        }
    }

    public BandeiraCartaoCredito tBand
    {
        get => tBandField;
        set
        {
            if (tBandField.Equals(value) != true)
            {
                tBandField = value;
                OnPropertyChanged(nameof(tBand));
            }
        }
    }

    public string cAut
    {
        get => cAutField;
        set
        {
            if (cAutField is null || cAutField.Equals(value) != true)
            {
                cAutField = value;
                OnPropertyChanged(nameof(cAut));
            }
        }
    }

    [XmlElement("CNPJReceb")]
    public string CNPJReceb { get; set; }

    [XmlElement("idTermPag")]
    public string idTermPag { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
