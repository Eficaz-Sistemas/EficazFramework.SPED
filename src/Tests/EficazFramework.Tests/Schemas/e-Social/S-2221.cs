namespace EficazFramework.SPED.Schemas.eSocial;

public class S2221Test : BaseESocialTest<S2221>
{
    private string _caso = "original";

    [SetUp]
    public void RestauraCaso() => _caso = "original";

    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao) => await ValidaCaso(versao);

    [Test]
    [TestCase("retificacao")]
    [TestCase("semCrm")]
    public async Task ValidaVariacoes(string caso)
    {
        _caso = caso;
        await ValidaCaso(Versao.v_S_01_03_00);
    }

    [Test]
    public void OmiteOpcionais()
    {
        _caso = "semCrm";
        _versao = Versao.v_S_01_03_00;
        var evento = new S2221();
        PreencheCampos(evento);
        evento.GeraEventoID();
        var xml = evento.Write();
        foreach (var tag in new[] { "nrRecibo", "nrCRM", "ufCRM" })
            xml.Should().NotContain($"<{tag}");
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S2221_v_S_01_03_00);
        var toxic = evento.Should().BeOfType<S2221>().Subject.evtToxic;
        toxic.ideVinculo.matricula.Should().Be("MAT123");
        toxic.toxicologico.codSeqExame.Should().Be("AB123456789");
        toxic.toxicologico.dtExame.Should().Be(new DateTime(2025, 2, 10));
    }

    private async Task ValidaCaso(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtToxic/{versao}";
        ValidationSchema = Resources.Schemas.eSocial.S2221_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public void TextoVazioNaoEscreveTag()
    {
        _versao = Versao.v_S_01_03_00;
        var evento = new S2221();
        PreencheCampos(evento);
        evento.evtToxic.ideEvento.nrRecibo = "";
        var toxicologico = evento.evtToxic.toxicologico;
        toxicologico.nrCRM = "";
        toxicologico.ufCRM = "";
        evento.GeraEventoID();
        var xml = evento.Write();
        foreach (var tag in new[] { "nrRecibo", "nrCRM", "ufCRM" })
            xml.Should().NotContain($"<{tag}");
    }

    public override void PreencheCampos(S2221 evento)
    {
        evento.Versao = _versao;
        evento.evtToxic = new S2221EvtToxic()
        {
            ideEvento = new S2221IdeEvento()
            {
                indRetif = IndicadorRetificacao.Original,
                tpAmb = Ambiente.ProducaoRestrita_DadosReais,
                procEmi = EmissorEvento.AppEmpregador,
                verProc = "EficazFramework"
            },
            ideEmpregador = new Empregador()
            {
                tpInsc = PersonalidadeJuridica.CNPJ,
                nrInsc = CnpjCpf[..8]
            },
            ideVinculo = new S2221IdeVinculo()
            {
                cpfTrab = "12345678901",
                matricula = "MAT123"
            },
            toxicologico = new S2221Toxicologico()
            {
                dtExame = new DateTime(2025, 2, 10),
                cnpjLab = "34785515000166",
                codSeqExame = "AB123456789",
                nmMed = "Medico de Teste",
                nrCRM = "123456",
                ufCRM = "SP"
            }
        };

        if (_caso == "retificacao")
        {
            evento.evtToxic.ideEvento.indRetif = IndicadorRetificacao.Retificacao;
            evento.evtToxic.ideEvento.nrRecibo = "1.1.0000000000000000000";
        }
        if (_caso == "semCrm")
        {
            evento.evtToxic.toxicologico.nrCRM = null;
            evento.evtToxic.toxicologico.ufCRM = null;
        }
    }

    public override void ValidaInstanciasLeituraEscrita(S2221 instanciaPopulada, S2221 instanciaXml)
        => instanciaXml.evtToxic.Should().BeEquivalentTo(instanciaPopulada.evtToxic);
}
