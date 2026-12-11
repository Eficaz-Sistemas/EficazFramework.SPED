using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using AwesomeAssertions;
using EficazFramework.SPED.Schemas.NFe;
using NUnit.Framework;
using NFeDoc = EficazFramework.SPED.Schemas.NFe.NFe;

namespace EficazFramework.SPED.Validators;

/// <summary>
/// Roteiro de escrita do XML da NF-e (Docs/Fiscal/nfe-xsd-regras-preenchimento.md, seção 6.1): cada defeito do modelo (F1 a F8) com o
/// caso que o reproduzia, validado no XSD oficial (PL 010i) depois do <c>Serialize()</c>.
/// </summary>
public class RoteiroEscritaXmlNFeTests
{
    private static readonly XNamespace Ns = "http://www.portalfiscal.inf.br/nfe";

    private static XmlValidator Validator() => XmlValidator.Create().ForNFe().AllowUnsigned();

    /// <summary>NF-e de exemplo (válida no XSD) com o ICMS do primeiro item trocado.</summary>
    private static NFeDoc NFeComIcms(Tributacao_ICMS_Identifier grupo, DetalhamentoICMS_Tributacao tributacao)
    {
        NFeDoc nfe = Schemas.Mock.NFe.PreencheNFeFake();
        nfe.InformacoesNFe.Items[0].Imposto.EstaduaisMunicipais =
            [new DetalhamentoICMS { TributacaoIndentifier = grupo, Tributacao = tributacao }];
        return nfe;
    }

    private static string Serializar(NFeDoc nfe)
    {
        string xml = nfe.Serialize();
        var resultado = Validator().Validate(xml);
        resultado.IsValid.Should().BeTrue(string.Join(" | ", resultado.Errors.Take(5).Select(e => e.Message)));
        return xml;
    }

    private static XElement Icms(string xml) =>
        XDocument.Parse(xml).Descendants(Ns + "ICMS").First().Elements().First();

    [OneTimeSetUp]
    public void Cultura() => CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

    [Test]
    public void Baseline_NFeDeExemplo_ValidaNoXsd() => Serializar(Schemas.Mock.NFe.PreencheNFeFake());

    // ---- F1: pFCPST seguia o pICMSST e saía como <pFCPST /> vazio ----

    [Test]
    public void F1_Icms10_SemFcpSt_NaoGravaPFcpSt()
    {
        string xml = Serializar(NFeComIcms(Tributacao_ICMS_Identifier.ICMS10, new DetalhamentoICMS_Tributacao
        {
            Origem = OrigemMercadoria.Nacional, CST = CST_ICMS.CST_10, modBC = 3, vBC = 100, pICMS = 18, vICMS = 18,
            modBCST = 4, vBCST = 120, pICMSST = 18, vICMSST = 3.6
        }));

        Icms(xml).Elements().Select(e => e.Name.LocalName).Should().NotContain("pFCPST");
    }

    [TestCase(Tributacao_ICMS_Identifier.ICMSSN201)]
    [TestCase(Tributacao_ICMS_Identifier.ICMSSN202)]
    public void F1_IcmsSnComSt_SemFcpSt_Valida(Tributacao_ICMS_Identifier grupo)
    {
        DetalhamentoICMS_Tributacao t = new()
        {
            Origem = OrigemMercadoria.Nacional,
            CSOSN = grupo == Tributacao_ICMS_Identifier.ICMSSN201 ? CSOSN_ICMS.CST201 : CSOSN_ICMS.CST202,
            modBCST = 4, vBCST = 120, pICMSST = 18, vICMSST = 3.6
        };
        if (grupo == Tributacao_ICMS_Identifier.ICMSSN201) { t.pCredSN = 1.25; t.vCredICMSSN = 1.5; }

        Icms(Serializar(NFeComIcms(grupo, t))).Elements().Select(e => e.Name.LocalName).Should().NotContain("pFCPST");
    }

    [Test]
    public void F1_Icms10_ComTrioFcpSt_GravaOTrio()
    {
        string xml = Serializar(NFeComIcms(Tributacao_ICMS_Identifier.ICMS10, new DetalhamentoICMS_Tributacao
        {
            Origem = OrigemMercadoria.Nacional, CST = CST_ICMS.CST_10, modBC = 3, vBC = 100, pICMS = 18, vICMS = 18,
            modBCST = 4, vBCST = 120, pICMSST = 18, vICMSST = 3.6, vBCFCPST = 120, pFCPST = 2, vFCPST = 2.4
        }));

        var nomes = Icms(xml).Elements().Select(e => e.Name.LocalName).ToList();
        nomes.Should().Contain(["vBCFCPST", "pFCPST", "vFCPST"]);
        Icms(xml).Element(Ns + "pFCPST")!.Value.Should().Be("2.00");
    }

    // ---- F2: vCredICMSSN era mapeado como atributo ----

    [Test]
    public void F2_Icmssn101_GravaVCredIcmsSnComoElemento_ELeDeVolta()
    {
        string xml = Serializar(NFeComIcms(Tributacao_ICMS_Identifier.ICMSSN101, new DetalhamentoICMS_Tributacao
        {
            Origem = OrigemMercadoria.Nacional, CSOSN = CSOSN_ICMS.CST101, pCredSN = 1.25, vCredICMSSN = 1.5
        }));

        Icms(xml).Attributes().Should().BeEmpty();
        Icms(xml).Elements(Ns + "vCredICMSSN").Should().ContainSingle().Which.Value.Should().Be("1.50");

        var volta = (DetalhamentoICMS)NFeDoc.Deserialize(xml).InformacoesNFe.Items[0].Imposto.EstaduaisMunicipais[0];
        volta.Tributacao.vCredICMSSN.Should().Be(1.5);
    }

    // ---- F3: vICMSDeson descartado em silêncio fora dos CST 40/41/50 ----

    [TestCase(Tributacao_ICMS_Identifier.ICMS20, CST_ICMS.CST_20, 9)]
    [TestCase(Tributacao_ICMS_Identifier.ICMS20, CST_ICMS.CST_20, 10)]
    [TestCase(Tributacao_ICMS_Identifier.ICMS20, CST_ICMS.CST_20, 11)]
    [TestCase(Tributacao_ICMS_Identifier.ICMS20, CST_ICMS.CST_20, 12)]
    [TestCase(Tributacao_ICMS_Identifier.ICMS30, CST_ICMS.CST_30, 6)]
    [TestCase(Tributacao_ICMS_Identifier.ICMS70, CST_ICMS.CST_70, 12)]
    [TestCase(Tributacao_ICMS_Identifier.ICMS90, CST_ICMS.CST_90, 9)]
    [TestCase(Tributacao_ICMS_Identifier.ICMS40, CST_ICMS.CST_40, 90)]
    [TestCase(Tributacao_ICMS_Identifier.ICMS40, CST_ICMS.CST_40, 16)]
    public void F3_Desoneracao_ChegaAoXmlNosGruposQueOLeiautePrevê(Tributacao_ICMS_Identifier grupo, CST_ICMS cst, int motivo)
    {
        DetalhamentoICMS_Tributacao t = new() { Origem = OrigemMercadoria.Nacional, CST = cst, vICMSDeson = 5, motDesICMS = (DetalhamentoICMS_CST40_MotivoDesoneracao)motivo };
        switch (cst)
        {
            case CST_ICMS.CST_20: t.modBC = 3; t.pRedBC = 10; t.vBC = 90; t.pICMS = 18; t.vICMS = 16.2; break;
            case CST_ICMS.CST_30: t.modBCST = 4; t.vBCST = 120; t.pICMSST = 18; t.vICMSST = 3.6; break;
            case CST_ICMS.CST_70:
                t.modBC = 3; t.pRedBC = 10; t.vBC = 90; t.pICMS = 18; t.vICMS = 16.2; t.modBCST = 4; t.vBCST = 120; t.pICMSST = 18; t.vICMSST = 3.6; break;
            case CST_ICMS.CST_90: t.modBC = 3; t.vBC = 100; t.pICMS = 18; t.vICMS = 18; break;
        }

        string xml = Serializar(NFeComIcms(grupo, t));

        Icms(xml).Element(Ns + "vICMSDeson")!.Value.Should().Be("5.00");
        Icms(xml).Element(Ns + "motDesICMS")!.Value.Should().Be(motivo.ToString(CultureInfo.InvariantCulture));
        var nomes = Icms(xml).Elements().Select(e => e.Name.LocalName).ToList();
        nomes.IndexOf("vICMSDeson").Should().BeLessThan(nomes.IndexOf("motDesICMS"));
    }

    [Test]
    public void F3_Desoneracao_SemValor_NaoGravaNada()
    {
        string xml = Serializar(NFeComIcms(Tributacao_ICMS_Identifier.ICMS20, new DetalhamentoICMS_Tributacao
        {
            Origem = OrigemMercadoria.Nacional, CST = CST_ICMS.CST_20, modBC = 3, pRedBC = 10, vBC = 90, pICMS = 18, vICMS = 16.2
        }));

        Icms(xml).Elements().Select(e => e.Name.LocalName).Should().NotContain(["vICMSDeson", "motDesICMS"]);
    }

    // ---- F4: ICMSST com CST 41 perdia vBCSTRet / vICMSSTRet ----

    [Test]
    public void F4_IcmsSt_Cst41_GravaOsValoresRetidosEDoDestino()
    {
        string xml = Serializar(NFeComIcms(Tributacao_ICMS_Identifier.ICMSST, new DetalhamentoICMS_Tributacao
        {
            Origem = OrigemMercadoria.Nacional, CST = CST_ICMS.CST_41, vBCSTRet = 100, vICMSSTRet = 18, vBCSTDest = 110, vICMSSTDest = 19.8
        }));

        Icms(xml).Elements().Select(e => e.Name.LocalName).Should().Equal("orig", "CST", "vBCSTRet", "vICMSSTRet", "vBCSTDest", "vICMSSTDest");
    }

    // ---- F6: leitura dos decimais dependia da cultura do host ----

    [TestCase("pt-BR")]
    [TestCase("en-US")]
    [TestCase("")]
    public void F6_LeituraDeDecimais_NaoDependeDaCulturaDoHost(string cultura)
    {
        string xml = NFeComIcms(Tributacao_ICMS_Identifier.ICMS10, new DetalhamentoICMS_Tributacao
        {
            Origem = OrigemMercadoria.Nacional, CST = CST_ICMS.CST_10, modBC = 3, vBC = 1234.56, pICMS = 18, vICMS = 222.22,
            modBCST = 4, vBCST = 1500.5, pICMSST = 18, vICMSST = 3.6
        }).Serialize();

        CultureInfo anterior = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultura);
            NFeDoc lida = NFeDoc.Deserialize(xml);
            var t = ((DetalhamentoICMS)lida.InformacoesNFe.Items[0].Imposto.EstaduaisMunicipais[0]).Tributacao;
            t.vBC.Should().Be(1234.56);
            t.vICMS.Should().Be(222.22);
            t.vBCST.Should().Be(1500.5);
            lida.InformacoesNFe.Items[0].Dados.ValorTotalBruto.Should().Be(89.91);
            lida.InformacoesNFe.Transporte.Volumes[0].pesoL.Should().Be(140.4);
            lida.InformacoesNFe.Transporte.Volumes[0].pesoB.Should().Be(140.7);
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }

    // ---- F8: dhCont gravava só a data ----

    [Test]
    public void F8_DataHoraContingencia_GravaDataHoraComOffset_ELeDeVolta()
    {
        NFeDoc nfe = Schemas.Mock.NFe.PreencheNFeFake();
        DateTime quando = new(2026, 12, 1, 10, 30, 5, DateTimeKind.Local);
        nfe.InformacoesNFe.IdentificacaoOperacao.DataHoraContingencia = quando;
        nfe.InformacoesNFe.IdentificacaoOperacao.JustificativaContingencia = "Contingencia de teste do roteiro";

        string xml = Serializar(nfe);

        XDocument.Parse(xml).Descendants(Ns + "dhCont").Single().Value
            .Should().MatchRegex(@"^2026-12-01T10:30:05[+-]\d{2}:\d{2}$");
        NFeDoc.Deserialize(xml).InformacoesNFe.IdentificacaoOperacao.DataHoraContingencia.Should().Be(quando);
    }
}
