namespace EficazFramework.SPED.Schemas.eSocial;

public class S2555Test : BaseESocialTest<S2555>
{
    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtConsolidContProc/{versao}";
        ValidationSchema = Resources.Schemas.eSocial.S2555_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S2555_v_S_01_03_00);
        var ideProc = evento.Should().BeOfType<S2555>().Subject.evtConsolidContProc.ideProc;
        ideProc.nrProcTrab.Should().Be("12345678901234567890");
        ideProc.perApurPgto.Should().Be("2025-02");
    }

    public override void PreencheCampos(S2555 evento)
    {
        evento.Versao = _versao;
        evento.evtConsolidContProc = new S2555EvtConsolidContProc()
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
            ideProc = new S2555IdeProc()
            {
                nrProcTrab = "12345678901234567890",
                perApurPgto = "2025-02"
            }
        };
    }

    public override void ValidaInstanciasLeituraEscrita(S2555 instanciaPopulada, S2555 instanciaXml)
        => instanciaXml.evtConsolidContProc.Should().BeEquivalentTo(instanciaPopulada.evtConsolidContProc);
}
