using EficazFramework.SPED.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFe;

public partial class ProtocoloRecebimento : INotifyPropertyChanged
{
    public ProtocoloRecebimento() : base()
    {
        // Me.signatureField = New SignatureType()
        // Me.infProtField = New InformacoesProtocolo()
    }

    private InformacoesProtocolo infProtField;
    private SignatureType signatureField;
    private string versaoField;
    private static XmlSerializer sSerializer;


    [XmlElement("infProt")]
    public InformacoesProtocolo InformacoesProtocolo
    {
        get => infProtField;
        set
        {
            if (infProtField is null || infProtField.Equals(value) != true)
            {
                infProtField = value;
                OnPropertyChanged(nameof(InformacoesProtocolo));
            }
        }
    }

    [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public SignatureType Signature
    {
        get => signatureField;
        set
        {
            if (signatureField is null || signatureField.Equals(value) != true)
            {
                signatureField = value;
                OnPropertyChanged(nameof(Signature));
            }
        }
    }

    [XmlAttribute()]
    public string versao
    {
        get => versaoField;
        set
        {
            if (versaoField is null || versaoField.Equals(value) != true)
            {
                versaoField = value;
                OnPropertyChanged(nameof(versao));
            }
        }
    }

    public virtual string Serialize()
    {
        System.IO.StreamReader streamReader = null;
        System.IO.MemoryStream memoryStream = null;
        try
        {
            memoryStream = new System.IO.MemoryStream();
            sSerializer ??= new XmlSerializer(typeof(ProtocoloRecebimento));
            sSerializer.Serialize(memoryStream, this);
            memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
            streamReader = new System.IO.StreamReader(memoryStream);
            return streamReader.ReadToEnd();
        }
        finally
        {
            streamReader?.Dispose();
            memoryStream?.Dispose();
        }
    }


    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class InformacoesProtocolo : INotifyPropertyChanged
{
    private Ambiente tpAmbField;

    private string verAplicField;

    private string chNFeField;

    private DateTime dhRecbtoField;

    private string nProtField;

    private byte[] digValField;

    private string cStatField;

    private string xMotivoField;

    private string idField;

    [XmlElement("tpAmb")]
    public Ambiente Ambiente
    {
        get => tpAmbField;
        set
        {
            if (tpAmbField.Equals(value) != true)
            {
                tpAmbField = value;
                OnPropertyChanged(nameof(Ambiente));
            }
        }
    }

    [XmlElement("verAplic")]
    public string VersaoAplicativo
    {
        get => verAplicField;
        set
        {
            if (verAplicField is null || verAplicField.Equals(value) != true)
            {
                verAplicField = value;
                OnPropertyChanged(nameof(VersaoAplicativo));
            }
        }
    }

    [XmlElement("chNFe")]
    public string ChaveNFe
    {
        get => chNFeField;
        set
        {
            if (chNFeField is null || chNFeField.Equals(value) != true)
            {
                chNFeField = value;
                OnPropertyChanged(nameof(ChaveNFe));
            }
        }
    }

    private string chave_codificada = null;

    [XmlIgnore]
    public string ChaveNFeCodificada => chave_codificada;

    private byte[] chaveArray;

    [XmlIgnore]
    public byte[] ChaveNFeCodificadaByte => chaveArray;

    public string ChaveNFeFormatada
    {
        get
        {
            var builder = new System.Text.StringBuilder();
            for (int i = 0; i <= 10; i++)
            {
                builder.Append(ChaveNFe.AsSpan(i * 4, 4));
                if (i < 10)
                {
                    builder.Append(' ');
                }
            }

            return builder.ToString();
        }
    }

    [XmlElement("dhRecbto")]
    public DateTime DataHoraRecebimento
    {
        get => dhRecbtoField;
        set
        {
            if (dhRecbtoField.Equals(value) != true)
            {
                dhRecbtoField = value;
                OnPropertyChanged(nameof(DataHoraRecebimento));
            }
        }
    }

    [XmlElement("nProt")]
    public string Protocolo
    {
        get => nProtField;
        set
        {
            if (nProtField is null || nProtField.Equals(value) != true)
            {
                nProtField = value;
                OnPropertyChanged(nameof(Protocolo));
            }
        }
    }

    [XmlElement("digVal", DataType = "base64Binary")]
    public byte[] DigestValue
    {
        get => digValField;
        set
        {
            if (digValField is null || digValField.Equals(value) != true)
            {
                digValField = value;
                OnPropertyChanged(nameof(DigestValue));
            }
        }
    }

    [XmlElement("cStat")]
    public string StatusNFeCodigo
    {
        get => cStatField;
        set
        {
            if (cStatField is null || cStatField.Equals(value) != true)
            {
                cStatField = value;
                OnPropertyChanged(nameof(StatusNFeCodigo));
            }
        }
    }

    [XmlElement("xMotivo")]
    public string StatusNfeMotivo
    {
        get => xMotivoField;
        set
        {
            if (xMotivoField is null || xMotivoField.Equals(value) != true)
            {
                xMotivoField = value;
                OnPropertyChanged(nameof(StatusNfeMotivo));
            }
        }
    }

    [XmlElement("cMsg")]
    public string cMsg { get; set; }

    [XmlElement("xMsg")]
    public string xMsg { get; set; }

    [XmlAttribute(DataType = "ID")]
    public string Id
    {
        get => idField;
        set
        {
            if (idField is null || idField.Equals(value) != true)
            {
                idField = value;
                OnPropertyChanged(nameof(Id));
            }
        }
    }

    public void SetCodeBarRaw(string encodedString, byte[] encodedArray)
    {
        chave_codificada = encodedString;
        chaveArray = encodedArray;
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public virtual void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
