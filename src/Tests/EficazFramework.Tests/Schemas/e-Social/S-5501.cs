namespace EficazFramework.SPED.Schemas.eSocial;

public class S5501Test : BaseESocialTest<S5501>
{
    private bool _semTributos;

    [SetUp]
    public void RestauraCaso() => _semTributos = false;

    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao) => await ValidaCaso(versao);

    [Test]
    public async Task ValidaSemTributos()
    {
        _semTributos = true;
        _versao = Versao.v_S_01_03_00;
        var evento = new S5501();
        PreencheCampos(evento);
        evento.GeraEventoID();
        var xml = evento.Write();
        xml.Should().NotContain("<infoTributos").And.NotContain("<infoCRIRRF");
        await ValidaCaso(Versao.v_S_01_03_00);
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S5501_v_S_01_03_00);
        var ideProc = evento.Should().BeOfType<S5501>().Subject.evtTribProcTrab.ideProc;
        ideProc.infoTributos.Should().ContainSingle()
            .Which.infoCRContrib.Should().ContainSingle()
            .Which.vrCR.Should().Be(200.00m);
        ideProc.infoCRIRRF.Should().ContainSingle()
            .Which.tpCR.Should().Be(S5501TpCRIRRF.CcpNinter);
        evento.Write().Should().Contain("<tpCR>056152</tpCR>");
    }

    private async Task ValidaCaso(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtTribProcTrab/{versao}";
        ValidationSchema = Resources.Schemas.eSocial.S5501_v_S_01_03_00;
        await TestaEvento();
    }

    public override void PreencheCampos(S5501 evento)
    {
        evento.Versao = _versao;
        evento.evtTribProcTrab = new S5501EvtTribProcTrab()
        {
            ideEvento = new S5501IdeEvento()
            {
                nrRecArqBase = "1.1.0000000000000000000"
            },
            ideEmpregador = new Empregador()
            {
                tpInsc = PersonalidadeJuridica.CNPJ,
                nrInsc = CnpjCpf[..8]
            },
            ideProc = new S5501IdeProc()
            {
                nrProcTrab = "12345678901234567890",
                perApur = "2025-02",
                infoTributos =
                [
                    new S5501InfoTributos()
                    {
                        perRef = "2024-12",
                        infoCRContrib =
                        [
                            new S5501InfoCRContrib() { tpCR = "113851", vrCR = 200.00m }
                        ]
                    }
                ],
                infoCRIRRF =
                [
                    new S5501InfoCRIRRF() { tpCR = S5501TpCRIRRF.CcpNinter, vrCR = 100.00m }
                ]
            }
        };

        if (_semTributos)
        {
            evento.evtTribProcTrab.ideProc.infoTributos.Clear();
            evento.evtTribProcTrab.ideProc.infoCRIRRF.Clear();
        }
    }

    public override void ValidaInstanciasLeituraEscrita(S5501 instanciaPopulada, S5501 instanciaXml)
        => instanciaXml.evtTribProcTrab.Should().BeEquivalentTo(instanciaPopulada.evtTribProcTrab);
}
