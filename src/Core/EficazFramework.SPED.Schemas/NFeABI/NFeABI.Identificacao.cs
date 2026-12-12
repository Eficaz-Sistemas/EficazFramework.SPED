#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Identificação da NFe-ABI (grupo ide, B01).
/// </summary>
public partial class IdentificacaoABI : INotifyPropertyChanged
{
    private OrgaoIBGE uFField;
    private string codigoNumericoField;
    private string modeloField = "77";
    private int serieField;
    private int numeroField;
    private DateTime? dataHoraEmissaoField;
    private TipoDocumentoABI tipoDocumentoField;
    private TipoImpressaoABI tipoImpressaoField;
    private ModalidadeNaturezaOperacaoABI modalidadeNaturezaField;
    private FormaEmissaoABI formaEmissaoField;
    private string siteAutorizadorField;
    private string digitoVerificadorField;
    private Ambiente ambienteField;
    private FinalidadeEmissaoABI finalidadeField;
    private string tipoPagamentoAntecipadoField;
    private ProcessoEmissaoABI processoDeEmissaoField;
    private string versaoProcessoEmissaoField;
    private ContingenciaABI contingenciaField;

    [XmlElement("cUF")]
    public OrgaoIBGE UF
    {
        get => uFField;
        set
        {
            if (!Equals(uFField, value))
            {
                uFField = value;
                OnPropertyChanged(nameof(UF));
            }
        }
    }

    [XmlElement("cNF")]
    public string CodigoNumerico
    {
        get => codigoNumericoField;
        set
        {
            if (!Equals(codigoNumericoField, value))
            {
                codigoNumericoField = value;
                OnPropertyChanged(nameof(CodigoNumerico));
            }
        }
    }

    [XmlElement("mod")]
    public string Modelo
    {
        get => modeloField;
        set
        {
            if (!Equals(modeloField, value))
            {
                modeloField = value;
                OnPropertyChanged(nameof(Modelo));
            }
        }
    }

    [XmlElement("serie")]
    public int Serie
    {
        get => serieField;
        set
        {
            if (!Equals(serieField, value))
            {
                serieField = value;
                OnPropertyChanged(nameof(Serie));
            }
        }
    }

    [XmlElement("nNF")]
    public int Numero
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

    [XmlIgnore()]
    public DateTime? DataHoraEmissao
    {
        get => dataHoraEmissaoField;
        set
        {
            if (dataHoraEmissaoField != value)
            {
                dataHoraEmissaoField = value;
                OnPropertyChanged(nameof(DataHoraEmissao));
            }
        }
    }

    [XmlElement("dhEmi")]
    public string DataHoraEmissaoXml
    {
        get => dataHoraEmissaoField.HasValue ? $"{dataHoraEmissaoField.Value:yyyy-MM-ddTHH:mm:ssK}" : null;
        set => DataHoraEmissao = string.IsNullOrWhiteSpace(value) ? null : DateTime.Parse(value);
    }

    public bool ShouldSerializeDataHoraEmissaoXml() => dataHoraEmissaoField.HasValue;

    [XmlElement("tpNF")]
    public TipoDocumentoABI TipoDocumento
    {
        get => tipoDocumentoField;
        set
        {
            if (!Equals(tipoDocumentoField, value))
            {
                tipoDocumentoField = value;
                OnPropertyChanged(nameof(TipoDocumento));
            }
        }
    }

    [XmlElement("tpImp")]
    public TipoImpressaoABI TipoImpressao
    {
        get => tipoImpressaoField;
        set
        {
            if (!Equals(tipoImpressaoField, value))
            {
                tipoImpressaoField = value;
                OnPropertyChanged(nameof(TipoImpressao));
            }
        }
    }

    [XmlElement("gModNat")]
    public ModalidadeNaturezaOperacaoABI ModalidadeNatureza
    {
        get => modalidadeNaturezaField;
        set
        {
            if (!Equals(modalidadeNaturezaField, value))
            {
                modalidadeNaturezaField = value;
                OnPropertyChanged(nameof(ModalidadeNatureza));
            }
        }
    }

    [XmlElement("tpEmis")]
    public FormaEmissaoABI FormaEmissao
    {
        get => formaEmissaoField;
        set
        {
            if (!Equals(formaEmissaoField, value))
            {
                formaEmissaoField = value;
                OnPropertyChanged(nameof(FormaEmissao));
            }
        }
    }

    [XmlElement("nSiteAutoriz")]
    public string SiteAutorizador
    {
        get => siteAutorizadorField;
        set
        {
            if (!Equals(siteAutorizadorField, value))
            {
                siteAutorizadorField = value;
                OnPropertyChanged(nameof(SiteAutorizador));
            }
        }
    }

    [XmlElement("cDV")]
    public string DigitoVerificador
    {
        get => digitoVerificadorField;
        set
        {
            if (!Equals(digitoVerificadorField, value))
            {
                digitoVerificadorField = value;
                OnPropertyChanged(nameof(DigitoVerificador));
            }
        }
    }

    [XmlElement("tpAmb")]
    public Ambiente Ambiente
    {
        get => ambienteField;
        set
        {
            if (!Equals(ambienteField, value))
            {
                ambienteField = value;
                OnPropertyChanged(nameof(Ambiente));
            }
        }
    }

    [XmlElement("finNFe")]
    public FinalidadeEmissaoABI Finalidade
    {
        get => finalidadeField;
        set
        {
            if (!Equals(finalidadeField, value))
            {
                finalidadeField = value;
                OnPropertyChanged(nameof(Finalidade));
            }
        }
    }

    [XmlElement("tpPagAnt")]
    public string TipoPagamentoAntecipado
    {
        get => tipoPagamentoAntecipadoField;
        set
        {
            if (!Equals(tipoPagamentoAntecipadoField, value))
            {
                tipoPagamentoAntecipadoField = value;
                OnPropertyChanged(nameof(TipoPagamentoAntecipado));
            }
        }
    }

    [XmlElement("procEmi")]
    public ProcessoEmissaoABI ProcessoDeEmissao
    {
        get => processoDeEmissaoField;
        set
        {
            if (!Equals(processoDeEmissaoField, value))
            {
                processoDeEmissaoField = value;
                OnPropertyChanged(nameof(ProcessoDeEmissao));
            }
        }
    }

    [XmlElement("verProc")]
    public string VersaoProcessoEmissao
    {
        get => versaoProcessoEmissaoField;
        set
        {
            if (!Equals(versaoProcessoEmissaoField, value))
            {
                versaoProcessoEmissaoField = value;
                OnPropertyChanged(nameof(VersaoProcessoEmissao));
            }
        }
    }

    [XmlElement("gCont")]
    public ContingenciaABI Contingencia
    {
        get => contingenciaField;
        set
        {
            if (!Equals(contingenciaField, value))
            {
                contingenciaField = value;
                OnPropertyChanged(nameof(Contingencia));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Grupo Modalidade e Natureza da operação (gModNat).
/// </summary>
public partial class ModalidadeNaturezaOperacaoABI : INotifyPropertyChanged
{
    private string modalidadeField;
    private string naturezaField;
    private string detalhamentoField;

    [XmlElement("modOper")]
    public string Modalidade
    {
        get => modalidadeField;
        set
        {
            if (!Equals(modalidadeField, value))
            {
                modalidadeField = value;
                OnPropertyChanged(nameof(Modalidade));
            }
        }
    }

    [XmlElement("natOper")]
    public string Natureza
    {
        get => naturezaField;
        set
        {
            if (!Equals(naturezaField, value))
            {
                naturezaField = value;
                OnPropertyChanged(nameof(Natureza));
            }
        }
    }

    [XmlElement("detOper")]
    public string Detalhamento
    {
        get => detalhamentoField;
        set
        {
            if (!Equals(detalhamentoField, value))
            {
                detalhamentoField = value;
                OnPropertyChanged(nameof(Detalhamento));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Grupo de Contingência (gCont).
/// </summary>
public partial class ContingenciaABI : INotifyPropertyChanged
{
    private DateTime? dataHoraField;
    private string justificativaField;

    [XmlIgnore()]
    public DateTime? DataHora
    {
        get => dataHoraField;
        set
        {
            if (dataHoraField != value)
            {
                dataHoraField = value;
                OnPropertyChanged(nameof(DataHora));
            }
        }
    }

    [XmlElement("dhCont")]
    public string DataHoraXml
    {
        get => dataHoraField.HasValue ? $"{dataHoraField.Value:yyyy-MM-ddTHH:mm:ssK}" : null;
        set => DataHora = string.IsNullOrWhiteSpace(value) ? null : DateTime.Parse(value);
    }

    public bool ShouldSerializeDataHoraXml() => dataHoraField.HasValue;

    [XmlElement("xJust")]
    public string Justificativa
    {
        get => justificativaField;
        set
        {
            if (!Equals(justificativaField, value))
            {
                justificativaField = value;
                OnPropertyChanged(nameof(Justificativa));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


