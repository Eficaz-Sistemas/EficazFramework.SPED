using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoICMS : INotifyPropertyChanged
{
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private DetalhamentoICMS_Tributacao itemField;

    private Tributacao_ICMS_Identifier itemElementNameField;

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */

    [XmlElement("ICMS00", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS02", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS10", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS15", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS20", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS30", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS40", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS51", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS53", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS60", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS61", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS70", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMS90", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMSSN101", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMSSN102", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMSSN201", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMSSN202", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMSSN500", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMSSN900", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMSPart", typeof(DetalhamentoICMS_Tributacao))]
    [XmlElement("ICMSST", typeof(DetalhamentoICMS_Tributacao))]
    [XmlChoiceIdentifier("TributacaoIndentifier")]
    public DetalhamentoICMS_Tributacao Tributacao
    {
        get => itemField;
        set
        {
            if (itemField is null || itemField.Equals(value) != true)
            {
                itemField = value;
                OnPropertyChanged(nameof(Tributacao));
            }
        }
    }

    [XmlIgnore()]
    public Tributacao_ICMS_Identifier TributacaoIndentifier
    {
        get => itemElementNameField;
        set
        {
            if (itemElementNameField.Equals(value) != true)
            {
                itemElementNameField = value;
                OnPropertyChanged(nameof(TributacaoIndentifier));
            }
        }
    }

    [XmlIgnore()]
    public bool isST
    {
        get
        {
            if (Tributacao is null)
            {
                return false;
            }

            if ((int)TributacaoIndentifier <= 8)
            {
                if (Tributacao.CST == CST_ICMS.CST_10 | (int)Tributacao.CST == 30 | Tributacao.CST == CST_ICMS.CST_70)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if ((int)TributacaoIndentifier >= 10 & (int)TributacaoIndentifier <= 15)
            {
                if (Tributacao.CSOSN == CSOSN_ICMS.CST201 | Tributacao.CSOSN == CSOSN_ICMS.CST202 | Tributacao.CSOSN == CSOSN_ICMS.CST203)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (TributacaoIndentifier == Tributacao_ICMS_Identifier.ICMSST)
            {
                return true;
            }
            else
            {
                return false;
            }
            // Select Case Tributacao.GetType()
            // Case GetType(ICMS_CST_10), GetType(ICMS_CST_70)
            // Return True

            // Case Else
            // Return False
            // End Select
        }
    }

    [XmlElement("ICMSPrevistoPagtoAntecip")]
    public DetalhamentoICMS_ICMSPrevistoPagtoAntecip ICMSPrevistoPagtoAntecip { get; set; }

    public string CST_Formatado
    {
        get
        {
            if (Tributacao != null)
            {
                try
                {
                    if ((int)TributacaoIndentifier <= 12)
                    {
                        return (int)Tributacao.Origem + string.Format("{0:#00}", Tributacao.CSTFinal);
                    }
                    else if ((int)TributacaoIndentifier >= 14 & (int)TributacaoIndentifier <= 19)
                    {
                        return (int)Tributacao.Origem + string.Format("{0:#000}", Tributacao.CSTFinal);
                    }
                    else if (TributacaoIndentifier == Tributacao_ICMS_Identifier.ICMSST)
                    {
                        return (int)Tributacao.Origem + string.Format("{0:#00}", Tributacao.CSTFinal);
                    }
                    else
                    {
                        try
                        {
                            return (int)Tributacao.Origem + string.Format("{0:#00}", Tributacao.CSTFinal);
                        }
                        catch (Exception)
                        {
                            return null;
                        }
                    }
                }
                catch (Exception)
                {
                    return null;
                }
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

/// <summary>
/// Clase genérica para tratamento das tributações de ICMS.
/// </summary>
public partial class DetalhamentoICMS_Tributacao : INotifyPropertyChanged
{
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private OrigemMercadoria origField;

    private CST_ICMS cSTField = CST_ICMS.CST_NA;

    private CSOSN_ICMS cSOSNField = CSOSN_ICMS.CSTNA;

    private double? vBCField;

    private double? pICMSField;

    private double? vICMSField;

    private DetalhamentoICMS_CST00_ModBC modBCField00;

    private DetalhamentoICMS_CST10_ModBC modBCField10;

    private DetalhamentoICMS_CST10_ModBCST modBCSTField10;

    private DetalhamentoICMS_CST20_ModBC modBCField20;

    private DetalhamentoICMS_CST30_ModBCST modBCSTField30;

    private DetalhamentoICMS_CST51_ModBC? modBCField51;

    private double? vBCSTRetField;

    private double? pSTField;

    private double? vICMSSTRetField;

    private DetalhamentoICMS_CST70_ModBC modBCField70;

    private DetalhamentoICMS_CST70_ModBCST modBCSTField70;

    private DetalhamentoICMS_CST90_ModBC modBCField90;

    private DetalhamentoICMS_CST90_ModBCST modBCSTField90;

    private double? pMVASTField;

    private double? pRedBCSTField;

    private double? vBCSTField;

    private double? pICMSSTField;

    private double? vICMSSTField;

    // ##FCP
    private double? vBCFCPSTField;

    private double? pFCPSTField;

    private double? vFCPSTField;

    private double? pRedBCField;

    private DetalhamentoICMS_CST40_MotivoDesoneracao motDesICMSField;

    private double? pvICMSDeson;

    private double? pCredSNField;

    private double? vCredICMSSNField;

    private DetalhamentoICMSSN_CSOSN201_ModBCST modBCSTField201;

    private DetalhamentoICMSSN_CSOSN202_ModBCST modBCSTField202;

    private DetalhamentoICMSSN_CSOSN900_ModBC modBCField900;

    private DetalhamentoICMSSN_CSOSN900_ModBCST modBCSTField900;

    private DetalhamentoICMS_Part_ModBC modBCFieldPart;

    private DetalhamentoICMS_Part_ModBCST modBCSTFieldPart;

    private Estado uFSTField;

    private double? pBCOpField;

    private double? vBCSTDestField;

    private double? vICMSSTDestField;

    private double? vBCEfetField;

    private double? pICMSEfetField;

    private double? vICMSEfetField;

    private int? modBCField;

    private int? modBCSTField;

    // NT 2023.001 ICMS Monofásico para Combustíveis
    private double? qBCMonoRet_OpcField;

    private double? adRemICMSRetField;

    private double? vICMSMonoRetField;

    [XmlElement("orig")]
    public OrigemMercadoria Origem
    {
        get => origField;
        set
        {
            if (origField.Equals(value) != true)
            {
                origField = value;
                OnPropertyChanged(nameof(Origem));
            }
        }
    }

    public CST_ICMS CST
    {
        get => cSTField;
        set
        {
            if (cSTField.Equals(value) != true)
            {
                cSTField = value;
                OnPropertyChanged("CSTNormal");
            }
        }
    }

    public bool ShouldSerializeCST() => CST != CST_ICMS.CST_NA;

    [XmlIgnore]
    public decimal? qBCMono { get; set; }

    [XmlElement("qBCMono")]
    public string qBCMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCMono, 1, 4);
        set => qBCMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCMono_XML() => qBCMono.HasValue;

    [XmlIgnore]
    public decimal? adRemICMS { get; set; }

    [XmlElement("adRemICMS")]
    public string adRemICMS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(adRemICMS, 2, 4);
        set => adRemICMS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeadRemICMS_XML() => adRemICMS.HasValue;

    [XmlIgnore]
    public decimal? vICMSMonoOp { get; set; }

    [XmlElement("vICMSMonoOp")]
    public string vICMSMonoOp_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSMonoOp, 2, 2);
        set => vICMSMonoOp = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSMonoOp_XML() => vICMSMonoOp.HasValue;

    public CSOSN_ICMS CSOSN
    {
        get => cSOSNField;
        set
        {
            if (cSOSNField.Equals(value) != true)
            {
                cSOSNField = value;
                OnPropertyChanged(nameof(CSOSN));
            }
        }
    }

    public bool ShouldSerializeCSOSN() => CSOSN != CSOSN_ICMS.CSTNA;

    public int CSTFinal
    {
        get
        {
            if (CST != CST_ICMS.CST_NA)
            {
                return (int)CST;
            }
            else if (CSOSN != CSOSN_ICMS.CSTNA)
            {
                return (int)CSOSN;
            }
            else
            {
                return 0;
            }
        }
    }

    [XmlIgnore()]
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

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vBC' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vBC")]
    public string vBC_XML
    {
        get
        {
            if (vBC.HasValue == true)
            {
                return string.Format("{0:0.00}", vBC).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vBCField is null || vBCField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vBCField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vBCField = default;
                    }
                }
                else
                {
                    vBCField = default;
                }

                OnPropertyChanged(nameof(vBC));
            }
        }
    }

    public bool ShouldSerializevBC_XML() => vBCField.HasValue & CST != CST_ICMS.CST_30 & CST != CST_ICMS.CST_40 & CST != CST_ICMS.CST_41 & CST != CST_ICMS.CST_50 & CST != CST_ICMS.CST_60 & (CSOSN == CSOSN_ICMS.CSTNA | CSOSN == CSOSN_ICMS.CST900);

    public double? pICMS
    {
        get => pICMSField;
        set
        {
            if (pICMSField is null || pICMSField.Equals(value) != true)
            {
                pICMSField = value;
                OnPropertyChanged(nameof(pICMS));
            }
        }
    }

    public bool ShouldSerializepICMS() => pICMSField.HasValue & CST != CST_ICMS.CST_30 & CST != CST_ICMS.CST_40 & CST != CST_ICMS.CST_41 & CST != CST_ICMS.CST_50 & CST != CST_ICMS.CST_60 & (CSOSN == CSOSN_ICMS.CSTNA | CSOSN == CSOSN_ICMS.CST900);

    [XmlIgnore()]
    public double? vICMS
    {
        get => vICMSField;
        set
        {
            if (vICMSField is null || vICMSField.Equals(value) != true)
            {
                vICMSField = value;
                OnPropertyChanged(nameof(vICMS));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vICMS' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vICMS")]
    public string vICMS_XML
    {
        get
        {
            if (vICMS.HasValue == true)
            {
                return string.Format("{0:0.00}", vICMS).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vICMSField is null || vICMSField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vICMSField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vICMSField = default;
                    }
                }
                else
                {
                    vICMSField = default;
                }

                OnPropertyChanged(nameof(vICMS));
            }
        }
    }

    public bool ShouldSerializevICMS_XML() => vICMSField.HasValue & CST != CST_ICMS.CST_30 & CST != CST_ICMS.CST_60 & (CSOSN == CSOSN_ICMS.CSTNA | CSOSN == CSOSN_ICMS.CST900);

    [XmlIgnore]
    public decimal? pFCP { get; set; }

    [XmlElement("pFCP")]
    public string pFCP_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pFCP, 2, 4);
        set => pFCP = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepFCP_XML() => pFCP.HasValue;

    [XmlIgnore]
    public decimal? vFCP { get; set; }

    [XmlElement("vFCP")]
    public string vFCP_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vFCP, 2, 2);
        set => vFCP = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevFCP_XML() => vFCP.HasValue;

    [XmlIgnore]
    public decimal? vICMSMono { get; set; }

    [XmlElement("vICMSMono")]
    public string vICMSMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSMono, 2, 2);
        set => vICMSMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSMono_XML() => vICMSMono.HasValue;

    [XmlIgnore]
    public decimal? vBCFCP { get; set; }

    [XmlElement("vBCFCP")]
    public string vBCFCP_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vBCFCP, 2, 2);
        set => vBCFCP = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevBCFCP_XML() => vBCFCP.HasValue;

    [XmlIgnore()]
    public DetalhamentoICMS_CST00_ModBC modBC00
    {
        get => modBCField00;
        set
        {
            if (modBCField00.Equals(value) != true)
            {
                modBCField00 = value;
                modBCField = (int?)value;
                OnPropertyChanged(nameof(modBC00));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_CST10_ModBC modBC10
    {
        get => modBCField10;
        set
        {
            if (modBCField10.Equals(value) != true)
            {
                modBCField10 = value;
                modBCField = (int?)value;
                OnPropertyChanged(nameof(modBC10));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_CST10_ModBCST modBCST10
    {
        get => modBCSTField10;
        set
        {
            if (modBCSTField10.Equals(value) != true)
            {
                modBCSTField10 = value;
                modBCSTField = (int?)value;
                OnPropertyChanged(nameof(modBCST10));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_CST20_ModBC modBC20
    {
        get => modBCField20;
        set
        {
            if (modBCField20.Equals(value) != true)
            {
                modBCField20 = value;
                modBCField = (int?)value;
                OnPropertyChanged(nameof(modBC20));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_CST30_ModBCST modBCST30
    {
        get => modBCSTField30;
        set
        {
            if (modBCSTField30.Equals(value) != true)
            {
                modBCSTField30 = value;
                modBCSTField = (int?)value;
                OnPropertyChanged(nameof(modBCST30));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_CST51_ModBC modBC51
    {
        get
        {
            if (modBCField51.HasValue)
            {
                return modBCField51.Value;
            }
            else
            {
                return DetalhamentoICMS_CST51_ModBC.ValorOperacao;
            }
        }
        set
        {
            if (modBCField51.Equals(value) != true)
            {
                modBCField51 = value;
                OnPropertyChanged(nameof(modBC51));
            }
        }
    }

    [XmlIgnore()]
    public double? vBCSTRet
    {
        get => vBCSTRetField;
        set
        {
            if (vBCSTRetField is null || vBCSTRetField.Equals(value) != true)
            {
                vBCSTRetField = value;
                OnPropertyChanged(nameof(vBCSTRet));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vBCSTRet' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vBCSTRet")]
    public string vBCSTRet_XML
    {
        get
        {
            if (vBCSTRet.HasValue == true)
            {
                return string.Format("{0:0.00}", vBCSTRet).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vBCSTRetField is null || vBCSTRetField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vBCSTRetField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vBCSTRetField = default;
                    }
                }
                else
                {
                    vBCSTRetField = default;
                }

                OnPropertyChanged(nameof(vBCSTRet));
            }
        }
    }

    public bool ShouldSerializevBCSTRet_XML() => vBCSTRet.HasValue & (CST == CST_ICMS.CST_60 | CSOSN == CSOSN_ICMS.CST500);

    [XmlIgnore()]
    public double? pST
    {
        get => pSTField;
        set
        {
            if (pSTField is null || pSTField.Equals(value) != true)
            {
                pSTField = value;
                OnPropertyChanged(nameof(pST));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'pST' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("pST")]
    public string pST_XML
    {
        get
        {
            if (pST.HasValue == true)
            {
                return string.Format("{0:0.00}", pST).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (pSTField is null || pSTField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        pSTField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        pSTField = default;
                    }
                }
                else
                {
                    pSTField = default;
                }

                OnPropertyChanged(nameof(pST));
            }
        }
    }

    public bool ShouldSerializepST_XML() => pST.HasValue & (CST == CST_ICMS.CST_60 | CSOSN == CSOSN_ICMS.CST500);

    [XmlIgnore]
    public decimal? vICMSSubstituto { get; set; }

    [XmlElement("vICMSSubstituto")]
    public string vICMSSubstituto_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSSubstituto, 2, 2);
        set => vICMSSubstituto = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSSubstituto_XML() => vICMSSubstituto.HasValue;

    [XmlIgnore()]
    public double? vICMSSTRet
    {
        get => vICMSSTRetField;
        set
        {
            if (vICMSSTRetField is null || vICMSSTRetField.Equals(value) != true)
            {
                vICMSSTRetField = value;
                OnPropertyChanged(nameof(vICMSSTRet));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vICMSSTRet' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vICMSSTRet")]
    public string vICMSSTRet_XML
    {
        get
        {
            if (vICMSSTRet.HasValue == true)
            {
                return string.Format("{0:0.00}", vICMSSTRet).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vICMSSTRetField is null || vICMSSTRetField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vICMSSTRetField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vICMSSTRetField = default;
                    }
                }
                else
                {
                    vICMSSTRetField = default;
                }

                OnPropertyChanged(nameof(vICMSSTRet));
            }
        }
    }

    public bool ShouldSerializevICMSSTRet_XML() => vICMSSTRet.HasValue & (CST == CST_ICMS.CST_60 | CSOSN == CSOSN_ICMS.CST500);

    [XmlIgnore]
    public decimal? vBCFCPSTRet { get; set; }

    [XmlElement("vBCFCPSTRet")]
    public string vBCFCPSTRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vBCFCPSTRet, 2, 2);
        set => vBCFCPSTRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevBCFCPSTRet_XML() => vBCFCPSTRet.HasValue;

    [XmlIgnore]
    public decimal? pFCPSTRet { get; set; }

    [XmlElement("pFCPSTRet")]
    public string pFCPSTRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pFCPSTRet, 2, 4);
        set => pFCPSTRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepFCPSTRet_XML() => pFCPSTRet.HasValue;

    [XmlIgnore]
    public decimal? vFCPSTRet { get; set; }

    [XmlElement("vFCPSTRet")]
    public string vFCPSTRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vFCPSTRet, 2, 2);
        set => vFCPSTRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevFCPSTRet_XML() => vFCPSTRet.HasValue;

    [XmlIgnore()]
    public DetalhamentoICMS_CST70_ModBC modBC70
    {
        get => modBCField70;
        set
        {
            if (modBCField70.Equals(value) != true)
            {
                modBCField70 = value;
                modBCField = (int?)value;
                OnPropertyChanged(nameof(modBC70));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_CST70_ModBCST modBCST70
    {
        get => modBCSTField70;
        set
        {
            if (modBCSTField70.Equals(value) != true)
            {
                modBCSTField70 = value;
                modBCSTField = (int?)value;
                OnPropertyChanged(nameof(modBCST70));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_CST90_ModBC modBC90
    {
        get => modBCField90;
        set
        {
            if (modBCField90.Equals(value) != true)
            {
                modBCField90 = value;
                modBCField = (int?)value;
                OnPropertyChanged(nameof(modBC90));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_CST90_ModBCST modBCST90
    {
        get => modBCSTField90;
        set
        {
            if (modBCSTField90.Equals(value) != true)
            {
                modBCSTField90 = value;
                modBCSTField = (int?)value;
                OnPropertyChanged(nameof(modBCST90));
            }
        }
    }

    public double? pMVAST
    {
        get => pMVASTField;
        set
        {
            if (pMVASTField is null || pMVASTField.Equals(value) != true)
            {
                pMVASTField = value;
                OnPropertyChanged(nameof(pMVAST));
            }
        }
    }

    public bool ShouldSerializepMVAST() => pMVAST.HasValue == true & (CST == CST_ICMS.CST_10 | CST == CST_ICMS.CST_30 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST202 | CSOSN == CSOSN_ICMS.CST203 | CSOSN == CSOSN_ICMS.CST900);

    public double? pRedBCST
    {
        get => pRedBCSTField;
        set
        {
            if (pRedBCSTField is null || pRedBCSTField.Equals(value) != true)
            {
                pRedBCSTField = value;
                OnPropertyChanged(nameof(pRedBCST));
            }
        }
    }

    public bool ShouldSerializepRedBCST() => pRedBCST.HasValue == true & (CST == CST_ICMS.CST_10 | CST == CST_ICMS.CST_30 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST202 | CSOSN == CSOSN_ICMS.CST203 | CSOSN == CSOSN_ICMS.CST900);

    [XmlIgnore()]
    public double? vBCST
    {
        get => vBCSTField;
        set
        {
            if (vBCSTField is null || vBCSTField.Equals(value) != true)
            {
                vBCSTField = value;
                OnPropertyChanged(nameof(vBCST));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vBCST' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vBCST")]
    public string vBCST_XML
    {
        get
        {
            if (vBCST.HasValue == true)
            {
                return string.Format("{0:0.00}", vBCST).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vBCSTField is null || vBCSTField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vBCSTField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vBCSTField = default;
                    }
                }
                else
                {
                    vBCSTField = default;
                }

                OnPropertyChanged(nameof(vBCST));
            }
        }
    }

    public bool ShouldSerializevBCST_XML() => vBCST.HasValue == true & (CST == CST_ICMS.CST_10 | CST == CST_ICMS.CST_30 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST202 | CSOSN == CSOSN_ICMS.CST203 | CSOSN == CSOSN_ICMS.CST900);

    public double? pICMSST
    {
        get => pICMSSTField;
        set
        {
            if (pICMSSTField is null || pICMSSTField.Equals(value) != true)
            {
                pICMSSTField = value;
                OnPropertyChanged(nameof(pICMSST));
            }
        }
    }

    public bool ShouldSerializepICMSST() => pICMSST.HasValue == true & (CST == CST_ICMS.CST_10 | CST == CST_ICMS.CST_30 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST202 | CSOSN == CSOSN_ICMS.CST203 | CSOSN == CSOSN_ICMS.CST900);

    [XmlIgnore()]
    public double? vICMSST
    {
        get => vICMSSTField;
        set
        {
            if (vICMSSTField is null || vICMSSTField.Equals(value) != true)
            {
                vICMSSTField = value;
                OnPropertyChanged(nameof(vICMSST));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vICMSST' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vICMSST")]
    public string vICMSST_XML
    {
        get
        {
            if (vICMSST.HasValue == true)
            {
                return string.Format("{0:0.00}", vICMSST).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vICMSSTField is null || vICMSSTField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vICMSSTField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vICMSSTField = default;
                    }
                }
                else
                {
                    vICMSSTField = default;
                }

                OnPropertyChanged(nameof(vICMSST));
            }
        }
    }

    public bool ShouldSerializevICMSST_XML() => vICMSST.HasValue == true & (CST == CST_ICMS.CST_10 | CST == CST_ICMS.CST_30 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST202 | CSOSN == CSOSN_ICMS.CST203 | CSOSN == CSOSN_ICMS.CST900);

    // ## FCP da ST

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vBCFCPST' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vBCFCPST")]
    public string vBCFCPST_XML
    {
        get
        {
            if (vBCFCPST.HasValue == true)
            {
                return string.Format("{0:0.00}", vBCFCPST).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vBCFCPSTField is null || vBCFCPSTField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vBCFCPSTField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vBCFCPSTField = default;
                    }
                }
                else
                {
                    vBCFCPSTField = default;
                }

                OnPropertyChanged(nameof(vBCFCPST));
            }
        }
    }

    public bool ShouldSerializevBCFCPST_XML() => vBCFCPST.HasValue == true & (CST == CST_ICMS.CST_10 | CST == CST_ICMS.CST_30 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST202 | CSOSN == CSOSN_ICMS.CST203 | CSOSN == CSOSN_ICMS.CST900);

    [XmlIgnore()]
    public double? vBCFCPST
    {
        get => vBCFCPSTField;
        set
        {
            if (vBCFCPSTField is null || vBCFCPSTField.Equals(value) != true)
            {
                vBCFCPSTField = value;
                OnPropertyChanged(nameof(vBCFCPST));
            }
        }
    }

    public double? pFCPST
    {
        get => pFCPSTField;
        set
        {
            if (pFCPSTField is null || pFCPSTField.Equals(value) != true)
            {
                pFCPSTField = value;
                OnPropertyChanged(nameof(pFCPST));
            }
        }
    }

    public bool ShouldSerializepFCPST() => pICMSST.HasValue == true & (CST == CST_ICMS.CST_10 | CST == CST_ICMS.CST_30 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST202 | CSOSN == CSOSN_ICMS.CST203 | CSOSN == CSOSN_ICMS.CST900);

    [XmlIgnore()]
    public double? vFCPST
    {
        get => vFCPSTField;
        set
        {
            if (vFCPSTField is null || vFCPSTField.Equals(value) != true)
            {
                vFCPSTField = value;
                OnPropertyChanged(nameof(vFCPST));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vFCPST' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vFCPST")]
    public string vFCPST_XML
    {
        get
        {
            if (vFCPST.HasValue == true)
            {
                return string.Format("{0:0.00}", vFCPST).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vFCPSTField is null || vFCPSTField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vFCPSTField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vFCPSTField = default;
                    }
                }
                else
                {
                    vFCPSTField = default;
                }

                OnPropertyChanged(nameof(vFCPST));
            }
        }
    }

    public bool ShouldSerializevFCPST_XML() => vFCPST.HasValue == true & (CST == CST_ICMS.CST_10 | CST == CST_ICMS.CST_30 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST202 | CSOSN == CSOSN_ICMS.CST203 | CSOSN == CSOSN_ICMS.CST900);

    [XmlIgnore]
    public decimal? vICMSSTDeson { get; set; }

    [XmlElement("vICMSSTDeson")]
    public string vICMSSTDeson_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSSTDeson, 2, 2);
        set => vICMSSTDeson = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSSTDeson_XML() => vICMSSTDeson.HasValue;

    [XmlElement("motDesICMSST")]
    public string motDesICMSST { get; set; }

    [XmlIgnore]
    public decimal? qBCMonoReten { get; set; }

    [XmlElement("qBCMonoReten")]
    public string qBCMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCMonoReten, 1, 4);
        set => qBCMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCMonoReten_XML() => qBCMonoReten.HasValue;

    [XmlIgnore]
    public decimal? adRemICMSReten { get; set; }

    [XmlElement("adRemICMSReten")]
    public string adRemICMSReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(adRemICMSReten, 2, 4);
        set => adRemICMSReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeadRemICMSReten_XML() => adRemICMSReten.HasValue;

    [XmlIgnore]
    public decimal? vICMSMonoReten { get; set; }

    [XmlElement("vICMSMonoReten")]
    public string vICMSMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSMonoReten, 2, 2);
        set => vICMSMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSMonoReten_XML() => vICMSMonoReten.HasValue;

    [XmlIgnore]
    public decimal? pRedAdRem { get; set; }

    [XmlElement("pRedAdRem")]
    public string pRedAdRem_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pRedAdRem, 2, 2);
        set => pRedAdRem = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepRedAdRem_XML() => pRedAdRem.HasValue;

    [XmlElement("motRedAdRem")]
    public string motRedAdRem { get; set; }

    public double? pRedBC
    {
        get => pRedBCField;
        set
        {
            if (pRedBCField is null || pRedBCField.Equals(value) != true)
            {
                pRedBCField = value;
                OnPropertyChanged(nameof(pRedBC));
            }
        }
    }

    public bool ShouldSerializepRedBC() => pRedBC.HasValue == true & (CST == CST_ICMS.CST_20 | CST == CST_ICMS.CST_51 | CST == CST_ICMS.CST_70 | CST == CST_ICMS.CST_90 | CSOSN == CSOSN_ICMS.CST900);

    // ICMS40 (CST 40, 41 e 50): o leiaute traz vICMSDeson e motDesICMS juntos e nessa ordem (sequência opcional). Sem valor
    // desonerado, nenhum dos dois é gravado; o vICMSDeson vai com 2 decimais pela propriedade string, declarada antes do motivo.

    [XmlIgnore()]
    public double? vICMSDeson
    {
        get => pvICMSDeson;
        set
        {
            if (pvICMSDeson is null || pvICMSDeson.Equals(value) != true)
            {
                pvICMSDeson = value;
                OnPropertyChanged(nameof(vICMSDeson));
            }
        }
    }

    public bool ShouldSerializevICMSDeson() => pvICMSDeson.HasValue & (CST == CST_ICMS.CST_40 | CST == CST_ICMS.CST_41 | CST == CST_ICMS.CST_50);

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e (2 decimais, ponto).
    /// Utilize o campo 'vICMSDeson' (Double?) para trabalho. Ambos estarão automaticamente em sincronia.
    /// </summary>
    [XmlElement("vICMSDeson")]
    public string vICMSDeson_XML
    {
        get => pvICMSDeson.HasValue ? pvICMSDeson.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : null;
        set
        {
            double? valor = value is not null
                && double.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double lido)
                ? lido
                : null;
            if (pvICMSDeson.Equals(valor) != true)
            {
                pvICMSDeson = valor;
                OnPropertyChanged(nameof(vICMSDeson));
            }
        }
    }

    public bool ShouldSerializevICMSDeson_XML() => ShouldSerializevICMSDeson();

    public DetalhamentoICMS_CST40_MotivoDesoneracao motDesICMS
    {
        get => motDesICMSField;
        set
        {
            if (motDesICMSField.Equals(value) != true)
            {
                motDesICMSField = value;
                OnPropertyChanged(nameof(motDesICMS));
            }
        }
    }

    /// <summary>O motivo só acompanha o valor desonerado (o grupo é opcional e os dois vão juntos).</summary>
    public bool ShouldSerializemotDesICMS() => ShouldSerializevICMSDeson();

    [XmlElement("indDeduzDeson")]
    public string indDeduzDeson { get; set; }

    [XmlElement("cBenefRBC")]
    public string cBenefRBC { get; set; }

    [XmlIgnore]
    public decimal? vICMSOp { get; set; }

    [XmlElement("vICMSOp")]
    public string vICMSOp_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSOp, 2, 2);
        set => vICMSOp = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSOp_XML() => vICMSOp.HasValue;

    [XmlIgnore]
    public decimal? pDif { get; set; }

    [XmlElement("pDif")]
    public string pDif_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pDif, 2, 4);
        set => pDif = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepDif_XML() => pDif.HasValue;

    [XmlIgnore]
    public decimal? vICMSDif { get; set; }

    [XmlElement("vICMSDif")]
    public string vICMSDif_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSDif, 2, 2);
        set => vICMSDif = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSDif_XML() => vICMSDif.HasValue;

    [XmlIgnore]
    public decimal? pFCPDif { get; set; }

    [XmlElement("pFCPDif")]
    public string pFCPDif_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pFCPDif, 2, 4);
        set => pFCPDif = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepFCPDif_XML() => pFCPDif.HasValue;

    [XmlIgnore]
    public decimal? vFCPDif { get; set; }

    [XmlElement("vFCPDif")]
    public string vFCPDif_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vFCPDif, 2, 2);
        set => vFCPDif = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevFCPDif_XML() => vFCPDif.HasValue;

    [XmlIgnore]
    public decimal? vFCPEfet { get; set; }

    [XmlElement("vFCPEfet")]
    public string vFCPEfet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vFCPEfet, 2, 2);
        set => vFCPEfet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevFCPEfet_XML() => vFCPEfet.HasValue;

    [XmlIgnore]
    public decimal? vICMSMonoDif { get; set; }

    [XmlElement("vICMSMonoDif")]
    public string vICMSMonoDif_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSMonoDif, 2, 2);
        set => vICMSMonoDif = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSMonoDif_XML() => vICMSMonoDif.HasValue;

    [XmlIgnore]
    public decimal? qBCMonoDif { get; set; }

    [XmlElement("qBCMonoDif")]
    public string qBCMonoDif_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCMonoDif, 1, 4);
        set => qBCMonoDif = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCMonoDif_XML() => qBCMonoDif.HasValue;

    [XmlIgnore]
    public decimal? adRemICMSDif { get; set; }

    [XmlElement("adRemICMSDif")]
    public string adRemICMSDif_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(adRemICMSDif, 2, 4);
        set => adRemICMSDif = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeadRemICMSDif_XML() => adRemICMSDif.HasValue;

    public double? pCredSN
    {
        get => pCredSNField;
        set
        {
            if (pCredSNField is null || pCredSNField.Equals(value) != true)
            {
                pCredSNField = value;
                OnPropertyChanged(nameof(pCredSN));
            }
        }
    }

    public bool ShouldSerializepCredSN() => pCredSN.HasValue && (CSOSN == CSOSN_ICMS.CST101 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST900);

    public double? vCredICMSSN
    {
        get => vCredICMSSNField;
        set
        {
            if (vCredICMSSNField is null || vCredICMSSNField.Equals(value) != true)
            {
                vCredICMSSNField = value;
                OnPropertyChanged(nameof(vCredICMSSN));
            }
        }
    }

    public bool ShouldSerializevCredICMSSN() => vCredICMSSN.HasValue && (CSOSN == CSOSN_ICMS.CST101 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST900);

    [XmlAttribute("vCredICMSSN")]
    public string vCredICMSSN_XML
    {
        get
        {
            if (vCredICMSSN.HasValue == true)
            {
                return string.Format("{0:0.00}", vCredICMSSN).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vCredICMSSNField is null || vCredICMSSNField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vCredICMSSNField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vCredICMSSNField = default;
                    }
                }
                else
                {
                    vCredICMSSNField = default;
                }

                OnPropertyChanged(nameof(vCredICMSSN));
            }
        }
    }

    public bool ShouldSerializevCredICMSSN_XML() => vCredICMSSN.HasValue && (CSOSN == CSOSN_ICMS.CST101 | CSOSN == CSOSN_ICMS.CST201 | CSOSN == CSOSN_ICMS.CST900);

    [XmlIgnore()]
    public DetalhamentoICMSSN_CSOSN201_ModBCST modBCST201
    {
        get => modBCSTField201;
        set
        {
            if (modBCSTField201.Equals(value) != true)
            {
                modBCSTField201 = value;
                modBCSTField = (int?)value;
                OnPropertyChanged(nameof(modBCST201));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMSSN_CSOSN202_ModBCST modBCST202
    {
        get => modBCSTField202;
        set
        {
            if (modBCSTField202.Equals(value) != true)
            {
                modBCSTField202 = value;
                modBCSTField = (int?)value;
                OnPropertyChanged(nameof(modBCST202));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMSSN_CSOSN900_ModBC modBC900
    {
        get => modBCField900;
        set
        {
            if (modBCField900.Equals(value) != true)
            {
                modBCField900 = value;
                modBCField = (int?)value;
                OnPropertyChanged(nameof(modBC900));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMSSN_CSOSN900_ModBCST modBCST900
    {
        get => modBCSTField900;
        set
        {
            if (modBCSTField900.Equals(value) != true)
            {
                modBCSTField900 = value;
                modBCSTField = (int?)value;
                OnPropertyChanged(nameof(modBCST900));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_Part_ModBC modBCPart
    {
        get => (DetalhamentoICMS_Part_ModBC)modBCField;
        set
        {
            if (modBCField.Equals(value) != true)
            {
                modBCFieldPart = value;
                modBCField = (int?)value;
                OnPropertyChanged(nameof(modBCPart));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_Part_ModBCST modBCSTPart
    {
        get => (DetalhamentoICMS_Part_ModBCST)modBCSTField;
        set
        {
            if (modBCSTField.Equals(value) != true)
            {
                modBCSTFieldPart = value;
                modBCSTField = (int?)value;
                OnPropertyChanged(nameof(modBCST));
            }
        }
    }

    public Estado UFST
    {
        get => uFSTField;
        set
        {
            if (uFSTField.Equals(value) != true)
            {
                uFSTField = value;
                OnPropertyChanged(nameof(UFST));
            }
        }
    }

    public bool ShouldSerializeUFST() => pBCOpField.HasValue == true;

    public double? pBCOp
    {
        get => pBCOpField;
        set
        {
            if (pBCOpField is null || pBCOpField.Equals(value) != true)
            {
                pBCOpField = value;
                OnPropertyChanged(nameof(pBCOp));
            }
        }
    }

    public bool ShouldSerializepBCOp() => pBCOpField.HasValue == true;

    [XmlIgnore()]
    public double? vBCSTDest
    {
        get => vBCSTDestField;
        set
        {
            if (vBCSTDestField is null || vBCSTDestField.Equals(value) != true)
            {
                vBCSTDestField = value;
                OnPropertyChanged(nameof(vBCSTDest));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vBCSTDest' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vBCSTDest")]
    public string vBCSTDest_XML
    {
        get
        {
            if (vBCSTDestField.HasValue == true)
            {
                return string.Format("{0:0.00}", vBCSTDestField).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vBCSTDestField is null || vBCSTDestField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vBCSTDestField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vBCSTDestField = default;
                    }
                }
                else
                {
                    vBCSTDestField = default;
                }

                OnPropertyChanged(nameof(vBCSTDest));
            }
        }
    }

    public bool ShouldSerializevBCSTDest_XML() => vBCSTDest.HasValue == true;

    [XmlIgnore()]
    public double? vICMSSTDest
    {
        get => vICMSSTDestField;
        set
        {
            if (vICMSSTDestField is null || vICMSSTDestField.Equals(value) != true)
            {
                vICMSSTDestField = value;
                OnPropertyChanged(nameof(vICMSSTDest));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'vICMSST' (Double?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vICMSSTDest")]
    public string vICMSSTDest_XML
    {
        get
        {
            if (vICMSSTDest.HasValue == true)
            {
                return string.Format("{0:0.00}", vICMSSTDest).Replace(",", ".");
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (vICMSSTDestField is null || vICMSSTDestField.Equals(value) != true)
            {
                if (value != null)
                {
                    if (double.TryParse(value, out double noresult))
                    {
                        if (!value.Contains(".") & !value.Contains(","))
                            value = value + "00"; // fix for 0 decimal values
                        vICMSSTDestField = Convert.ToDouble(value) / 100d;
                    }
                    else
                    {
                        vICMSSTDestField = default;
                    }
                }
                else
                {
                    vICMSSTDestField = default;
                }

                OnPropertyChanged(nameof(vICMSSTDest));
            }
        }
    }

    public bool ShouldSerializevICMSSTDest_XML() => vICMSSTDest.HasValue == true;

    [XmlIgnore]
    public decimal? pRedBCEfet { get; set; }

    [XmlElement("pRedBCEfet")]
    public string pRedBCEfet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pRedBCEfet, 2, 4);
        set => pRedBCEfet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepRedBCEfet_XML() => pRedBCEfet.HasValue;

    [XmlElement("vBCEfet")]
    public double? vBCEfet
    {
        get => vBCEfetField;
        set
        {
            if (vBCEfetField is null || vBCEfetField.Equals(value) != true)
            {
                vBCEfetField = value;
                OnPropertyChanged(nameof(vBCEfet));
            }
        }
    }

    public bool ShouldSerializevBCEfet() => vBCEfetField.HasValue;

    public double? pICMSEfet
    {
        get => pICMSEfetField;
        set
        {
            if (pICMSEfetField is null || pICMSEfetField.Equals(value) != true)
            {
                pICMSEfetField = value;
                OnPropertyChanged(nameof(pICMSEfet));
            }
        }
    }

    public bool ShouldSerializepICMSEfet() => pICMSEfetField.HasValue;

    public double? vICMSEfet
    {
        get => vICMSEfetField;
        set
        {
            if (vICMSEfetField is null || vICMSEfetField.Equals(value) != true)
            {
                vICMSEfetField = value;
                OnPropertyChanged("vIvICMSEfetCMS");
            }
        }
    }

    public bool ShouldSerializevICMSEfet() => vICMSEfetField.HasValue;

    /// <summary>
    /// Propriedade genérica apenas para compatibilidade com Parser XML.
    /// Para correto funcionamento, utilizar as propriedades modBCXXXX.
    /// A sincronização das demais para com esta, no ato da escrita do arquivo XML deve ser feita manualmente.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public int? modBC
    {
        get => modBCField;
        set
        {
            if (modBCField.Equals(value) != true)
            {
                modBCField = value;
                OnPropertyChanged(nameof(modBC));
            }
        }
    }

    [XmlIgnore()]
    public bool modBCSpecified
    {
        get => modBCField.HasValue;
        set
        {
            if (value == false)
            {
                modBCField = default;
            }
        }
    }

    public bool ShouldSerializemodBC() => modBCField.HasValue;

    /// <summary>
    /// Propriedade genérica apenas para compatibilidade com Parser XML.
    /// Para correto funcionamento, utilizar as propriedades modBCXXXX.
    /// A sincronização das demais para com esta, no ato da escrita do arquivo XML deve ser feita manualmente.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public int? modBCST
    {
        get => modBCSTField;
        set
        {
            if (modBCSTField.Equals(value) != true)
            {
                modBCSTField = value;
                OnPropertyChanged(nameof(modBCST));
            }
        }
    }

    [XmlIgnore()]
    public bool modBCSTSpecified
    {
        get => modBCSTField.HasValue;
        set
        {
            if (value == false)
            {
                modBCSTField = default;
            }
        }
    }

    public bool ShouldSerializemodBCST() => modBCSTField.HasValue;

    // NT 2023.001 ICMS Monofásico para Combustíveis
    public double? qBCMonoRet
    {
        get => qBCMonoRet_OpcField;
        set
        {
            if (qBCMonoRet_OpcField is null || qBCMonoRet_OpcField.Equals(value) != true)
            {
                qBCMonoRet_OpcField = value;
                OnPropertyChanged("qBCMonoRet_Opc");
            }
        }
    }

    public bool ShouldSerializeqBCMonoRet() => qBCMonoRet_OpcField.HasValue;

    public double? adRemICMSRet
    {
        get => adRemICMSRetField;
        set
        {
            if (adRemICMSRetField is null || adRemICMSRetField.Equals(value) != true)
            {
                adRemICMSRetField = value;
                OnPropertyChanged("adRemICMSRet");
            }
        }
    }

    public bool ShouldSerializeadRemICMSRet() => adRemICMSRetField.HasValue;

    public double? vICMSMonoRet
    {
        get => vICMSMonoRetField;
        set
        {
            if (vICMSMonoRetField is null || vICMSMonoRetField.Equals(value) != true)
            {
                vICMSMonoRetField = value;
                OnPropertyChanged("vICMSMonoRet");
            }
        }
    }

    public bool ShouldSerializevICMSMonoRet() => vICMSMonoRetField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

/// <summary>
/// Campos referente EC 87/2015
/// </summary>
public partial class DetalhamentoICMS_UF_Destinataria : INotifyPropertyChanged
{
    private double? vBCUFDestField;

    private double? pFCPUFDestField;

    private double? pICMSUFDestField;

    private double? pICMSInterField;

    private double? pICMSInterPartField;

    private double? vFCPUFDestField;

    private double? vICMSUFDestField;

    private double? vICMSUFRemField;

    [XmlElement("vBCUFDest")]
    public double? BaseCalculoUFDestino
    {
        get => vBCUFDestField;
        set
        {
            if (vBCUFDestField is null || vBCUFDestField.Equals(value) != true)
            {
                vBCUFDestField = value;
                OnPropertyChanged(nameof(BaseCalculoUFDestino));
            }
        }
    }

    public bool ShouldSerializeBaseCalculoUFDestino() => BaseCalculoUFDestino.HasValue;

    [XmlIgnore]
    public decimal? vBCFCPUFDest { get; set; }

    [XmlElement("vBCFCPUFDest")]
    public string vBCFCPUFDest_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vBCFCPUFDest, 2, 2);
        set => vBCFCPUFDest = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevBCFCPUFDest_XML() => vBCFCPUFDest.HasValue;

    [XmlElement("pFCPUFDest")]
    public double? PercentualICMS_FCP
    {
        get => pFCPUFDestField;
        set
        {
            if (pFCPUFDestField is null || pFCPUFDestField.Equals(value) != true)
            {
                pFCPUFDestField = value;
                OnPropertyChanged(nameof(PercentualICMS_FCP));
            }
        }
    }

    public bool ShouldSerializePercentualICMS_FCP() => PercentualICMS_FCP.HasValue;

    [XmlElement("pICMSUFDest")]
    public double? PercentualICMS_UFDestino
    {
        get => pICMSUFDestField;
        set
        {
            if (pICMSUFDestField is null || pICMSUFDestField.Equals(value) != true)
            {
                pICMSUFDestField = value;
                OnPropertyChanged(nameof(PercentualICMS_UFDestino));
            }
        }
    }

    public bool ShouldSerializePercentualICMS_UFDestino() => PercentualICMS_UFDestino.HasValue;

    [XmlElement("pICMSInter")]
    public double? PercentualICMS_Interno
    {
        get => pICMSInterField;
        set
        {
            if (pICMSInterField is null || pICMSInterField.Equals(value) != true)
            {
                pICMSInterField = value;
                OnPropertyChanged(nameof(PercentualICMS_Interno));
            }
        }
    }

    public bool ShouldSerializePercentualICMS_Interno() => PercentualICMS_Interno.HasValue;

    [XmlElement("pICMSInterPart")]
    public double? PercentualICMS_InternoPartilha
    {
        get => pICMSInterPartField;
        set
        {
            if (pICMSInterPartField is null || pICMSInterPartField.Equals(value) != true)
            {
                pICMSInterPartField = value;
                OnPropertyChanged(nameof(PercentualICMS_InternoPartilha));
            }
        }
    }

    public bool ShouldSerializePercentualICMS_InternoPartilha() => PercentualICMS_InternoPartilha.HasValue;

    [XmlElement("vFCPUFDest")]
    public double? ValorICMS_FCP
    {
        get => vFCPUFDestField;
        set
        {
            if (vFCPUFDestField is null || vFCPUFDestField.Equals(value) != true)
            {
                vFCPUFDestField = value;
                OnPropertyChanged(nameof(ValorICMS_FCP));
            }
        }
    }

    public bool ShouldSerializeValorICMS_FCP() => ValorICMS_FCP.HasValue;

    [XmlElement("vICMSUFDest")]
    public double? ValorICMS_UFDestinataria
    {
        get => vICMSUFDestField;
        set
        {
            if (vICMSUFDestField is null || vICMSUFDestField.Equals(value) != true)
            {
                vICMSUFDestField = value;
                OnPropertyChanged(nameof(ValorICMS_UFDestinataria));
            }
        }
    }

    public bool ShouldSerializeValorICMS_UFDestinataria() => ValorICMS_UFDestinataria.HasValue;

    [XmlElement("vICMSUFRemet")]
    public double? ValorICMS_UFRemetente
    {
        get => vICMSUFRemField;
        set
        {
            if (vICMSUFRemField is null || vICMSUFRemField.Equals(value) != true)
            {
                vICMSUFRemField = value;
                OnPropertyChanged(nameof(ValorICMS_UFRemetente));
            }
        }
    }

    public bool ShouldSerializeValorICMS_UFRemetente() => ValorICMS_UFRemetente.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
