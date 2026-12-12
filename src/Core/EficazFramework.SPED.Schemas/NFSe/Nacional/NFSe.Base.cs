using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Classe base para tipos da NFSe Nacional que implementa INotifyPropertyChanged.
/// </summary>
public abstract class NFSeNacionalBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Dispara o evento PropertyChanged para a propriedade informada.
    /// </summary>
    /// <param name="propertyName">Nome da propriedade (preenchido automaticamente se omitido).</param>
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

/// <summary>
/// Tipo Versão da NFSe - 1.01 (conforme XSD `Versao`).
/// </summary>
public enum Versao
{
    [XmlEnum("1.01")]
    V1_01
}

/// <summary>
/// Tipos de ambiente do Sistema Nacional NFS-e: 1 - Produção; 2 - Homologação.
/// </summary>
public enum Ambiente
{
    [XmlEnum("1")]
    Producao = 1,
    [XmlEnum("2")]
    Homologacao = 2
}

/// <summary>
/// Tipo Ambiente Gerador de NFS-e: 1 - Prefeitura; 2 - Sistema Nacional da NFS-e.
/// </summary>
public enum AmbienteGerador
{
    [XmlEnum("1")]
    Prefeitura = 1,
    [XmlEnum("2")]
    SistemaNacional = 2
}

/// <summary>
/// Tipo de emissão da NFS-e: 1 - Emissão normal; 2 - Emissão original em leiaute próprio do município.
/// </summary>
public enum TipoEmissao
{
    [XmlEnum("1")]
    Normal = 1,
    [XmlEnum("2")]
    LeiauteMunicipal = 2
}

/// <summary>
/// Emitente da DPS: 1 - Prestador; 2 - Tomador; 3 - Intermediário.
/// </summary>
public enum EmitenteDps
{
    [XmlEnum("1")]
    Prestador = 1,
    [XmlEnum("2")]
    Tomador = 2,
    [XmlEnum("3")]
    Intermediario = 3
}
