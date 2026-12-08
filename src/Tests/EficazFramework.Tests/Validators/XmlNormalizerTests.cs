using System.IO;
using System.Linq;
using AwesomeAssertions;
using NUnit.Framework;

namespace EficazFramework.SPED.Validators;

public class XmlNormalizerTests
{
    [Test]
    public void Normalize_RemoveVaziosEOrdena()
    {
        const string xml = "<consSitNFe xmlns=\"http://www.portalfiscal.inf.br/nfe\" versao=\"4.00\"><chNFe>35200100000000000000550010000000011000000011</chNFe><xServ>CONSULTAR</xServ><tpAmb>2</tpAmb></consSitNFe>";
        var v = XmlValidator.Create().ForConsultaSituacao();
        var normalizado = v.Normalize(xml);
        var doc = System.Xml.Linq.XDocument.Parse(normalizado);
        doc.Root!.Elements().Select(e => e.Name.LocalName).Should().Equal("tpAmb", "xServ", "chNFe");
    }

    [TestCase("001.xml")]
    [TestCase("002.xml")]
    public void Normalize_NaoPioraAmostras(string arquivo)
    {
        var xml = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Resources", "Samples", "NFe", arquivo));
        var v = XmlValidator.Create().ForNFe().AllowUnsigned();
        var antes = v.Validate(xml).Count;
        var depois = v.Validate(v.Normalize(xml)).Count;
        TestContext.Out.WriteLine($"{arquivo}: {antes} -> {depois}");
        depois.Should().BeLessThanOrEqualTo(antes);
    }
}
