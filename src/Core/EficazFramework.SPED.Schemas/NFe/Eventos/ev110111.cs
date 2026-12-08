namespace EficazFramework.SPED.Schemas.NFe;

/// <summary>
/// Cancelamento
/// </summary>
[XmlType("ev110111", Namespace = "http://www.portalfiscal.inf.br/nfe")]
public class ev110111 : DetalheEvento
{
    public ev110111() => Descricao = "Cancelamento";

    [XmlElement("nProt")]
    public string? Protocolo { get; set; }

    [XmlElement("xJust")]
    public string? Justificativa { get; set; }

}
