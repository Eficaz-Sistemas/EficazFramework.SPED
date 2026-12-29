namespace EficazFramework.SPED.Schemas.eSocial;

public class S3500Test : BaseESocialTest<S3500>
{
    private string _caso = "S-2500";

    [SetUp]
    public void RestauraCaso() => _caso = "S-2500";

    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao) => await ValidaCaso(versao);

    [Test]
    [TestCase("S-2501", "cpfTrab")]
    [TestCase("S-2555", "ideSeqProc")]
    public async Task ValidaDemaisExclusoes(string tpEvento, string tagOmitida)
    {
        _caso = tpEvento;
        var evento = new S3500();
        _versao = Versao.v_S_01_03_00;
        PreencheCampos(evento);
        evento.GeraEventoID();
        evento.Write().Should().NotContain($"<{tagOmitida}");
        await ValidaCaso(Versao.v_S_01_03_00);
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S3500_v_S_01_03_00);
        var info = evento.Should().BeOfType<S3500>().Subject.evtExcProcTrab.infoExclusao;
        info.tpEvento.Should().Be("S-2500");
        info.ideProcTrab.cpfTrab.Should().Be("12345678901");
        info.ideProcTrab.perApurPgto.Should().BeNull();
    }

    private async Task ValidaCaso(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtExcProcTrab/{versao}";
        ValidationSchema = Resources.Schemas.eSocial.S3500_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public void TextoVazioNaoEscreveTag()
    {
        _versao = Versao.v_S_01_03_00;
        var evento = new S3500();
        PreencheCampos(evento);
        var ideProcTrab = evento.evtExcProcTrab.infoExclusao.ideProcTrab;
        ideProcTrab.cpfTrab = "";
        ideProcTrab.perApurPgto = "";
        evento.GeraEventoID();
        var xml = evento.Write();
        foreach (var tag in new[] { "cpfTrab", "perApurPgto" })
            xml.Should().NotContain($"<{tag}");
    }

    public override void PreencheCampos(S3500 evento)
    {
        evento.Versao = _versao;
        evento.evtExcProcTrab = new S3500EvtExcProcTrab()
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
            infoExclusao = new S3500InfoExclusao()
            {
                tpEvento = "S-2500",
                nrRecEvt = "1.1.0000000000000000000",
                ideProcTrab = new S3500IdeProcTrab()
                {
                    nrProcTrab = "12345678901234567890",
                    cpfTrab = "12345678901",
                    ideSeqProc = 1
                }
            }
        };

        var info = evento.evtExcProcTrab.infoExclusao;
        info.tpEvento = _caso;
        if (_caso != "S-2500")
        {
            info.ideProcTrab.cpfTrab = null;
            info.ideProcTrab.perApurPgto = "2025-02";
        }
        if (_caso == "S-2555")
            info.ideProcTrab.ideSeqProc = null;
    }

    public override void ValidaInstanciasLeituraEscrita(S3500 instanciaPopulada, S3500 instanciaXml)
        => instanciaXml.evtExcProcTrab.Should().BeEquivalentTo(instanciaPopulada.evtExcProcTrab);
}
