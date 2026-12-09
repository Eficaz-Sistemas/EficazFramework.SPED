using System;
using System.Threading.Tasks;
using NUnit.Framework;

namespace EficazFramework.SPED.Schemas.eSocial;

public class S2500Test : BaseESocialTest<S2500>
{
    private int _alt;

    [Test]
    [TestCase(0)]
    [TestCase(1)]
    public async Task Valida(int alt)
    {
        _alt = alt;
        _versao = Versao.v_S_01_03_00;
        ValidationSchemaNamespace = $"http://www.esocial.gov.br/schema/evt/evtProcTrab/{_versao}";
        ValidationSchema = Resources.Schemas.eSocial.S2500_v_S_01_03_00;
        await TestaEvento();
    }

    [Test]
    public async Task Read_v_S_01_03_00()
    {
        var evento = await Evento.ReadAsync(Resources.Samples.eSocial.S2500_v_S_01_03_00.Replace("34785515000166", CnpjCpf));
        evento.Should().NotBeNull();
        evento.Should().BeOfType<S2500>();

        var lido = evento as S2500;
        var esperado = new S2500();
        _alt = 0;
        PreencheCampos(esperado);
        ComparaCampos(esperado, lido);
    }

    public override void PreencheCampos(S2500 evento)
    {
        evento.Versao = _versao;

        evento.evtProcTrab = new S2500EvtProcTrab
        {
            ideEvento = new S2500IdeEvento
            {
                indRetif = IndicadorRetificacao.Original,
                nrRecibo = null,
                tpAmb = Ambiente.ProducaoRestrita_DadosReais,
                procEmi = EmissorEvento.AppEmpregador,
                verProc = "EficazFramework"
            },
            ideEmpregador = new S2500IdeEmpregador
            {
                tpInsc = PersonalidadeJuridica.CNPJ,
                nrInsc = CnpjCpf,
                ideResp = new S2500IdeResp
                {
                    tpInsc = PersonalidadeJuridica.CNPJ,
                    nrInsc = "98765432000110",
                    dtAdmRespDir = new DateTime(2026, 10, 2),
                    matRespDir = "Exemplo matRespDir"
                }
            },
            infoProcesso = new S2500InfoProcesso
            {
                origem = S2500Origem.ProcessoJudicialTrabalhista,
                nrProcTrab = "123456789012345",
                obsProcTrab = "X",
                dadosCompl = new S2500DadosCompl
                {
                    infoProcJud = (_alt % 2) == 0 ? new S2500InfoProcJud
                    {
                        dtSent = new DateTime(2026, 10, 3),
                        ufVara = "AC",
                        codMunic = "1234567",
                        idVara = 1,
                        infoPatPrec = 2026m
                    } : null,
                    infoCCP = (_alt % 2) == 1 ? new S2500InfoCCP
                    {
                        dtCCP = new DateTime(2026, 10, 16),
                        tpCCP = S2500TpCCP.CcpAmbitoEmpresa,
                        cnpjCCP = "98765432000110"
                    } : null
                }
            },
            ideTrab = new S2500IdeTrab
            {
                cpfTrab = "12345678901",
                nmTrab = "ABCXDEF",
                dtNascto = new DateTime(2026, 10, 4),
                nmSoc = "ABCXDEF",
                ideSeqTrab = 1,
                infoContr = new System.Collections.Generic.List<S2500InfoContr>
                {
                    new S2500InfoContr
                    {
                        tpContr = S2500TpContr.TrabalhadorComVinculoFormalizadoEsocial,
                        indContr = SimNaoString.Sim,
                        dtAdmOrig = new DateTime(2026, 10, 5),
                        indReint = SimNaoString.Sim,
                        indCateg = SimNaoString.Sim,
                        indNatAtiv = SimNaoString.Sim,
                        indMotDeslig = SimNaoString.Sim,
                        matricula = "Exemplo matricula",
                        codCateg = "123",
                        dtInicio = new DateTime(2026, 10, 6),
                        infoCompl = new S2500InfoCompl
                        {
                            nmCargo = "X",
                            codCBO = "123456",
                            nmFuncao = "X",
                            CBOFuncao = "123456",
                            natAtividade = NaturezaAtividade.Urbano,
                            remuneracao = new System.Collections.Generic.List<S2500Remuneracao>
                            {
                                new S2500Remuneracao
                                {
                                    dtRemun = new DateTime(2026, 10, 7),
                                    vrSalFx = 2026m,
                                    undSalFixo = UnidadeSalarial.Hora,
                                    dscSalVar = "X"
                                }
                            },
                            infoVinc = new S2500InfoVinc
                            {
                                tpRegTrab = S2500TpRegTrab.CltConsolidacaoLeisTrabalhoLegislacoes,
                                tpRegPrev = S2500TpRegPrev.RegimeGeralPrevidenciaSocialRgps,
                                dtAdm = new DateTime(2026, 10, 8),
                                tmpParc = TempoParcial.NaoETempoParcial,
                                duracao = new S2500Duracao
                                {
                                    tpContr = TipoContrato.Indeterminado,
                                    dtTerm = new DateTime(2026, 10, 9),
                                    clauAssec = SimNaoString.Sim,
                                    objDet = "X"
                                },
                                observacoes = new System.Collections.Generic.List<S2500Observacoes>
                                {
                                    new S2500Observacoes
                                    {
                                        observacao = "X"
                                    }
                                },
                                sucessaoVinc = new S2500SucessaoVinc
                                {
                                    tpInsc = S2500TpInsc.Cnpj,
                                    nrInsc = "98765432000110",
                                    matricAnt = "Exemplo matricAnt",
                                    dtTransf = new DateTime(2026, 10, 10)
                                },
                                infoDeslig = new S2500InfoDeslig
                                {
                                    dtDeslig = new DateTime(2026, 10, 11),
                                    mtvDeslig = "12",
                                    dtProjFimAPI = new DateTime(2026, 10, 12),
                                    pensAlim = S2500PensAlim.NaoExistePensaoAlimenticia,
                                    percAliment = 100.00m,
                                    vrAlim = 2026m
                                }
                            },
                            infoTerm = new S2500InfoTerm
                            {
                                dtTerm = new DateTime(2026, 10, 13),
                                mtvDesligTSV = S2500MtvDesligTSV.ExoneracaoDiretorNaoEmpregadoSem
                            },
                            localTrabalho = new S2500LocalTrabalho
                            {
                                localTrabGeral = new S2500LocalTrabGeral
                                {
                                    tpInsc = TipoInscricao.CNPJ,
                                    nrInsc = "98765432000110",
                                    descComp = "2026-10"
                                },
                                localTempDom = new S2500LocalTempDom
                                {
                                    tpLograd = "1",
                                    dscLograd = "X",
                                    nrLograd = "123",
                                    complemento = "2026-10",
                                    bairro = "X",
                                    cep = "12345678",
                                    codMunic = "1234567",
                                    uf = "AC"
                                }
                            }
                        },
                        mudCategAtiv = new System.Collections.Generic.List<S2500MudCategAtiv>
                        {
                            new S2500MudCategAtiv
                            {
                                codCateg = "123",
                                natAtividade = NaturezaAtividade.Urbano,
                                dtMudCategAtiv = new DateTime(2026, 10, 14)
                            }
                        },
                        unicContr = new System.Collections.Generic.List<S2500UnicContr>
                        {
                            new S2500UnicContr
                            {
                                matUnic = "Exemplo matUnic",
                                codCateg = "123",
                                dtInicio = new DateTime(2026, 10, 15)
                            }
                        },
                        ideEstab = new S2500IdeEstab
                        {
                            tpInsc = TipoInscricao.CNPJ,
                            nrInsc = "98765432000110",
                            infoVlr = new S2500InfoVlr
                            {
                                compIni = "2026-10",
                                compFim = "2026-10",
                                indReperc = S2500IndReperc.DecisaoComRepercussaoTributariaOu,
                                indenSD = SimNaoString.Sim,
                                indenAbono = SimNaoString.Sim,
                                abono = new System.Collections.Generic.List<S2500Abono>
                                {
                                    new S2500Abono
                                    {
                                        anoBase = 2026
                                    }
                                },
                                idePeriodo = new System.Collections.Generic.List<S2500IdePeriodo>
                                {
                                    new S2500IdePeriodo
                                    {
                                        perRef = "2026-10",
                                        baseCalculo = new S2500BaseCalculo
                                        {
                                            vrBcCpMensal = 2026m,
                                            vrBcCp13 = 2026m,
                                            infoAgNocivo = new S2500InfoAgNocivo
                                            {
                                                grauExp = S2500GrauExp.NaoEnsejadorAposentadoriaEspecial
                                            }
                                        },
                                        infoFGTS = new S2500InfoFGTS
                                        {
                                            vrBcFGTSProcTrab = 2026m,
                                            vrBcFGTSSefip = 2026m,
                                            vrBcFGTSDecAnt = 2026m
                                        },
                                        baseMudCateg = new S2500BaseMudCateg
                                        {
                                            codCateg = "123",
                                            vrBcCPrev = 2026m
                                        },
                                        infoInterm = new System.Collections.Generic.List<S2500InfoInterm>
                                        {
                                            new S2500InfoInterm
                                            {
                                                dia = 1,
                                                hrsTrab = "1212"
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        };
    }

    public override void ValidaInstanciasLeituraEscrita(S2500 instanciaPopulada, S2500 instanciaXml)
    {
        instanciaXml.Should().NotBeNull();
        instanciaXml.evtProcTrab.Should().NotBeNull();

        instanciaXml.evtProcTrab.Id.Should().Be(instanciaPopulada.evtProcTrab.Id);
        ComparaCampos(instanciaPopulada, instanciaXml);
    }

    private static void ComparaCampos(S2500 instanciaPopulada, S2500 instanciaXml)
    {
        var pop = instanciaPopulada.evtProcTrab;
        var xml = instanciaXml.evtProcTrab;

        xml.ideEvento.indRetif.Should().Be(pop.ideEvento.indRetif);
        xml.ideEvento.nrRecibo.Should().Be(pop.ideEvento.nrRecibo);
        xml.ideEvento.tpAmb.Should().Be(pop.ideEvento.tpAmb);
        xml.ideEvento.procEmi.Should().Be(pop.ideEvento.procEmi);
        xml.ideEvento.verProc.Should().Be(pop.ideEvento.verProc);
        xml.ideEmpregador.tpInsc.Should().Be(pop.ideEmpregador.tpInsc);
        xml.ideEmpregador.nrInsc.Should().Be(pop.ideEmpregador.nrInsc);
        if (pop.ideEmpregador.ideResp != null)
        {
            xml.ideEmpregador.ideResp.tpInsc.Should().Be(pop.ideEmpregador.ideResp.tpInsc);
            xml.ideEmpregador.ideResp.nrInsc.Should().Be(pop.ideEmpregador.ideResp.nrInsc);
            if (pop.ideEmpregador.ideResp.dtAdmRespDir.HasValue)
                xml.ideEmpregador.ideResp.dtAdmRespDir.Value.Should().BeSameDateAs(pop.ideEmpregador.ideResp.dtAdmRespDir.Value);
            else
                xml.ideEmpregador.ideResp.dtAdmRespDir.Should().BeNull();
            xml.ideEmpregador.ideResp.matRespDir.Should().Be(pop.ideEmpregador.ideResp.matRespDir);
        }
        else
            xml.ideEmpregador.ideResp.Should().BeNull();
        xml.infoProcesso.origem.Should().Be(pop.infoProcesso.origem);
        xml.infoProcesso.nrProcTrab.Should().Be(pop.infoProcesso.nrProcTrab);
        xml.infoProcesso.obsProcTrab.Should().Be(pop.infoProcesso.obsProcTrab);
        if (pop.infoProcesso.dadosCompl.infoProcJud != null)
        {
            xml.infoProcesso.dadosCompl.infoProcJud.dtSent.Should().BeSameDateAs(pop.infoProcesso.dadosCompl.infoProcJud.dtSent);
            xml.infoProcesso.dadosCompl.infoProcJud.ufVara.Should().Be(pop.infoProcesso.dadosCompl.infoProcJud.ufVara);
            xml.infoProcesso.dadosCompl.infoProcJud.codMunic.Should().Be(pop.infoProcesso.dadosCompl.infoProcJud.codMunic);
            xml.infoProcesso.dadosCompl.infoProcJud.idVara.Should().Be(pop.infoProcesso.dadosCompl.infoProcJud.idVara);
            xml.infoProcesso.dadosCompl.infoProcJud.infoPatPrec.Should().Be(pop.infoProcesso.dadosCompl.infoProcJud.infoPatPrec);
        }
        else
            xml.infoProcesso.dadosCompl.infoProcJud.Should().BeNull();
        if (pop.infoProcesso.dadosCompl.infoCCP != null)
        {
            xml.infoProcesso.dadosCompl.infoCCP.dtCCP.Should().BeSameDateAs(pop.infoProcesso.dadosCompl.infoCCP.dtCCP);
            xml.infoProcesso.dadosCompl.infoCCP.tpCCP.Should().Be(pop.infoProcesso.dadosCompl.infoCCP.tpCCP);
            xml.infoProcesso.dadosCompl.infoCCP.cnpjCCP.Should().Be(pop.infoProcesso.dadosCompl.infoCCP.cnpjCCP);
        }
        else
            xml.infoProcesso.dadosCompl.infoCCP.Should().BeNull();
        xml.ideTrab.cpfTrab.Should().Be(pop.ideTrab.cpfTrab);
        xml.ideTrab.nmTrab.Should().Be(pop.ideTrab.nmTrab);
        if (pop.ideTrab.dtNascto.HasValue)
            xml.ideTrab.dtNascto.Value.Should().BeSameDateAs(pop.ideTrab.dtNascto.Value);
        else
            xml.ideTrab.dtNascto.Should().BeNull();
        xml.ideTrab.nmSoc.Should().Be(pop.ideTrab.nmSoc);
        xml.ideTrab.ideSeqTrab.Should().Be(pop.ideTrab.ideSeqTrab);
        xml.ideTrab.infoContr.Should().HaveCount(pop.ideTrab.infoContr.Count);
        for (var i2 = 0; i2 < pop.ideTrab.infoContr.Count; i2++)
        {
            xml.ideTrab.infoContr[i2].tpContr.Should().Be(pop.ideTrab.infoContr[i2].tpContr);
            xml.ideTrab.infoContr[i2].indContr.Should().Be(pop.ideTrab.infoContr[i2].indContr);
            if (pop.ideTrab.infoContr[i2].dtAdmOrig.HasValue)
                xml.ideTrab.infoContr[i2].dtAdmOrig.Value.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].dtAdmOrig.Value);
            else
                xml.ideTrab.infoContr[i2].dtAdmOrig.Should().BeNull();
            xml.ideTrab.infoContr[i2].indReint.Should().Be(pop.ideTrab.infoContr[i2].indReint);
            xml.ideTrab.infoContr[i2].indCateg.Should().Be(pop.ideTrab.infoContr[i2].indCateg);
            xml.ideTrab.infoContr[i2].indNatAtiv.Should().Be(pop.ideTrab.infoContr[i2].indNatAtiv);
            xml.ideTrab.infoContr[i2].indMotDeslig.Should().Be(pop.ideTrab.infoContr[i2].indMotDeslig);
            xml.ideTrab.infoContr[i2].matricula.Should().Be(pop.ideTrab.infoContr[i2].matricula);
            xml.ideTrab.infoContr[i2].codCateg.Should().Be(pop.ideTrab.infoContr[i2].codCateg);
            if (pop.ideTrab.infoContr[i2].dtInicio.HasValue)
                xml.ideTrab.infoContr[i2].dtInicio.Value.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].dtInicio.Value);
            else
                xml.ideTrab.infoContr[i2].dtInicio.Should().BeNull();
            if (pop.ideTrab.infoContr[i2].infoCompl != null)
            {
                xml.ideTrab.infoContr[i2].infoCompl.nmCargo.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.nmCargo);
                xml.ideTrab.infoContr[i2].infoCompl.codCBO.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.codCBO);
                xml.ideTrab.infoContr[i2].infoCompl.nmFuncao.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.nmFuncao);
                xml.ideTrab.infoContr[i2].infoCompl.CBOFuncao.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.CBOFuncao);
                xml.ideTrab.infoContr[i2].infoCompl.natAtividade.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.natAtividade);
                xml.ideTrab.infoContr[i2].infoCompl.remuneracao.Should().HaveCount(pop.ideTrab.infoContr[i2].infoCompl.remuneracao.Count);
                for (var i4 = 0; i4 < pop.ideTrab.infoContr[i2].infoCompl.remuneracao.Count; i4++)
                {
                    xml.ideTrab.infoContr[i2].infoCompl.remuneracao[i4].dtRemun.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].infoCompl.remuneracao[i4].dtRemun);
                    xml.ideTrab.infoContr[i2].infoCompl.remuneracao[i4].vrSalFx.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.remuneracao[i4].vrSalFx);
                    xml.ideTrab.infoContr[i2].infoCompl.remuneracao[i4].undSalFixo.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.remuneracao[i4].undSalFixo);
                    xml.ideTrab.infoContr[i2].infoCompl.remuneracao[i4].dscSalVar.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.remuneracao[i4].dscSalVar);
                }
                if (pop.ideTrab.infoContr[i2].infoCompl.infoVinc != null)
                {
                    xml.ideTrab.infoContr[i2].infoCompl.infoVinc.tpRegTrab.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.tpRegTrab);
                    xml.ideTrab.infoContr[i2].infoCompl.infoVinc.tpRegPrev.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.tpRegPrev);
                    xml.ideTrab.infoContr[i2].infoCompl.infoVinc.dtAdm.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.dtAdm);
                    xml.ideTrab.infoContr[i2].infoCompl.infoVinc.tmpParc.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.tmpParc);
                    if (pop.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao != null)
                    {
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.tpContr.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.tpContr);
                        if (pop.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.dtTerm.HasValue)
                            xml.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.dtTerm.Value.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.dtTerm.Value);
                        else
                            xml.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.dtTerm.Should().BeNull();
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.clauAssec.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.clauAssec);
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.objDet.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.objDet);
                    }
                    else
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.duracao.Should().BeNull();
                    xml.ideTrab.infoContr[i2].infoCompl.infoVinc.observacoes.Should().HaveCount(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.observacoes.Count);
                    for (var i5 = 0; i5 < pop.ideTrab.infoContr[i2].infoCompl.infoVinc.observacoes.Count; i5++)
                    {
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.observacoes[i5].observacao.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.observacoes[i5].observacao);
                    }
                    if (pop.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc != null)
                    {
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.tpInsc.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.tpInsc);
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.nrInsc.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.nrInsc);
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.matricAnt.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.matricAnt);
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.dtTransf.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.dtTransf);
                    }
                    else
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.sucessaoVinc.Should().BeNull();
                    if (pop.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig != null)
                    {
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.dtDeslig.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.dtDeslig);
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.mtvDeslig.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.mtvDeslig);
                        if (pop.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.dtProjFimAPI.HasValue)
                            xml.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.dtProjFimAPI.Value.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.dtProjFimAPI.Value);
                        else
                            xml.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.dtProjFimAPI.Should().BeNull();
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.pensAlim.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.pensAlim);
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.percAliment.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.percAliment);
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.vrAlim.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.vrAlim);
                    }
                    else
                        xml.ideTrab.infoContr[i2].infoCompl.infoVinc.infoDeslig.Should().BeNull();
                }
                else
                    xml.ideTrab.infoContr[i2].infoCompl.infoVinc.Should().BeNull();
                if (pop.ideTrab.infoContr[i2].infoCompl.infoTerm != null)
                {
                    xml.ideTrab.infoContr[i2].infoCompl.infoTerm.dtTerm.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].infoCompl.infoTerm.dtTerm);
                    xml.ideTrab.infoContr[i2].infoCompl.infoTerm.mtvDesligTSV.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.infoTerm.mtvDesligTSV);
                }
                else
                    xml.ideTrab.infoContr[i2].infoCompl.infoTerm.Should().BeNull();
                if (pop.ideTrab.infoContr[i2].infoCompl.localTrabalho != null)
                {
                    if (pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTrabGeral != null)
                    {
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTrabGeral.tpInsc.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTrabGeral.tpInsc);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTrabGeral.nrInsc.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTrabGeral.nrInsc);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTrabGeral.descComp.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTrabGeral.descComp);
                    }
                    else
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTrabGeral.Should().BeNull();
                    if (pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom != null)
                    {
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.tpLograd.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.tpLograd);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.dscLograd.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.dscLograd);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.nrLograd.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.nrLograd);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.complemento.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.complemento);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.bairro.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.bairro);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.cep.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.cep);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.codMunic.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.codMunic);
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.uf.Should().Be(pop.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.uf);
                    }
                    else
                        xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.localTempDom.Should().BeNull();
                }
                else
                    xml.ideTrab.infoContr[i2].infoCompl.localTrabalho.Should().BeNull();
            }
            else
                xml.ideTrab.infoContr[i2].infoCompl.Should().BeNull();
            xml.ideTrab.infoContr[i2].mudCategAtiv.Should().HaveCount(pop.ideTrab.infoContr[i2].mudCategAtiv.Count);
            for (var i3 = 0; i3 < pop.ideTrab.infoContr[i2].mudCategAtiv.Count; i3++)
            {
                xml.ideTrab.infoContr[i2].mudCategAtiv[i3].codCateg.Should().Be(pop.ideTrab.infoContr[i2].mudCategAtiv[i3].codCateg);
                xml.ideTrab.infoContr[i2].mudCategAtiv[i3].natAtividade.Should().Be(pop.ideTrab.infoContr[i2].mudCategAtiv[i3].natAtividade);
                xml.ideTrab.infoContr[i2].mudCategAtiv[i3].dtMudCategAtiv.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].mudCategAtiv[i3].dtMudCategAtiv);
            }
            xml.ideTrab.infoContr[i2].unicContr.Should().HaveCount(pop.ideTrab.infoContr[i2].unicContr.Count);
            for (var i3 = 0; i3 < pop.ideTrab.infoContr[i2].unicContr.Count; i3++)
            {
                xml.ideTrab.infoContr[i2].unicContr[i3].matUnic.Should().Be(pop.ideTrab.infoContr[i2].unicContr[i3].matUnic);
                xml.ideTrab.infoContr[i2].unicContr[i3].codCateg.Should().Be(pop.ideTrab.infoContr[i2].unicContr[i3].codCateg);
                if (pop.ideTrab.infoContr[i2].unicContr[i3].dtInicio.HasValue)
                    xml.ideTrab.infoContr[i2].unicContr[i3].dtInicio.Value.Should().BeSameDateAs(pop.ideTrab.infoContr[i2].unicContr[i3].dtInicio.Value);
                else
                    xml.ideTrab.infoContr[i2].unicContr[i3].dtInicio.Should().BeNull();
            }
            xml.ideTrab.infoContr[i2].ideEstab.tpInsc.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.tpInsc);
            xml.ideTrab.infoContr[i2].ideEstab.nrInsc.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.nrInsc);
            xml.ideTrab.infoContr[i2].ideEstab.infoVlr.compIni.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.compIni);
            xml.ideTrab.infoContr[i2].ideEstab.infoVlr.compFim.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.compFim);
            xml.ideTrab.infoContr[i2].ideEstab.infoVlr.indReperc.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.indReperc);
            xml.ideTrab.infoContr[i2].ideEstab.infoVlr.indenSD.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.indenSD);
            xml.ideTrab.infoContr[i2].ideEstab.infoVlr.indenAbono.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.indenAbono);
            xml.ideTrab.infoContr[i2].ideEstab.infoVlr.abono.Should().HaveCount(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.abono.Count);
            for (var i3 = 0; i3 < pop.ideTrab.infoContr[i2].ideEstab.infoVlr.abono.Count; i3++)
            {
                xml.ideTrab.infoContr[i2].ideEstab.infoVlr.abono[i3].anoBase.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.abono[i3].anoBase);
            }
            xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo.Should().HaveCount(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo.Count);
            for (var i3 = 0; i3 < pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo.Count; i3++)
            {
                xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].perRef.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].perRef);
                if (pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo != null)
                {
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.vrBcCpMensal.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.vrBcCpMensal);
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.vrBcCp13.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.vrBcCp13);
                    if (pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.infoAgNocivo != null)
                    {
                        xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.infoAgNocivo.grauExp.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.infoAgNocivo.grauExp);
                    }
                    else
                        xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.infoAgNocivo.Should().BeNull();
                }
                else
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseCalculo.Should().BeNull();
                if (pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoFGTS != null)
                {
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoFGTS.vrBcFGTSProcTrab.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoFGTS.vrBcFGTSProcTrab);
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoFGTS.vrBcFGTSSefip.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoFGTS.vrBcFGTSSefip);
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoFGTS.vrBcFGTSDecAnt.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoFGTS.vrBcFGTSDecAnt);
                }
                else
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoFGTS.Should().BeNull();
                if (pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseMudCateg != null)
                {
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseMudCateg.codCateg.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseMudCateg.codCateg);
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseMudCateg.vrBcCPrev.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseMudCateg.vrBcCPrev);
                }
                else
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].baseMudCateg.Should().BeNull();
                xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoInterm.Should().HaveCount(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoInterm.Count);
                for (var i4 = 0; i4 < pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoInterm.Count; i4++)
                {
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoInterm[i4].dia.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoInterm[i4].dia);
                    xml.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoInterm[i4].hrsTrab.Should().Be(pop.ideTrab.infoContr[i2].ideEstab.infoVlr.idePeriodo[i3].infoInterm[i4].hrsTrab);
                }
            }
        }
    }
}
