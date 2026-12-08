using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Grupo de detalhamento de Produtos e Serviços da NF-e
/// </summary>
public partial class Item : INotifyPropertyChanged
{
    public Item() : base()
    {
        // Me.impostoField = New Tributacao()
        // Me.prodField = New Produto()
    }

    private Produto prodField;

    private Tributacao impostoField;

    private TributacaoDevolucao impostoDevolvidoField;

    private string infAdProdField;

    private string nItemField;

    [XmlElement("prod")]
    public Produto Dados
    {
        get => prodField;
        set
        {
            if (prodField is null || prodField.Equals(value) != true)
            {
                prodField = value;
                OnPropertyChanged(nameof(Dados));
            }
        }
    }

    [XmlElement("imposto")]
    public Tributacao Imposto
    {
        get => impostoField;
        set
        {
            if (impostoField is null || impostoField.Equals(value) != true)
            {
                impostoField = value;
                OnPropertyChanged(nameof(Imposto));
            }
        }
    }

    [XmlElement("impostoDevol")]
    public TributacaoDevolucao ImpostoDevolvido
    {
        get => impostoDevolvidoField;
        set
        {
            if (impostoDevolvidoField is null || impostoDevolvidoField.Equals(value) != true)
            {
                impostoDevolvidoField = value;
                OnPropertyChanged(nameof(ImpostoDevolvido));
            }
        }
    }

    [XmlElement("infAdProd")]
    public string InformacoesAdicionais
    {
        get => infAdProdField;
        set
        {
            if (infAdProdField is null || infAdProdField.Equals(value) != true)
            {
                infAdProdField = value;
                OnPropertyChanged(nameof(InformacoesAdicionais));
            }
        }
    }

    [XmlElement("obsItem")]
    public Item_obsItem obsItem { get; set; }

    [XmlElement("vItem")]
    public decimal? ValorItem { get; set; }

    public bool ShouldSerializeValorItem() => ValorItem.HasValue;

    [XmlElement("DFeReferenciado")]
    public List<Item_DFeReferenciado> DFeReferenciado { get; set; } = [];

    [XmlElement("gPagAntecipado")]
    public Item_gPagAntecipado gPagAntecipado { get; set; }

    public bool PossuiInformacoesAdicionais
    {
        get
        {
            if (!string.IsNullOrEmpty(InformacoesAdicionais) & string.IsNullOrWhiteSpace(InformacoesAdicionais))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    [XmlAttribute("nItem")]
    public string NumeroSequencial
    {
        get => nItemField;
        set
        {
            if (nItemField is null || nItemField.Equals(value) != true)
            {
                nItemField = value;
                OnPropertyChanged(nameof(NumeroSequencial));
            }
        }
    }

    public double vCustoST
    {
        get
        {
            double ST = 0d;
            try
            {
                var icms = Imposto.EstaduaisMunicipais[0];
                var trib = icms.GetType().GetRuntimeProperty("Tributacao").GetValue(icms, null);
                ST = Convert.ToDouble(trib.GetType().GetRuntimeProperty("vICMSST").GetValue(trib));
            }
            catch (Exception)
            {
            }

            double bruto = 0d;
            if (Dados.ValorTotalBruto.HasValue == true)
                bruto = (double)Dados.ValorTotalBruto;
            return Math.Round(ST / bruto * 100d, 2);
        }
    }

    public double vCustoTotal
    {
        get
        {
            double v = 0d;
            if (Dados.ValorTotalBruto.HasValue == true)
                v = (double)Dados.ValorTotalBruto;
            try
            {
                if (Imposto.ICMS != null)
                {
                    if (Imposto.ICMS.Tributacao != null)
                    {
                        if (Imposto.ICMS.Tributacao.vICMSST.HasValue == true)
                            v = (double)(v + Imposto.ICMS.Tributacao.vICMSST); // Me.Imposto.DemaisImpostos(0).Tributacao.vICMSST()
                    }
                }
            }
            catch (Exception)
            {
            }

            try
            {
                if (Imposto.IPI != null)
                {
                    if (Imposto.IPI.Tributacao != null)
                    {
                        if (Imposto.IPI.Tributacao.ValorIPI.HasValue == true)
                            v = (double)(v + Imposto.IPI.Tributacao.ValorIPI); // Me.Imposto.DemaisImpostos(1).Tributacao.ValorIPI()
                    }
                }
            }
            catch (Exception)
            {
            }

            return Math.Round(v, 2);
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
