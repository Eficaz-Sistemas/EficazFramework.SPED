#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Totais da NFe-ABI (total).
/// </summary>
public partial class TotaisABI : INotifyPropertyChanged
{
    private decimal? valorTotalOperacaoField;
    private decimal? valorOperacaoIndividualField;
    private TotaisTributosABI tributosField;
    private decimal? valorNFField;

    [XmlIgnore()]
    public decimal? ValorTotalOperacao
    {
        get => valorTotalOperacaoField;
        set
        {
            if (valorTotalOperacaoField != value)
            {
                valorTotalOperacaoField = value;
                OnPropertyChanged(nameof(ValorTotalOperacao));
            }
        }
    }

    [XmlElement("vTotalOperacao")]
    public string ValorTotalOperacao_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorTotalOperacao, 2, 2);
        set => ValorTotalOperacao = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorTotalOperacao_XML() => valorTotalOperacaoField.HasValue;

    [XmlIgnore()]
    public decimal? ValorOperacaoIndividual
    {
        get => valorOperacaoIndividualField;
        set
        {
            if (valorOperacaoIndividualField != value)
            {
                valorOperacaoIndividualField = value;
                OnPropertyChanged(nameof(ValorOperacaoIndividual));
            }
        }
    }

    [XmlElement("vOperacIndiv")]
    public string ValorOperacaoIndividual_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorOperacaoIndividual, 2, 2);
        set => ValorOperacaoIndividual = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorOperacaoIndividual_XML() => valorOperacaoIndividualField.HasValue;

    [XmlElement("tribTot")]
    public TotaisTributosABI Tributos
    {
        get => tributosField;
        set
        {
            if (!Equals(tributosField, value))
            {
                tributosField = value;
                OnPropertyChanged(nameof(Tributos));
            }
        }
    }

    [XmlIgnore()]
    public decimal? ValorNF
    {
        get => valorNFField;
        set
        {
            if (valorNFField != value)
            {
                valorNFField = value;
                OnPropertyChanged(nameof(ValorNF));
            }
        }
    }

    [XmlElement("vNF")]
    public string ValorNF_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorNF, 2, 2);
        set => ValorNF = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorNF_XML() => valorNFField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Totais dos tributos (tribTot).
/// </summary>
public partial class TotaisTributosABI : INotifyPropertyChanged
{
    private decimal? valorRedutorAjusteIndividualField;
    private decimal? valorRedutorSocialIndividualField;
    private decimal? baseCalculoField;
    private decimal? valorIBSUFField;
    private decimal? valorIBSMunField;
    private decimal? valorCBSField;

    [XmlIgnore()]
    public decimal? ValorRedutorAjusteIndividual
    {
        get => valorRedutorAjusteIndividualField;
        set
        {
            if (valorRedutorAjusteIndividualField != value)
            {
                valorRedutorAjusteIndividualField = value;
                OnPropertyChanged(nameof(ValorRedutorAjusteIndividual));
            }
        }
    }

    [XmlElement("vRedAjusteIndiv")]
    public string ValorRedutorAjusteIndividual_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorRedutorAjusteIndividual, 2, 2);
        set => ValorRedutorAjusteIndividual = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorRedutorAjusteIndividual_XML() => valorRedutorAjusteIndividualField.HasValue;

    [XmlIgnore()]
    public decimal? ValorRedutorSocialIndividual
    {
        get => valorRedutorSocialIndividualField;
        set
        {
            if (valorRedutorSocialIndividualField != value)
            {
                valorRedutorSocialIndividualField = value;
                OnPropertyChanged(nameof(ValorRedutorSocialIndividual));
            }
        }
    }

    [XmlElement("vRedSocialIndiv")]
    public string ValorRedutorSocialIndividual_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorRedutorSocialIndividual, 2, 2);
        set => ValorRedutorSocialIndividual = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorRedutorSocialIndividual_XML() => valorRedutorSocialIndividualField.HasValue;

    [XmlIgnore()]
    public decimal? BaseCalculo
    {
        get => baseCalculoField;
        set
        {
            if (baseCalculoField != value)
            {
                baseCalculoField = value;
                OnPropertyChanged(nameof(BaseCalculo));
            }
        }
    }

    [XmlElement("vBC")]
    public string BaseCalculo_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(BaseCalculo, 2, 2);
        set => BaseCalculo = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeBaseCalculo_XML() => baseCalculoField.HasValue;

    [XmlIgnore()]
    public decimal? ValorIBSUF
    {
        get => valorIBSUFField;
        set
        {
            if (valorIBSUFField != value)
            {
                valorIBSUFField = value;
                OnPropertyChanged(nameof(ValorIBSUF));
            }
        }
    }

    [XmlElement("vIBSUF")]
    public string ValorIBSUF_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorIBSUF, 2, 2);
        set => ValorIBSUF = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorIBSUF_XML() => valorIBSUFField.HasValue;

    [XmlIgnore()]
    public decimal? ValorIBSMun
    {
        get => valorIBSMunField;
        set
        {
            if (valorIBSMunField != value)
            {
                valorIBSMunField = value;
                OnPropertyChanged(nameof(ValorIBSMun));
            }
        }
    }

    [XmlElement("vIBSMun")]
    public string ValorIBSMun_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorIBSMun, 2, 2);
        set => ValorIBSMun = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorIBSMun_XML() => valorIBSMunField.HasValue;

    [XmlIgnore()]
    public decimal? ValorCBS
    {
        get => valorCBSField;
        set
        {
            if (valorCBSField != value)
            {
                valorCBSField = value;
                OnPropertyChanged(nameof(ValorCBS));
            }
        }
    }

    [XmlElement("vCBS")]
    public string ValorCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorCBS, 2, 2);
        set => ValorCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorCBS_XML() => valorCBSField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


