using System;
using System.Threading.Tasks;
using NUnit.Framework;

namespace EficazFramework.SPED.Schemas.eSocial;

public class S2501Test : BaseESocialTest<S2501>
{
    [Test]
    [TestCase(Versao.v_S_01_03_00)]
    public async Task Valida(Versao versao)
    {
        _versao = versao;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtContProc/{_versao}";
        ValidationSchema = Resources.Schemas.eSocial.S2501_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S2501_v_S_01_03_00.Replace("34785515000166", CnpjCpf));
        evento.Should().NotBeNull();
        evento.Should().BeOfType<S2501>();

        var lido = evento as S2501;
        var esperado = new S2501();
        PreencheCampos(esperado);
        ComparaCampos(esperado, lido);
    }

    public override void PreencheCampos(S2501 evento)
    {
        evento.Versao = _versao;

        evento.evtContProc = new S2501EvtContProc
        {
            ideEvento = new S2501IdeEvento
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
            ideProc = new S2501IdeProc
            {
                nrProcTrab = "123456789012345",
                perApurPgto = "2026-10",
                ideSeqProc = 1,
                obs = "X"
            },
            ideTrab = new System.Collections.Generic.List<S2501IdeTrab>
            {
                new S2501IdeTrab
                {
                    calcTrib = new System.Collections.Generic.List<S2501CalcTrib>
                    {
                        new S2501CalcTrib
                        {
                            infoCRContrib = new System.Collections.Generic.List<S2501InfoCRContrib>
                            {
                                new S2501InfoCRContrib
                                {
                                    tpCR = "123456",
                                    vrCR = 2026m
                                }
                            },
                            perRef = "2026-10",
                            vrBcCpMensal = 2026m,
                            vrBcCp13 = 2026m
                        }
                    },
                    infoCRIRRF = new System.Collections.Generic.List<S2501InfoCRIRRF>
                    {
                        new S2501InfoCRIRRF
                        {
                            infoIR = new S2501InfoIR
                            {
                                rendIsen0561 = new S2501RendIsen0561
                                {
                                    vlrDiarias = 2026m,
                                    vlrDiariasSpecified = true,
                                    vlrAjudaCusto = 2026m,
                                    vlrAjudaCustoSpecified = true,
                                    vlrIndResContrato = 2026m,
                                    vlrIndResContratoSpecified = true,
                                    vlrAbonoPec = 2026m,
                                    vlrAbonoPecSpecified = true,
                                    vlrAuxMoradia = 2026m,
                                    vlrAuxMoradiaSpecified = true
                                },
                                vrRendTrib = 2026m,
                                vrRendTribSpecified = true,
                                vrRendTrib13 = 2026m,
                                vrRendTrib13Specified = true,
                                vrRendMoleGrave = 2026m,
                                vrRendMoleGraveSpecified = true,
                                vrRendMoleGrave13 = 2026m,
                                vrRendMoleGrave13Specified = true,
                                vrRendIsen65 = 2026m,
                                vrRendIsen65Specified = true,
                                vrRendIsen65Dec = 2026m,
                                vrRendIsen65DecSpecified = true,
                                vrJurosMora = 2026m,
                                vrJurosMoraSpecified = true,
                                vrJurosMora13 = 2026m,
                                vrJurosMora13Specified = true,
                                vrRendIsenNTrib = 2026m,
                                vrRendIsenNTribSpecified = true,
                                descIsenNTrib = "X",
                                vrPrevOficial = 2026m,
                                vrPrevOficialSpecified = true,
                                vrPrevOficial13 = 2026m,
                                vrPrevOficial13Specified = true
                            },
                            infoRRA = new S2501InfoRRA
                            {
                                despProcJud = new S2501DespProcJud
                                {
                                    vlrDespCustas = 2026m,
                                    vlrDespCustasSpecified = true,
                                    vlrDespAdvogados = 2026m,
                                    vlrDespAdvogadosSpecified = true
                                },
                                ideAdv = new System.Collections.Generic.List<S2501IdeAdv>
                                {
                                    new S2501IdeAdv
                                    {
                                        tpInsc = PersonalidadeJuridica.CNPJ,
                                        tpInscSpecified = true,
                                        nrInsc = "98765432000110",
                                        vlrAdv = 2026m,
                                        vlrAdvSpecified = true
                                    }
                                },
                                descRRA = "X",
                                qtdMesesRRA = 10m,
                                qtdMesesRRASpecified = true
                            },
                            dedDepen = new System.Collections.Generic.List<S2501DedDepen>
                            {
                                new S2501DedDepen
                                {
                                    tpRend = S2501TpRend.RemuneracaoMensal,
                                    tpRendSpecified = true,
                                    cpfDep = "12345678901",
                                    vlrDeducao = 2026m,
                                    vlrDeducaoSpecified = true
                                }
                            },
                            penAlim = new System.Collections.Generic.List<S2501PenAlim>
                            {
                                new S2501PenAlim
                                {
                                    tpRend = S2501PenAlimTpRend.RemuneracaoMensal,
                                    tpRendSpecified = true,
                                    cpfDep = "12345678901",
                                    vlrPensao = 2026m,
                                    vlrPensaoSpecified = true
                                }
                            },
                            infoProcRet = new System.Collections.Generic.List<S2501InfoProcRet>
                            {
                                new S2501InfoProcRet
                                {
                                    infoValores = new System.Collections.Generic.List<S2501InfoValores>
                                    {
                                        new S2501InfoValores
                                        {
                                            dedSusp = new System.Collections.Generic.List<S2501DedSusp>
                                            {
                                                new S2501DedSusp
                                                {
                                                    benefPen = new System.Collections.Generic.List<S2501BenefPen>
                                                    {
                                                        new S2501BenefPen
                                                        {
                                                            cpfDep = "12345678901",
                                                            vlrDepenSusp = 2026m,
                                                            vlrDepenSuspSpecified = true
                                                        }
                                                    },
                                                    indTpDeducao = S2501IndTpDeducao.PrevidenciaOficial,
                                                    indTpDeducaoSpecified = true,
                                                    vlrDedSusp = 2026m,
                                                    vlrDedSuspSpecified = true
                                                }
                                            },
                                            indApuracao = IndicadorApuracao.Mensal,
                                            indApuracaoSpecified = true,
                                            vlrNRetido = 2026m,
                                            vlrNRetidoSpecified = true,
                                            vlrDepJud = 2026m,
                                            vlrDepJudSpecified = true,
                                            vlrCmpAnoCal = 2026m,
                                            vlrCmpAnoCalSpecified = true,
                                            vlrCmpAnoAnt = 2026m,
                                            vlrCmpAnoAntSpecified = true,
                                            vlrRendSusp = 2026m,
                                            vlrRendSuspSpecified = true
                                        }
                                    },
                                    tpProcRet = S2501TpProcRet.Administrativo,
                                    tpProcRetSpecified = true,
                                    nrProcRet = "12345678901234567",
                                    codSusp = "1"
                                }
                            },
                            tpCR = S2501TpCR.IrrfDecisaoJusticaTrabalho,
                            vrCR = 2026m,
                            vrCR13 = 2026m,
                            vrCR13Specified = true
                        }
                    },
                    infoIRComplem = new S2501InfoIRComplem
                    {
                        infoDep = new System.Collections.Generic.List<S2501InfoDep>
                        {
                            new S2501InfoDep
                            {
                                cpfDep = "12345678901",
                                dtNascto = new DateTime(2026, 10, 2),
                                dtNasctoSpecified = true,
                                nome = "ABCXDEF",
                                depIRRF = SimNaoString.Sim,
                                depIRRFSpecified = true,
                                tpDep = "12",
                                descrDep = "X"
                            }
                        },
                        dtLaudo = new DateTime(2026, 10, 3),
                        dtLaudoSpecified = true
                    },
                    cpfTrab = "12345678901"
                }
            }
        };
    }

    public override void ValidaInstanciasLeituraEscrita(S2501 instanciaPopulada, S2501 instanciaXml)
    {
        instanciaXml.Should().NotBeNull();
        instanciaXml.evtContProc.Should().NotBeNull();

        instanciaXml.evtContProc.Id.Should().Be(instanciaPopulada.evtContProc.Id);
        ComparaCampos(instanciaPopulada, instanciaXml);
    }

    private static void ComparaCampos(S2501 instanciaPopulada, S2501 instanciaXml)
    {
        var pop = instanciaPopulada.evtContProc;
        var xml = instanciaXml.evtContProc;

        xml.ideEvento.indRetif.Should().Be(pop.ideEvento.indRetif);
        xml.ideEvento.nrRecibo.Should().Be(pop.ideEvento.nrRecibo);
        xml.ideEvento.tpAmb.Should().Be(pop.ideEvento.tpAmb);
        xml.ideEvento.procEmi.Should().Be(pop.ideEvento.procEmi);
        xml.ideEvento.verProc.Should().Be(pop.ideEvento.verProc);
        xml.ideEmpregador.tpInsc.Should().Be(pop.ideEmpregador.tpInsc);
        xml.ideEmpregador.nrInsc.Should().Be(pop.ideEmpregador.nrInsc);
        xml.ideProc.nrProcTrab.Should().Be(pop.ideProc.nrProcTrab);
        xml.ideProc.perApurPgto.Should().Be(pop.ideProc.perApurPgto);
        xml.ideProc.ideSeqProc.Should().Be(pop.ideProc.ideSeqProc);
        xml.ideProc.obs.Should().Be(pop.ideProc.obs);
        xml.ideTrab.Should().HaveCount(pop.ideTrab.Count);
        for (var i2 = 0; i2 < pop.ideTrab.Count; i2++)
        {
            xml.ideTrab[i2].calcTrib.Should().HaveCount(pop.ideTrab[i2].calcTrib.Count);
            for (var i3 = 0; i3 < pop.ideTrab[i2].calcTrib.Count; i3++)
            {
                xml.ideTrab[i2].calcTrib[i3].infoCRContrib.Should().HaveCount(pop.ideTrab[i2].calcTrib[i3].infoCRContrib.Count);
                for (var i4 = 0; i4 < pop.ideTrab[i2].calcTrib[i3].infoCRContrib.Count; i4++)
                {
                    xml.ideTrab[i2].calcTrib[i3].infoCRContrib[i4].tpCR.Should().Be(pop.ideTrab[i2].calcTrib[i3].infoCRContrib[i4].tpCR);
                    xml.ideTrab[i2].calcTrib[i3].infoCRContrib[i4].vrCR.Should().Be(pop.ideTrab[i2].calcTrib[i3].infoCRContrib[i4].vrCR);
                }
                xml.ideTrab[i2].calcTrib[i3].perRef.Should().Be(pop.ideTrab[i2].calcTrib[i3].perRef);
                xml.ideTrab[i2].calcTrib[i3].vrBcCpMensal.Should().Be(pop.ideTrab[i2].calcTrib[i3].vrBcCpMensal);
                xml.ideTrab[i2].calcTrib[i3].vrBcCp13.Should().Be(pop.ideTrab[i2].calcTrib[i3].vrBcCp13);
            }
            xml.ideTrab[i2].infoCRIRRF.Should().HaveCount(pop.ideTrab[i2].infoCRIRRF.Count);
            for (var i3 = 0; i3 < pop.ideTrab[i2].infoCRIRRF.Count; i3++)
            {
                if (pop.ideTrab[i2].infoCRIRRF[i3].infoIR != null)
                {
                    if (pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561 != null)
                    {
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrDiariasSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrDiariasSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrDiarias.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrDiarias);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAjudaCustoSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAjudaCustoSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAjudaCusto.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAjudaCusto);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrIndResContratoSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrIndResContratoSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrIndResContrato.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrIndResContrato);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAbonoPecSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAbonoPecSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAbonoPec.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAbonoPec);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAuxMoradiaSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAuxMoradiaSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAuxMoradia.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.vlrAuxMoradia);
                    }
                    else
                        xml.ideTrab[i2].infoCRIRRF[i3].infoIR.rendIsen0561.Should().BeNull();
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendTribSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendTribSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendTrib.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendTrib);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendTrib13Specified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendTrib13Specified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendTrib13.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendTrib13);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendMoleGraveSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendMoleGraveSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendMoleGrave.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendMoleGrave);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendMoleGrave13Specified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendMoleGrave13Specified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendMoleGrave13.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendMoleGrave13);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsen65Specified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsen65Specified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsen65.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsen65);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsen65DecSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsen65DecSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsen65Dec.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsen65Dec);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrJurosMoraSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrJurosMoraSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrJurosMora.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrJurosMora);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrJurosMora13Specified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrJurosMora13Specified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrJurosMora13.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrJurosMora13);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsenNTribSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsenNTribSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsenNTrib.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrRendIsenNTrib);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.descIsenNTrib.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.descIsenNTrib);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrPrevOficialSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrPrevOficialSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrPrevOficial.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrPrevOficial);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrPrevOficial13Specified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrPrevOficial13Specified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.vrPrevOficial13.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoIR.vrPrevOficial13);
                }
                else
                    xml.ideTrab[i2].infoCRIRRF[i3].infoIR.Should().BeNull();
                if (pop.ideTrab[i2].infoCRIRRF[i3].infoRRA != null)
                {
                    if (pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud != null)
                    {
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.vlrDespCustasSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.vlrDespCustasSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.vlrDespCustas.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.vlrDespCustas);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.vlrDespAdvogadosSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.vlrDespAdvogadosSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.vlrDespAdvogados.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.vlrDespAdvogados);
                    }
                    else
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.despProcJud.Should().BeNull();
                    xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv.Should().HaveCount(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv.Count);
                    for (var i5 = 0; i5 < pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv.Count; i5++)
                    {
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].tpInscSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].tpInscSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].tpInsc.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].tpInsc);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].nrInsc.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].nrInsc);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].vlrAdvSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].vlrAdvSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].vlrAdv.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.ideAdv[i5].vlrAdv);
                    }
                    xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.descRRA.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.descRRA);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.qtdMesesRRASpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.qtdMesesRRASpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.qtdMesesRRA.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoRRA.qtdMesesRRA);
                }
                else
                    xml.ideTrab[i2].infoCRIRRF[i3].infoRRA.Should().BeNull();
                xml.ideTrab[i2].infoCRIRRF[i3].dedDepen.Should().HaveCount(pop.ideTrab[i2].infoCRIRRF[i3].dedDepen.Count);
                for (var i4 = 0; i4 < pop.ideTrab[i2].infoCRIRRF[i3].dedDepen.Count; i4++)
                {
                    xml.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].tpRendSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].tpRendSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].tpRend.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].tpRend);
                    xml.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].cpfDep.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].cpfDep);
                    xml.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].vlrDeducaoSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].vlrDeducaoSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].vlrDeducao.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].dedDepen[i4].vlrDeducao);
                }
                xml.ideTrab[i2].infoCRIRRF[i3].penAlim.Should().HaveCount(pop.ideTrab[i2].infoCRIRRF[i3].penAlim.Count);
                for (var i4 = 0; i4 < pop.ideTrab[i2].infoCRIRRF[i3].penAlim.Count; i4++)
                {
                    xml.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].tpRendSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].tpRendSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].tpRend.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].tpRend);
                    xml.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].cpfDep.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].cpfDep);
                    xml.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].vlrPensaoSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].vlrPensaoSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].vlrPensao.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].penAlim[i4].vlrPensao);
                }
                xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet.Should().HaveCount(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet.Count);
                for (var i4 = 0; i4 < pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet.Count; i4++)
                {
                    xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores.Should().HaveCount(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores.Count);
                    for (var i5 = 0; i5 < pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores.Count; i5++)
                    {
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp.Should().HaveCount(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp.Count);
                        for (var i6 = 0; i6 < pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp.Count; i6++)
                        {
                            xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen.Should().HaveCount(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen.Count);
                            for (var i7 = 0; i7 < pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen.Count; i7++)
                            {
                                xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen[i7].cpfDep.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen[i7].cpfDep);
                                xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen[i7].vlrDepenSuspSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen[i7].vlrDepenSuspSpecified);
                                xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen[i7].vlrDepenSusp.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].benefPen[i7].vlrDepenSusp);
                            }
                            xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].indTpDeducaoSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].indTpDeducaoSpecified);
                            xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].indTpDeducao.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].indTpDeducao);
                            xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].vlrDedSuspSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].vlrDedSuspSpecified);
                            xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].vlrDedSusp.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].dedSusp[i6].vlrDedSusp);
                        }
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].indApuracaoSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].indApuracaoSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].indApuracao.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].indApuracao);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrNRetidoSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrNRetidoSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrNRetido.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrNRetido);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrDepJudSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrDepJudSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrDepJud.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrDepJud);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrCmpAnoCalSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrCmpAnoCalSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrCmpAnoCal.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrCmpAnoCal);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrCmpAnoAntSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrCmpAnoAntSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrCmpAnoAnt.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrCmpAnoAnt);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrRendSuspSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrRendSuspSpecified);
                        xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrRendSusp.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].infoValores[i5].vlrRendSusp);
                    }
                    xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].tpProcRetSpecified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].tpProcRetSpecified);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].tpProcRet.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].tpProcRet);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].nrProcRet.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].nrProcRet);
                    xml.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].codSusp.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].infoProcRet[i4].codSusp);
                }
                xml.ideTrab[i2].infoCRIRRF[i3].tpCR.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].tpCR);
                xml.ideTrab[i2].infoCRIRRF[i3].vrCR.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].vrCR);
                xml.ideTrab[i2].infoCRIRRF[i3].vrCR13Specified.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].vrCR13Specified);
                xml.ideTrab[i2].infoCRIRRF[i3].vrCR13.Should().Be(pop.ideTrab[i2].infoCRIRRF[i3].vrCR13);
            }
            if (pop.ideTrab[i2].infoIRComplem != null)
            {
                xml.ideTrab[i2].infoIRComplem.infoDep.Should().HaveCount(pop.ideTrab[i2].infoIRComplem.infoDep.Count);
                for (var i4 = 0; i4 < pop.ideTrab[i2].infoIRComplem.infoDep.Count; i4++)
                {
                    xml.ideTrab[i2].infoIRComplem.infoDep[i4].cpfDep.Should().Be(pop.ideTrab[i2].infoIRComplem.infoDep[i4].cpfDep);
                    xml.ideTrab[i2].infoIRComplem.infoDep[i4].dtNasctoSpecified.Should().Be(pop.ideTrab[i2].infoIRComplem.infoDep[i4].dtNasctoSpecified);
                    xml.ideTrab[i2].infoIRComplem.infoDep[i4].dtNascto.Should().BeSameDateAs(pop.ideTrab[i2].infoIRComplem.infoDep[i4].dtNascto);
                    xml.ideTrab[i2].infoIRComplem.infoDep[i4].nome.Should().Be(pop.ideTrab[i2].infoIRComplem.infoDep[i4].nome);
                    xml.ideTrab[i2].infoIRComplem.infoDep[i4].depIRRFSpecified.Should().Be(pop.ideTrab[i2].infoIRComplem.infoDep[i4].depIRRFSpecified);
                    xml.ideTrab[i2].infoIRComplem.infoDep[i4].depIRRF.Should().Be(pop.ideTrab[i2].infoIRComplem.infoDep[i4].depIRRF);
                    xml.ideTrab[i2].infoIRComplem.infoDep[i4].tpDep.Should().Be(pop.ideTrab[i2].infoIRComplem.infoDep[i4].tpDep);
                    xml.ideTrab[i2].infoIRComplem.infoDep[i4].descrDep.Should().Be(pop.ideTrab[i2].infoIRComplem.infoDep[i4].descrDep);
                }
                xml.ideTrab[i2].infoIRComplem.dtLaudoSpecified.Should().Be(pop.ideTrab[i2].infoIRComplem.dtLaudoSpecified);
                xml.ideTrab[i2].infoIRComplem.dtLaudo.Should().BeSameDateAs(pop.ideTrab[i2].infoIRComplem.dtLaudo);
            }
            else
                xml.ideTrab[i2].infoIRComplem.Should().BeNull();
            xml.ideTrab[i2].cpfTrab.Should().Be(pop.ideTrab[i2].cpfTrab);
        }
    }
}
