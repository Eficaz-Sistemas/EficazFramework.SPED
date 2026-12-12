#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Identificação do imóvel (imovel; também usado em imovelTorna).
/// </summary>
public partial class ImovelABI : INotifyPropertyChanged
{
    private TipoImovelABI tipoField;
    private CadastroImovelABI cadastroField;
    private string especieField;
    private string descricaoOutrasEspeciesField;
    private string enquadramentoField;
    private Endereco enderecoField;
    private string observacaoLocalField;
    private decimal? areaTotalField;
    private string unidadeAreaTotalField;
    private string cartorioRegistroField;
    private string matriculaTranscricaoField;

    [XmlElement("tipo")]
    public TipoImovelABI Tipo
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

    [XmlElement("cadastro")]
    public CadastroImovelABI Cadastro
    {
        get => cadastroField;
        set
        {
            if (!Equals(cadastroField, value))
            {
                cadastroField = value;
                OnPropertyChanged(nameof(Cadastro));
            }
        }
    }

    [XmlElement("espImovel")]
    public string Especie
    {
        get => especieField;
        set
        {
            if (!Equals(especieField, value))
            {
                especieField = value;
                OnPropertyChanged(nameof(Especie));
            }
        }
    }

    [XmlElement("xOutrosEspecies")]
    public string DescricaoOutrasEspecies
    {
        get => descricaoOutrasEspeciesField;
        set
        {
            if (!Equals(descricaoOutrasEspeciesField, value))
            {
                descricaoOutrasEspeciesField = value;
                OnPropertyChanged(nameof(DescricaoOutrasEspecies));
            }
        }
    }

    [XmlElement("enquadramento")]
    public string Enquadramento
    {
        get => enquadramentoField;
        set
        {
            if (!Equals(enquadramentoField, value))
            {
                enquadramentoField = value;
                OnPropertyChanged(nameof(Enquadramento));
            }
        }
    }

    [XmlElement("enderImovel")]
    public Endereco Endereco
    {
        get => enderecoField;
        set
        {
            if (!Equals(enderecoField, value))
            {
                enderecoField = value;
                OnPropertyChanged(nameof(Endereco));
            }
        }
    }

    [XmlElement("obsLocalImovel")]
    public string ObservacaoLocal
    {
        get => observacaoLocalField;
        set
        {
            if (!Equals(observacaoLocalField, value))
            {
                observacaoLocalField = value;
                OnPropertyChanged(nameof(ObservacaoLocal));
            }
        }
    }

    [XmlIgnore()]
    public decimal? AreaTotal
    {
        get => areaTotalField;
        set
        {
            if (areaTotalField != value)
            {
                areaTotalField = value;
                OnPropertyChanged(nameof(AreaTotal));
            }
        }
    }

    [XmlElement("areaTotal")]
    public string AreaTotal_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(AreaTotal, 2, 2);
        set => AreaTotal = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAreaTotal_XML() => areaTotalField.HasValue;

    [XmlElement("uAreaTotal")]
    public string UnidadeAreaTotal
    {
        get => unidadeAreaTotalField;
        set
        {
            if (!Equals(unidadeAreaTotalField, value))
            {
                unidadeAreaTotalField = value;
                OnPropertyChanged(nameof(UnidadeAreaTotal));
            }
        }
    }

    [XmlElement("cartorioRegistro")]
    public string CartorioRegistro
    {
        get => cartorioRegistroField;
        set
        {
            if (!Equals(cartorioRegistroField, value))
            {
                cartorioRegistroField = value;
                OnPropertyChanged(nameof(CartorioRegistro));
            }
        }
    }

    [XmlElement("matricTransc")]
    public string MatriculaTranscricao
    {
        get => matriculaTranscricaoField;
        set
        {
            if (!Equals(matriculaTranscricaoField, value))
            {
                matriculaTranscricaoField = value;
                OnPropertyChanged(nameof(MatriculaTranscricao));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Informações cadastrais do imóvel (cadastro).
/// </summary>
public partial class CadastroImovelABI : INotifyPropertyChanged
{
    private string cIBField;
    private string indicadorIPTUField;
    private string numeroIPTUField;
    private string indicadorINCRAField;
    private string numeroINCRAField;
    private string indicadorRIPField;
    private string numeroRIPField;

    [XmlElement("cCIB")]
    public string CIB
    {
        get => cIBField;
        set
        {
            if (!Equals(cIBField, value))
            {
                cIBField = value;
                OnPropertyChanged(nameof(CIB));
            }
        }
    }

    [XmlElement("indIPTU")]
    public string IndicadorIPTU
    {
        get => indicadorIPTUField;
        set
        {
            if (!Equals(indicadorIPTUField, value))
            {
                indicadorIPTUField = value;
                OnPropertyChanged(nameof(IndicadorIPTU));
            }
        }
    }

    [XmlElement("nIPTU")]
    public string NumeroIPTU
    {
        get => numeroIPTUField;
        set
        {
            if (!Equals(numeroIPTUField, value))
            {
                numeroIPTUField = value;
                OnPropertyChanged(nameof(NumeroIPTU));
            }
        }
    }

    [XmlElement("indINCRA")]
    public string IndicadorINCRA
    {
        get => indicadorINCRAField;
        set
        {
            if (!Equals(indicadorINCRAField, value))
            {
                indicadorINCRAField = value;
                OnPropertyChanged(nameof(IndicadorINCRA));
            }
        }
    }

    [XmlElement("nINCRA")]
    public string NumeroINCRA
    {
        get => numeroINCRAField;
        set
        {
            if (!Equals(numeroINCRAField, value))
            {
                numeroINCRAField = value;
                OnPropertyChanged(nameof(NumeroINCRA));
            }
        }
    }

    [XmlElement("indRIP")]
    public string IndicadorRIP
    {
        get => indicadorRIPField;
        set
        {
            if (!Equals(indicadorRIPField, value))
            {
                indicadorRIPField = value;
                OnPropertyChanged(nameof(IndicadorRIP));
            }
        }
    }

    [XmlElement("nRIP")]
    public string NumeroRIP
    {
        get => numeroRIPField;
        set
        {
            if (!Equals(numeroRIPField, value))
            {
                numeroRIPField = value;
                OnPropertyChanged(nameof(NumeroRIP));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


