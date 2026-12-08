using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoItemMedicamento_Rastro : INotifyPropertyChanged
{
    private string nLoteField;

    private string qLoteField;

    private DateTime? dFabField;

    private string dValField;

    private string cProdAnvisaField;

    private double? vPMCField;

    public string nLote
    {
        get => nLoteField;
        set
        {
            if (nLoteField is null || nLoteField.Equals(value) != true)
            {
                nLoteField = value;
                OnPropertyChanged(nameof(nLote));
            }
        }
    }

    public string qLote
    {
        get => qLoteField;
        set
        {
            if (qLoteField is null || qLoteField.Equals(value) != true)
            {
                qLoteField = value;
                OnPropertyChanged(nameof(qLote));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataFabricacao
    {
        get => dFabField;
        set
        {
            if (dFabField is null || dFabField.Equals(value) != true)
            {
                dFabField = value;
                OnPropertyChanged(nameof(DataFabricacao));
            }
        }
    }

    /// <summary>
    /// Formato AAAA-MM-DD
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public string dFab
    {
        get
        {
            if (DataFabricacao.HasValue == true)
            {
                return string.Format("{0:yyyy-MM-dd}", DataFabricacao);
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (dFabField is null || dFabField.Equals(value) != true)
            {
                if (value != null)
                {
                    var dt = value.Split("-");
                    dFabField = new DateTime(Convert.ToInt32(dt[0]), Convert.ToInt32(dt[1]), Convert.ToInt32(dt[2].Substring(0, 2)));
                }
                else
                {
                    dFabField = default;
                }

                OnPropertyChanged(nameof(DataFabricacao));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataValidade
    {
        get => dValField.ToDate(DateFormat.XML_AAAAMMDD);
        set
        {
            if (dValField is null || dValField.Equals(value) != true)
            {
                dValField = Convert.ToString(value);
                OnPropertyChanged(nameof(DataValidade));
            }
        }
    }

    /// <summary>
    /// Formato AAAA-MM-DD
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public string dVal
    {
        get
        {
            if (DataValidade.HasValue == true)
            {
                return string.Format("{0:yyyy-MM-dd}", DataValidade);
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (dValField is null || dValField.Equals(value) != true)
            {
                if (value != null)
                {
                    var dt = value.Split("-");
                    dValField = Convert.ToString(new DateTime(Convert.ToInt32(dt[0]), Convert.ToInt32(dt[1]), Convert.ToInt32(dt[2].Substring(0, 2))));
                }
                else
                {
                    dValField = null;
                }

                OnPropertyChanged(nameof(DataValidade));
            }
        }
    }

    [XmlElement("cAgreg")]
    public string cAgreg { get; set; }

    public string cProdANVISA
    {
        get => cProdAnvisaField;
        set
        {
            if (cProdAnvisaField is null || cProdAnvisaField.Equals(value) != true)
            {
                cProdAnvisaField = value;
                OnPropertyChanged(nameof(cProdANVISA));
            }
        }
    }

    public double? vPMC
    {
        get => vPMCField;
        set
        {
            if (vPMCField is null || vPMCField.Equals(value) != true)
            {
                vPMCField = value;
                OnPropertyChanged(nameof(vPMC));
            }
        }
    }

    public bool ShouldSerializevPMC() => vPMC.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

}

public partial class DetalhamentoItemMedicamento : INotifyPropertyChanged
{
    private string nLoteField;

    private string qLoteField;

    private DateTime? dFabField;

    private string dValField;

    private string cProdAnvisaField;

    private double? vPMCField;

    public string nLote
    {
        get => nLoteField;
        set
        {
            if (nLoteField is null || nLoteField.Equals(value) != true)
            {
                nLoteField = value;
                OnPropertyChanged(nameof(nLote));
            }
        }
    }

    public string qLote
    {
        get => qLoteField;
        set
        {
            if (qLoteField is null || qLoteField.Equals(value) != true)
            {
                qLoteField = value;
                OnPropertyChanged(nameof(qLote));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataFabricacao
    {
        get => dFabField;
        set
        {
            if (dFabField is null || dFabField.Equals(value) != true)
            {
                dFabField = value;
                OnPropertyChanged(nameof(DataFabricacao));
            }
        }
    }

    /// <summary>
    /// Formato AAAA-MM-DD
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public string dFab
    {
        get
        {
            if (DataFabricacao.HasValue == true)
            {
                return string.Format("{0:yyyy-MM-dd}", DataFabricacao);
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (dFabField is null || dFabField.Equals(value) != true)
            {
                if (value != null)
                {
                    var dt = value.Split("-");
                    dFabField = new DateTime(Convert.ToInt32(dt[0]), Convert.ToInt32(dt[1]), Convert.ToInt32(dt[2].Substring(0, 2)));
                }
                else
                {
                    dFabField = default;
                }

                OnPropertyChanged(nameof(DataFabricacao));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? DataValidade
    {
        get => dValField.ToDate(DateFormat.XML_AAAAMMDD);
        set
        {
            if (dValField is null || dValField.Equals(value) != true)
            {
                dValField = Convert.ToString(value);
                OnPropertyChanged(nameof(DataValidade));
            }
        }
    }

    /// <summary>
    /// Formato AAAA-MM-DD
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public string dVal
    {
        get
        {
            if (DataValidade.HasValue == true)
            {
                return string.Format("{0:yyyy-MM-dd}", DataValidade);
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (dValField is null || dValField.Equals(value) != true)
            {
                if (value != null)
                {
                    var dt = value.Split("-");
                    dValField = Convert.ToString(new DateTime(Convert.ToInt32(dt[0]), Convert.ToInt32(dt[1]), Convert.ToInt32(dt[2].Substring(0, 2))));
                }
                else
                {
                    dValField = null;
                }

                OnPropertyChanged(nameof(DataValidade));
            }
        }
    }

    public string cProdANVISA
    {
        get => cProdAnvisaField;
        set
        {
            if (cProdAnvisaField is null || cProdAnvisaField.Equals(value) != true)
            {
                cProdAnvisaField = value;
                OnPropertyChanged(nameof(cProdANVISA));
            }
        }
    }

    [XmlElement("xMotivoIsencao")]
    public string xMotivoIsencao { get; set; }

    public double? vPMC
    {
        get => vPMCField;
        set
        {
            if (vPMCField is null || vPMCField.Equals(value) != true)
            {
                vPMCField = value;
                OnPropertyChanged(nameof(vPMC));
            }
        }
    }

    public bool ShouldSerializevPMC() => vPMC.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

}
