#nullable disable
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFeABI;

/// <summary>
/// Informações da operação (infOper).
/// </summary>
public partial class OperacaoABI : INotifyPropertyChanged
{
    private decimal? proporcaoTransmitidaField;
    private decimal? valorTotalOperacaoField;
    private string indicadorTornaField;
    private TornaABI tornaField;
    private IncorporacaoLoteABI incorporacaoLoteField;
    private RedutorAjusteImovelABI redutorAjusteImovelField;
    private string indicadorRedutorSocialField;
    private decimal? valorRedutorSocialField;
    private InstrumentoABI instrumentoField;
    private string indicadorIntermediacaoCorretagemField;
    private List<IntermediacaoCorretagemABI> intermediacoesField = [];

    [XmlIgnore()]
    public decimal? ProporcaoTransmitida
    {
        get => proporcaoTransmitidaField;
        set
        {
            if (proporcaoTransmitidaField != value)
            {
                proporcaoTransmitidaField = value;
                OnPropertyChanged(nameof(ProporcaoTransmitida));
            }
        }
    }

    [XmlElement("pTransImovel")]
    public string ProporcaoTransmitida_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ProporcaoTransmitida, 2, 4);
        set => ProporcaoTransmitida = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeProporcaoTransmitida_XML() => proporcaoTransmitidaField.HasValue;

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

    [XmlElement("indTorna")]
    public string IndicadorTorna
    {
        get => indicadorTornaField;
        set
        {
            if (!Equals(indicadorTornaField, value))
            {
                indicadorTornaField = value;
                OnPropertyChanged(nameof(IndicadorTorna));
            }
        }
    }

    [XmlElement("gTorna")]
    public TornaABI Torna
    {
        get => tornaField;
        set
        {
            if (!Equals(tornaField, value))
            {
                tornaField = value;
                OnPropertyChanged(nameof(Torna));
            }
        }
    }

    [XmlElement("gIncorpLote")]
    public IncorporacaoLoteABI IncorporacaoLote
    {
        get => incorporacaoLoteField;
        set
        {
            if (!Equals(incorporacaoLoteField, value))
            {
                incorporacaoLoteField = value;
                OnPropertyChanged(nameof(IncorporacaoLote));
            }
        }
    }

    [XmlElement("gRedAjusteImovel")]
    public RedutorAjusteImovelABI RedutorAjusteImovel
    {
        get => redutorAjusteImovelField;
        set
        {
            if (!Equals(redutorAjusteImovelField, value))
            {
                redutorAjusteImovelField = value;
                OnPropertyChanged(nameof(RedutorAjusteImovel));
            }
        }
    }

    [XmlElement("indRedSocial")]
    public string IndicadorRedutorSocial
    {
        get => indicadorRedutorSocialField;
        set
        {
            if (!Equals(indicadorRedutorSocialField, value))
            {
                indicadorRedutorSocialField = value;
                OnPropertyChanged(nameof(IndicadorRedutorSocial));
            }
        }
    }

    [XmlIgnore()]
    public decimal? ValorRedutorSocial
    {
        get => valorRedutorSocialField;
        set
        {
            if (valorRedutorSocialField != value)
            {
                valorRedutorSocialField = value;
                OnPropertyChanged(nameof(ValorRedutorSocial));
            }
        }
    }

    [XmlElement("vRedSocial")]
    public string ValorRedutorSocial_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorRedutorSocial, 2, 2);
        set => ValorRedutorSocial = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorRedutorSocial_XML() => valorRedutorSocialField.HasValue;

    [XmlElement("instrumento")]
    public InstrumentoABI Instrumento
    {
        get => instrumentoField;
        set
        {
            if (!Equals(instrumentoField, value))
            {
                instrumentoField = value;
                OnPropertyChanged(nameof(Instrumento));
            }
        }
    }

    [XmlElement("indIntermedCorret")]
    public string IndicadorIntermediacaoCorretagem
    {
        get => indicadorIntermediacaoCorretagemField;
        set
        {
            if (!Equals(indicadorIntermediacaoCorretagemField, value))
            {
                indicadorIntermediacaoCorretagemField = value;
                OnPropertyChanged(nameof(IndicadorIntermediacaoCorretagem));
            }
        }
    }

    [XmlElement("gIntermedCorret")]
    public List<IntermediacaoCorretagemABI> Intermediacoes
    {
        get => intermediacoesField;
        set
        {
            intermediacoesField = value;
            OnPropertyChanged(nameof(Intermediacoes));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Grupo Torna (gTorna).
/// </summary>
public partial class TornaABI : INotifyPropertyChanged
{
    private decimal? valorTornaField;
    private List<ImovelABI> imoveisField = [];

    [XmlIgnore()]
    public decimal? ValorTorna
    {
        get => valorTornaField;
        set
        {
            if (valorTornaField != value)
            {
                valorTornaField = value;
                OnPropertyChanged(nameof(ValorTorna));
            }
        }
    }

    [XmlElement("vTorna")]
    public string ValorTorna_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorTorna, 2, 2);
        set => ValorTorna = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorTorna_XML() => valorTornaField.HasValue;

    [XmlElement("imovelTorna")]
    public List<ImovelABI> Imoveis
    {
        get => imoveisField;
        set
        {
            imoveisField = value;
            OnPropertyChanged(nameof(Imoveis));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Alienação decorrente de incorporação, loteamento ou desmembramento (gIncorpLote).
/// </summary>
public partial class IncorporacaoLoteABI : INotifyPropertyChanged
{
    private string indicadorField;
    private string cNPJEmpreendimentoField;
    private string cIBObraField;
    private string cNOField;

    [XmlElement("indIncorpLote")]
    public string Indicador
    {
        get => indicadorField;
        set
        {
            if (!Equals(indicadorField, value))
            {
                indicadorField = value;
                OnPropertyChanged(nameof(Indicador));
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

    [XmlElement("cCIBObra")]
    public string CIBObra
    {
        get => cIBObraField;
        set
        {
            if (!Equals(cIBObraField, value))
            {
                cIBObraField = value;
                OnPropertyChanged(nameof(CIBObra));
            }
        }
    }

    [XmlElement("CNO")]
    public string CNO
    {
        get => cNOField;
        set
        {
            if (!Equals(cNOField, value))
            {
                cNOField = value;
                OnPropertyChanged(nameof(CNO));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Redutor de ajuste do imóvel (gRedAjusteImovel).
/// </summary>
public partial class RedutorAjusteImovelABI : INotifyPropertyChanged
{
    private decimal? valorInicialField;
    private decimal? valorITBIField;
    private decimal? valorLaudemioField;
    private decimal? valorContrapartidasField;
    private decimal? valorRedutorAjusteField;

    [XmlIgnore()]
    public decimal? ValorInicial
    {
        get => valorInicialField;
        set
        {
            if (valorInicialField != value)
            {
                valorInicialField = value;
                OnPropertyChanged(nameof(ValorInicial));
            }
        }
    }

    [XmlElement("vInicial")]
    public string ValorInicial_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorInicial, 2, 2);
        set => ValorInicial = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorInicial_XML() => valorInicialField.HasValue;

    [XmlIgnore()]
    public decimal? ValorITBI
    {
        get => valorITBIField;
        set
        {
            if (valorITBIField != value)
            {
                valorITBIField = value;
                OnPropertyChanged(nameof(ValorITBI));
            }
        }
    }

    [XmlElement("vITBI")]
    public string ValorITBI_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorITBI, 2, 2);
        set => ValorITBI = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorITBI_XML() => valorITBIField.HasValue;

    [XmlIgnore()]
    public decimal? ValorLaudemio
    {
        get => valorLaudemioField;
        set
        {
            if (valorLaudemioField != value)
            {
                valorLaudemioField = value;
                OnPropertyChanged(nameof(ValorLaudemio));
            }
        }
    }

    [XmlElement("vLaudemio")]
    public string ValorLaudemio_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorLaudemio, 2, 2);
        set => ValorLaudemio = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorLaudemio_XML() => valorLaudemioField.HasValue;

    [XmlIgnore()]
    public decimal? ValorContrapartidas
    {
        get => valorContrapartidasField;
        set
        {
            if (valorContrapartidasField != value)
            {
                valorContrapartidasField = value;
                OnPropertyChanged(nameof(ValorContrapartidas));
            }
        }
    }

    [XmlElement("vContrap")]
    public string ValorContrapartidas_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorContrapartidas, 2, 2);
        set => ValorContrapartidas = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorContrapartidas_XML() => valorContrapartidasField.HasValue;

    [XmlIgnore()]
    public decimal? ValorRedutorAjuste
    {
        get => valorRedutorAjusteField;
        set
        {
            if (valorRedutorAjusteField != value)
            {
                valorRedutorAjusteField = value;
                OnPropertyChanged(nameof(ValorRedutorAjuste));
            }
        }
    }

    [XmlElement("vRedAjusteImovel")]
    public string ValorRedutorAjuste_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorRedutorAjuste, 2, 2);
        set => ValorRedutorAjuste = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorRedutorAjuste_XML() => valorRedutorAjusteField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Instrumento da operação (instrumento).
/// </summary>
public partial class InstrumentoABI : INotifyPropertyChanged
{
    private string tipoField;
    private string descricaoOutrosField;
    private DateTime? dataField;

    [XmlElement("tpInstrumento")]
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

    [XmlElement("xOutrosInst")]
    public string DescricaoOutros
    {
        get => descricaoOutrosField;
        set
        {
            if (!Equals(descricaoOutrosField, value))
            {
                descricaoOutrosField = value;
                OnPropertyChanged(nameof(DescricaoOutros));
            }
        }
    }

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

    [XmlElement("dtInstrumento")]
    public string DataXml
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Date(Data);
        set => Data = EficazFramework.SPED.Schemas.DfeFormat.ParseDate(value);
    }

    public bool ShouldSerializeDataXml() => dataField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


/// <summary>
/// Intermediação/corretagem (gIntermedCorret, 0-99).
/// </summary>
public partial class IntermediacaoCorretagemABI : INotifyPropertyChanged
{
    private string numeroField;
    private string cNPJ_CPFItemField;
    private PersonalidadeJuridicaABI cNPJ_CPFItemElementNameField;
    private string razaoSocialField;
    private decimal? valorCorretagemField;

    [XmlAttribute(AttributeName = "nCorretagem")]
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

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("IntermediadorPersonalidadeJuridica")]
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
    public PersonalidadeJuridicaABI IntermediadorPersonalidadeJuridica
    {
        get => cNPJ_CPFItemElementNameField;
        set
        {
            if (cNPJ_CPFItemElementNameField != value)
            {
                cNPJ_CPFItemElementNameField = value;
                OnPropertyChanged(nameof(IntermediadorPersonalidadeJuridica));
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

    [XmlIgnore()]
    public decimal? ValorCorretagem
    {
        get => valorCorretagemField;
        set
        {
            if (valorCorretagemField != value)
            {
                valorCorretagemField = value;
                OnPropertyChanged(nameof(ValorCorretagem));
            }
        }
    }

    [XmlElement("vCorretagem")]
    public string ValorCorretagem_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(ValorCorretagem, 2, 2);
        set => ValorCorretagem = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeValorCorretagem_XML() => valorCorretagemField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


