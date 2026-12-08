using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Produto : INotifyPropertyChanged
{
    public Produto() : base()
    {
        itemsField = new List<object>();
        diField = new List<DeclaracaoImportacao>();
    }

    private string cProdField;

    private string cEANField;

    private string xProdField;

    private string nCMField;

    private string eXTIPIField;

    private string cFOPField;

    private string uComField;

    private double? qComField;

    private double? vUnComField;

    private double? vProdField;

    private string cEANTribField;

    private string uTribField;

    private double? qTribField;

    private double? vUnTribField;

    private double? vFreteField;

    private double? vSegField;

    private double? vDescField;

    private double? vOutroField;

    private IndicadorTotal indTotField;

    private string _nFCIField;

    private List<DeclaracaoImportacao> diField = new List<DeclaracaoImportacao>();

    private string xPedField;

    private int? nItemPedField;

    private List<object> itemsField;

    private string _cest;

    [XmlElement("cProd")]
    public string Codigo
    {
        get => cProdField;
        set
        {
            if (cProdField is null || cProdField.Equals(value) != true)
            {
                cProdField = value;
                OnPropertyChanged(nameof(Codigo));
            }
        }
    }

    /// <summary>
    /// Global Trade Item Number: Código do Produto, antigo código EAN ou código de barras.
    /// Preencher com código GTIN-8, GTIN-12, GTIN-13 ou GTIN-14. Não informar conteúdo da TAG em caso do produto não possuir este código.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("cEAN")]
    public string GTIN
    {
        get => cEANField;
        set
        {
            if (cEANField is null || cEANField.Equals(value) != true)
            {
                cEANField = value;
                OnPropertyChanged(nameof(GTIN));
            }
        }
    }

    [XmlElement("cBarra")]
    public string cBarra { get; set; }

    [XmlElement("xProd")]
    public string Descricao
    {
        get => xProdField;
        set
        {
            if (xProdField is null || xProdField.Equals(value) != true)
            {
                xProdField = value;
                OnPropertyChanged(nameof(Descricao));
            }
        }
    }

    public string NCM
    {
        get => nCMField;
        set
        {
            if (nCMField is null || nCMField.Equals(value) != true)
            {
                nCMField = value;
                OnPropertyChanged(nameof(NCM));
            }
        }
    }

    [XmlElement("NVE")]
    public List<string> NVE { get; set; } = [];

    public string CEST
    {
        get => _cest;
        set
        {
            if (_cest is null || _cest.Equals(value) != true)
            {
                _cest = value;
                OnPropertyChanged(nameof(CEST));
            }
        }
    }

    [XmlElement("indEscala")]
    public string indEscala { get; set; }

    [XmlElement("CNPJFab")]
    public string CNPJFab { get; set; }

    [XmlElement("cBenef")]
    public string cBenef { get; set; }

    [XmlElement("gCred")]
    public List<Produto_gCred> gCred { get; set; } = [];

    [XmlElement("tpCredPresIBSZFM")]
    public string tpCredPresIBSZFM { get; set; }

    public string EXTIPI
    {
        get => eXTIPIField;
        set
        {
            if (eXTIPIField is null || eXTIPIField.Equals(value) != true)
            {
                eXTIPIField = value;
                OnPropertyChanged(nameof(EXTIPI));
            }
        }
    }

    [XmlElement("nDPI")]
    public string nDPI { get; set; }

    public string CFOP
    {
        get => cFOPField;
        set
        {
            if (cFOPField is null || cFOPField.Equals(value) != true)
            {
                cFOPField = value;
                OnPropertyChanged(nameof(CFOP));
            }
        }
    }

    [XmlElement("uCom")]
    public string UnidadeComercial
    {
        get => uComField;
        set
        {
            if (uComField is null || uComField.Equals(value) != true)
            {
                uComField = value;
                OnPropertyChanged(nameof(UnidadeComercial));
            }
        }
    }

    [XmlElement("qCom")]
    public double? QuantidadeComercial
    {
        get => qComField;
        set
        {
            if (qComField is null || qComField.Equals(value) != true)
            {
                qComField = value;
                OnPropertyChanged("qCom");
            }
        }
    }

    public bool ShouldSerializeQuantidadeComercial() => qComField.HasValue;

    [XmlElement("vUnCom")]
    public double? ValorUnitarioComercial
    {
        get => vUnComField;
        set
        {
            if (vUnComField is null || vUnComField.Equals(value) != true)
            {
                vUnComField = value;
                OnPropertyChanged(nameof(ValorUnitarioComercial));
            }
        }
    }

    public bool ShouldSerializeValorUnitarioComercial() => vUnComField.HasValue;

    [XmlIgnore()]
    public double? ValorTotalBruto
    {
        get => vProdField;
        set
        {
            if (vProdField is null || vProdField.Equals(value) != true)
            {
                vProdField = value;
                OnPropertyChanged(nameof(ValorTotalBruto));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'ValorTotalBruto' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vProd")]
    public string ValorTotalBruto_XML
    {
        get
        {
            if (ValorTotalBruto.HasValue == true)
            {
                return string.Format("{0:0.00}", ValorTotalBruto).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vProdField is null || vProdField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vProdField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vProdField = default;
                    }
                }
                else
                {
                    vProdField = default;
                }

                OnPropertyChanged(nameof(ValorTotalBruto));
            }
        }
    }

    public bool ShouldSerializeValorTotalBruto_XML() => vProdField.HasValue;

    [XmlIgnore]
    public decimal? vUnComLiq { get; set; }

    [XmlElement("vUnComLiq")]
    public string vUnComLiq_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vUnComLiq, 1, 10);
        set => vUnComLiq = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevUnComLiq_XML() => vUnComLiq.HasValue;

    [XmlIgnore]
    public decimal? vProdLiq { get; set; }

    [XmlElement("vProdLiq")]
    public string vProdLiq_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vProdLiq, 2, 2);
        set => vProdLiq = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevProdLiq_XML() => vProdLiq.HasValue;

    /// <summary>
    /// Global Trade Item Number: Código do Produto, antigo código EAN ou código de barras.
    /// Preencher com código GTIN-8, GTIN-12, GTIN-13 ou GTIN-14 da unidade tributável do produto.
    /// Não informar conteúdo da TAG em caso do produto não possuir este código.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("cEANTrib")]
    public string GTIN_Tributavel
    {
        get => cEANTribField;
        set
        {
            if (cEANTribField is null || cEANTribField.Equals(value) != true)
            {
                cEANTribField = value;
                OnPropertyChanged(nameof(GTIN_Tributavel));
            }
        }
    }

    [XmlElement("cBarraTrib")]
    public string cBarraTrib { get; set; }

    [XmlElement("uTrib")]
    public string UnidadeTributavel
    {
        get => uTribField;
        set
        {
            if (uTribField is null || uTribField.Equals(value) != true)
            {
                uTribField = value;
                OnPropertyChanged(nameof(UnidadeTributavel));
            }
        }
    }

    [XmlElement("qTrib")]
    public double? QuantidadeTributavel
    {
        get => qTribField;
        set
        {
            if (qTribField is null || qTribField.Equals(value) != true)
            {
                qTribField = value;
                OnPropertyChanged(nameof(QuantidadeTributavel));
            }
        }
    }

    public bool ShouldSerializeQuantidadeTributavel() => qTribField.HasValue;

    [XmlElement("vUnTrib")]
    public double? ValorUnitarioTributavel
    {
        get => vUnTribField;
        set
        {
            if (vUnTribField is null || vUnTribField.Equals(value) != true)
            {
                vUnTribField = value;
                OnPropertyChanged(nameof(ValorUnitarioTributavel));
            }
        }
    }

    public bool ShouldSerializeValorUnitarioTributavel() => vUnTribField.HasValue;

    [XmlElement("vFrete")]
    public double? ValorFrete
    {
        get => vFreteField;
        set
        {
            if (vFreteField is null || vFreteField.Equals(value) != true)
            {
                vFreteField = value;
                OnPropertyChanged(nameof(ValorFrete));
            }
        }
    }

    public bool ShouldSerializeValorFrete() => vFreteField.HasValue;

    [XmlElement("vSeg")]
    public double? ValorSeguro
    {
        get => vSegField;
        set
        {
            if (vSegField is null || vSegField.Equals(value) != true)
            {
                vSegField = value;
                OnPropertyChanged(nameof(ValorSeguro));
            }
        }
    }

    public bool ShouldSerializeValorSeguro() => vSegField.HasValue;

    [XmlElement("vDesc")]
    public double? ValorDesconto
    {
        get => vDescField;
        set
        {
            if (vDescField is null || vDescField.Equals(value) != true)
            {
                vDescField = value;
                OnPropertyChanged(nameof(ValorDesconto));
            }
        }
    }

    public bool ShouldSerializeValorDesconto() => vDescField.HasValue;

    [XmlElement("vOutro")]
    public double? ValorOutrasDespesas
    {
        get => vOutroField;
        set
        {
            if (vOutroField is null || vOutroField.Equals(value) != true)
            {
                vOutroField = value;
                OnPropertyChanged(nameof(ValorOutrasDespesas));
            }
        }
    }

    public bool ShouldSerializeValorOutrasDespesas() => vOutroField.HasValue;

    [XmlElement("indTot")]
    public IndicadorTotal IndicadorComposicaoTotal
    {
        get => indTotField;
        set
        {
            if (indTotField.Equals(value) != true)
            {
                indTotField = value;
                OnPropertyChanged(nameof(IndicadorComposicaoTotal));
            }
        }
    }

    [XmlElement("indBemMovelUsado")]
    public string indBemMovelUsado { get; set; }

    [XmlElement("cAtivSN")]
    public string cAtivSN { get; set; }

    [XmlElement("DI")]
    public List<DeclaracaoImportacao> Importacoes
    {
        get => diField;
        set
        {
            if (diField is null || diField.Equals(value) != true)
            {
                diField = value;
                OnPropertyChanged(nameof(Importacoes));
            }
        }
    }

    [XmlElement("detExport")]
    public List<Produto_detExport> detExport { get; set; } = [];

    public bool PossuiFCI
    {
        get
        {
            return !(string.IsNullOrEmpty(NumeroFCI) | string.IsNullOrWhiteSpace(NumeroFCI));
        }
    }

    [XmlElement("xPed")]
    public string PedidoCompraNumero
    {
        get => xPedField;
        set
        {
            if (xPedField is null || xPedField.Equals(value) != true)
            {
                xPedField = value;
                OnPropertyChanged(nameof(PedidoCompraNumero));
            }
        }
    }

    [XmlElement("nItemPed")]
    public int? PedidoCompraItem
    {
        get => nItemPedField;
        set
        {
            if (nItemPedField is null || nItemPedField.Equals(value) != true)
            {
                nItemPedField = value;
                OnPropertyChanged("nItemPed");
            }
        }
    }

    public bool ShouldSerializePedidoCompraItem() => nItemPedField.HasValue;

    [XmlElement("nFCI")]
    public string NumeroFCI
    {
        get => _nFCIField;
        set
        {
            if (cProdField is null || cProdField.Equals(value) != true)
            {
                _nFCIField = value;
                OnPropertyChanged(nameof(NumeroFCI));
            }
        }
    }

    [XmlElement("arma", typeof(DetalhamentoItemArma))]
    [XmlElement("comb", typeof(DetalhamentoItemCombustivel))]
    [XmlElement("med", typeof(DetalhamentoItemMedicamento))]
    [XmlElement("rastro", typeof(DetalhamentoItemMedicamento_Rastro))]
    [XmlElement("veicProd", typeof(DetalhamentoItemVeiculo))]
    public List<object> Detalhamentos
    {
        get => itemsField;
        set
        {
            if (itemsField is null || itemsField.Equals(value) != true)
            {
                itemsField = value;
                OnPropertyChanged(nameof(Detalhamentos));
            }
        }
    }

    [XmlElement("infProdNFF")]
    public Produto_infProdNFF infProdNFF { get; set; }

    [XmlElement("infProdEmb")]
    public Produto_infProdEmb infProdEmb { get; set; }

    [XmlElement("nRECOPI")]
    public string nRECOPI { get; set; }

    [XmlElement("identProd")]
    public Produto_identProd identProd { get; set; }

    [XmlIgnore()]
    public List<DetalhamentoItemArma> DetalhamentoArmamento
    {
        get
        {
            if (Detalhamentos != null)
            {
                return (from arma in Detalhamentos
                        where ReferenceEquals(arma.GetType(), typeof(DetalhamentoItemArma))
                        select (DetalhamentoItemArma)arma).ToList();
            }
            else
            {
                return null;
            }
        }
    }

    [XmlIgnore()]
    public List<DetalhamentoItemMedicamento> DetalhamentoMedicamento
    {
        get
        {
            if (Detalhamentos != null)
            {
                return (from rastro in Detalhamentos
                        where ReferenceEquals(rastro.GetType(), typeof(DetalhamentoItemMedicamento))
                        select (DetalhamentoItemMedicamento)rastro).ToList();
            }
            else
            {
                return null;
            }
        }
    }

    [XmlIgnore()]
    public List<DetalhamentoItemMedicamento_Rastro> DetalhamentoMedicamento_Rastro
    {
        get
        {
            if (Detalhamentos != null)
            {
                return (from rastro in Detalhamentos
                        where ReferenceEquals(rastro.GetType(), typeof(DetalhamentoItemMedicamento_Rastro))
                        select (DetalhamentoItemMedicamento_Rastro)rastro).ToList();
            }
            else
            {
                return null;
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoItemCombustivel DetalhamentoCombustivel
    {
        get
        {
            if (Detalhamentos != null)
            {
                foreach (var obj in Detalhamentos)
                {
                    if (ReferenceEquals(obj.GetType(), typeof(DetalhamentoItemCombustivel)))
                    {
                        return (DetalhamentoItemCombustivel)obj;
                    }
                }

                return null;
            }
            else
            {
                return null;
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoItemVeiculo DetalhamentoVeiculo
    {
        get
        {
            if (Detalhamentos != null)
            {
                foreach (var obj in Detalhamentos)
                {
                    if (ReferenceEquals(obj.GetType(), typeof(DetalhamentoItemVeiculo)))
                    {
                        return (DetalhamentoItemVeiculo)obj;
                    }
                }

                return null;
            }
            else
            {
                return null;
            }
        }
    }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public event PropertyChangedEventHandler PropertyChanged;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */


}
