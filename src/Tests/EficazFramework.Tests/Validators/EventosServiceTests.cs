using System;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using AwesomeAssertions;
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Validators;

/// <summary>Reproduz o evento montado por NFeService.EnvioEventoAsync e valida no XSD (antes de assinar/enviar).</summary>
public class EventosServiceTests
{
    private const string Chave = "35200100000000000191550010000000011000000011";

    [OneTimeSetUp]
    public void Cultura() => CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

    private static Evento Monta(CodigoEvento tp, DetalheEvento detalhe, string? desc = null) => new()
    {
        Versao = "1.00",
        InformacaoEvento = new()
        {
            Ambiente = Ambiente.Homologacao,
            ChaveNFe = Chave,
            CNPJ_CPF = "00000000000191",
            PersonalidadeJuridica = PersonalidadeJuridica.CNPJ,
            EventoDetalhe = detalhe,
            EventoCodigo = tp,
            EventoData = DateTime.Now,
            EventoNumeroSequencial = "1",
            Orgao = OrgaoIBGE.SP,
            EventoVersao = "1.00",
        }
    };

    public static System.Collections.Generic.IEnumerable<TestCaseData> Casos()
    {
        yield return new TestCaseData(CodigoEvento.Cancelamento, (Func<DetalheEvento>)(() => new ev110111 { Versao = VersaoServicoEvento.Versao_1_00, Justificativa = "Cancelamento por erro de digitacao" })).SetName("Cancelamento (sem nProt, como o serviço)");
        yield return new TestCaseData(CodigoEvento.Cancelamento, (Func<DetalheEvento>)(() => new ev110111 { Versao = VersaoServicoEvento.Versao_1_00, Protocolo = "135200000000001", Justificativa = "Cancelamento por erro de digitacao" })).SetName("Cancelamento (com nProt)");
        yield return new TestCaseData(CodigoEvento.Ciencia, (Func<DetalheEvento>)(() => new DetalheEventoNaoMapeado { Versao = VersaoServicoEvento.Versao_1_00, Descricao = "Ciencia da Operacao" })).SetName("Ciencia");
        yield return new TestCaseData(CodigoEvento.Confirmacao, (Func<DetalheEvento>)(() => new DetalheEventoNaoMapeado { Versao = VersaoServicoEvento.Versao_1_00, Descricao = "Confirmacao da Operacao" })).SetName("Confirmacao");
        yield return new TestCaseData(CodigoEvento.Desconhecimento, (Func<DetalheEvento>)(() => new DetalheEventoNaoMapeado { Versao = VersaoServicoEvento.Versao_1_00, Descricao = "Desconhecimento da Operacao" })).SetName("Desconhecimento");
        yield return new TestCaseData(CodigoEvento.NaoRealizada, (Func<DetalheEvento>)(() => new DetalheEventoNaoMapeado { Versao = VersaoServicoEvento.Versao_1_00, Descricao = "Operacao nao Realizada", Justificativa = "Mercadoria nao recebida pelo destinatario" })).SetName("NaoRealizada");
    }

    [Test]
    public void InutilizacaoMontadaPeloServico_ValidaNoXsd()
    {
        var uf = OrgaoIBGE.MG;
        var ano = DateTime.Now.Year % 100;
        var xml = new InutilizacaoNFe
        {
            versao = "4.00",
            InformacoesInutilizacao = new()
            {
                Ambiente = Ambiente.Homologacao,
                cUF = uf,
                ano = ano,
                CNPJ = "06080250001265",
                Modelo = ModeloDocumento.NFe,
                serie = 99.ToString(),
                NumeroNFInicial = 75,
                NumeroNFFinal = 77,
                Justificativa = "falha na sequencia de numeracao.",
                Id = $"ID{(int)uf}{ano:00}06080250001265{(int)ModeloDocumento.NFe}099000000075000000077"
            }
        }.Serialize();
        var v = XmlValidator.Create().ForInutilizacao().AllowUnsigned();
        var r = v.Validate(v.Normalize(xml));
        foreach (var e in r.Take(8)) TestContext.Out.WriteLine("  " + e);
        r.IsValid.Should().BeTrue();
    }

    [TestCaseSource(nameof(Casos))]
    public void EventoMontadoPeloServico_ValidaNoXsd(CodigoEvento tp, Func<DetalheEvento> detalhe)
    {
        var xml = Monta(tp, detalhe()).Serialize();
        var v = XmlValidator.Create().ForEvento().AllowUnsigned();
        var r = v.Validate(v.Normalize(xml));
        foreach (var e in r.Take(8)) TestContext.Out.WriteLine("  " + e);
        if (tp == CodigoEvento.Cancelamento && detalhe() is ev110111 { Protocolo: null })
            r.IsValid.Should().BeFalse("o cancelamento sem nProt deve ser barrado antes do envio");
        else
            r.IsValid.Should().BeTrue();
    }
}
