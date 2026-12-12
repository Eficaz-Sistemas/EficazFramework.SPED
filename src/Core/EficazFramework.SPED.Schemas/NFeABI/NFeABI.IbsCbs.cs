#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Informações da tributação (gInfTrib).
/// </summary>
public partial class TributacaoABI : INotifyPropertyChanged
{
    private CompraGovernamentalABI compraGovernamentalField;
    private IbsCbsABI iBSCBSField;

    [XmlElement("gCompraGov")]
    public CompraGovernamentalABI CompraGovernamental
    {
        get => compraGovernamentalField;
        set
        {
            if (!Equals(compraGovernamentalField, value))
            {
                compraGovernamentalField = value;
                OnPropertyChanged(nameof(CompraGovernamental));
            }
        }
    }

    [XmlElement("IBSCBS")]
    public IbsCbsABI IBSCBS
    {
        get => iBSCBSField;
        set
        {
            if (!Equals(iBSCBSField, value))
            {
                iBSCBSField = value;
                OnPropertyChanged(nameof(IBSCBS));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Grupo de compra governamental (gCompraGov).
/// </summary>
public partial class CompraGovernamentalABI : INotifyPropertyChanged
{
    private string tipoEnteField;
    private decimal? percentualReducaoField;
    private string tipoOperacaoField;

    [XmlElement("tpEnteGov")]
    public string TipoEnte
    {
        get => tipoEnteField;
        set
        {
            if (!Equals(tipoEnteField, value))
            {
                tipoEnteField = value;
                OnPropertyChanged(nameof(TipoEnte));
            }
        }
    }

    [XmlIgnore()]
    public decimal? PercentualReducao
    {
        get => percentualReducaoField;
        set
        {
            if (percentualReducaoField != value)
            {
                percentualReducaoField = value;
                OnPropertyChanged(nameof(PercentualReducao));
            }
        }
    }

    [XmlElement("pRedutor")]
    public string PercentualReducao_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(PercentualReducao, 2, 4);
        set => PercentualReducao = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializePercentualReducao_XML() => percentualReducaoField.HasValue;

    [XmlElement("tpOperGov")]
    public string TipoOperacao
    {
        get => tipoOperacaoField;
        set
        {
            if (!Equals(tipoOperacaoField, value))
            {
                tipoOperacaoField = value;
                OnPropertyChanged(nameof(TipoOperacao));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Informações do IBS e da CBS (IBSCBS).
/// </summary>
public partial class IbsCbsABI : INotifyPropertyChanged
{
    private string cSTField;
    private string classificacaoTributariaField;
    private GrupoIbsCbsABI grupoIBSCBSField;
    private EstornoCreditoABI estornoCreditoField;

    [XmlElement("CST")]
    public string CST
    {
        get => cSTField;
        set
        {
            if (!Equals(cSTField, value))
            {
                cSTField = value;
                OnPropertyChanged(nameof(CST));
            }
        }
    }

    [XmlElement("cClassTrib")]
    public string ClassificacaoTributaria
    {
        get => classificacaoTributariaField;
        set
        {
            if (!Equals(classificacaoTributariaField, value))
            {
                classificacaoTributariaField = value;
                OnPropertyChanged(nameof(ClassificacaoTributaria));
            }
        }
    }

    [XmlElement("gIBSCBS")]
    public GrupoIbsCbsABI GrupoIBSCBS
    {
        get => grupoIBSCBSField;
        set
        {
            if (!Equals(grupoIBSCBSField, value))
            {
                grupoIBSCBSField = value;
                OnPropertyChanged(nameof(GrupoIBSCBS));
            }
        }
    }

    [XmlElement("gEstornoCred")]
    public EstornoCreditoABI EstornoCredito
    {
        get => estornoCreditoField;
        set
        {
            if (!Equals(estornoCreditoField, value))
            {
                estornoCreditoField = value;
                OnPropertyChanged(nameof(EstornoCredito));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Grupo de informações do IBS e da CBS (gIBSCBS).
/// </summary>
public partial class GrupoIbsCbsABI : INotifyPropertyChanged
{
    private PagamentoAntecipadoInfoABI pagamentoAntecipadoField;
    private decimal? valorOperacaoIndividualField;
    private decimal? valorTornaIndividualField;
    private decimal? valorRedutorAjusteIndividualField;
    private decimal? valorRedutorSocialIndividualField;
    private decimal? baseCalculoField;
    private IbsUFABI iBSUFField;
    private IbsMunABI iBSMunField;
    private CbsABI cBSField;
    private TributacaoCompraGovABI tributacaoCompraGovField;

    [XmlElement("gInfPagAntecip")]
    public PagamentoAntecipadoInfoABI PagamentoAntecipado
    {
        get => pagamentoAntecipadoField;
        set
        {
            if (!Equals(pagamentoAntecipadoField, value))
            {
                pagamentoAntecipadoField = value;
                OnPropertyChanged(nameof(PagamentoAntecipado));
            }
        }
    }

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

    [XmlIgnore()]
    public decimal? ValorTornaIndividual
    {
        get => valorTornaIndividualField;
        set
        {
            if (valorTornaIndividualField != value)
            {
                valorTornaIndividualField = value;
                OnPropertyChanged(nameof(ValorTornaIndividual));
            }
        }
    }

    [XmlElement("vTornaIndiv")]
    public string ValorTornaIndividual_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorTornaIndividual, 2, 2);
        set => ValorTornaIndividual = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorTornaIndividual_XML() => valorTornaIndividualField.HasValue;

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

    [XmlElement("gIBSUF")]
    public IbsUFABI IBSUF
    {
        get => iBSUFField;
        set
        {
            if (!Equals(iBSUFField, value))
            {
                iBSUFField = value;
                OnPropertyChanged(nameof(IBSUF));
            }
        }
    }

    [XmlElement("gIBSMun")]
    public IbsMunABI IBSMun
    {
        get => iBSMunField;
        set
        {
            if (!Equals(iBSMunField, value))
            {
                iBSMunField = value;
                OnPropertyChanged(nameof(IBSMun));
            }
        }
    }

    [XmlElement("gCBS")]
    public CbsABI CBS
    {
        get => cBSField;
        set
        {
            if (!Equals(cBSField, value))
            {
                cBSField = value;
                OnPropertyChanged(nameof(CBS));
            }
        }
    }

    [XmlElement("gTribCompraGov")]
    public TributacaoCompraGovABI TributacaoCompraGov
    {
        get => tributacaoCompraGovField;
        set
        {
            if (!Equals(tributacaoCompraGovField, value))
            {
                tributacaoCompraGovField = value;
                OnPropertyChanged(nameof(TributacaoCompraGov));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Informações de pagamento antecipado (gInfPagAntecip).
/// </summary>
public partial class PagamentoAntecipadoInfoABI : INotifyPropertyChanged
{
    private decimal? valorField;
    private DateTime? dataField;
    private string indicadorCNPJEmpreendimentoField;
    private string cNPJEmpreendimentoField;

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

    [XmlElement("vPagAntecip")]
    public string Valor_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Valor, 2, 2);
        set => Valor = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValor_XML() => valorField.HasValue;

    [XmlIgnore()]
    public DateTime? Data
    {
        get => dataField;
        set
        {
            if (dataField != value)
            {
                dataField = value;
                OnPropertyChanged(nameof(Data));
            }
        }
    }

    [XmlElement("dtPagAntecip")]
    public string DataXml
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Date(Data);
        set => Data = EficazFramework.SPED.Schemas.DfeFormat.ParseDate(value);
    }

    public bool ShouldSerializeDataXml() => dataField.HasValue;

    [XmlElement("indCNPJempImob")]
    public string IndicadorCNPJEmpreendimento
    {
        get => indicadorCNPJEmpreendimentoField;
        set
        {
            if (!Equals(indicadorCNPJEmpreendimentoField, value))
            {
                indicadorCNPJEmpreendimentoField = value;
                OnPropertyChanged(nameof(IndicadorCNPJEmpreendimento));
            }
        }
    }

    [XmlElement("CNPJempImob")]
    public string CNPJEmpreendimento
    {
        get => cNPJEmpreendimentoField;
        set
        {
            if (!Equals(cNPJEmpreendimentoField, value))
            {
                cNPJEmpreendimentoField = value;
                OnPropertyChanged(nameof(CNPJEmpreendimento));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Redução de alíquota (gRed).
/// </summary>
public partial class ReducaoAliquotaABI : INotifyPropertyChanged
{
    private decimal? percentualReducaoField;
    private decimal? aliquotaEfetivaField;

    [XmlIgnore()]
    public decimal? PercentualReducao
    {
        get => percentualReducaoField;
        set
        {
            if (percentualReducaoField != value)
            {
                percentualReducaoField = value;
                OnPropertyChanged(nameof(PercentualReducao));
            }
        }
    }

    [XmlElement("pRedAliq")]
    public string PercentualReducao_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(PercentualReducao, 2, 4);
        set => PercentualReducao = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializePercentualReducao_XML() => percentualReducaoField.HasValue;

    [XmlIgnore()]
    public decimal? AliquotaEfetiva
    {
        get => aliquotaEfetivaField;
        set
        {
            if (aliquotaEfetivaField != value)
            {
                aliquotaEfetivaField = value;
                OnPropertyChanged(nameof(AliquotaEfetiva));
            }
        }
    }

    [XmlElement("pAliqEfet")]
    public string AliquotaEfetiva_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(AliquotaEfetiva, 2, 4);
        set => AliquotaEfetiva = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquotaEfetiva_XML() => aliquotaEfetivaField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// IBS de competência das UF (gIBSUF).
/// </summary>
public partial class IbsUFABI : INotifyPropertyChanged
{
    private decimal? aliquotaField;
    private ReducaoAliquotaABI reducaoField;
    private decimal? valorField;

    [XmlIgnore()]
    public decimal? Aliquota
    {
        get => aliquotaField;
        set
        {
            if (aliquotaField != value)
            {
                aliquotaField = value;
                OnPropertyChanged(nameof(Aliquota));
            }
        }
    }

    [XmlElement("pIBSUF")]
    public string Aliquota_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Aliquota, 2, 4);
        set => Aliquota = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquota_XML() => aliquotaField.HasValue;

    [XmlElement("gRed")]
    public ReducaoAliquotaABI Reducao
    {
        get => reducaoField;
        set
        {
            if (!Equals(reducaoField, value))
            {
                reducaoField = value;
                OnPropertyChanged(nameof(Reducao));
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

    [XmlElement("vIBSUF")]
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
/// IBS de competência dos municípios (gIBSMun).
/// </summary>
public partial class IbsMunABI : INotifyPropertyChanged
{
    private decimal? aliquotaField;
    private ReducaoAliquotaABI reducaoField;
    private decimal? valorField;

    [XmlIgnore()]
    public decimal? Aliquota
    {
        get => aliquotaField;
        set
        {
            if (aliquotaField != value)
            {
                aliquotaField = value;
                OnPropertyChanged(nameof(Aliquota));
            }
        }
    }

    [XmlElement("pIBSMun")]
    public string Aliquota_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Aliquota, 2, 4);
        set => Aliquota = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquota_XML() => aliquotaField.HasValue;

    [XmlElement("gRed")]
    public ReducaoAliquotaABI Reducao
    {
        get => reducaoField;
        set
        {
            if (!Equals(reducaoField, value))
            {
                reducaoField = value;
                OnPropertyChanged(nameof(Reducao));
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

    [XmlElement("vIBSMun")]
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
/// CBS (gCBS).
/// </summary>
public partial class CbsABI : INotifyPropertyChanged
{
    private decimal? aliquotaField;
    private ReducaoAliquotaABI reducaoField;
    private decimal? valorField;

    [XmlIgnore()]
    public decimal? Aliquota
    {
        get => aliquotaField;
        set
        {
            if (aliquotaField != value)
            {
                aliquotaField = value;
                OnPropertyChanged(nameof(Aliquota));
            }
        }
    }

    [XmlElement("pCBS")]
    public string Aliquota_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Aliquota, 2, 4);
        set => Aliquota = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquota_XML() => aliquotaField.HasValue;

    [XmlElement("gRed")]
    public ReducaoAliquotaABI Reducao
    {
        get => reducaoField;
        set
        {
            if (!Equals(reducaoField, value))
            {
                reducaoField = value;
                OnPropertyChanged(nameof(Reducao));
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

    [XmlElement("vCBS")]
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
/// Tributação regular em compra governamental (gTribCompraGov).
/// </summary>
public partial class TributacaoCompraGovABI : INotifyPropertyChanged
{
    private decimal? aliquotaIBSUFField;
    private decimal? valorIBSUFField;
    private decimal? aliquotaIBSMunField;
    private decimal? valorIBSMunField;
    private decimal? aliquotaCBSField;
    private decimal? valorCBSField;

    [XmlIgnore()]
    public decimal? AliquotaIBSUF
    {
        get => aliquotaIBSUFField;
        set
        {
            if (aliquotaIBSUFField != value)
            {
                aliquotaIBSUFField = value;
                OnPropertyChanged(nameof(AliquotaIBSUF));
            }
        }
    }

    [XmlElement("pAliqIBSUF")]
    public string AliquotaIBSUF_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(AliquotaIBSUF, 2, 4);
        set => AliquotaIBSUF = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquotaIBSUF_XML() => aliquotaIBSUFField.HasValue;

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

    [XmlElement("vTribIBSUF")]
    public string ValorIBSUF_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorIBSUF, 2, 2);
        set => ValorIBSUF = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorIBSUF_XML() => valorIBSUFField.HasValue;

    [XmlIgnore()]
    public decimal? AliquotaIBSMun
    {
        get => aliquotaIBSMunField;
        set
        {
            if (aliquotaIBSMunField != value)
            {
                aliquotaIBSMunField = value;
                OnPropertyChanged(nameof(AliquotaIBSMun));
            }
        }
    }

    [XmlElement("pAliqIBSMun")]
    public string AliquotaIBSMun_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(AliquotaIBSMun, 2, 4);
        set => AliquotaIBSMun = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquotaIBSMun_XML() => aliquotaIBSMunField.HasValue;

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

    [XmlElement("vTribIBSMun")]
    public string ValorIBSMun_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorIBSMun, 2, 2);
        set => ValorIBSMun = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorIBSMun_XML() => valorIBSMunField.HasValue;

    [XmlIgnore()]
    public decimal? AliquotaCBS
    {
        get => aliquotaCBSField;
        set
        {
            if (aliquotaCBSField != value)
            {
                aliquotaCBSField = value;
                OnPropertyChanged(nameof(AliquotaCBS));
            }
        }
    }

    [XmlElement("pAliqCBS")]
    public string AliquotaCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(AliquotaCBS, 2, 4);
        set => AliquotaCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquotaCBS_XML() => aliquotaCBSField.HasValue;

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

    [XmlElement("vTribCBS")]
    public string ValorCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorCBS, 2, 2);
        set => ValorCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorCBS_XML() => valorCBSField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Estorno de crédito (gEstornoCred).
/// </summary>
public partial class EstornoCreditoABI : INotifyPropertyChanged
{
    private decimal? valorIBSField;
    private decimal? valorCBSField;

    [XmlIgnore()]
    public decimal? ValorIBS
    {
        get => valorIBSField;
        set
        {
            if (valorIBSField != value)
            {
                valorIBSField = value;
                OnPropertyChanged(nameof(ValorIBS));
            }
        }
    }

    [XmlElement("vIBSEstCred")]
    public string ValorIBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorIBS, 2, 2);
        set => ValorIBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorIBS_XML() => valorIBSField.HasValue;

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

    [XmlElement("vCBSEstCred")]
    public string ValorCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorCBS, 2, 2);
        set => ValorCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorCBS_XML() => valorCBSField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Informações da tributação do regime de transição (gInfTribTransic).
/// </summary>
public partial class TributacaoTransicaoABI : INotifyPropertyChanged
{
    private string cNPJ_CPFItemField;
    private PersonalidadeJuridicaABI cNPJ_CPFItemElementNameField;
    private string razaoSocialField;
    private IbsCbsTransicaoABI iBSCBSField;

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("ContribuintePersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => cNPJ_CPFItemField;
        set
        {
            if (!Equals(cNPJ_CPFItemField, value))
            {
                cNPJ_CPFItemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public PersonalidadeJuridicaABI ContribuintePersonalidadeJuridica
    {
        get => cNPJ_CPFItemElementNameField;
        set
        {
            if (cNPJ_CPFItemElementNameField != value)
            {
                cNPJ_CPFItemElementNameField = value;
                OnPropertyChanged(nameof(ContribuintePersonalidadeJuridica));
            }
        }
    }

    [XmlElement("xNome")]
    public string RazaoSocial
    {
        get => razaoSocialField;
        set
        {
            if (!Equals(razaoSocialField, value))
            {
                razaoSocialField = value;
                OnPropertyChanged(nameof(RazaoSocial));
            }
        }
    }

    [XmlElement("IBSCBS")]
    public IbsCbsTransicaoABI IBSCBS
    {
        get => iBSCBSField;
        set
        {
            if (!Equals(iBSCBSField, value))
            {
                iBSCBSField = value;
                OnPropertyChanged(nameof(IBSCBS));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// IBS/CBS do regime de transição.
/// </summary>
public partial class IbsCbsTransicaoABI : INotifyPropertyChanged
{
    private string cSTField;
    private string classificacaoTributariaField;
    private ExigibilidadeSuspensaABI exigibilidadeSuspensaField;
    private GrupoIbsCbsTransicaoABI grupoIBSCBSField;

    [XmlElement("CST")]
    public string CST
    {
        get => cSTField;
        set
        {
            if (!Equals(cSTField, value))
            {
                cSTField = value;
                OnPropertyChanged(nameof(CST));
            }
        }
    }

    [XmlElement("cClassTrib")]
    public string ClassificacaoTributaria
    {
        get => classificacaoTributariaField;
        set
        {
            if (!Equals(classificacaoTributariaField, value))
            {
                classificacaoTributariaField = value;
                OnPropertyChanged(nameof(ClassificacaoTributaria));
            }
        }
    }

    [XmlElement("gExigSusp")]
    public ExigibilidadeSuspensaABI ExigibilidadeSuspensa
    {
        get => exigibilidadeSuspensaField;
        set
        {
            if (!Equals(exigibilidadeSuspensaField, value))
            {
                exigibilidadeSuspensaField = value;
                OnPropertyChanged(nameof(ExigibilidadeSuspensa));
            }
        }
    }

    [XmlElement("gIBSCBSTransic")]
    public GrupoIbsCbsTransicaoABI GrupoIBSCBS
    {
        get => grupoIBSCBSField;
        set
        {
            if (!Equals(grupoIBSCBSField, value))
            {
                grupoIBSCBSField = value;
                OnPropertyChanged(nameof(GrupoIBSCBS));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Exigibilidade suspensa (gExigSusp).
/// </summary>
public partial class ExigibilidadeSuspensaABI : INotifyPropertyChanged
{
    private string tipoSuspensaoField;
    private string numeroProcessoField;

    [XmlElement("tpSusp")]
    public string TipoSuspensao
    {
        get => tipoSuspensaoField;
        set
        {
            if (!Equals(tipoSuspensaoField, value))
            {
                tipoSuspensaoField = value;
                OnPropertyChanged(nameof(TipoSuspensao));
            }
        }
    }

    [XmlElement("nProcesso")]
    public string NumeroProcesso
    {
        get => numeroProcessoField;
        set
        {
            if (!Equals(numeroProcessoField, value))
            {
                numeroProcessoField = value;
                OnPropertyChanged(nameof(NumeroProcesso));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Grupo de IBS/CBS da transição (gIBSCBSTransic).
/// </summary>
public partial class GrupoIbsCbsTransicaoABI : INotifyPropertyChanged
{
    private string cNPJIncorporadoraField;
    private DateTime? dataRecebimentoUnicoField;
    private decimal? valorRecebidoRETField;
    private decimal? valorFinanciadoRETField;
    private decimal? valorReceitaTotalField;
    private decimal? baseCalculoField;
    private IbsUFTransicaoABI iBSUFField;
    private IbsMunTransicaoABI iBSMunField;
    private CbsTransicaoABI cBSField;

    [XmlElement("CNPJIncImob")]
    public string CNPJIncorporadora
    {
        get => cNPJIncorporadoraField;
        set
        {
            if (!Equals(cNPJIncorporadoraField, value))
            {
                cNPJIncorporadoraField = value;
                OnPropertyChanged(nameof(CNPJIncorporadora));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataRecebimentoUnico
    {
        get => dataRecebimentoUnicoField;
        set
        {
            if (dataRecebimentoUnicoField != value)
            {
                dataRecebimentoUnicoField = value;
                OnPropertyChanged(nameof(DataRecebimentoUnico));
            }
        }
    }

    [XmlElement("dtRecUni")]
    public string DataRecebimentoUnicoXml
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Date(DataRecebimentoUnico);
        set => DataRecebimentoUnico = EficazFramework.SPED.Schemas.DfeFormat.ParseDate(value);
    }

    public bool ShouldSerializeDataRecebimentoUnicoXml() => dataRecebimentoUnicoField.HasValue;

    [XmlIgnore()]
    public decimal? ValorRecebidoRET
    {
        get => valorRecebidoRETField;
        set
        {
            if (valorRecebidoRETField != value)
            {
                valorRecebidoRETField = value;
                OnPropertyChanged(nameof(ValorRecebidoRET));
            }
        }
    }

    [XmlElement("vRecRecebRET")]
    public string ValorRecebidoRET_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorRecebidoRET, 2, 2);
        set => ValorRecebidoRET = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorRecebidoRET_XML() => valorRecebidoRETField.HasValue;

    [XmlIgnore()]
    public decimal? ValorFinanciadoRET
    {
        get => valorFinanciadoRETField;
        set
        {
            if (valorFinanciadoRETField != value)
            {
                valorFinanciadoRETField = value;
                OnPropertyChanged(nameof(ValorFinanciadoRET));
            }
        }
    }

    [XmlElement("vRecFinRET")]
    public string ValorFinanciadoRET_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorFinanciadoRET, 2, 2);
        set => ValorFinanciadoRET = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorFinanciadoRET_XML() => valorFinanciadoRETField.HasValue;

    [XmlIgnore()]
    public decimal? ValorReceitaTotal
    {
        get => valorReceitaTotalField;
        set
        {
            if (valorReceitaTotalField != value)
            {
                valorReceitaTotalField = value;
                OnPropertyChanged(nameof(ValorReceitaTotal));
            }
        }
    }

    [XmlElement("vRecTotal")]
    public string ValorReceitaTotal_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorReceitaTotal, 2, 2);
        set => ValorReceitaTotal = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorReceitaTotal_XML() => valorReceitaTotalField.HasValue;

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

    [XmlElement("gIBSUF")]
    public IbsUFTransicaoABI IBSUF
    {
        get => iBSUFField;
        set
        {
            if (!Equals(iBSUFField, value))
            {
                iBSUFField = value;
                OnPropertyChanged(nameof(IBSUF));
            }
        }
    }

    [XmlElement("gIBSMun")]
    public IbsMunTransicaoABI IBSMun
    {
        get => iBSMunField;
        set
        {
            if (!Equals(iBSMunField, value))
            {
                iBSMunField = value;
                OnPropertyChanged(nameof(IBSMun));
            }
        }
    }

    [XmlElement("gCBS")]
    public CbsTransicaoABI CBS
    {
        get => cBSField;
        set
        {
            if (!Equals(cBSField, value))
            {
                cBSField = value;
                OnPropertyChanged(nameof(CBS));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// IBS UF na transição.
/// </summary>
public partial class IbsUFTransicaoABI : INotifyPropertyChanged
{
    private decimal? aliquotaField;
    private decimal? valorField;

    [XmlIgnore()]
    public decimal? Aliquota
    {
        get => aliquotaField;
        set
        {
            if (aliquotaField != value)
            {
                aliquotaField = value;
                OnPropertyChanged(nameof(Aliquota));
            }
        }
    }

    [XmlElement("pIBSUF")]
    public string Aliquota_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Aliquota, 2, 4);
        set => Aliquota = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquota_XML() => aliquotaField.HasValue;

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

    [XmlElement("vIBSUF")]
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
/// IBS municipal na transição.
/// </summary>
public partial class IbsMunTransicaoABI : INotifyPropertyChanged
{
    private decimal? aliquotaField;
    private decimal? valorField;

    [XmlIgnore()]
    public decimal? Aliquota
    {
        get => aliquotaField;
        set
        {
            if (aliquotaField != value)
            {
                aliquotaField = value;
                OnPropertyChanged(nameof(Aliquota));
            }
        }
    }

    [XmlElement("pIBSMun")]
    public string Aliquota_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Aliquota, 2, 4);
        set => Aliquota = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquota_XML() => aliquotaField.HasValue;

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

    [XmlElement("vIBSMun")]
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
/// CBS na transição.
/// </summary>
public partial class CbsTransicaoABI : INotifyPropertyChanged
{
    private decimal? aliquotaField;
    private decimal? valorField;

    [XmlIgnore()]
    public decimal? Aliquota
    {
        get => aliquotaField;
        set
        {
            if (aliquotaField != value)
            {
                aliquotaField = value;
                OnPropertyChanged(nameof(Aliquota));
            }
        }
    }

    [XmlElement("pCBS")]
    public string Aliquota_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Aliquota, 2, 4);
        set => Aliquota = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeAliquota_XML() => aliquotaField.HasValue;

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

    [XmlElement("vCBS")]
    public string Valor_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(Valor, 2, 2);
        set => Valor = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValor_XML() => valorField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


