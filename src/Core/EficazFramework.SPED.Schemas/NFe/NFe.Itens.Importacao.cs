using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class DeclaracaoImportacao : INotifyPropertyChanged
{
    private string nDIField;

    private DateTime? dDIField;

    private string xLocDesembField;

    private Estado uFDesembField;

    private DateTime? dDesembField;

    private TipoViaTransporteDI ctpViaTransp = TipoViaTransporteDI.EntradaSaidaFicticia;

    private double? cAFRMMField;

    private TipoIntermedioDI ctpIntermedio = TipoIntermedioDI.ContaPropria;

    private string cExportadorField;

    private List<ProdutoDeclaracaoImportacao> adiField;

    public DeclaracaoImportacao() : base()
    {
        adiField = [];
    }

    public string nDI
    {
        get => nDIField;
        set
        {
            if (nDIField is null || nDIField.Equals(value) != true)
            {
                nDIField = value;
                OnPropertyChanged(nameof(nDI));
            }
        }
    }

    public DateTime? dDI
    {
        get => dDIField;
        set
        {
            if (dDIField is null || dDIField.Equals(value) != true)
            {
                dDIField = value;
                OnPropertyChanged(nameof(dDI));
            }
        }
    }

    public bool ShouldSerializedDI() => dDIField.HasValue;

    public string xLocDesemb
    {
        get => xLocDesembField;
        set
        {
            if (xLocDesembField is null || xLocDesembField.Equals(value) != true)
            {
                xLocDesembField = value;
                OnPropertyChanged(nameof(xLocDesemb));
            }
        }
    }

    public Estado UFDesemb
    {
        get => uFDesembField;
        set
        {
            if (uFDesembField.Equals(value) != true)
            {
                uFDesembField = value;
                OnPropertyChanged(nameof(UFDesemb));
            }
        }
    }

    public DateTime? dDesemb
    {
        get => dDesembField;
        set
        {
            if (dDesembField is null || dDesembField.Equals(value) != true)
            {
                dDesembField = value;
                OnPropertyChanged(nameof(dDesemb));
            }
        }
    }

    public bool ShouldSerializedDesemb() => dDesembField.HasValue;

    public TipoViaTransporteDI tpViaTransp
    {
        get => ctpViaTransp;
        set
        {
            if (ctpViaTransp.Equals(value) != true)
            {
                ctpViaTransp = value;
                OnPropertyChanged(nameof(tpViaTransp));
            }
        }
    }

    [XmlElement("vAFRMM")]
    public double? ValorAFRMM
    {
        get => cAFRMMField;
        set
        {
            if (cAFRMMField is null || cAFRMMField.Equals(value) != true)
            {
                cAFRMMField = value;
                OnPropertyChanged(nameof(ValorAFRMM));
            }
        }
    }

    public bool ShouldSerializeValorAFRMM() => ValorAFRMM.HasValue;

    public bool ShouldSerializedValorAFRMM() => cAFRMMField.HasValue;

    public TipoIntermedioDI tpIntermedio
    {
        get => ctpIntermedio;
        set
        {
            if (ctpIntermedio.Equals(value) != true)
            {
                ctpIntermedio = value;
                OnPropertyChanged(nameof(tpIntermedio));
            }
        }
    }

    [XmlElement("CNPJ")]
    public string CNPJ { get; set; }

    [XmlElement("CPF")]
    public string CPF { get; set; }

    [XmlElement("UFTerceiro")]
    public string UFTerceiro { get; set; }

    public string cExportador
    {
        get => cExportadorField;
        set
        {
            if (cExportadorField is null || cExportadorField.Equals(value) != true)
            {
                cExportadorField = value;
                OnPropertyChanged(nameof(cExportador));
            }
        }
    }

    [XmlElement("adi")]
    public List<ProdutoDeclaracaoImportacao> adi
    {
        get => adiField;
        set
        {
            if (adiField is null || adiField.Equals(value) != true)
            {
                adiField = value;
                OnPropertyChanged(nameof(adi));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class ProdutoDeclaracaoImportacao : INotifyPropertyChanged
{
    private string nAdicaoField;

    private string nSeqAdicField;

    private string cFabricanteField;

    private string vDescDIField;

    public string nAdicao
    {
        get => nAdicaoField;
        set
        {
            if (nAdicaoField is null || nAdicaoField.Equals(value) != true)
            {
                nAdicaoField = value;
                OnPropertyChanged(nameof(nAdicao));
            }
        }
    }

    public string nSeqAdic
    {
        get => nSeqAdicField;
        set
        {
            if (nSeqAdicField is null || nSeqAdicField.Equals(value) != true)
            {
                nSeqAdicField = value;
                OnPropertyChanged(nameof(nSeqAdic));
            }
        }
    }

    public string cFabricante
    {
        get => cFabricanteField;
        set
        {
            if (cFabricanteField is null || cFabricanteField.Equals(value) != true)
            {
                cFabricanteField = value;
                OnPropertyChanged(nameof(cFabricante));
            }
        }
    }

    public string vDescDI
    {
        get => vDescDIField;
        set
        {
            if (vDescDIField is null || vDescDIField.Equals(value) != true)
            {
                vDescDIField = value;
                OnPropertyChanged(nameof(vDescDI));
            }
        }
    }

    [XmlElement("nDraw")]
    public string nDraw { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
