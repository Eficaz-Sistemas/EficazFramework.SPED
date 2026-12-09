using System;
using System.Threading.Tasks;
using NUnit.Framework;

namespace EficazFramework.SPED.Schemas.eSocial;

public class S2231Test : BaseESocialTest<S2231>
{
    private bool _fim;

    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao)
    {
        _fim = false;
        await ValidaEvento(versao);
    }

    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task ValidaFim(Versao versao)
    {
        _fim = true;
        await ValidaEvento(versao);
    }

    private async Task ValidaEvento(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtCessao/{versao}";
        ValidationSchema = Resources.Schemas.eSocial.S2231_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S2231_v_S_01_03_00.Replace("34785515000166", CnpjCpf));
        evento.Should().NotBeNull();
        evento.Should().BeOfType<S2231>();

        var ev2231 = evento as S2231;

        // ideEvento
        ev2231.evtCessao.ideEvento.indRetif.Should().Be(IndicadorRetificacao.Original);
        ev2231.evtCessao.ideEvento.nrRecibo.Should().BeNull();
        ev2231.evtCessao.ideEvento.tpAmb.Should().Be(Ambiente.ProducaoRestrita_DadosReais);
        ev2231.evtCessao.ideEvento.procEmi.Should().Be(EmissorEvento.AppEmpregador);
        ev2231.evtCessao.ideEvento.verProc.Should().Be("EficazFramework");

        // ideEmpregador
        ev2231.evtCessao.ideEmpregador.tpInsc.Should().Be(PersonalidadeJuridica.CNPJ);
        ev2231.evtCessao.ideEmpregador.nrInsc.Should().Be(CnpjCpf);

        // ideVinculo
        ev2231.evtCessao.ideVinculo.cpfTrab.Should().Be("12345678901");
        ev2231.evtCessao.ideVinculo.matricula.Should().Be("123");

        // infoCessao
        var info = ev2231.evtCessao.infoCessao;
        info.Should().NotBeNull();
        info.fimCessao.Should().BeNull();
        info.iniCessao.Should().NotBeNull();
        info.iniCessao.dtIniCessao.Should().Be(new DateTime(2026, 10, 1));
        info.iniCessao.cnpjCess.Should().Be("98765432000110");
        info.iniCessao.respRemun.Should().Be(SimNaoString.Sim);
    }

    public override void PreencheCampos(S2231 evento)
    {
        evento.Versao = _versao;

        evento.evtCessao = new S2231EvtCessao
        {
            ideEvento = new S2231IdeEvento
            {
                indRetif = IndicadorRetificacao.Original,
                nrRecibo = null,
                tpAmb = Ambiente.ProducaoRestrita_DadosReais,
                procEmi = EmissorEvento.AppEmpregador,
                verProc = "EficazFramework"
            },

            ideEmpregador = new Empregador
            {
                tpInsc = PersonalidadeJuridica.CNPJ,
                nrInsc = CnpjCpf
            },

            ideVinculo = new S2231IdeVinculo
            {
                cpfTrab = "12345678901",
                matricula = "123"
            },

            infoCessao = new S2231InfoCessao
            {
                iniCessao = _fim ? null : new S2231IniCessao
                {
                    dtIniCessao = new DateTime(2026, 10, 1),
                    cnpjCess = "98765432000110",
                    respRemun = SimNaoString.Sim
                },
                fimCessao = _fim ? new S2231FimCessao
                {
                    dtTermCessao = new DateTime(2026, 11, 30)
                } : null
            }
        };
    }

    public override void ValidaInstanciasLeituraEscrita(S2231 instanciaPopulada, S2231 instanciaXml)
    {
        instanciaXml.Should().NotBeNull();
        instanciaXml.evtCessao.Should().NotBeNull();

        var pop = instanciaPopulada.evtCessao;
        var xml = instanciaXml.evtCessao;

        xml.Id.Should().Be(pop.Id);
        xml.ideEvento.indRetif.Should().Be(pop.ideEvento.indRetif);
        xml.ideEvento.nrRecibo.Should().Be(pop.ideEvento.nrRecibo);
        xml.ideEvento.tpAmb.Should().Be(pop.ideEvento.tpAmb);
        xml.ideEvento.procEmi.Should().Be(pop.ideEvento.procEmi);
        xml.ideEvento.verProc.Should().Be(pop.ideEvento.verProc);

        xml.ideEmpregador.tpInsc.Should().Be(pop.ideEmpregador.tpInsc);
        xml.ideEmpregador.nrInsc.Should().Be(pop.ideEmpregador.nrInsc);

        xml.ideVinculo.cpfTrab.Should().Be(pop.ideVinculo.cpfTrab);
        xml.ideVinculo.matricula.Should().Be(pop.ideVinculo.matricula);

        if (_fim)
        {
            xml.infoCessao.iniCessao.Should().BeNull();
            xml.infoCessao.fimCessao.dtTermCessao.Should().BeSameDateAs(pop.infoCessao.fimCessao.dtTermCessao);
        }
        else
        {
            xml.infoCessao.fimCessao.Should().BeNull();
            xml.infoCessao.iniCessao.dtIniCessao.Should().BeSameDateAs(pop.infoCessao.iniCessao.dtIniCessao);
            xml.infoCessao.iniCessao.cnpjCess.Should().Be(pop.infoCessao.iniCessao.cnpjCess);
            xml.infoCessao.iniCessao.respRemun.Should().Be(pop.infoCessao.iniCessao.respRemun);
        }
    }
}
