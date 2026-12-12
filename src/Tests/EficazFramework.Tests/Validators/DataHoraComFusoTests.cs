using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using AwesomeAssertions;
using EficazFramework.SPED.Schemas;
using NUnit.Framework;
using NFeDoc = EficazFramework.SPED.Schemas.NFe.NFe;

namespace EficazFramework.SPED.Validators;

/// <summary>Campos TDateTimeUTC (dhEmi, dhSaiEnt, dhCont, dhEvento, dhRegEvento): o XML sempre leva o fuso, qualquer que seja o Kind da data.</summary>
public class DataHoraComFusoTests
{
    private static readonly XNamespace Ns = "http://www.portalfiscal.inf.br/nfe";
    private const string PadraoComFuso = @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}[+-]\d{2}:\d{2}$";

    [OneTimeSetUp]
    public void Cultura() => CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

    [TestCase(DateTimeKind.Unspecified)]
    [TestCase(DateTimeKind.Local)]
    [TestCase(DateTimeKind.Utc)]
    public void Helper_SempreGravaOffset(DateTimeKind kind)
    {
        string? texto = DfeFormat.DataHoraComFuso(new DateTime(2026, 12, 12, 0, 0, 0, kind));
        texto.Should().MatchRegex(PadraoComFuso);
    }

    [Test]
    public void Helper_NuloDevolveNulo() => DfeFormat.DataHoraComFuso(null).Should().BeNull();

    [Test]
    public void Helper_Utc_ConverteParaOHorarioLocalSemPerderOInstante()
    {
        DateTime utc = new(2026, 12, 12, 15, 0, 0, DateTimeKind.Utc);
        DateTimeOffset.Parse(DfeFormat.DataHoraComFuso(utc)!, CultureInfo.InvariantCulture).UtcDateTime.Should().Be(utc);
    }

    [Test]
    public void Helper_NaoDependeDaCultura()
    {
        CultureInfo anterior = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fi-FI"); // separador de hora "."
            DfeFormat.DataHoraComFuso(new DateTime(2026, 12, 12, 8, 30, 0, DateTimeKind.Local)).Should().MatchRegex(PadraoComFuso);
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }

    [Test]
    public void NFe_DatasSemFuso_ValidamNoXsd()
    {
        NFeDoc nfe = Schemas.Mock.NFe.PreencheNFeFake();
        var ide = nfe.InformacoesNFe.IdentificacaoOperacao;
        ide.DataHoraEmissao = new DateTime(2026, 12, 12, 8, 0, 0, DateTimeKind.Unspecified);
        ide.DataHoraSaidaEntrada = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Unspecified);
        ide.DataHoraContingencia = new DateTime(2026, 12, 11, 22, 10, 0, DateTimeKind.Unspecified);
        ide.JustificativaContingencia = "Contingencia de teste da data e hora";

        string xml = nfe.Serialize();

        XDocument doc = XDocument.Parse(xml);
        foreach (string tag in new[] { "dhEmi", "dhSaiEnt", "dhCont" })
            doc.Descendants(Ns + tag).Single().Value.Should().MatchRegex(PadraoComFuso, tag);
        var resultado = XmlValidator.Create().ForNFe().AllowUnsigned().Validate(xml);
        resultado.IsValid.Should().BeTrue(string.Join(" | ", resultado.Errors.Take(5).Select(e => e.Message)));
    }

    [Test]
    public void Evento_DataSemFuso_GravaOffset()
    {
        Schemas.NFe.InformacaoEvento info = new() { EventoData = new DateTime(2026, 12, 12, 9, 0, 0, DateTimeKind.Unspecified) };
        info.EventoDataString.Should().MatchRegex(PadraoComFuso);
    }
}
