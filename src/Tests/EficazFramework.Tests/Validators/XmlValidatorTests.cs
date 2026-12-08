using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AwesomeAssertions;
using EficazFramework.SPED.Validators;
using NUnit.Framework;

namespace EficazFramework.SPED.Validators;

public class XmlValidatorTests
{
    private static string Sample(string fileName) =>
        File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Resources", "Samples", "NFe", fileName));

    public static IEnumerable<TestCaseData> Perfis()
    {
        yield return new TestCaseData((Func<XmlValidator, XmlValidator>)(v => v.ForNFe())).SetName("NFe");
        yield return new TestCaseData((Func<XmlValidator, XmlValidator>)(v => v.ForEvento())).SetName("Evento");
        yield return new TestCaseData((Func<XmlValidator, XmlValidator>)(v => v.ForInutilizacao())).SetName("Inutilizacao");
        yield return new TestCaseData((Func<XmlValidator, XmlValidator>)(v => v.ForConsultaSituacao())).SetName("ConsultaSituacao");
        yield return new TestCaseData((Func<XmlValidator, XmlValidator>)(v => v.ForConsultaCadastro())).SetName("ConsultaCadastro");
        yield return new TestCaseData((Func<XmlValidator, XmlValidator>)(v => v.ForDistDFe())).SetName("DistDFe");
        yield return new TestCaseData((Func<XmlValidator, XmlValidator>)(v => v.ForConsultaGtin())).SetName("ConsultaGtin");
    }

    [TestCaseSource(nameof(Perfis))]
    public void SchemasEmbutidosCompilam(Func<XmlValidator, XmlValidator> perfil)
    {
        var validator = perfil(XmlValidator.Create());
        var resultado = validator.Validate("<raizInexistente xmlns=\"http://www.portalfiscal.inf.br/nfe\"/>");
        resultado.IsValid.Should().BeFalse("o elemento raiz não é declarado em nenhum schema");
    }

    [Test]
    public void XmlMalformadoRetornaErro()
    {
        var resultado = XmlValidator.Create().ForNFe().Validate("<NFe");
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Single().Message.Should().Contain("malformado");
    }

    [Test]
    public void SemSchemaSelecionadoLanca()
    {
        var act = () => XmlValidator.Create().Validate("<a/>");
        act.Should().Throw<InvalidOperationException>();
    }

    [TestCase("001.xml")]
    [TestCase("002.xml")]
    [TestCase("003.xml")]
    [TestCase("004.xml")]
    public async Task AmostrasNFe_Diagnostico(string arquivo)
    {
        var resultado = await XmlValidator.Create().ForNFe().AllowUnsigned().ValidateAsync(Sample(arquivo));
        TestContext.Out.WriteLine($"{arquivo}: {resultado.Count} ocorrência(s)");
        foreach (var item in resultado.Take(30))
            TestContext.Out.WriteLine("  " + item);
    }
}
