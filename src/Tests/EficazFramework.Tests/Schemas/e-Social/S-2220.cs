using System;
using System.Threading.Tasks;
using NUnit.Framework;

namespace EficazFramework.SPED.Schemas.eSocial;

public class S2220Test : BaseESocialTest<S2220>
{
    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtMonit/{_versao}";
        ValidationSchema = Resources.Schemas.eSocial.S2220_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S2220_v_S_01_03_00.Replace("34785515000166", CnpjCpf));
        evento.Should().NotBeNull();
        evento.Should().BeOfType<S2220>();

        var lido = evento as S2220;
        var esperado = new S2220();
        PreencheCampos(esperado);
        ComparaCampos(esperado, lido);
    }

    public override void PreencheCampos(S2220 evento)
    {
        evento.Versao = _versao;

        evento.evtMonit = new S2220EvtMonit
        {
            ideEvento = new S2220IdeEvento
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
            ideVinculo = new S2220IdeVinculo
            {
                cpfTrab = "12345678901",
                matricula = "Exemplo matricula",
                codCateg = "123"
            },
            exMedOcup = new S2220ExMedOcup
            {
                tpExameOcup = S2220TpExameOcup.ExameMedicoAdmissional,
                aso = new S2220Aso
                {
                    dtAso = new DateTime(2026, 10, 2),
                    resAso = S2220ResAso.Apto,
                    exame = new System.Collections.Generic.List<S2220Exame>
                    {
                        new S2220Exame
                        {
                            dtExm = new DateTime(2026, 10, 3),
                            procRealizado = "1234",
                            obsProc = "X",
                            ordExame = S2220OrdExame.Inicial,
                            indResult = S2220IndResult.Normal
                        }
                    },
                    medico = new S2220Medico
                    {
                        nmMed = "ABCXDEF",
                        nrCRM = "123",
                        ufCRM = "AC"
                    }
                },
                respMonit = new S2220RespMonit
                {
                    cpfResp = "12345678901",
                    nmResp = "ABCXDEF",
                    nrCRM = "123",
                    ufCRM = "AC"
                }
            }
        };
    }

    public override void ValidaInstanciasLeituraEscrita(S2220 instanciaPopulada, S2220 instanciaXml)
    {
        instanciaXml.Should().NotBeNull();
        instanciaXml.evtMonit.Should().NotBeNull();

        instanciaXml.evtMonit.Id.Should().Be(instanciaPopulada.evtMonit.Id);
        ComparaCampos(instanciaPopulada, instanciaXml);
    }

    private static void ComparaCampos(S2220 instanciaPopulada, S2220 instanciaXml)
    {
        var pop = instanciaPopulada.evtMonit;
        var xml = instanciaXml.evtMonit;

        xml.ideEvento.indRetif.Should().Be(pop.ideEvento.indRetif);
        xml.ideEvento.nrRecibo.Should().Be(pop.ideEvento.nrRecibo);
        xml.ideEvento.tpAmb.Should().Be(pop.ideEvento.tpAmb);
        xml.ideEvento.procEmi.Should().Be(pop.ideEvento.procEmi);
        xml.ideEvento.verProc.Should().Be(pop.ideEvento.verProc);
        xml.ideEmpregador.tpInsc.Should().Be(pop.ideEmpregador.tpInsc);
        xml.ideEmpregador.nrInsc.Should().Be(pop.ideEmpregador.nrInsc);
        xml.ideVinculo.cpfTrab.Should().Be(pop.ideVinculo.cpfTrab);
        xml.ideVinculo.matricula.Should().Be(pop.ideVinculo.matricula);
        xml.ideVinculo.codCateg.Should().Be(pop.ideVinculo.codCateg);
        xml.exMedOcup.tpExameOcup.Should().Be(pop.exMedOcup.tpExameOcup);
        xml.exMedOcup.aso.dtAso.Should().BeSameDateAs(pop.exMedOcup.aso.dtAso);
        xml.exMedOcup.aso.resAso.Should().Be(pop.exMedOcup.aso.resAso);
        xml.exMedOcup.aso.exame.Should().HaveCount(pop.exMedOcup.aso.exame.Count);
        for (var i2 = 0; i2 < pop.exMedOcup.aso.exame.Count; i2++)
        {
            xml.exMedOcup.aso.exame[i2].dtExm.Should().BeSameDateAs(pop.exMedOcup.aso.exame[i2].dtExm);
            xml.exMedOcup.aso.exame[i2].procRealizado.Should().Be(pop.exMedOcup.aso.exame[i2].procRealizado);
            xml.exMedOcup.aso.exame[i2].obsProc.Should().Be(pop.exMedOcup.aso.exame[i2].obsProc);
            xml.exMedOcup.aso.exame[i2].ordExame.Should().Be(pop.exMedOcup.aso.exame[i2].ordExame);
            xml.exMedOcup.aso.exame[i2].indResult.Should().Be(pop.exMedOcup.aso.exame[i2].indResult);
        }
        xml.exMedOcup.aso.medico.nmMed.Should().Be(pop.exMedOcup.aso.medico.nmMed);
        xml.exMedOcup.aso.medico.nrCRM.Should().Be(pop.exMedOcup.aso.medico.nrCRM);
        xml.exMedOcup.aso.medico.ufCRM.Should().Be(pop.exMedOcup.aso.medico.ufCRM);
        if (pop.exMedOcup.respMonit != null)
        {
            xml.exMedOcup.respMonit.cpfResp.Should().Be(pop.exMedOcup.respMonit.cpfResp);
            xml.exMedOcup.respMonit.nmResp.Should().Be(pop.exMedOcup.respMonit.nmResp);
            xml.exMedOcup.respMonit.nrCRM.Should().Be(pop.exMedOcup.respMonit.nrCRM);
            xml.exMedOcup.respMonit.ufCRM.Should().Be(pop.exMedOcup.respMonit.ufCRM);
        }
        else
            xml.exMedOcup.respMonit.Should().BeNull();
    }
}
