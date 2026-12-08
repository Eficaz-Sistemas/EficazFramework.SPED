using System;
using System.IO;
using System.Linq;
using EficazFramework.SPED.Schemas.NFe;
using NUnit.Framework;

namespace EficazFramework.SPED.Validators;

/// <summary>
/// Conformidade das classes do schema NFe com o XSD oficial (PL 010i): estrutura, ordem, atributos e enumerações.
/// </summary>
public class ConformidadeNFeTests
{
    private const string Ns = "http://www.portalfiscal.inf.br/nfe";

    [Test]
    public void NfeProc_Diagnostico()
    {
        var schemas = XmlValidator.Create().ForNFe().Schemas!;
        var analisador = new XsdConformanceAnalyzer(schemas);
        var divergencias = analisador.Analisar(Ns, "nfeProc", typeof(ProcessoNFe));

        var arquivo = Path.Combine(Path.GetTempPath(), "conformidade-nfeProc.txt");
        File.WriteAllLines(arquivo, divergencias);
        TestContext.Out.WriteLine($"{divergencias.Count} divergência(s) -> {arquivo}");
        foreach (var d in divergencias)
            TestContext.Out.WriteLine(d);
    }
}
