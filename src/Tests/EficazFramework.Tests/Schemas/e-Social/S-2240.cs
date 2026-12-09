using System;
using System.Threading.Tasks;
using NUnit.Framework;

namespace EficazFramework.SPED.Schemas.eSocial;

public class S2240Test : BaseESocialTest<S2240>
{
    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtExpRisco/{_versao}";
        ValidationSchema = Resources.Schemas.eSocial.S2240_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S2240_v_S_01_03_00.Replace("34785515000166", CnpjCpf));
        evento.Should().NotBeNull();
        evento.Should().BeOfType<S2240>();

        var lido = evento as S2240;
        var esperado = new S2240();
        PreencheCampos(esperado);
        ComparaCampos(esperado, lido);
    }

    public override void PreencheCampos(S2240 evento)
    {
        evento.Versao = _versao;

        evento.evtExpRisco = new S2240EvtExpRisco
        {
            ideEvento = new S2240IdeEvento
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
            ideVinculo = new S2240IdeVinculo
            {
                cpfTrab = "12345678901",
                matricula = "Exemplo matricula",
                codCateg = "123"
            },
            infoExpRisco = new S2240InfoExpRisco
            {
                dtIniCondicao = new DateTime(2026, 10, 2),
                dtFimCondicao = new DateTime(2026, 10, 3),
                infoAmb = new System.Collections.Generic.List<S2240InfoAmb>
                {
                    new S2240InfoAmb
                    {
                        localAmb = S2240LocalAmb.EstabelecimentoProprioEmpregador,
                        dscSetor = "X",
                        tpInsc = TipoInscricao.CNPJ,
                        nrInsc = "98765432000110"
                    }
                },
                infoAtiv = new S2240InfoAtiv
                {
                    dscAtivDes = "X"
                },
                agNoc = new System.Collections.Generic.List<S2240AgNoc>
                {
                    new S2240AgNoc
                    {
                        codAgNoc = "12.34.567",
                        dscAgNoc = "X",
                        tpAval = S2240TpAval.CriterioQuantitativo,
                        intConc = 2026m,
                        limTol = 2026m,
                        unMed = 1,
                        tecMedicao = "X",
                        nrProcJud = "12345678901234567",
                        epcEpi = new S2240EpcEpi
                        {
                            utilizEPC = S2240UtilizEPC.NaoSeAplica,
                            eficEpc = SimNaoString.Sim,
                            utilizEPI = S2240UtilizEPI.NaoSeAplica,
                            eficEpi = SimNaoString.Sim,
                            epi = new System.Collections.Generic.List<S2240Epi>
                            {
                                new S2240Epi
                                {
                                    docAval = "X"
                                }
                            },
                            epiCompl = new S2240EpiCompl
                            {
                                medProtecao = SimNaoString.Sim,
                                condFuncto = SimNaoString.Sim,
                                usoInint = SimNaoString.Sim,
                                przValid = SimNaoString.Sim,
                                periodicTroca = SimNaoString.Sim,
                                higienizacao = SimNaoString.Sim
                            }
                        }
                    }
                },
                respReg = new System.Collections.Generic.List<S2240RespReg>
                {
                    new S2240RespReg
                    {
                        cpfResp = "12345678901",
                        ideOC = S2240IdeOC.ConselhoRegionalMedicinaCrm,
                        dscOC = "X",
                        nrOC = "123",
                        ufOC = "AC"
                    }
                },
                obs = new S2240Obs
                {
                    obsCompl = "2026-10"
                }
            }
        };
    }

    public override void ValidaInstanciasLeituraEscrita(S2240 instanciaPopulada, S2240 instanciaXml)
    {
        instanciaXml.Should().NotBeNull();
        instanciaXml.evtExpRisco.Should().NotBeNull();

        instanciaXml.evtExpRisco.Id.Should().Be(instanciaPopulada.evtExpRisco.Id);
        ComparaCampos(instanciaPopulada, instanciaXml);
    }

    private static void ComparaCampos(S2240 instanciaPopulada, S2240 instanciaXml)
    {
        var pop = instanciaPopulada.evtExpRisco;
        var xml = instanciaXml.evtExpRisco;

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
        xml.infoExpRisco.dtIniCondicao.Should().BeSameDateAs(pop.infoExpRisco.dtIniCondicao);
        if (pop.infoExpRisco.dtFimCondicao.HasValue)
            xml.infoExpRisco.dtFimCondicao.Value.Should().BeSameDateAs(pop.infoExpRisco.dtFimCondicao.Value);
        else
            xml.infoExpRisco.dtFimCondicao.Should().BeNull();
        xml.infoExpRisco.infoAmb.Should().HaveCount(pop.infoExpRisco.infoAmb.Count);
        for (var i2 = 0; i2 < pop.infoExpRisco.infoAmb.Count; i2++)
        {
            xml.infoExpRisco.infoAmb[i2].localAmb.Should().Be(pop.infoExpRisco.infoAmb[i2].localAmb);
            xml.infoExpRisco.infoAmb[i2].dscSetor.Should().Be(pop.infoExpRisco.infoAmb[i2].dscSetor);
            xml.infoExpRisco.infoAmb[i2].tpInsc.Should().Be(pop.infoExpRisco.infoAmb[i2].tpInsc);
            xml.infoExpRisco.infoAmb[i2].nrInsc.Should().Be(pop.infoExpRisco.infoAmb[i2].nrInsc);
        }
        xml.infoExpRisco.infoAtiv.dscAtivDes.Should().Be(pop.infoExpRisco.infoAtiv.dscAtivDes);
        xml.infoExpRisco.agNoc.Should().HaveCount(pop.infoExpRisco.agNoc.Count);
        for (var i2 = 0; i2 < pop.infoExpRisco.agNoc.Count; i2++)
        {
            xml.infoExpRisco.agNoc[i2].codAgNoc.Should().Be(pop.infoExpRisco.agNoc[i2].codAgNoc);
            xml.infoExpRisco.agNoc[i2].dscAgNoc.Should().Be(pop.infoExpRisco.agNoc[i2].dscAgNoc);
            xml.infoExpRisco.agNoc[i2].tpAval.Should().Be(pop.infoExpRisco.agNoc[i2].tpAval);
            xml.infoExpRisco.agNoc[i2].intConc.Should().Be(pop.infoExpRisco.agNoc[i2].intConc);
            xml.infoExpRisco.agNoc[i2].limTol.Should().Be(pop.infoExpRisco.agNoc[i2].limTol);
            xml.infoExpRisco.agNoc[i2].unMed.Should().Be(pop.infoExpRisco.agNoc[i2].unMed);
            xml.infoExpRisco.agNoc[i2].tecMedicao.Should().Be(pop.infoExpRisco.agNoc[i2].tecMedicao);
            xml.infoExpRisco.agNoc[i2].nrProcJud.Should().Be(pop.infoExpRisco.agNoc[i2].nrProcJud);
            if (pop.infoExpRisco.agNoc[i2].epcEpi != null)
            {
                xml.infoExpRisco.agNoc[i2].epcEpi.utilizEPC.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.utilizEPC);
                xml.infoExpRisco.agNoc[i2].epcEpi.eficEpc.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.eficEpc);
                xml.infoExpRisco.agNoc[i2].epcEpi.utilizEPI.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.utilizEPI);
                xml.infoExpRisco.agNoc[i2].epcEpi.eficEpi.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.eficEpi);
                xml.infoExpRisco.agNoc[i2].epcEpi.epi.Should().HaveCount(pop.infoExpRisco.agNoc[i2].epcEpi.epi.Count);
                for (var i4 = 0; i4 < pop.infoExpRisco.agNoc[i2].epcEpi.epi.Count; i4++)
                {
                    xml.infoExpRisco.agNoc[i2].epcEpi.epi[i4].docAval.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.epi[i4].docAval);
                }
                if (pop.infoExpRisco.agNoc[i2].epcEpi.epiCompl != null)
                {
                    xml.infoExpRisco.agNoc[i2].epcEpi.epiCompl.medProtecao.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.epiCompl.medProtecao);
                    xml.infoExpRisco.agNoc[i2].epcEpi.epiCompl.condFuncto.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.epiCompl.condFuncto);
                    xml.infoExpRisco.agNoc[i2].epcEpi.epiCompl.usoInint.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.epiCompl.usoInint);
                    xml.infoExpRisco.agNoc[i2].epcEpi.epiCompl.przValid.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.epiCompl.przValid);
                    xml.infoExpRisco.agNoc[i2].epcEpi.epiCompl.periodicTroca.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.epiCompl.periodicTroca);
                    xml.infoExpRisco.agNoc[i2].epcEpi.epiCompl.higienizacao.Should().Be(pop.infoExpRisco.agNoc[i2].epcEpi.epiCompl.higienizacao);
                }
                else
                    xml.infoExpRisco.agNoc[i2].epcEpi.epiCompl.Should().BeNull();
            }
            else
                xml.infoExpRisco.agNoc[i2].epcEpi.Should().BeNull();
        }
        xml.infoExpRisco.respReg.Should().HaveCount(pop.infoExpRisco.respReg.Count);
        for (var i2 = 0; i2 < pop.infoExpRisco.respReg.Count; i2++)
        {
            xml.infoExpRisco.respReg[i2].cpfResp.Should().Be(pop.infoExpRisco.respReg[i2].cpfResp);
            xml.infoExpRisco.respReg[i2].ideOC.Should().Be(pop.infoExpRisco.respReg[i2].ideOC);
            xml.infoExpRisco.respReg[i2].dscOC.Should().Be(pop.infoExpRisco.respReg[i2].dscOC);
            xml.infoExpRisco.respReg[i2].nrOC.Should().Be(pop.infoExpRisco.respReg[i2].nrOC);
            xml.infoExpRisco.respReg[i2].ufOC.Should().Be(pop.infoExpRisco.respReg[i2].ufOC);
        }
        if (pop.infoExpRisco.obs != null)
        {
            xml.infoExpRisco.obs.obsCompl.Should().Be(pop.infoExpRisco.obs.obsCompl);
        }
        else
            xml.infoExpRisco.obs.Should().BeNull();
    }
}
