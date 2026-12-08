using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class Emitente : INotifyPropertyChanged
{
    public Emitente() : base()
    {
        enderEmitField = new Endereco();
    }

    private string itemField;

    private PersonalidadeJuridica itemElementNameField;

    private string xNomeField;

    private string xFantField;

    private Endereco enderEmitField;

    private string ieField;

    private string iESTField;

    private string imField;

    private string cNAEField;

    private RegimeTributario cRTField;

    private byte[] _logo;

    [XmlIgnore()]
    public byte[] Logo
    {
        get => _logo;
        set
        {
            _logo = value;
            OnPropertyChanged(nameof(Logo));
        }
    }

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("EmitentePersonalidadeJuridica")]
    public string CNPJ_CPF
    {
        get => itemField;
        set
        {
            if (itemField is null || itemField.Equals(value) != true)
            {
                itemField = value;
                OnPropertyChanged(nameof(CNPJ_CPF));
            }
        }
    }

    [XmlIgnore()]
    public PersonalidadeJuridica EmitentePersonalidadeJuridica
    {
        get => itemElementNameField;
        set
        {
            if (itemElementNameField.Equals(value) != true)
            {
                itemElementNameField = value;
                OnPropertyChanged("ItemElementName");
            }
        }
    }

    [XmlElement("xNome")]
    public string RazaoSocial
    {
        get => xNomeField;
        set
        {
            if (xNomeField is null || xNomeField.Equals(value) != true)
            {
                xNomeField = value;
                OnPropertyChanged(nameof(RazaoSocial));
            }
        }
    }

    [XmlIgnore()]
    public string CNPJ_CPFFormatado => CNPJ_CPF?.FormatRFBDocument() ?? null;

    [XmlElement("xFant")]
    public string NomeFantasia
    {
        get => xFantField;
        set
        {
            if (xFantField is null || xFantField.Equals(value) != true)
            {
                xFantField = value;
                OnPropertyChanged(nameof(NomeFantasia));
            }
        }
    }

    [XmlElement("enderEmit")]
    public Endereco Endereco
    {
        get => enderEmitField;
        set
        {
            if (enderEmitField is null || enderEmitField.Equals(value) != true)
            {
                enderEmitField = value;
                OnPropertyChanged(nameof(Endereco));
            }
        }
    }

    [XmlElement("IE")]
    public string InscricaoEstadual
    {
        get => ieField;
        set
        {
            if (ieField is null || ieField.Equals(value) != true)
            {
                ieField = value;
                OnPropertyChanged(nameof(InscricaoEstadual));
            }
        }
    }

    [XmlIgnore()]
    public string IEFormatado => InscricaoEstadual?.FormatIE(Endereco.UF.ToString()) ?? null;

    [XmlElement("IEST")]
    public string InscricaoEstadualST
    {
        get => iESTField;
        set
        {
            if (iESTField is null || iESTField.Equals(value) != true)
            {
                iESTField = value;
                OnPropertyChanged(nameof(InscricaoEstadualST));
            }
        }
    }

    [XmlElement("IM")]
    public string InscricaoMunicipal
    {
        get => imField;
        set
        {
            if (imField is null || imField.Equals(value) != true)
            {
                imField = value;
                OnPropertyChanged(nameof(InscricaoMunicipal));
            }
        }
    }

    public string CNAE
    {
        get => cNAEField;
        set
        {
            if (cNAEField is null || cNAEField.Equals(value) != true)
            {
                cNAEField = value;
                OnPropertyChanged(nameof(CNAE));
            }
        }
    }

    [XmlElement("CRT")]
    public RegimeTributario RegimeTributario
    {
        get => cRTField;
        set
        {
            if (cRTField.Equals(value) != true)
            {
                cRTField = value;
                OnPropertyChanged(nameof(RegimeTributario));
            }
        }
    }

    [XmlElement("tpRegimeIBSCBS")]
    public string tpRegimeIBSCBS { get; set; }

    [XmlElement("ISUFEmit")]
    public string ISUFEmit { get; set; }

    [XmlElement("gIdentificacaoAdicional")]
    public TIdentificacaoAdicional gIdentificacaoAdicional { get; set; }

    [XmlElement("gContranotaPR")]
    public Emitente_gContranotaPR gContranotaPR { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

/// <summary>
/// Informações do fisco emitente, grupo de uso exclusivo do fisco.
/// </summary>
public partial class Fisco : INotifyPropertyChanged
{
    private string cNPJField;
    private string xOrgaoField;
    private string matrField;
    private string xAgenteField;
    private string foneField;
    private Estado ufField;
    private string nDARField;
    private string dEmiField;
    private string vDARField;
    private string repEmiField;
    private DateTime? dPagField;

    public string CNPJ
    {
        get => cNPJField;
        set
        {
            if (cNPJField is null || cNPJField.Equals(value) != true)
            {
                cNPJField = value;
                OnPropertyChanged(nameof(CNPJ));
            }
        }
    }

    [XmlElement("xOrgao")]
    public string Orgao
    {
        get => xOrgaoField;
        set
        {
            if (xOrgaoField is null || xOrgaoField.Equals(value) != true)
            {
                xOrgaoField = value;
                OnPropertyChanged(nameof(Orgao));
            }
        }
    }

    [XmlElement("matr")]
    public string AgenteMatricula
    {
        get => matrField;
        set
        {
            if (matrField is null || matrField.Equals(value) != true)
            {
                matrField = value;
                OnPropertyChanged(nameof(AgenteMatricula));
            }
        }
    }

    [XmlElement("xAgente")]
    public string AgenteNome
    {
        get => xAgenteField;
        set
        {
            if (xAgenteField is null || xAgenteField.Equals(value) != true)
            {
                xAgenteField = value;
                OnPropertyChanged(nameof(AgenteNome));
            }
        }
    }

    public string fone
    {
        get => foneField;
        set
        {
            if (foneField is null || foneField.Equals(value) != true)
            {
                foneField = value;
                OnPropertyChanged(nameof(fone));
            }
        }
    }

    public Estado UF
    {
        get => ufField;
        set
        {
            if (ufField.Equals(value) != true)
            {
                ufField = value;
                OnPropertyChanged(nameof(UF));
            }
        }
    }

    /// <summary>
    /// Número do Documento de Arrecadação Estadual
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("nDAR")]
    public string NumeroDAR
    {
        get => nDARField;
        set
        {
            if (nDARField is null || nDARField.Equals(value) != true)
            {
                nDARField = value;
                OnPropertyChanged(nameof(NumeroDAR));
            }
        }
    }

    /// <summary>
    /// Data de emissão do Documento de Arrecadação Estadual
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("dEmi")]
    public string DataEmissaoDAR
    {
        get => dEmiField;
        set
        {
            if (dEmiField is null || dEmiField.Equals(value) != true)
            {
                dEmiField = value;
                OnPropertyChanged(nameof(DataEmissaoDAR));
            }
        }
    }

    /// <summary>
    /// Valor Total do Documento de Arrecadação Estadual
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("vDAR")]
    public string ValorDAR
    {
        get => vDARField;
        set
        {
            if (vDARField is null || vDARField.Equals(value) != true)
            {
                vDARField = value;
                OnPropertyChanged(nameof(ValorDAR));
            }
        }
    }

    [XmlElement("repEmi")]
    public string ReparticaoFiscal
    {
        get => repEmiField;
        set
        {
            if (repEmiField is null || repEmiField.Equals(value) != true)
            {
                repEmiField = value;
                OnPropertyChanged(nameof(ReparticaoFiscal));
            }
        }
    }

    [XmlElement("dPag")]
    public DateTime? DataPagamentoDAR
    {
        get => dPagField;
        set
        {
            if (dPagField is null || dPagField.Equals(value) != true)
            {
                dPagField = value;
                OnPropertyChanged(nameof(DataPagamentoDAR));
            }
        }
    }

    public bool ShouldSerializeDataPagamentoDAR() => DataPagamentoDAR.HasValue;

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
