namespace EficazFramework.SPED.Schemas.eSocial;

public class S5503Test : BaseESocialTest<S5503>
{
    private bool _semOpcionais;

    [SetUp]
    public void RestauraCaso() => _semOpcionais = false;

    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao) => await ValidaCaso(versao);

    [Test]
    public async Task ValidaSemOpcionais()
    {
        _semOpcionais = true;
        _versao = Versao.v_S_01_03_00;
        var evento = new S5503();
        PreencheCampos(evento);
        evento.GeraEventoID();
        var xml = evento.Write();
        xml.Should().Contain("<totalFGTS>0</totalFGTS>");
        foreach (var tag in new[] { "matricula", "codCateg", "categOrig", "ideEstab" })
            xml.Should().NotContain($"<{tag}");
        await ValidaCaso(Versao.v_S_01_03_00);
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S5503_v_S_01_03_00);
        var evt = evento.Should().BeOfType<S5503>().Subject.evtFGTSProcTrab;
        evt.ideProc.origem.Should().Be(S2500Origem.ProcessoJudicialTrabalhista);
        var basePerRef = evt.infoTrabFGTS.Should().ContainSingle()
            .Which.infoFGTSProcTrab.ideEstab.basePerRef.Should().ContainSingle().Subject;
        basePerRef.tpValorProcTrab.Should().Be(S5503TpValorProcTrab.FgtsProcesso);
        basePerRef.dpsFGTSProcTrab.Should().Be(80.00m);
    }

    private async Task ValidaCaso(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtFGTSProcTrab/{versao}";
        ValidationSchema = Resources.Schemas.eSocial.S5503_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public void TextoVazioNaoEscreveTag()
    {
        _versao = Versao.v_S_01_03_00;
        var evento = new S5503();
        PreencheCampos(evento);
        var info = evento.evtFGTSProcTrab.infoTrabFGTS[0];
        info.matricula = "";
        info.codCateg = "";
        info.categOrig = "";
        info.infoFGTSProcTrab.ideEstab = null;
        evento.GeraEventoID();
        var xml = evento.Write();
        foreach (var tag in new[] { "matricula", "codCateg", "categOrig" })
            xml.Should().NotContain($"<{tag}");
    }

    public override void PreencheCampos(S5503 evento)
    {
        evento.Versao = _versao;
        evento.evtFGTSProcTrab = new S5503EvtFGTSProcTrab()
        {
            ideEvento = new S5503IdeEvento()
            {
                nrRecArqBase = "1.1.0000000000000000000",
                perApur = "2025-02"
            },
            ideEmpregador = new Empregador()
            {
                tpInsc = PersonalidadeJuridica.CNPJ,
                nrInsc = CnpjCpf[..8]
            },
            ideProc = new S5503IdeProc()
            {
                origem = S2500Origem.ProcessoJudicialTrabalhista,
                nrProcTrab = "12345678901234567890"
            },
            ideTrabalhador = new S5503IdeTrabalhador()
            {
                cpfTrab = "12345678901"
            },
            infoTrabFGTS =
            [
                new S5503InfoTrabFGTS()
                {
                    matricula = "MAT123",
                    codCateg = "101",
                    categOrig = "101",
                    infoFGTSProcTrab = new S5503InfoFGTSProcTrab()
                    {
                        totalFGTS = 80.00m,
                        ideEstab = new S5503IdeEstab()
                        {
                            tpInsc = PersonalidadeJuridica.CNPJ,
                            nrInsc = "34785515000166",
                            basePerRef =
                            [
                                new S5503BasePerRef()
                                {
                                    perRef = "2024-12",
                                    codCateg = "101",
                                    tpValorProcTrab = S5503TpValorProcTrab.FgtsProcesso,
                                    remFGTSProcTrab = 1000.00m,
                                    dpsFGTSProcTrab = 80.00m,
                                    remFGTSSefip = 900.00m,
                                    dpsFGTSSefip = 72.00m,
                                    remFGTSDecAnt = 800.00m,
                                    dpsFGTSDecAnt = 64.00m
                                }
                            ]
                        }
                    }
                }
            ]
        };

        if (_semOpcionais)
        {
            var info = evento.evtFGTSProcTrab.infoTrabFGTS[0];
            info.matricula = null;
            info.codCateg = null;
            info.categOrig = null;
            info.infoFGTSProcTrab.totalFGTS = 0m;
            info.infoFGTSProcTrab.ideEstab = null;
        }
    }

    public override void ValidaInstanciasLeituraEscrita(S5503 instanciaPopulada, S5503 instanciaXml)
        => instanciaXml.evtFGTSProcTrab.Should().BeEquivalentTo(instanciaPopulada.evtFGTSProcTrab);
}
