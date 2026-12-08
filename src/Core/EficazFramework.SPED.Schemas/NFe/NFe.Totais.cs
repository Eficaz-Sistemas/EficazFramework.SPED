using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Totais : INotifyPropertyChanged
{
    //public Totais() : base()
    //{
    //      Me.retTribField = New TNFeInfNFeTotalRetTrib()
    //      Me.iSSQNtotField = New TNFeInfNFeTotalISSQNtot()
    //      Me.iCMSTotField = New TotalICMS()
    //}

    private TotalICMS iCMSTotField = null!;

    private TotalISSQN iSSQNtotField = null!;

    private TotalRetencaoTributos retTribField = null!;

    private DFeBase.TotaisImpostoSeletivo isTotField = null!;

    private DFeBase.TotaisIbsCbsMonofasico ibsCbsMonotField = null!;

    private decimal? vNFTotField = 0M;

    [XmlIgnore]
    public decimal? vProdLiqTot { get; set; }

    [XmlElement("vProdLiqTot")]
    public string vProdLiqTot_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vProdLiqTot, 2, 2);
        set => vProdLiqTot = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevProdLiqTot_XML() => vProdLiqTot.HasValue;

    [XmlElement("ICMSTot")]
    public TotalICMS ICMS
    {
        get => iCMSTotField;
        set
        {
            if (iCMSTotField is null || iCMSTotField.Equals(value) != true)
            {
                iCMSTotField = value;
                OnPropertyChanged(nameof(ICMS));
            }
        }
    }

    [XmlElement("ISSQNtot")]
    public TotalISSQN ISSQN
    {
        get => iSSQNtotField;
        set
        {
            if (iSSQNtotField is null || iSSQNtotField.Equals(value) != true)
            {
                iSSQNtotField = value;
                OnPropertyChanged(nameof(ISSQN));
            }
        }
    }

    [XmlElement("retTrib")]
    public TotalRetencaoTributos Retencoes
    {
        get => retTribField;
        set
        {
            if (retTribField is null || retTribField.Equals(value) != true)
            {
                retTribField = value;
                OnPropertyChanged(nameof(Retencoes));
            }
        }
    }

    /// <summary>
    /// Valores totais da NF com Imposto Seletivo
    /// </summary>
    [XmlElement("ISTot")]
    public DFeBase.TotaisImpostoSeletivo IS
    {
        get => isTotField;
        set
        {
            if (isTotField is null || isTotField.Equals(value) != true)
            {
                isTotField = value;
                OnPropertyChanged(nameof(IS));
            }
        }
    }

    /// <summary>
    /// Valores totais da NF com IBS / CBS
    /// </summary>
    [XmlElement("IBSCBSTot")]
    public DFeBase.TotaisIbsCbsMonofasico IBSCBSTot
    {
        get => ibsCbsMonotField;
        set
        {
            if (ibsCbsMonotField is null || ibsCbsMonotField.Equals(value) != true)
            {
                ibsCbsMonotField = value;
                OnPropertyChanged(nameof(IBSCBSTot));
            }
        }
    }

    /// <summary>
    /// Valor Total da NF considerando os impostos por fora IBS, CBS e IS
    /// </summary>
    [XmlElement("vNFTot")]
    public decimal? vNFTot
    {
        get => vNFTotField;
        set
        {
            if (vNFTotField is null || vNFTotField.Equals(value) != true)
            {
                vNFTotField = value;
                OnPropertyChanged(nameof(vNFTot));
            }
        }
    }

    public bool ShouldSerializevNFTot() => vNFTotField.HasValue && vNFTotField > 0.0M;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class TotalICMS : INotifyPropertyChanged
{
    private double? vBCField = 0.0;
    private double? vICMSField = 0.0;
    private double? vICMSDesoneradoField = 0.00;
    private double? vICMSFcpField = 0.0;
    private double? vBCSTField = 0.00;
    private double? vSTField = 0.0;
    private double? vICMSFcpStField = 0.0;
    private double? vICMSFcpStRetField = 0.0;
    private double? vProdField = 0.0;
    private double? vFreteField = 0.0;
    private double? vSegField = 0.0;
    private double? vDescField = 0.0;
    private double? vIIField = 0.0;
    private double? vIPIField = 0.0;
    private double? vIPIDevolField = 0.0;
    private double? vPISField = 0.0;
    private double? vCOFINSField = 0.0;
    private double? vOutroField = 0.0;
    private double? vNFField = 0.0;
    private double? vTotTribField = 0.0;

    [XmlElement("vBC")]
    public double? BaseDeCalculo
    {
        get => vBCField;
        set
        {
            if (vBCField is null || vBCField.Equals(value) != true)
            {
                vBCField = value;
                OnPropertyChanged(nameof(BaseDeCalculo));
            }
        }
    }

    public bool ShouldSerializeBaseDeCalculo() => vBCField.HasValue;

    [XmlElement("vICMS")]
    public double? ICMS
    {
        get => vICMSField;
        set
        {
            if (vICMSField is null || vICMSField.Equals(value) != true)
            {
                vICMSField = value;
                OnPropertyChanged(nameof(ICMS));
            }
        }
    }

    public bool ShouldSerializeICMS() => vICMSField.HasValue;


    [XmlElement("vICMSDeson")]
    public double? ICMSDesonerado
    {
        get => vICMSDesoneradoField;
        set
        {
            if (vICMSDesoneradoField is null || vICMSDesoneradoField.Equals(value) != true)
            {
                vICMSDesoneradoField = value;
                OnPropertyChanged(nameof(ICMSDesonerado));
            }
        }
    }

    public bool ShouldSerializeICMSDesonerado() => vICMSDesoneradoField.HasValue;

    private double? vFCPUFDestField;
    private double? vICMSUFDestField;
    private double? vICMSUFRemetField;
    private double? qBCMonoField;
    private double? vICMSMonoField;
    private double? qBCMonoRetenField;
    private double? vICMSMonoRetenField;
    private double? qBCMonoRetField;
    private double? vICMSMonoRetField;

    /// <summary>Valor total do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino (vFCPUFDest).</summary>
    [XmlElement("vFCPUFDest")]
    public double? ICMSFCPUFDestino
    {
        get => vFCPUFDestField;
        set
        {
            if (vFCPUFDestField.Equals(value) != true)
            {
                vFCPUFDestField = value;
                OnPropertyChanged(nameof(ICMSFCPUFDestino));
            }
        }
    }

    public bool ShouldSerializeICMSFCPUFDestino() => vFCPUFDestField.HasValue;

    /// <summary>Valor total do ICMS interestadual para a UF de destino - DIFAL (vICMSUFDest).</summary>
    [XmlElement("vICMSUFDest")]
    public double? ICMSUFDestino
    {
        get => vICMSUFDestField;
        set
        {
            if (vICMSUFDestField.Equals(value) != true)
            {
                vICMSUFDestField = value;
                OnPropertyChanged(nameof(ICMSUFDestino));
            }
        }
    }

    public bool ShouldSerializeICMSUFDestino() => vICMSUFDestField.HasValue;

    /// <summary>Valor total do ICMS interestadual para a UF do remetente (vICMSUFRemet).</summary>
    [XmlElement("vICMSUFRemet")]
    public double? ICMSUFRemetente
    {
        get => vICMSUFRemetField;
        set
        {
            if (vICMSUFRemetField.Equals(value) != true)
            {
                vICMSUFRemetField = value;
                OnPropertyChanged(nameof(ICMSUFRemetente));
            }
        }
    }

    public bool ShouldSerializeICMSUFRemetente() => vICMSUFRemetField.HasValue;


    [XmlElement("vFCP")]
    public double? ICMSFCP
    {
        get => vICMSFcpField;
        set
        {
            if (vICMSFcpField is null || vICMSFcpField.Equals(value) != true)
            {
                vICMSFcpField = value;
                OnPropertyChanged(nameof(ICMSFCP));
            }
        }
    }

    public bool ShouldSerializeICMSFCP() => vICMSFcpField.HasValue;


    [XmlElement("vBCST")]
    public double? BaseDeCalculoST
    {
        get => vBCSTField;
        set
        {
            if (vBCSTField is null || vBCSTField.Equals(value) != true)
            {
                vBCSTField = value;
                OnPropertyChanged(nameof(BaseDeCalculoST));
            }
        }
    }

    public bool ShouldSerializeBaseDeCalculoST() => vBCSTField.HasValue;

    [XmlElement("vST")]
    public double? ICMSST
    {
        get => vSTField;
        set
        {
            if (vSTField is null || vSTField.Equals(value) != true)
            {
                vSTField = value;
                OnPropertyChanged(nameof(ICMSST));
            }
        }
    }

    public bool ShouldSerializeICMSST() => vSTField.HasValue;

    [XmlElement("vFCPST")]
    public double? ICMSFCPST
    {
        get => vICMSFcpStField;
        set
        {
            if (vICMSFcpStField is null || vICMSFcpStField.Equals(value) != true)
            {
                vICMSFcpStField = value;
                OnPropertyChanged(nameof(ICMSFCPST));
            }
        }
    }

    public bool ShouldSerializeICMSFCPST() => vICMSFcpStField.HasValue;

    [XmlElement("vFCPSTRet")]
    public double? ICMSFCPSTRet
    {
        get => vICMSFcpStRetField;
        set
        {
            if (vICMSFcpStRetField is null || vICMSFcpStRetField.Equals(value) != true)
            {
                vICMSFcpStRetField = value;
                OnPropertyChanged(nameof(ICMSFCPSTRet));
            }
        }
    }

    public bool ShouldSerializeICMSFCPSTRet() => vICMSFcpStRetField.HasValue;

    /// <summary>Total da quantidade tributada do ICMS monofásico próprio (qBCMono).</summary>
    [XmlElement("qBCMono")]
    public double? qBCMono
    {
        get => qBCMonoField;
        set
        {
            if (qBCMonoField.Equals(value) != true)
            {
                qBCMonoField = value;
                OnPropertyChanged(nameof(qBCMono));
            }
        }
    }

    public bool ShouldSerializeqBCMono() => qBCMonoField.HasValue;

    /// <summary>Valor total do ICMS monofásico próprio (vICMSMono).</summary>
    [XmlElement("vICMSMono")]
    public double? ICMSMono
    {
        get => vICMSMonoField;
        set
        {
            if (vICMSMonoField.Equals(value) != true)
            {
                vICMSMonoField = value;
                OnPropertyChanged(nameof(ICMSMono));
            }
        }
    }

    public bool ShouldSerializeICMSMono() => vICMSMonoField.HasValue;

    /// <summary>Total da quantidade tributada do ICMS monofásico sujeito a retenção (qBCMonoReten).</summary>
    [XmlElement("qBCMonoReten")]
    public double? qBCMonoReten
    {
        get => qBCMonoRetenField;
        set
        {
            if (qBCMonoRetenField.Equals(value) != true)
            {
                qBCMonoRetenField = value;
                OnPropertyChanged(nameof(qBCMonoReten));
            }
        }
    }

    public bool ShouldSerializeqBCMonoReten() => qBCMonoRetenField.HasValue;

    /// <summary>Valor total do ICMS monofásico sujeito a retenção (vICMSMonoReten).</summary>
    [XmlElement("vICMSMonoReten")]
    public double? ICMSMonoReten
    {
        get => vICMSMonoRetenField;
        set
        {
            if (vICMSMonoRetenField.Equals(value) != true)
            {
                vICMSMonoRetenField = value;
                OnPropertyChanged(nameof(ICMSMonoReten));
            }
        }
    }

    public bool ShouldSerializeICMSMonoReten() => vICMSMonoRetenField.HasValue;

    /// <summary>Total da quantidade tributada do ICMS monofásico retido anteriormente (qBCMonoRet).</summary>
    [XmlElement("qBCMonoRet")]
    public double? qBCMonoRet
    {
        get => qBCMonoRetField;
        set
        {
            if (qBCMonoRetField.Equals(value) != true)
            {
                qBCMonoRetField = value;
                OnPropertyChanged(nameof(qBCMonoRet));
            }
        }
    }

    public bool ShouldSerializeqBCMonoRet() => qBCMonoRetField.HasValue;

    /// <summary>Valor total do ICMS monofásico retido anteriormente (vICMSMonoRet).</summary>
    [XmlElement("vICMSMonoRet")]
    public double? ICMSMonoRet
    {
        get => vICMSMonoRetField;
        set
        {
            if (vICMSMonoRetField.Equals(value) != true)
            {
                vICMSMonoRetField = value;
                OnPropertyChanged(nameof(ICMSMonoRet));
            }
        }
    }

    public bool ShouldSerializeICMSMonoRet() => vICMSMonoRetField.HasValue;

    [XmlElement("vProd")]
    public double? Produtos
    {
        get => vProdField;
        set
        {
            if (vProdField is null || vProdField.Equals(value) != true)
            {
                vProdField = value;
                OnPropertyChanged(nameof(Produtos));
            }
        }
    }

    public bool ShouldSerializeProdutos() => vProdField.HasValue;

    [XmlElement("vFrete")]
    public double? Frete
    {
        get => vFreteField;
        set
        {
            if (vFreteField is null || vFreteField.Equals(value) != true)
            {
                vFreteField = value;
                OnPropertyChanged(nameof(Frete));
            }
        }
    }

    public bool ShouldSerializeFrete() => vFreteField.HasValue;

    [XmlElement("vSeg")]
    public double? Seguros
    {
        get => vSegField;
        set
        {
            if (vSegField is null || vSegField.Equals(value) != true)
            {
                vSegField = value;
                OnPropertyChanged(nameof(Seguros));
            }
        }
    }

    public bool ShouldSerializeSeguros() => vSegField.HasValue;

    [XmlElement("vDesc")]
    public double? Desconto
    {
        get => vDescField;
        set
        {
            if (vDescField is null || vDescField.Equals(value) != true)
            {
                vDescField = value;
                OnPropertyChanged(nameof(Desconto));
            }
        }
    }

    public bool ShouldSerializeDesconto() => vDescField.HasValue;

    /// <summary>
    /// What the hell is that?
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vII")]
    public double? II
    {
        get => vIIField;
        set
        {
            if (vIIField is null || vIIField.Equals(value) != true)
            {
                vIIField = value;
                OnPropertyChanged(nameof(II));
            }
        }
    }

    public bool ShouldSerializeII() => vIIField.HasValue;

    [XmlElement("vIPI")]
    public double? IPI
    {
        get => vIPIField;
        set
        {
            if (vIPIField is null || vIPIField.Equals(value) != true)
            {
                vIPIField = value;
                OnPropertyChanged(nameof(IPI));
            }
        }
    }

    public bool ShouldSerializeIPI() => vIPIField.HasValue;

    [XmlElement("vIPIDevol")]
    public double? vIPIDevol
    {
        get => vIPIDevolField;
        set
        {
            if (vIPIDevolField is null || vIPIDevolField.Equals(value) != true)
            {
                vIPIDevolField = value;
                OnPropertyChanged(nameof(vIPIDevol));
            }
        }
    }

    public bool ShouldSerializevIPIDevol() => vIPIDevolField.HasValue;

    [XmlElement("vPIS")]
    public double? PIS
    {
        get => vPISField;
        set
        {
            if (vPISField is null || vPISField.Equals(value) != true)
            {
                vPISField = value;
                OnPropertyChanged(nameof(PIS));
            }
        }
    }

    public bool ShouldSerializePIS() => vPISField.HasValue;

    [XmlElement("vCOFINS")]
    public double? COFINS
    {
        get => vCOFINSField;
        set
        {
            if (vCOFINSField is null || vCOFINSField.Equals(value) != true)
            {
                vCOFINSField = value;
                OnPropertyChanged(nameof(COFINS));
            }
        }
    }

    public bool ShouldSerializeCOFINS() => vCOFINSField.HasValue;

    [XmlElement("vOutro")]
    public double? Outros
    {
        get => vOutroField;
        set
        {
            if (vOutroField is null || vOutroField.Equals(value) != true)
            {
                vOutroField = value;
                OnPropertyChanged(nameof(Outros));
            }
        }
    }

    public bool ShouldSerializeOutros() => vOutroField.HasValue;

    [XmlElement("vNF")]
    public double? TotalNF
    {
        get => vNFField;
        set
        {
            if (vNFField is null || vNFField.Equals(value) != true)
            {
                vNFField = value;
                OnPropertyChanged(nameof(TotalNF));
            }
        }
    }

    public bool ShouldSerializeTotalNF() => vNFField.HasValue;

    [XmlElement("vTotTrib")]
    public double? TotalTributos
    {
        get => vTotTribField;
        set
        {
            if (vTotTribField is null || vTotTribField.Equals(value) != true)
            {
                vTotTribField = value;
                OnPropertyChanged(nameof(TotalTributos));
            }
        }
    }

    public bool ShouldSerializeTotalTributos() => vTotTribField.HasValue;


    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class TotalISSQN : INotifyPropertyChanged
{
    private double? vServField;

    private double? vBCField;

    private double? vISSField;

    private double? vPISField;

    private double? vCOFINSField;

    public double? vServ
    {
        get => vServField;
        set
        {
            if (vServField is null || vServField.Equals(value) != true)
            {
                vServField = value;
                OnPropertyChanged(nameof(vServ));
            }
        }
    }

    public bool ShouldSerializevServ() => vServ.HasValue;

    public double? vBC
    {
        get => vBCField;
        set
        {
            if (vBCField is null || vBCField.Equals(value) != true)
            {
                vBCField = value;
                OnPropertyChanged(nameof(vBC));
            }
        }
    }

    public bool ShouldSerializevBC() => vBC.HasValue;

    public double? vISS
    {
        get => vISSField;
        set
        {
            if (vISSField is null || vISSField.Equals(value) != true)
            {
                vISSField = value;
                OnPropertyChanged(nameof(vISS));
            }
        }
    }

    public bool ShouldSerializevISS() => vISS.HasValue;

    public double? vPIS
    {
        get => vPISField;
        set
        {
            if (vPISField is null || vPISField.Equals(value) != true)
            {
                vPISField = value;
                OnPropertyChanged(nameof(vPIS));
            }
        }
    }

    public bool ShouldSerializevPIS() => vPIS.HasValue;

    public double? vCOFINS
    {
        get => vCOFINSField;
        set
        {
            if (vCOFINSField is null || vCOFINSField.Equals(value) != true)
            {
                vCOFINSField = value;
                OnPropertyChanged(nameof(vCOFINS));
            }
        }
    }

    public bool ShouldSerializevCOFINS() => vCOFINS.HasValue;

    [XmlIgnore]
    public DateTime? dCompet { get; set; }

    [XmlElement("dCompet")]
    public string dCompet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Date(dCompet);
        set => dCompet = EficazFramework.SPED.Schemas.DfeFormat.ParseDate(value);
    }

    public bool ShouldSerializedCompet_XML() => dCompet.HasValue;

    [XmlIgnore]
    public decimal? vDeducao { get; set; }

    [XmlElement("vDeducao")]
    public string vDeducao_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vDeducao, 1, 2);
        set => vDeducao = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevDeducao_XML() => vDeducao.HasValue;

    [XmlIgnore]
    public decimal? vOutro { get; set; }

    [XmlElement("vOutro")]
    public string vOutro_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vOutro, 1, 2);
        set => vOutro = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevOutro_XML() => vOutro.HasValue;

    [XmlIgnore]
    public decimal? vDescIncond { get; set; }

    [XmlElement("vDescIncond")]
    public string vDescIncond_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vDescIncond, 1, 2);
        set => vDescIncond = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevDescIncond_XML() => vDescIncond.HasValue;

    [XmlIgnore]
    public decimal? vDescCond { get; set; }

    [XmlElement("vDescCond")]
    public string vDescCond_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vDescCond, 1, 2);
        set => vDescCond = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevDescCond_XML() => vDescCond.HasValue;

    [XmlIgnore]
    public decimal? vISSRet { get; set; }

    [XmlElement("vISSRet")]
    public string vISSRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vISSRet, 1, 2);
        set => vISSRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevISSRet_XML() => vISSRet.HasValue;

    [XmlElement("cRegTrib")]
    public string cRegTrib { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

}

public partial class TotalRetencaoTributos : INotifyPropertyChanged
{
    private string vRetPISField;
    private string vRetCOFINSField;
    private string vRetCSLLField;
    private string vBCIRRFField;
    private string vIRRFField;
    private string vBCRetPrevField;
    private string vRetPrevField;

    public string vRetPIS
    {
        get => vRetPISField;
        set
        {
            if (vRetPISField is null || vRetPISField.Equals(value) != true)
            {
                vRetPISField = value;
                OnPropertyChanged(nameof(vRetPIS));
            }
        }
    }

    public string vRetCOFINS
    {
        get => vRetCOFINSField;
        set
        {
            if (vRetCOFINSField is null || vRetCOFINSField.Equals(value) != true)
            {
                vRetCOFINSField = value;
                OnPropertyChanged(nameof(vRetCOFINS));
            }
        }
    }

    public string vRetCSLL
    {
        get => vRetCSLLField;
        set
        {
            if (vRetCSLLField is null || vRetCSLLField.Equals(value) != true)
            {
                vRetCSLLField = value;
                OnPropertyChanged(nameof(vRetCSLL));
            }
        }
    }

    public string vBCIRRF
    {
        get => vBCIRRFField;
        set
        {
            if (vBCIRRFField is null || vBCIRRFField.Equals(value) != true)
            {
                vBCIRRFField = value;
                OnPropertyChanged(nameof(vBCIRRF));
            }
        }
    }

    public string vIRRF
    {
        get => vIRRFField;
        set
        {
            if (vIRRFField is null || vIRRFField.Equals(value) != true)
            {
                vIRRFField = value;
                OnPropertyChanged(nameof(vIRRF));
            }
        }
    }

    public string vBCRetPrev
    {
        get => vBCRetPrevField;
        set
        {
            if (vBCRetPrevField is null || vBCRetPrevField.Equals(value) != true)
            {
                vBCRetPrevField = value;
                OnPropertyChanged(nameof(vBCRetPrev));
            }
        }
    }

    public string vRetPrev
    {
        get => vRetPrevField;
        set
        {
            if (vRetPrevField is null || vRetPrevField.Equals(value) != true)
            {
                vRetPrevField = value;
                OnPropertyChanged(nameof(vRetPrev));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
