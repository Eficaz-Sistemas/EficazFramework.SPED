using System;
using System.Threading.Tasks;
using NUnit.Framework;

namespace EficazFramework.SPED.Schemas.eSocial;

public class S1270Test : BaseESocialTest<S1270>
{
    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtContratAvNP/{_versao}";
        ValidationSchema = Resources.Schemas.eSocial.S1270_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S1270_v_S_01_03_00.Replace("34785515000166", CnpjCpf));
        evento.Should().NotBeNull();
        evento.Should().BeOfType<S1270>();

        var lido = evento as S1270;
        var esperado = new S1270();
        PreencheCampos(esperado);
        ComparaCampos(esperado, lido);
    }

    public override void PreencheCampos(S1270 evento)
    {
        evento.Versao = _versao;

        evento.evtContratAvNP = new S1270EvtContratAvNP
        {
            ideEvento = new S1270IdeEvento
            {
                indRetif = IndicadorRetificacao.Original,
                nrRecibo = null,
                perApur = "2026-10",
                indGuia = IndicadorGuia.DAE,
                tpAmb = Ambiente.ProducaoRestrita_DadosReais,
                procEmi = EmissorEvento.AppEmpregador,
                verProc = "EficazFramework"
            },
            ideEmpregador = new Empregador
            {
                tpInsc = PersonalidadeJuridica.CNPJ,
                nrInsc = CnpjCpf
            },
            remunAvNP = new System.Collections.Generic.List<S1270RemunAvNP>
            {
                new S1270RemunAvNP
                {
                    tpInsc = TipoInscricao.CNPJ,
                    nrInsc = "98765432000110",
                    codLotacao = "123",
                    vrBcCp00 = 2026m,
                    vrBcCp15 = 2026m,
                    vrBcCp20 = 2026m,
                    vrBcCp25 = 2026m,
                    vrBcCp13 = 2026m,
                    vrBcFgts = 2026m,
                    vrDescCP = 2026m
                }
            }
        };
    }

    public override void ValidaInstanciasLeituraEscrita(S1270 instanciaPopulada, S1270 instanciaXml)
    {
        instanciaXml.Should().NotBeNull();
        instanciaXml.evtContratAvNP.Should().NotBeNull();

        instanciaXml.evtContratAvNP.Id.Should().Be(instanciaPopulada.evtContratAvNP.Id);
        ComparaCampos(instanciaPopulada, instanciaXml);
    }

    private static void ComparaCampos(S1270 instanciaPopulada, S1270 instanciaXml)
    {
        var pop = instanciaPopulada.evtContratAvNP;
        var xml = instanciaXml.evtContratAvNP;

        xml.ideEvento.indRetif.Should().Be(pop.ideEvento.indRetif);
        xml.ideEvento.nrRecibo.Should().Be(pop.ideEvento.nrRecibo);
        xml.ideEvento.perApur.Should().Be(pop.ideEvento.perApur);
        xml.ideEvento.indGuia.Should().Be(pop.ideEvento.indGuia);
        xml.ideEvento.tpAmb.Should().Be(pop.ideEvento.tpAmb);
        xml.ideEvento.procEmi.Should().Be(pop.ideEvento.procEmi);
        xml.ideEvento.verProc.Should().Be(pop.ideEvento.verProc);
        xml.ideEmpregador.tpInsc.Should().Be(pop.ideEmpregador.tpInsc);
        xml.ideEmpregador.nrInsc.Should().Be(pop.ideEmpregador.nrInsc);
        xml.remunAvNP.Should().HaveCount(pop.remunAvNP.Count);
        for (var i2 = 0; i2 < pop.remunAvNP.Count; i2++)
        {
            xml.remunAvNP[i2].tpInsc.Should().Be(pop.remunAvNP[i2].tpInsc);
            xml.remunAvNP[i2].nrInsc.Should().Be(pop.remunAvNP[i2].nrInsc);
            xml.remunAvNP[i2].codLotacao.Should().Be(pop.remunAvNP[i2].codLotacao);
            xml.remunAvNP[i2].vrBcCp00.Should().Be(pop.remunAvNP[i2].vrBcCp00);
            xml.remunAvNP[i2].vrBcCp15.Should().Be(pop.remunAvNP[i2].vrBcCp15);
            xml.remunAvNP[i2].vrBcCp20.Should().Be(pop.remunAvNP[i2].vrBcCp20);
            xml.remunAvNP[i2].vrBcCp25.Should().Be(pop.remunAvNP[i2].vrBcCp25);
            xml.remunAvNP[i2].vrBcCp13.Should().Be(pop.remunAvNP[i2].vrBcCp13);
            xml.remunAvNP[i2].vrBcFgts.Should().Be(pop.remunAvNP[i2].vrBcFgts);
            xml.remunAvNP[i2].vrDescCP.Should().Be(pop.remunAvNP[i2].vrDescCP);
        }
    }
}
