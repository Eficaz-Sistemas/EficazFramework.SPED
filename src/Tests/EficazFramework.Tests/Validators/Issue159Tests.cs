using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using AwesomeAssertions;
using NUnit.Framework;
using NFeDoc = EficazFramework.SPED.Schemas.NFe.NFe;

namespace EficazFramework.SPED.Validators;

/// <summary>Round-trip e conformidade XSD da NF-e (issue #159).</summary>
public class Issue159Tests
{
    private static string Sample(string f) =>
        File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Resources", "Samples", "NFe", f));

    private static XmlValidator Validator() => XmlValidator.Create().ForNFe().AllowUnsigned();

    private static void Dump(string titulo, XmlValidationResult r)
    {
        TestContext.Out.WriteLine($"{titulo}: {r.Count} erro(s)");
        foreach (var e in r.Take(25)) TestContext.Out.WriteLine("  " + e);
    }

    private static string RoundTrip(string arquivo)
    {
        var nfe = NFeDoc.Deserialize(XDocument.Parse(Sample(arquivo)).Root!.Element(XName.Get("NFe", "http://www.portalfiscal.inf.br/nfe"))!.ToString());
        return nfe.Serialize();
    }

    [OneTimeSetUp]
    public void Cultura() => CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

    [TestCase("001.xml")]
    [TestCase("002.xml")]
    [TestCase("003.xml")]
    public void RoundTrip_Normalizado_ValidaNoXsd(string arquivo)
    {
        var v = Validator();
        var xml = RoundTrip(arquivo);
        Dump(arquivo + " (bruto)", v.Validate(xml));
        var normalizado = v.Normalize(xml);
        var r = v.Validate(normalizado);
        Dump(arquivo + " (normalizado)", r);
        r.IsValid.Should().BeTrue();
    }

    [Test]
    public void RoundTrip_Amostra004_SoRestaCepInvalidoDoDado()
    {
        // a amostra 004 traz CEP com 9 dígitos (dado de origem inválido; o normalizador não inventa valores)
        var v = Validator();
        var r = v.Validate(v.Normalize(RoundTrip("004.xml")));
        r.Errors.Should().OnlyContain(e => e.Message.Contains(":CEP"));
    }

    [Test]
    public void RoundTrip_PreservaOrdemEFormatoDoIcmsETotais()
    {
        var v = Validator();
        var doc = XDocument.Parse(v.Normalize(RoundTrip("001.xml")));
        XNamespace ns = "http://www.portalfiscal.inf.br/nfe";

        var icms = doc.Descendants(ns + "ICMS").First().Elements().First();
        TestContext.Out.WriteLine(icms.ToString());
        var nomes = icms.Elements().Select(e => e.Name.LocalName).ToList();
        if (nomes.Contains("modBC") && nomes.Contains("vBC"))
            nomes.IndexOf("modBC").Should().BeLessThan(nomes.IndexOf("vBC"));

        foreach (var e in doc.Descendants(ns + "ICMSTot").Elements())
            e.Value.Should().MatchRegex(@"^\d+\.\d{2}$", $"{e.Name.LocalName} deve ter 2 casas (TDec_1302)");
        foreach (var e in doc.Descendants(ns + "detPag").Elements(ns + "vPag"))
            e.Value.Should().MatchRegex(@"^\d+\.\d{2}$");
    }

    [Test]
    public void InfRespTec_Serializa_ERetornaNoRoundTrip()
    {
        var nfe = Schemas.Mock.NFe.PreencheNFeFake();
        nfe.InformacoesNFe.infRespTec = new() { CNPJ = "12345678000195", xContato = "Suporte", email = "suporte@exemplo.com.br", fone = "3133334444" };
        var v = Validator();
        var xml = v.Normalize(nfe.Serialize());
        v.Validate(xml).IsValid.Should().BeTrue();
        var volta = NFeDoc.Deserialize(xml);
        volta.InformacoesNFe.infRespTec.Should().NotBeNull();
        volta.InformacoesNFe.infRespTec.CNPJ.Should().Be("12345678000195");
        volta.InformacoesNFe.infRespTec.email.Should().Be("suporte@exemplo.com.br");
    }

    [Test]
    public async System.Threading.Tasks.Task Autoriza4_XmlPronto_ValidaArgumentosAntesDeEnviar()
    {
        var svc = new Services.NFe.NFeService();
        var semInf = new System.Xml.XmlDocument();
        semInf.LoadXml("<NFe xmlns=\"http://www.portalfiscal.inf.br/nfe\"/>");
        await FluentActions.Awaiting(() => svc.Autoriza4Async(semInf, "1")).Should().ThrowAsync<ArgumentException>();

        var chaveCurta = new System.Xml.XmlDocument();
        chaveCurta.LoadXml("<NFe xmlns=\"http://www.portalfiscal.inf.br/nfe\"><infNFe Id=\"NFe123\"/></NFe>");
        await FluentActions.Awaiting(() => svc.Autoriza4Async(chaveCurta, "1")).Should().ThrowAsync<ArgumentException>();

        var valido = new System.Xml.XmlDocument();
        valido.LoadXml($"<NFe xmlns=\"http://www.portalfiscal.inf.br/nfe\"><infNFe Id=\"NFe{new string((char)51, 44)}\"/></NFe>");
        // sem certificado: falha antes de qualquer envio e sem alterar o XML recebido
        await FluentActions.Awaiting(() => svc.Autoriza4Async(valido, "1")).Should().ThrowAsync<ArgumentNullException>();
        valido.GetElementsByTagName("Signature").Count.Should().Be(0);
    }

    [Test]
    public void ObjetoPopulado_SerializaValidoAposNormalizar()
    {
        var nfe = Schemas.Mock.NFe.PreencheNFeFake();
        var v = Validator();
        var xml = nfe.Serialize();
        Dump("Mock (bruto)", v.Validate(xml));
        var r = v.Validate(v.Normalize(xml));
        Dump("Mock (normalizado)", r);
        r.IsValid.Should().BeTrue();
    }

    [TestCase("001.xml")]
    [TestCase("002.xml")]
    [TestCase("003.xml")]
    public void Serialize_DireitoDoObjeto_JaSaiValido(string arquivo)
    {
        var nfe = NFeDoc.Deserialize(XDocument.Parse(Sample(arquivo)).Root!.Element(XName.Get("NFe", "http://www.portalfiscal.inf.br/nfe"))!.ToString());
        nfe.Signature = null; // amostras vêm assinadas; documento assinado não é normalizado
        Validator().Validate(nfe.Serialize()).IsValid.Should().BeTrue();
    }

    [Test]
    public void Serialize_OptOut_MantemSaidaBruta()
    {
        var nfe = NFeDoc.Deserialize(XDocument.Parse(Sample("001.xml")).Root!.Element(XName.Get("NFe", "http://www.portalfiscal.inf.br/nfe"))!.ToString());
        nfe.Signature = null;
        nfe.NormalizarAoSerializar = false;
        Validator().Validate(nfe.Serialize()).IsValid.Should().BeFalse();
    }

    [Test]
    public void Serialize_DocumentoAssinado_NaoEhNormalizado()
    {
        var nfe = NFeDoc.Deserialize(XDocument.Parse(Sample("001.xml")).Root!.Element(XName.Get("NFe", "http://www.portalfiscal.inf.br/nfe"))!.ToString());
        nfe.Signature.Should().NotBeNull();
        var xml = nfe.Serialize();
        xml.Should().Contain("<Signature");
        // saída idêntica à do serializador puro: nada foi reordenado/reformatado, o digest segue válido
        nfe.NormalizarAoSerializar = false;
        xml.Should().Be(nfe.Serialize());
    }

    [Test]
    public void Normalize_NaoAlteraDocumentoJaValido()
    {
        var v = Validator();
        var uma = v.Normalize(RoundTrip("001.xml"));
        v.Normalize(uma).Should().Be(uma, "a normalização deve ser idempotente");
    }
}
