using EficazFramework.SPED.Extensions;
using System.Reflection;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DetalhamentoItemVeiculo : INotifyPropertyChanged
{
    private VeiculoTipoOperacao tpOpField;
    private string chassiField;
    private string cCorField;
    private string xCorField;
    private string potField;
    private string cilinField;
    private string pesoLField;
    private string pesoBField;
    private string nSerieField;
    private VeiculoTipoCombustivel tpCombField;
    private string nMotorField;
    private string cMTField;
    private string distField;
    private int? anoModField;
    private int? anoFabField;
    private string tpPintField;
    private VeiculoTipo tpVeicField;
    private VeiculoEspecie espVeicField;
    private VeiculoCondicaoChassi vINField;
    private VeiculoCondicao condVeicField;
    private string cModField;
    private VeiculoCorDENATRAN cCorDENATRANField;
    private int? lotaField;
    private VeiculoRestricao tpRestField;

    public VeiculoTipoOperacao tpOp
    {
        get => tpOpField;
        set
        {
            if (tpOpField.Equals(value) != true)
            {
                tpOpField = value;
                OnPropertyChanged(nameof(tpOp));
            }
        }
    }

    public string chassi
    {
        get => chassiField;
        set
        {
            if (chassiField is null || chassiField.Equals(value) != true)
            {
                chassiField = value;
                OnPropertyChanged(nameof(chassi));
            }
        }
    }

    public string cCor
    {
        get => cCorField;
        set
        {
            if (cCorField is null || cCorField.Equals(value) != true)
            {
                cCorField = value;
                OnPropertyChanged(nameof(cCor));
            }
        }
    }

    public string xCor
    {
        get => xCorField;
        set
        {
            if (xCorField is null || xCorField.Equals(value) != true)
            {
                xCorField = value;
                OnPropertyChanged(nameof(xCor));
            }
        }
    }

    public string pot
    {
        get => potField;
        set
        {
            if (potField is null || potField.Equals(value) != true)
            {
                potField = value;
                OnPropertyChanged(nameof(pot));
            }
        }
    }

    [XmlIgnore()]
    public double? Potencia
    {
        get
        {
            if (pot != null)
            {
                try
                {
                    return double.Parse(potField.Replace(",", "."));
                }
                catch (Exception)
                {
                    return default;
                }
            }

            return default;
        }
    }

    public string cilin
    {
        get => cilinField;
        set
        {
            if (cilinField is null || cilinField.Equals(value) != true)
            {
                cilinField = value;
                OnPropertyChanged(nameof(cilin));
            }
        }
    }

    [XmlIgnore()]
    public double? Cilindradas
    {
        get
        {
            if (pot != null)
            {
                try
                {
                    return double.Parse(cilinField.Replace(",", "."));
                }
                catch (Exception)
                {
                    return default;
                }
            }

            return default;
        }
    }

    public string pesoL
    {
        get => pesoLField;
        set
        {
            if (pesoLField is null || pesoLField.Equals(value) != true)
            {
                pesoLField = value;
                OnPropertyChanged(nameof(pesoL));
            }
        }
    }

    [XmlIgnore()]
    public double? PesoLiquido
    {
        get
        {
            if (pot != null)
            {
                try
                {
                    return double.Parse(pesoLField.Replace(",", "."));
                }
                catch (Exception)
                {
                    return default;
                }
            }

            return default;
        }
    }

    public string pesoB
    {
        get => pesoBField;
        set
        {
            if (pesoBField is null || pesoBField.Equals(value) != true)
            {
                pesoBField = value;
                OnPropertyChanged(nameof(pesoB));
            }
        }
    }

    [XmlIgnore()]
    public double? PesoBruto
    {
        get
        {
            if (pot != null)
            {
                try
                {
                    return double.Parse(pesoBField.Replace(",", "."));
                }
                catch (Exception)
                {
                    return default;
                }
            }

            return default;
        }
    }

    public string nSerie
    {
        get => nSerieField;
        set
        {
            if (nSerieField is null || nSerieField.Equals(value) != true)
            {
                nSerieField = value;
                OnPropertyChanged(nameof(nSerie));
            }
        }
    }

    public VeiculoTipoCombustivel tpComb
    {
        get => tpCombField;
        set
        {
            if (tpCombField.Equals(value) != true)
            {
                tpCombField = value;
                OnPropertyChanged(nameof(tpComb));
            }
        }
    }

    public string nMotor
    {
        get => nMotorField;
        set
        {
            if (nMotorField is null || nMotorField.Equals(value) != true)
            {
                nMotorField = value;
                OnPropertyChanged(nameof(nMotor));
            }
        }
    }

    public string CMT
    {
        get => cMTField;
        set
        {
            if (cMTField is null || cMTField.Equals(value) != true)
            {
                cMTField = value;
                OnPropertyChanged(nameof(CMT));
            }
        }
    }

    [XmlIgnore()]
    public double? CMT_Formatado
    {
        get
        {
            if (pot != null)
            {
                try
                {
                    return double.Parse(cMTField.Replace(",", "."));
                }
                catch (Exception)
                {
                    return default;
                }
            }

            return default;
        }
    }

    public string dist
    {
        get => distField;
        set
        {
            if (distField is null || distField.Equals(value) != true)
            {
                distField = value;
                OnPropertyChanged(nameof(dist));
            }
        }
    }

    [XmlIgnore()]
    public double? Dist_Formatado
    {
        get
        {
            if (pot != null)
            {
                try
                {
                    return double.Parse(distField.Replace(",", "."));
                }
                catch (Exception)
                {
                    return default;
                }
            }

            return default;
        }
    }

    public int? anoMod
    {
        get => anoModField;
        set
        {
            if (anoModField is null || anoModField.Equals(value) != true)
            {
                anoModField = value;
                OnPropertyChanged(nameof(anoMod));
            }
        }
    }

    public int? anoFab
    {
        get => anoFabField;
        set
        {
            if (anoFabField is null || anoFabField.Equals(value) != true)
            {
                anoFabField = value;
                OnPropertyChanged(nameof(anoFab));
            }
        }
    }

    public string tpPint
    {
        get => tpPintField;
        set
        {
            if (tpPintField is null || tpPintField.Equals(value) != true)
            {
                tpPintField = value;
                OnPropertyChanged(nameof(tpPint));
            }
        }
    }

    public VeiculoTipo tpVeic
    {
        get => tpVeicField;
        set
        {
            if (tpVeicField.Equals(value) != true)
            {
                tpVeicField = value;
                OnPropertyChanged(nameof(tpVeic));
            }
        }
    }

    public VeiculoEspecie espVeic
    {
        get => espVeicField;
        set
        {
            if (espVeicField.Equals(value) != true)
            {
                espVeicField = value;
                OnPropertyChanged(nameof(espVeic));
            }
        }
    }

    public VeiculoCondicaoChassi VIN
    {
        get => vINField;
        set
        {
            if (vINField.Equals(value) != true)
            {
                vINField = value;
                OnPropertyChanged(nameof(VIN));
            }
        }
    }

    public VeiculoCondicao condVeic
    {
        get => condVeicField;
        set
        {
            if (condVeicField.Equals(value) != true)
            {
                condVeicField = value;
                OnPropertyChanged(nameof(condVeic));
            }
        }
    }

    public string cMod
    {
        get => cModField;
        set
        {
            if (cModField is null || cModField.Equals(value) != true)
            {
                cModField = value;
                OnPropertyChanged(nameof(cMod));
            }
        }
    }

    public VeiculoCorDENATRAN cCorDENATRAN
    {
        get => cCorDENATRANField;
        set
        {
            if (cCorDENATRANField.Equals(value) != true)
            {
                cCorDENATRANField = value;
                OnPropertyChanged(nameof(cCorDENATRAN));
            }
        }
    }

    public int? lota
    {
        get => lotaField;
        set
        {
            if (lotaField is null || lotaField.Equals(value) != true)
            {
                lotaField = value;
                OnPropertyChanged(nameof(lota));
            }
        }
    }

    public VeiculoRestricao tpRest
    {
        get => tpRestField;
        set
        {
            if (tpRestField.Equals(value) != true)
            {
                tpRestField = value;
                OnPropertyChanged(nameof(tpRest));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
