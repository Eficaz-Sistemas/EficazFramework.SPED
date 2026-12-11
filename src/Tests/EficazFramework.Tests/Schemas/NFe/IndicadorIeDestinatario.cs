using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Schemas.NFe.Tests;

/// <summary>
/// Indicador da IE do destinatário (indIEDest): 1 Contribuinte, 2 Isento, 9 Não Contribuinte. Os três valores têm de ser distintos
/// (o XmlSerializer escolhe o nome pelo valor numérico: dois membros com o mesmo valor gravavam o primeiro, e o 9 saía como 2).
/// </summary>
public class IndicadorIeDestinatarioTests
{
    private static readonly System.Xml.Serialization.XmlSerializer Serializer = new(typeof(Destinatario), "http://www.portalfiscal.inf.br/nfe");

    [TestCase(IndicadorIeDestinatario.Contribuinte, 1, "1")]
    [TestCase(IndicadorIeDestinatario.Isento, 2, "2")]
    [TestCase(IndicadorIeDestinatario.NaoContribuinte, 9, "9")]
    public void Valores_SaoOsDoLeiaute(IndicadorIeDestinatario indicador, int valor, string xml)
    {
        ((int)indicador).Should().Be(valor);

        using StringWriter writer = new();
        Serializer.Serialize(writer, new Destinatario { CNPJ_CPF = "04761382000127", IndicadorInscricaoEstDestinatorio = indicador });

        writer.ToString().Should().Contain($"<indIEDest>{xml}</indIEDest>");
    }

    [TestCase("1", IndicadorIeDestinatario.Contribuinte)]
    [TestCase("2", IndicadorIeDestinatario.Isento)]
    [TestCase("9", IndicadorIeDestinatario.NaoContribuinte)]
    public void Leitura_RecuperaOIndicadorDoXml(string xml, IndicadorIeDestinatario esperado)
    {
        using StringWriter escrito = new();
        Serializer.Serialize(escrito, new Destinatario { CNPJ_CPF = "04761382000127" });
        string documento = escrito.ToString().Replace("<indIEDest>9</indIEDest>", $"<indIEDest>{xml}</indIEDest>");

        Destinatario? destinatario = (Destinatario?)Serializer.Deserialize(new StringReader(documento));

        destinatario!.IndicadorInscricaoEstDestinatorio.Should().Be(esperado);
    }

    [Test]
    public void Padrao_EhNaoContribuinte()
    {
        new Destinatario().IndicadorInscricaoEstDestinatorio.Should().Be(IndicadorIeDestinatario.NaoContribuinte);
    }
}
