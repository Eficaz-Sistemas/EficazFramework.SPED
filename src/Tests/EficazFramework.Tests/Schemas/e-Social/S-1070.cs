namespace EficazFramework.SPED.Schemas.eSocial;

public class S1070Test : BaseESocialTest<S1070>
{
    private string _caso = "inclusao";

    [SetUp]
    public void RestauraCaso() => _caso = "inclusao";

    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao) => await ValidaCaso(versao);

    [Test]
    [TestCase("alteracao")]
    [TestCase("exclusao")]
    [TestCase("administrativo")]
    [TestCase("duasSuspensoes")]
    public async Task ValidaOperacoes(string caso)
    {
        _caso = caso;
        await ValidaCaso(Versao.v_S_01_03_00);
    }

    [Test]
    public void SerializaCodigosComFormatoDoLeiaute()
    {
        _versao = Versao.v_S_01_03_00;
        var xml = Escreve();
        xml.Should().Contain("<tpProc>4</tpProc>");
        xml.Should().Contain("<indSusp>01</indSusp>");
    }

    [Test]
    public void OmiteOpcionais()
    {
        _caso = "administrativo";
        _versao = Versao.v_S_01_03_00;
        var xml = Escreve();
        foreach (var tag in new[] { "fimValid", "indAutoria", "observacao", "dadosProcJud", "infoSusp", "novaValidade" })
            xml.Should().NotContain($"<{tag}");
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S1070_v_S_01_03_00);
        var info = evento.Should().BeOfType<S1070>().Subject.evtTabProcesso.infoProcesso;
        var inclusao = info.Item.Should().BeOfType<S1070Inclusao>().Subject;
        inclusao.ideProcesso.tpProc.Should().Be(S1070TpProc.ProcessoFap);
        inclusao.dadosProc.indMatProc.Should().Be(S1070IndMatProc.Tributaria);
        inclusao.dadosProc.infoSusp.Should().ContainSingle()
            .Which.indSusp.Should().Be(S1070IndSusp.LiminarMandadoSeguranca);
    }

    private async Task ValidaCaso(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtTabProcesso/{versao}";
        ValidationSchema = Resources.Schemas.eSocial.S1070_v_S_01_03_00;
        await TestaEvento();
    }

    private string Escreve()
    {
        var evento = new S1070();
        PreencheCampos(evento);
        evento.GeraEventoID();
        return evento.Write();
    }

    [Test]
    public void TextoVazioNaoEscreveTag()
    {
        _versao = Versao.v_S_01_03_00;
        var evento = new S1070();
        PreencheCampos(evento);
        var inclusao = (S1070Inclusao)evento.evtTabProcesso.infoProcesso.Item;
        inclusao.ideProcesso.fimValid = "";
        inclusao.dadosProc.observacao = "";
        evento.GeraEventoID();
        var xml = evento.Write();
        foreach (var tag in new[] { "fimValid", "observacao" })
            xml.Should().NotContain($"<{tag}");
    }

    public override void PreencheCampos(S1070 evento)
    {
        evento.Versao = _versao;
        evento.evtTabProcesso = new S1070TabelaProcesso()
        {
            ideEvento = new IdentificacaoCadastro()
            {
                tpAmb = Ambiente.ProducaoRestrita_DadosReais,
                procEmi = EmissorEvento.AppEmpregador,
                verProc = "EficazFramework"
            },
            ideEmpregador = new Empregador()
            {
                tpInsc = PersonalidadeJuridica.CNPJ,
                nrInsc = CnpjCpf[..8]
            },
            infoProcesso = new S1070InfoProcesso()
            {
                Item = new S1070Inclusao()
                {
                    ideProcesso = new S1070IdeProcesso()
                    {
                        tpProc = S1070TpProc.ProcessoFap,
                        nrProc = "12345678901234567890",
                        iniValid = "2025-01",
                        fimValid = "2025-12"
                    },
                    dadosProc = new S1070DadosProc()
                    {
                        indAutoria = S1070IndAutoria.ProprioContribuinte,
                        indMatProc = S1070IndMatProc.Tributaria,
                        observacao = "Processo de teste",
                        dadosProcJud = new S1070DadosProcJud()
                        {
                            ufVara = "SP",
                            codMunic = "3550308",
                            idVara = "12"
                        },
                        infoSusp =
                        [
                            new S1070InfoSusp()
                            {
                                codSusp = "12345678901234",
                                indSusp = S1070IndSusp.LiminarMandadoSeguranca,
                                dtDecisao = new DateTime(2025, 1, 15),
                                indDeposito = SimNaoString.Nao
                            }
                        ]
                    }
                }
            }
        };

        var inclusao = (S1070Inclusao)evento.evtTabProcesso.infoProcesso.Item;
        switch (_caso)
        {
            case "alteracao":
                evento.evtTabProcesso.infoProcesso.Item = new S1070Alteracao()
                {
                    ideProcesso = inclusao.ideProcesso,
                    dadosProc = inclusao.dadosProc,
                    novaValidade = new IdePeriodo() { iniValid = "2025-02", fimValid = "2025-11" }
                };
                break;
            case "exclusao":
                evento.evtTabProcesso.infoProcesso.Item = new S1070Exclusao() { ideProcesso = inclusao.ideProcesso };
                break;
            case "administrativo":
                inclusao.ideProcesso.tpProc = S1070TpProc.Administrativo;
                inclusao.ideProcesso.fimValid = null;
                inclusao.dadosProc.indAutoria = null;
                inclusao.dadosProc.observacao = null;
                inclusao.dadosProc.dadosProcJud = null;
                inclusao.dadosProc.infoSusp.Clear();
                break;
            case "duasSuspensoes":
                inclusao.dadosProc.infoSusp.Add(new S1070InfoSusp()
                {
                    codSusp = "2",
                    indSusp = S1070IndSusp.SemSuspensao,
                    dtDecisao = new DateTime(2025, 2, 1),
                    indDeposito = SimNaoString.Sim
                });
                break;
        }
    }

    public override void ValidaInstanciasLeituraEscrita(S1070 instanciaPopulada, S1070 instanciaXml)
        => instanciaXml.evtTabProcesso.Should().BeEquivalentTo(instanciaPopulada.evtTabProcesso);
}
