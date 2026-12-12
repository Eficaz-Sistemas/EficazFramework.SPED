#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Pagamento (pag).
/// </summary>
public partial class PagamentoABI : INotifyPropertyChanged
{
    private List<DetalhePagamentoImovelABI> detalhesImovelField = [];
    private List<DetalhePagamentoIncorporacaoLoteABI> detalhesIncorporacaoLoteField = [];

    [XmlElement("detPagImovel")]
    public List<DetalhePagamentoImovelABI> DetalhesImovel
    {
        get => detalhesImovelField;
        set
        {
            detalhesImovelField = value;
            OnPropertyChanged(nameof(DetalhesImovel));
        }
    }

    [XmlElement("detPagIncorpLote")]
    public List<DetalhePagamentoIncorporacaoLoteABI> DetalhesIncorporacaoLote
    {
        get => detalhesIncorporacaoLoteField;
        set
        {
            detalhesIncorporacaoLoteField = value;
            OnPropertyChanged(nameof(DetalhesIncorporacaoLote));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Detalhe do pagamento do imóvel (detPagImovel).
/// </summary>
public partial class DetalhePagamentoImovelABI : INotifyPropertyChanged
{
    private string numeroField;
    private string tipoField;
    private string descricaoField;
    private decimal? valorField;

    [XmlAttribute(AttributeName = "nDetPag")]
    public string Numero
    {
        get => numeroField;
        set
        {
            if (!Equals(numeroField, value))
            {
                numeroField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    [XmlElement("tPag")]
    public string Tipo
    {
        get => tipoField;
        set
        {
            if (!Equals(tipoField, value))
            {
                tipoField = value;
                OnPropertyChanged(nameof(Tipo));
            }
        }
    }

    [XmlElement("xPag")]
    public string Descricao
    {
        get => descricaoField;
        set
        {
            if (!Equals(descricaoField, value))
            {
                descricaoField = value;
                OnPropertyChanged(nameof(Descricao));
            }
        }
    }

    [XmlIgnore()]
    public decimal? Valor
    {
        get => valorField;
        set
        {
            if (valorField != value)
            {
                valorField = value;
                OnPropertyChanged(nameof(Valor));
            }
        }
    }

    [XmlElement("vPag")]
    public string Valor_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Valor, 2, 2);
        set => Valor = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValor_XML() => valorField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Detalhe do pagamento da incorporação de lote (detPagIncorpLote).
/// </summary>
public partial class DetalhePagamentoIncorporacaoLoteABI : INotifyPropertyChanged
{
    private string numeroField;
    private string tipoParcelaField;
    private string numeroParcelaField;
    private string descricaoParcelaField;

    [XmlAttribute(AttributeName = "nDetPag")]
    public string Numero
    {
        get => numeroField;
        set
        {
            if (!Equals(numeroField, value))
            {
                numeroField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    [XmlElement("tParcela")]
    public string TipoParcela
    {
        get => tipoParcelaField;
        set
        {
            if (!Equals(tipoParcelaField, value))
            {
                tipoParcelaField = value;
                OnPropertyChanged(nameof(TipoParcela));
            }
        }
    }

    [XmlElement("nParcela")]
    public string NumeroParcela
    {
        get => numeroParcelaField;
        set
        {
            if (!Equals(numeroParcelaField, value))
            {
                numeroParcelaField = value;
                OnPropertyChanged(nameof(NumeroParcela));
            }
        }
    }

    [XmlElement("xParcela")]
    public string DescricaoParcela
    {
        get => descricaoParcelaField;
        set
        {
            if (!Equals(descricaoParcelaField, value))
            {
                descricaoParcelaField = value;
                OnPropertyChanged(nameof(DescricaoParcela));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


