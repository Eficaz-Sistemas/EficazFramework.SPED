using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Grupo de informações da NFS-e (tipo `InformacoesNfse`).
/// </summary>
[XmlType("TCInfNFSe", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class InformacoesNfse : NFSeNacionalBase
{
    private string? _verCalcIBSCBS;
    private EmitenteRepresentante? _emitRepres;
    private string? _xLocEmi;
    private string? _xLocPrestacao;
    private long _nNFSe;
    private string? _cLocIncid;
    private string? _xLocIncid;
    private string? _xTribNac;
    private string? _xTribMun;
    private string? _xNBS;
    private string? _verAplic;
    private AmbienteGerador _ambGer;
    private TipoEmissao _tpEmis;
    private string? _procEmi;
    private string? _cStat;
    private DateTimeOffset _dhProc;
    private string? _nDFSe;
    private Emitente? _emit;
    private string? _xOutInf;
    private Valores? _valores;
    private IbsCbs? _iBSCBS;
    private DeclaracaoPrestacaoServico? _dps;
    private string? _id;

    /// <summary>
    /// Descrição do código do IBGE do município emissor da NFS-e.
    /// </summary>
    [XmlElement("xLocEmi")]
    public string? LocalEmissao
    {
        get => _xLocEmi;
        set { _xLocEmi = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Descrição do local da prestação do serviço.
    /// </summary>
    [XmlElement("xLocPrestacao")]
    public string? LocalPrestacao
    {
        get => _xLocPrestacao;
        set { _xLocPrestacao = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Número sequencial por tipo de emitente da NFS-e.
    /// </summary>
    [XmlElement("nNFSe")]
    public long Numero
    {
        get => _nNFSe;
        set { _nNFSe = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Código do município de incidência (IBGE) - opcional.
    /// </summary>
    [XmlElement("cLocIncid")]
    public string? LocalIncidenciaCodigo
    {
        get => _cLocIncid;
        set { _cLocIncid = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Descrição do município de incidência - opcional.
    /// </summary>
    [XmlElement("xLocIncid")]
    public string? LocalIncidenciaNome
    {
        get => _xLocIncid;
        set { _xLocIncid = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Descrição do código de tributação nacional do ISSQN.
    /// </summary>
    [XmlElement("xTribNac")]
    public string? TributacaoNacional
    {
        get => _xTribNac;
        set { _xTribNac = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Descrição do código de tributação municipal do ISSQN - opcional.
    /// </summary>
    [XmlElement("xTribMun")]
    public string? xTribMun
    {
        get => _xTribMun;
        set { _xTribMun = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Descrição do código da NBS - opcional.
    /// </summary>
    [XmlElement("xNBS")]
    public string? xNBS
    {
        get => _xNBS;
        set { _xNBS = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Versão do aplicativo que gerou a NFS-e.
    /// </summary>
    [XmlElement("verAplic")]
    public string? VersaoAplicativo
    {
        get => _verAplic;
        set { _verAplic = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Ambiente gerador da NFS-e.
    /// </summary>
    [XmlElement("ambGer")]
    public AmbienteGerador AmbienteGerador
    {
        get => _ambGer;
        set { _ambGer = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Processo de Emissão da DPS.
    /// </summary>
    [XmlElement("tpEmis")]
    public TipoEmissao TipoEmissao
    {
        get => _tpEmis;
        set { _tpEmis = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Processo de Emissão da DPS - opcional.
    /// </summary>
    [XmlElement("procEmi")]
    public string? procEmi
    {
        get => _procEmi;
        set { _procEmi = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Código do Status da mensagem.
    /// </summary>
    [XmlElement("cStat")]
    public string? CodigoSituacao
    {
        get => _cStat;
        set { _cStat = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Data/Hora da validação da DPS e geração da NFS-e (UTC).
    /// </summary>
    [XmlElement("dhProc")]
    public DateTimeOffset DataHoraProcessamento
    {
        get => _dhProc;
        set { _dhProc = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Número sequencial do documento gerado por ambiente gerador de DFSe do município.
    /// </summary>
    [XmlElement("nDFSe")]
    public string? NumeroSequencial
    {
        get => _nDFSe;
        set { _nDFSe = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações do emitente da NFS-e.
    /// </summary>
    [XmlElement("emit")]
    public Emitente? Emitente
    {
        get => _emit;
        set { _emit = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Uso da Administração Tributária Municipal - opcional.
    /// </summary>
    [XmlElement("xOutInf")]
    public string? xOutInf
    {
        get => _xOutInf;
        set { _xOutInf = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de valores referentes ao Serviço Prestado.
    /// </summary>
    [XmlElement("valores")]
    public Valores? Valores
    {
        get => _valores;
        set { _valores = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações geradas pelo sistema referentes ao IBS e à CBS - opcional.
    /// </summary>
    [XmlElement("IBSCBS")]
    public IbsCbs? IBSCBS
    {
        get => _iBSCBS;
        set { _iBSCBS = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações da DPS relativas ao serviço prestado.
    /// </summary>
    [XmlElement("DPS")]
    public DeclaracaoPrestacaoServico? DPS
    {
        get => _dps;
        set { _dps = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Identificador do elemento (atributo Id) - obrigatório.
    /// </summary>
    [XmlAttribute("Id")]
    public string? Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(); }
    }


    /// <summary>Versão da Calculadora de Tributos (IBS/CBS) que gerou a NFS-e (não informar nas NFS-e compartilhadas pelos municípios).</summary>
    [XmlElement("verCalcIBSCBS")]
    public string? verCalcIBSCBS
    {
        get => _verCalcIBSCBS;
        set { _verCalcIBSCBS = value; OnPropertyChanged(); }
    }

    /// <summary>Grupo de informações do representante do emitente (v1.02).</summary>
    [XmlElement("emitRepres")]
    public EmitenteRepresentante? emitRepres
    {
        get => _emitRepres;
        set { _emitRepres = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Tipo complexo do emitente da NFS-e (`Emitente`).
/// </summary>
[XmlType("TCEmitente", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class Emitente : NFSeNacionalBase
{
    private string? _cNPJ;
    private string? _cPF;
    private string? _iM;
    private string? _xNome;
    private string? _xFant;
    private EnderecoNacional? _enderNac;
    private string? _fone;
    private string? _email;

    /// <summary>
    /// Número do CNPJ do emitente da NFS-e.
    /// </summary>
    [XmlElement("CNPJ")]
    public string? Cnpj
    {
        get => _cNPJ;
        set { _cNPJ = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Número do CPF do emitente da NFS-e.
    /// </summary>
    [XmlElement("CPF")]
    public string? CPF
    {
        get => _cPF;
        set { _cPF = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Número da inscrição municipal - opcional.
    /// </summary>
    [XmlElement("IM")]
    public string? InscricaoMunicipal
    {
        get => _iM;
        set { _iM = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Nome / Razão Social do emitente.
    /// </summary>
    [XmlElement("xNome")]
    public string? Nome
    {
        get => _xNome;
        set { _xNome = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Nome / Fantasia do emitente - opcional.
    /// </summary>
    [XmlElement("xFant")]
    public string? xFant
    {
        get => _xFant;
        set { _xFant = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Grupo de informações do endereço nacional do Emitente da NFS-e.
    /// </summary>
    [XmlElement("enderNac")]
    public EnderecoNacional? EnderecoNacional
    {
        get => _enderNac;
        set { _enderNac = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Número do telefone do emitente - opcional.
    /// </summary>
    [XmlElement("fone")]
    public string? Telefone
    {
        get => _fone;
        set { _fone = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// E-mail do emitente - opcional.
    /// </summary>
    [XmlElement("email")]
    public string? Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }
}

/// <summary>
/// Representante do emitente da NFS-e (tipo TCEmitRepres, v1.02).
/// </summary>
[XmlType("TCEmitRepres", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class EmitenteRepresentante : NFSeNacionalBase
{
    private string? _indRepresentacao;
    private string? _CNPJ;
    private string? _CPF;


    /// <summary>Indicador de representação (1 a 3).</summary>
    [XmlElement("indRepresentacao")]
    public string? indRepresentacao
    {
        get => _indRepresentacao;
        set { _indRepresentacao = value; OnPropertyChanged(); }
    }

    /// <summary>CNPJ do representante.</summary>
    [XmlElement("CNPJ")]
    public string? CNPJ
    {
        get => _CNPJ;
        set { _CNPJ = value; OnPropertyChanged(); }
    }

    /// <summary>CPF do representante (alternativo ao CNPJ).</summary>
    [XmlElement("CPF")]
    public string? CPF
    {
        get => _CPF;
        set { _CPF = value; OnPropertyChanged(); }
    }
}
