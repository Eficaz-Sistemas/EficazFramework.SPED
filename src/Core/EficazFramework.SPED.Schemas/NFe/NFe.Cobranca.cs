using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Cobranca : INotifyPropertyChanged
{
    private CobrancaFatura fatField;
    private List<CobrancaDuplicata> dupField;

    public Cobranca() : base()
    {
        dupField = [];
        // Me.fatField = New TNFeInfNFeCobrFat()
    }

    public CobrancaFatura fat
    {
        get => fatField;
        set
        {
            if (fatField is null || fatField.Equals(value) != true)
            {
                fatField = value;
                OnPropertyChanged(nameof(fat));
            }
        }
    }

    [XmlElement("dup")]
    public List<CobrancaDuplicata> dup
    {
        get => dupField;
        set
        {
            if (dupField is null || dupField.Equals(value) != true)
            {
                dupField = value;
                OnPropertyChanged(nameof(dup));
            }
        }
    }

    public bool MostraFatura
    {
        get
        {
            if (dup is null)
            {
                return true;
            }
            else if (dup.Count <= 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class CobrancaFatura : INotifyPropertyChanged
{
    private string nFatField;
    private double? vOrigField;
    private double? vDescField;
    private double? vLiqField;

    public string nFat
    {
        get => nFatField;
        set
        {
            if (nFatField is null || nFatField.Equals(value) != true)
            {
                nFatField = value;
                OnPropertyChanged(nameof(nFat));
            }
        }
    }

    public double? vOrig
    {
        get => vOrigField;
        set
        {
            if (vOrigField is null || vOrigField.Equals(value) != true)
            {
                vOrigField = value;
                OnPropertyChanged(nameof(vOrig));
            }
        }
    }

    public double? vDesc
    {
        get => vDescField;
        set
        {
            if (vDescField is null || vDescField.Equals(value) != true)
            {
                vDescField = value;
                OnPropertyChanged(nameof(vDesc));
            }
        }
    }

    public double? vLiq
    {
        get => vLiqField;
        set
        {
            if (vLiqField is null || vLiqField.Equals(value) != true)
            {
                vLiqField = value;
                OnPropertyChanged(nameof(vLiq));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public override string ToString() => string.Format("FATURA: Valor original: {0:c2}" + '\r' + "Desconto: {1:c2}" + '\r' + "Valor Líquido: {2:c2}", vOrig, vDesc, vLiq);
}

public partial class CobrancaDuplicata : INotifyPropertyChanged
{
    private string nDupField;
    private DateTime? dVencField;
    private double? vDupField;

    public string nDup
    {
        get => nDupField;
        set
        {
            if (nDupField is null || nDupField.Equals(value) != true)
            {
                nDupField = value;
                OnPropertyChanged(nameof(nDup));
            }
        }
    }

    [XmlIgnore()]
    public DateTime? dVenc
    {
        get => dVencField;
        set
        {
            if (dVencField is null || dVencField.Equals(value) != true)
            {
                dVencField = value;
                OnPropertyChanged(nameof(dVenc));
            }
        }
    }

    /// <summary>
    /// Campo em formato string para escrita do XML no padrão exigido pela NF-e
    /// Utilize o campo 'dVenc' (Date?) para trabalho. Ambos estarão
    /// automaticamente em sincronia
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("dVenc")]
    public string dVencXML
    {
        get
        {
            if (dVenc.HasValue == true)
            {
                return string.Format("{0:yyyy-MM-dd}", dVenc);
            }
            else
            {
                return null;
            }
        }
        set
        {
            if (dVencField is null || dVencField.Equals(value) != true)
            {
                if (value != null)
                {
                    var dt = value.Split("-");
                    dVencField = new DateTime(Conversions.ToInteger(dt[0]), Conversions.ToInteger(dt[1]), Conversions.ToInteger(dt[2]));
                }
                else
                {
                    dVencField = default;
                }

                OnPropertyChanged(nameof(dVenc));
            }
        }
    }

    public double? vDup
    {
        get => vDupField;
        set
        {
            if (vDupField is null || vDupField.Equals(value) != true)
            {
                vDupField = value;
                OnPropertyChanged(nameof(vDup));
            }
        }
    }

    public bool ShouldSerializevDup() => vDupField.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public override string ToString() => string.Format("Nº {0}, venc.: {1:dd/MM/yyyy}, valor: {2:c2}", nDup, dVenc, vDup);

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
