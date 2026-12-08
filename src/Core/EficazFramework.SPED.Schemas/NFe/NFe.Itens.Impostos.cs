using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Tributacao : INotifyPropertyChanged
{

    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    public Tributacao() : base()
    {
        // Me.cOFINSSTField = New DetalhamentoCOFINSST()
        // Me.cOFINSField = New DetalhamentoCOFINS()
        // Me.pISSTField = New DetalhamentoPISST()
        // Me.pISField = New DetalhamentoPIS()
        itemsField = new List<object>();
    }

    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    private double? vTotTribField;
    private List<object> itemsField;
    private DetalhamentoPIS pISField;
    private DetalhamentoPISST pISSTField;
    private DetalhamentoCOFINS cOFINSField;
    private DetalhamentoCOFINSST cOFINSSTField;
    private DFeBase.ImpostoSeletivo isField;
    private DFeBase.TributacaoNfe ibsCbsField;


    /* TODO ERROR: Skipped EndRegionDirectiveTrivia */
    /* TODO ERROR: Skipped RegionDirectiveTrivia */
    [XmlElement("vTotTrib")]
    public double? ValorTotalTributos
    {
        get => vTotTribField;
        set
        {
            if (vTotTribField is null || vTotTribField.Equals(value) != true)
            {
                vTotTribField = value;
                OnPropertyChanged(nameof(ValorTotalTributos));
            }
        }
    }

    public bool ShouldSerializeValorTotalTributos() => vTotTribField.HasValue;

    [XmlElement("ICMS", typeof(DetalhamentoICMS))]
    [XmlElement("ICMSUFDest", typeof(DetalhamentoICMS_UF_Destinataria))]
    [XmlElement("II", typeof(DetalhamentoII))]
    [XmlElement("IPI", typeof(DetalhamentoIPI))]
    [XmlElement("ISSQN", typeof(DetalhamentoISSQN))]
    public List<object> EstaduaisMunicipais
    {
        get => itemsField;
        set
        {
            if (itemsField is null || itemsField.Equals(value) != true)
            {
                itemsField = value;
                OnPropertyChanged("Impostos");
            }
        }
    }

    public DetalhamentoPIS PIS
    {
        get => pISField;
        set
        {
            if (pISField is null || pISField.Equals(value) != true)
            {
                pISField = value;
                OnPropertyChanged(nameof(PIS));
            }
        }
    }

    public DetalhamentoPISST PISST
    {
        get => pISSTField;
        set
        {
            if (pISSTField is null || pISSTField.Equals(value) != true)
            {
                pISSTField = value;
                OnPropertyChanged(nameof(PISST));
            }
        }
    }

    public DetalhamentoCOFINS COFINS
    {
        get => cOFINSField;
        set
        {
            if (cOFINSField is null || cOFINSField.Equals(value) != true)
            {
                cOFINSField = value;
                OnPropertyChanged(nameof(COFINS));
            }
        }
    }

    public DetalhamentoCOFINSST COFINSST
    {
        get => cOFINSSTField;
        set
        {
            if (cOFINSSTField is null || cOFINSSTField.Equals(value) != true)
            {
                cOFINSSTField = value;
                OnPropertyChanged(nameof(COFINSST));
            }
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS ICMS
    {
        get
        {
            // Return _icms
            for (int i = 0, loopTo = EstaduaisMunicipais.Count - 1; i <= loopTo; i++)
            {
                if (EstaduaisMunicipais[i] is DetalhamentoICMS)
                {
                    return (DetalhamentoICMS)EstaduaisMunicipais[i];
                }
            }

            return null;
        }
    }

    [XmlIgnore()]
    public DetalhamentoICMS_UF_Destinataria ICMSUFDestino
    {
        get
        {
            // Return _icms
            for (int i = 0, loopTo = EstaduaisMunicipais.Count - 1; i <= loopTo; i++)
            {
                if (EstaduaisMunicipais[i] is DetalhamentoICMS_UF_Destinataria)
                {
                    return (DetalhamentoICMS_UF_Destinataria)EstaduaisMunicipais[i];
                }
            }

            return null;
        }
    }

    [XmlIgnore()]
    public DetalhamentoIPI IPI
    {
        get
        {
            // Return _icms
            for (int i = 0, loopTo = EstaduaisMunicipais.Count - 1; i <= loopTo; i++)
            {
                if (EstaduaisMunicipais[i] is DetalhamentoIPI)
                {
                    return (DetalhamentoIPI)EstaduaisMunicipais[i];
                }
            }

            return null;
        }
    }

    [XmlIgnore()]
    public DetalhamentoISSQN ISSQN
    {
        get
        {
            // Return _icms
            for (int i = 0, loopTo = EstaduaisMunicipais.Count - 1; i <= loopTo; i++)
            {
                if (EstaduaisMunicipais[i] is DetalhamentoISSQN)
                {
                    return (DetalhamentoISSQN)EstaduaisMunicipais[i];
                }
            }

            return null;
        }
    }

    /// <summary>
    /// Imposto de Importação
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlIgnore()]
    public DetalhamentoII II
    {
        get
        {
            // Return _icms
            for (int i = 0, loopTo = EstaduaisMunicipais.Count - 1; i <= loopTo; i++)
            {
                if (EstaduaisMunicipais[i] is DetalhamentoII)
                {
                    return (DetalhamentoII)EstaduaisMunicipais[i];
                }
            }

            return null;
        }
    }

    /// <summary>
    /// Grupo de informações do Imposto Seletivo
    /// </summary>
    public DFeBase.ImpostoSeletivo IS
    {
        get => isField;
        set
        {
            if (isField is null || isField.Equals(value) != true)
            {
                isField = value;
                OnPropertyChanged(nameof(IS));
            }
        }
    }

    /// <summary>
    /// Grupo de informações dos tributos IBS, CBS e Imposto Seletivo
    /// </summary>
    public DFeBase.TributacaoNfe IBSCBS
    {
        get => ibsCbsField;
        set
        {
            if (ibsCbsField is null || ibsCbsField.Equals(value) != true)
            {
                ibsCbsField = value;
                OnPropertyChanged(nameof(IBSCBS));
            }
        }
    }


    public event PropertyChangedEventHandler? PropertyChanged;
    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class TributacaoDevolucao : System.ComponentModel.INotifyPropertyChanged
{

    #region Constructor

    public TributacaoDevolucao() : base()
    {
    }

    #endregion

    #region Fields

    private double? pDevolField;
    private DetalhamentoIPI ipiField;

    #endregion

    #region Properties

    [XmlElement("pDevol")]
    public double? pDevol
    {
        get => pDevolField; set
        {
            if (pDevolField is null || pDevolField.Equals(value) != true)
            {
                pDevolField = value;
                OnPropertyChanged(nameof(pDevol));
            }
        }
    }

    public bool ShouldSerializepDevol() => pDevolField.HasValue;

    public DetalhamentoIPI IPI
    {
        get => ipiField; set
        {
            if (ipiField is null || ipiField.Equals(value) != true)
            {
                ipiField = value;
                OnPropertyChanged(nameof(IPI));
            }
        }
    }

    #endregion

    #region Events

    public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

    #endregion

    #region Handlers

    public virtual void OnPropertyChanged(string propertyName)
    {
        var handler = PropertyChanged;
        if (handler is not null)
        {
            handler(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }

    #endregion

}
