using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class InformacoesAdicionais : INotifyPropertyChanged
{
    private string infAdFiscoField;
    private string infCplField;
    private List<InformacoesAdicionaisObsContribuite> obsContField;
    private List<InformacoesAdicionaisObsFisco> obsFiscoField;
    private List<InformacoesAdicionaisProcRef> procRefField;

    public InformacoesAdicionais() : base()
    {
        procRefField = new List<InformacoesAdicionaisProcRef>();
        obsFiscoField = new List<InformacoesAdicionaisObsFisco>();
        obsContField = new List<InformacoesAdicionaisObsContribuite>();
    }

    public string infAdFisco
    {
        get => infAdFiscoField;
        set
        {
            if (infAdFiscoField is null || infAdFiscoField.Equals(value) != true)
            {
                infAdFiscoField = value;
                OnPropertyChanged(nameof(infAdFisco));
            }
        }
    }

    public string infCpl
    {
        get => infCplField;
        set
        {
            if (infCplField is null || infCplField.Equals(value) != true)
            {
                infCplField = value;
                OnPropertyChanged(nameof(infCpl));
            }
        }
    }

    [XmlElement("obsCont")]
    public List<InformacoesAdicionaisObsContribuite> obsCont
    {
        get => obsContField;
        set
        {
            if (obsContField is null || obsContField.Equals(value) != true)
            {
                obsContField = value;
                OnPropertyChanged(nameof(obsCont));
            }
        }
    }

    [XmlElement("obsFisco")]
    public List<InformacoesAdicionaisObsFisco> obsFisco
    {
        get => obsFiscoField;
        set
        {
            if (obsFiscoField is null || obsFiscoField.Equals(value) != true)
            {
                obsFiscoField = value;
                OnPropertyChanged(nameof(obsFisco));
            }
        }
    }

    [XmlElement("procRef")]
    public List<InformacoesAdicionaisProcRef> procRef
    {
        get => procRefField;
        set
        {
            if (procRefField is null || procRefField.Equals(value) != true)
            {
                procRefField = value;
                OnPropertyChanged(nameof(procRef));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class InformacoesAdicionaisObsContribuite : INotifyPropertyChanged
{
    private string xTextoField;
    private string xCampoField;

    public string xTexto
    {
        get => xTextoField;
        set
        {
            if (xTextoField is null || xTextoField.Equals(value) != true)
            {
                xTextoField = value;
                OnPropertyChanged(nameof(xTexto));
            }
        }
    }

    [XmlAttribute()]
    public string xCampo
    {
        get => xCampoField;
        set
        {
            if (xCampoField is null || xCampoField.Equals(value) != true)
            {
                xCampoField = value;
                OnPropertyChanged(nameof(xCampo));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class InformacoesAdicionaisObsFisco : INotifyPropertyChanged
{
    private string xTextoField;
    private string xCampoField;

    public string xTexto
    {
        get => xTextoField;
        set
        {
            if (xTextoField is null || xTextoField.Equals(value) != true)
            {
                xTextoField = value;
                OnPropertyChanged(nameof(xTexto));
            }
        }
    }

    [XmlAttribute()]
    public string xCampo
    {
        get => xCampoField;
        set
        {
            if (xCampoField is null || xCampoField.Equals(value) != true)
            {
                xCampoField = value;
                OnPropertyChanged(nameof(xCampo));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class InformacoesAdicionaisProcRef : INotifyPropertyChanged
{
    private string nProcField;

    private IndicadorProcessoReferenciado indProcField;

    public string nProc
    {
        get => nProcField;
        set
        {
            if (nProcField is null || nProcField.Equals(value) != true)
            {
                nProcField = value;
                OnPropertyChanged(nameof(nProc));
            }
        }
    }

    public IndicadorProcessoReferenciado indProc
    {
        get => indProcField;
        set
        {
            if (indProcField.Equals(value) != true)
            {
                indProcField = value;
                OnPropertyChanged(nameof(indProc));
            }
        }
    }

    [XmlElement("tpAto")]
    public string tpAto { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
