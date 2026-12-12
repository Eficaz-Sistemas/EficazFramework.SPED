using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class IdentificacaoNFe : INotifyPropertyChanged
{
    public IdentificacaoNFe() : base()
    {
        nFrefField = [];
    }

    private OrgaoIBGE cUFField;

    private string cNFField;

    private string natOpField;

    private FormaDePagamento? indPagField;

    private ModeloDocumento modField;

    private int serieField;

    private long nNFField;

    private DateTime? dEmiField;

    private DateTime? dhEmiField;

    private DateTime? dSaiEntField;

    private DateTime? dhSaiEntField;

    private TimeSpan? hSaiEntField;

    private OperacaoNFe tpNFField;

    private string cMunFGField;

    private string cMunFGIBSField;

    private List<ReferenciaDocFiscal> nFrefField;

    private TipoImpressao tpImpField;

    private FormaEmissao tpEmisField;

    private string cDVField;

    private Ambiente tpAmbField;

    private FinalidadeEmissao finNFeField;

    private TipoNfDebito? tpNFDebitoField;

    private TipoNfCredito? tpNFCreditoField;

    private ProcessoEmissao procEmiField;

    private string verProcField;

    private DateTime? dhContField;

    private string xJustField;

    private IndicadorConsumidorFinal _conumidorFinalField = IndicadorConsumidorFinal.Nao; // NEW 15/12/2016
    private TipoAtendimento _tpAtendimentoField; // NEW 15/12/2016
    private DestinoOperacao _destOperacao; // NEW 15/12/2016

    [XmlElement("cUF")]
    public OrgaoIBGE UF
    {
        get => cUFField;
        set
        {
            if (cUFField.Equals(value) != true)
            {
                cUFField = value;
                OnPropertyChanged(nameof(UF));
            }
        }
    }

    [XmlElement("cNF")]
    public string Chave
    {
        get => cNFField;
        set
        {
            if (cNFField is null || cNFField.Equals(value) != true)
            {
                cNFField = value;
                OnPropertyChanged(nameof(Chave));
            }
        }
    }

    [XmlElement("natOp")]
    public string NaturezaOperacao
    {
        get => natOpField;
        set
        {
            if (natOpField is null || natOpField.Equals(value) != true)
            {
                natOpField = value;
                OnPropertyChanged(nameof(NaturezaOperacao));
            }
        }
    }

    [XmlElement("indPag")]
    public FormaDePagamento? FormaDePagamento
    {
        get => indPagField;
        set
        {
            if (indPagField.Equals(value) != true)
            {
                indPagField = value;
                OnPropertyChanged(nameof(FormaDePagamento));
            }
        }
    }

    public bool ShouldSerializeFormaDePagamento() => FormaDePagamento.HasValue;

    [XmlElement("mod")]
    public ModeloDocumento Modelo
    {
        get => modField;
        set
        {
            if (modField.Equals(value) != true)
            {
                modField = value;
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
            if (serieField == default || serieField.Equals(value) != true)
            {
                serieField = value;
                OnPropertyChanged(nameof(Serie));
            }
        }
    }

    [XmlElement("nNF")]
    public long Numero
    {
        get => nNFField;
        set
        {
            if (nNFField == default || nNFField.Equals(value) != true)
            {
                nNFField = value;
                OnPropertyChanged(nameof(Numero));
            }
        }
    }

    /// <summary>
    /// Fornece valores válidos para NFe 2.00 e 3.10
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlIgnore()]
    public DateTime? DataEmissao
    {
        get
        {
            if (DataHoraEmissao.HasValue == true)
            {
                return dhEmiField.Value.Date;
            }
            else
            {
                return dEmiField;
            }
        }
        set
        {
            if (dEmiField is null || dEmiField.Equals(value) != true)
            {
                dEmiField = value;
                OnPropertyChanged(nameof(DataEmissao));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e 2.00
    /// Utilize o campo 'DataEmissao' (Date?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("dEmi")]
    public string DataEmissaoXML
    {
        get
        {
            if (DataEmissao.HasValue == true)
            {
                return string.Format("{0:yyyy-MM-dd}", DataEmissao);
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (dEmiField is null || dEmiField.Equals(value) != true)
            {
                if (value != null)
                {
                    var dt = value.Split("-");
                    dEmiField = new DateTime(Conversions.ToInteger(dt[0]), Conversions.ToInteger(dt[1]), Conversions.ToInteger(dt[2].Substring(0, 2)));
                }
                else
                {
                    dEmiField = default;
                }

                OnPropertyChanged(nameof(DataEmissao));
            }
        }
    }

    public bool ShouldSerializeDataEmissaoXML() => dEmiField.HasValue;

    [XmlIgnore()]
    public DateTime? DataHoraEmissao
    {
        get => dhEmiField;
        set
        {
            if (dhEmiField is null || dhEmiField.Equals(value) != true)
            {
                dhEmiField = value;
                OnPropertyChanged(nameof(DataHoraEmissao));
            }
        }
    }

    [XmlElement("dhEmi")]
    public string DataHoraEmissaoXml
    {
        get => DfeFormat.DataHoraComFuso(dhEmiField);
        set
        {
            var parsedValue = DateTime.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
            if (dhEmiField is null || dhEmiField.Equals(parsedValue) != true)
            {
                dhEmiField = parsedValue;
                OnPropertyChanged(nameof(DataHoraEmissao));
            }
        }
    }

    public bool ShouldSerializeDataHoraEmissaoXml() => dhEmiField.HasValue;

    /// <summary>
    /// Fornece valores válidos para NFe 2.00 e 3.10
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlIgnore()]
    public DateTime? DataSaidaEntrada
    {
        get
        {
            if (DataHoraSaidaEntrada.HasValue == true)
            {
                return dhSaiEntField.Value.Date;
            }
            else
            {
                return dSaiEntField;
            }
        }
        set
        {
            if (dSaiEntField is null || dSaiEntField.Equals(value) != true)
            {
                dSaiEntField = value;
                OnPropertyChanged(nameof(DataSaidaEntrada));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e 2.00
    /// Utilize o campo 'DataSaidaEntrada' (Date?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("dSaiEnt")]
    public string DataSaidaEntradaXML
    {
        get
        {
            if (DataSaidaEntrada.HasValue == true)
            {
                return string.Format("{0:yyyy-MM-dd}", DataSaidaEntrada);
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (dSaiEntField is null || dSaiEntField.Equals(value) != true)
            {
                if (value != null)
                {
                    var dt = value.Split("-");
                    if (dt.Length >= 3)
                    {
                        dSaiEntField = new DateTime(Conversions.ToInteger(dt[0]), Conversions.ToInteger(dt[1]), Conversions.ToInteger(dt[2].Substring(0, 2)));
                    }
                    else
                    {
                        dSaiEntField = default;
                    }
                }
                else
                {
                    dSaiEntField = default;
                }

                OnPropertyChanged(nameof(DataSaidaEntrada));
            }
        }
    }

    public bool ShouldSerializeDataSaidaEntradaXML() => dSaiEntField.HasValue;

    /// <summary>
    /// Fornece valores válidos para NFe 2.00 e 3.10
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlIgnore()]
    public TimeSpan? HoraSaidaEntrada
    {
        get
        {
            if (DataHoraSaidaEntrada.HasValue == true)
            {
                if (dhSaiEntField.Value.Hour != 0 & dhSaiEntField.Value.Minute != 0 & dhSaiEntField.Value.Second != 0)
                {
                    return dhSaiEntField.Value.TimeOfDay;
                }
                else
                {
                    return default;
                }
            }
            else
            {
                return hSaiEntField;
            }
        }
        set
        {
            if (hSaiEntField is null || hSaiEntField.Equals(value) != true)
            {
                hSaiEntField = value;
                OnPropertyChanged(nameof(HoraSaidaEntrada));
            }
        }
    }

    public bool ShouldSerializeHoraSaidaEntrada() => hSaiEntField.HasValue;

    [XmlIgnore()]
    public DateTime? DataHoraSaidaEntrada
    {
        get => dhSaiEntField;
        set
        {
            if (dhSaiEntField is null || dhSaiEntField.Equals(value) != true)
            {
                dhSaiEntField = value;
                OnPropertyChanged(nameof(DataHoraSaidaEntrada));
            }
        }
    }

    [XmlElement("dhSaiEnt")]
    public string DataHoraSaidaEntradaXml
    {
        get => DfeFormat.DataHoraComFuso(dhSaiEntField);
        set
        {
            var parsedValue = DateTime.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
            if (dhSaiEntField is null || dhSaiEntField.Equals(parsedValue) != true)
            {
                dhSaiEntField = parsedValue;
                OnPropertyChanged(nameof(DataHoraSaidaEntrada));
            }
        }
    }

    public bool ShouldSerializeDataHoraSaidaEntradaXml() => dhSaiEntField.HasValue;

    [XmlIgnore]
    public DateTime? dPrevEntrega { get; set; }

    [XmlElement("dPrevEntrega")]
    public string dPrevEntrega_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Date(dPrevEntrega);
        set => dPrevEntrega = EficazFramework.SPED.Schemas.DfeFormat.ParseDate(value);
    }

    public bool ShouldSerializedPrevEntrega_XML() => dPrevEntrega.HasValue;

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'HoraSaidaEntrada' (TimeSpan?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("hSaiEnt")]
    public string HoraSaidaEntradaXML
    {
        get
        {
            if (HoraSaidaEntrada.HasValue == true)
            {
                string str = string.Format("{0:00}", HoraSaidaEntrada.Value.Hours) + ":" + string.Format("{0:00}", HoraSaidaEntrada.Value.Minutes) + ":" + string.Format("{0:00}", HoraSaidaEntrada.Value.Seconds);
                return str;
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (hSaiEntField is null || hSaiEntField.Equals(value) != true)
            {
                if (value != null)
                {
                    var dt = value.Split(":");
                    if (dt.Length >= 3)
                    {
                        hSaiEntField = new TimeSpan(Conversions.ToInteger(dt[0]), Conversions.ToInteger(dt[1]), Conversions.ToInteger(dt[2]));
                    }
                    else
                    {
                        hSaiEntField = default;
                    }
                }
                else
                {
                    hSaiEntField = default;
                }

                OnPropertyChanged(nameof(HoraSaidaEntrada));
            }
        }
    }

    public bool ShouldSerializeHoraSaidaEntradaXML() => hSaiEntField.HasValue;

    [XmlElement("tpNF")]
    public OperacaoNFe TipoOperacao
    {
        get => tpNFField;
        set
        {
            if (tpNFField.Equals(value) != true)
            {
                tpNFField = value;
                OnPropertyChanged(nameof(TipoOperacao));
            }
        }
    }

    [XmlElement("idDest")]
    public DestinoOperacao DestinoOperacao // NEW!!! 15/12/2016
    {
        get => _destOperacao;
        set
        {
            _destOperacao = value;
            OnPropertyChanged(nameof(DestinoOperacao));
        }
    }

    [XmlElement("cMunFG")]
    public string CodigoMunicipio
    {
        get => cMunFGField;
        set
        {
            if (cMunFGField is null || cMunFGField.Equals(value) != true)
            {
                cMunFGField = value;
                OnPropertyChanged(nameof(CodigoMunicipio));
            }
        }
    }

    /// <summary>
    /// Informar o município de ocorrência do fato gerador do fato gerador do IBS / CBS. <br/>
    /// Campo preenchido somente quando <b><i>“indPres = 5 (Operação presencial, fora do estabelecimento)”</i></b>, 
    /// e não tiver endereço do destinatário (Grupo: E05) ou local de entrega (Grupo: G01).
    /// </summary>
    [XmlElement("cMunFGIBS")]
    public string CodigoMunicipioIbs
    {
        get => cMunFGIBSField;
        set
        {
            if (cMunFGIBSField is null || cMunFGIBSField.Equals(value) != true)
            {
                cMunFGIBSField = value;
                OnPropertyChanged(nameof(CodigoMunicipioIbs));
            }
        }
    }

    [XmlElement("tpImp")]
    public TipoImpressao TipoImpressao
    {
        get => tpImpField;
        set
        {
            if (tpImpField.Equals(value) != true)
            {
                tpImpField = value;
                OnPropertyChanged(nameof(TipoImpressao));
            }
        }
    }

    [XmlElement("tpEmis")]
    public FormaEmissao FormaEmissao
    {
        get => tpEmisField;
        set
        {
            if (tpEmisField.Equals(value) != true)
            {
                tpEmisField = value;
                OnPropertyChanged(nameof(FormaEmissao));
            }
        }
    }

    [XmlElement("cDV")]
    public string ChaveDigitoVerificador
    {
        get => cDVField;
        set
        {
            if (cDVField is null || cDVField.Equals(value) != true)
            {
                cDVField = value;
                OnPropertyChanged(nameof(ChaveDigitoVerificador));
            }
        }
    }

    [XmlElement("tpAmb")]
    public Ambiente Ambiente
    {
        get => tpAmbField;
        set
        {
            if (tpAmbField.Equals(value) != true)
            {
                tpAmbField = value;
                OnPropertyChanged(nameof(Ambiente));
            }
        }
    }

    [XmlElement("finNFe")]
    public FinalidadeEmissao Finalidade
    {
        get => finNFeField;
        set
        {
            if (finNFeField.Equals(value) != true)
            {
                finNFeField = value;
                OnPropertyChanged(nameof(Finalidade));
            }
        }
    }

    [XmlElement("tpNFDebito")]
    public TipoNfDebito? tpNFDebito
    {
        get => tpNFDebitoField;
        set
        {
            if (tpNFDebitoField.Equals(value) != true)
            {
                tpNFDebitoField = value;
                OnPropertyChanged(nameof(tpNFDebito));
            }
        }
    }

    [XmlElement("tpNFCredito")]
    public TipoNfCredito? tpNFCredito
    {
        get => tpNFCreditoField;
        set
        {
            if (tpNFCreditoField.Equals(value) != true)
            {
                tpNFCreditoField = value;
                OnPropertyChanged(nameof(tpNFCredito));
            }
        }
    }

    [XmlElement("indFinal")]
    public IndicadorConsumidorFinal ConsumidorFinal // NEW!!! 15/12/2016
    {
        get => _conumidorFinalField;
        set
        {
            if (value != _conumidorFinalField)
            {
                _conumidorFinalField = value;
                OnPropertyChanged(nameof(ConsumidorFinal));
            }
        }
    }

    [XmlElement("indPres")]
    public TipoAtendimento TipoAtendimento // NEW!!! 15/12/2016
    {
        get => _tpAtendimentoField;
        set
        {
            _tpAtendimentoField = value;
            OnPropertyChanged(nameof(TipoAtendimento));
        }
    }

    [XmlElement("indIntermed")]
    public string indIntermed { get; set; }

    public bool ShouldSerializetpNFDebito() => tpNFDebitoField.HasValue;

    public bool ShouldSerializetpNFCredito() => tpNFCreditoField.HasValue;

    [XmlElement("cIndOp")]
    public string cIndOp { get; set; }

    [XmlElement("procEmi")]
    public ProcessoEmissao ProcessoDeEmissao
    {
        get => procEmiField;
        set
        {
            if (procEmiField.Equals(value) != true)
            {
                procEmiField = value;
                OnPropertyChanged(nameof(ProcessoDeEmissao));
            }
        }
    }

    [XmlElement("verProc")]
    public string VersaoProcessoEmissao
    {
        get => verProcField;
        set
        {
            if (verProcField is null || verProcField.Equals(value) != true)
            {
                verProcField = value;
                OnPropertyChanged(nameof(VersaoProcessoEmissao));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'DataHoraContingencia' (Date?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("dhCont")]
    public string DataHoraContingenciaXML
    {
        get
        {
            if (DataHoraContingencia.HasValue == true)
            {
                return DfeFormat.DataHoraComFuso(DataHoraContingencia);
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (dhContField is null || dhContField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (DateTime.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime lidoCont))
                    {
                        dhContField = lidoCont;
                    }
                    else
                    {
                        dhContField = default;
                    }
                }
                else
                {
                    dhContField = default;
                }

                OnPropertyChanged(nameof(DataHoraContingencia));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataHoraContingencia
    {
        get => dhContField;
        set
        {
            if (dhContField is null || dhContField.Equals(value) != true)
            {
                dhContField = value;
                OnPropertyChanged(nameof(DataHoraContingencia));
            }
        }
    }

    [XmlElement("xJust")]
    public string JustificativaContingencia
    {
        get => xJustField;
        set
        {
            if (xJustField is null || xJustField.Equals(value) != true)
            {
                xJustField = value;
                OnPropertyChanged(nameof(JustificativaContingencia));
            }
        }
    }

    [XmlElement("NFref")]
    public List<ReferenciaDocFiscal> NotasFiscaisReferenciadas
    {
        get => nFrefField;
        set
        {
            if (nFrefField is null || nFrefField.Equals(value) != true)
            {
                nFrefField = value;
                OnPropertyChanged(nameof(NotasFiscaisReferenciadas));
            }
        }
    }

    [XmlElement("gCompraGov")]
    public TCompraGov gCompraGov { get; set; }

    [XmlElement("gPagAntecipado")]
    public IdentificacaoNFe_gPagAntecipado gPagAntecipado { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
