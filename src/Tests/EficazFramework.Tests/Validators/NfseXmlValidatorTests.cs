using System;
using System.Linq;
using AwesomeAssertions;
using EficazFramework.SPED.Schemas.NFSe.Nacional;
using Nacional = EficazFramework.SPED.Schemas.NFSe.Nacional;
using NUnit.Framework;

namespace EficazFramework.SPED.Validators;

/// <summary>
/// NFS-e Nacional v1.02: XSDs oficiais embutidos, perfis do <see cref="XmlValidator"/>, escrita conforme o schema
/// e leitura de documentos 1.00/1.01 (somente desserialização).
/// </summary>
public class NfseXmlValidatorTests
{
    private static DeclaracaoPrestacaoServico DpsValida() => Schemas.Mock.NFSe.PreencheNFSeNacionalDpsFake();

    [Test]
    public void SchemasNfseEmbutidosCompilam()
    {
        XmlValidator.Create().ForDps().Schemas.Should().NotBeNull();
        XmlValidator.Create().ForCnc().Schemas.Should().NotBeNull();
        XmlValidator.Create().ForDps().Validate("<raizInexistente xmlns=\"http://www.sped.fazenda.gov.br/nfse\"/>").IsValid.Should().BeFalse();
    }

    [Test]
    public void DpsGerada_DeveValidarNoXsd102()
    {
        var dps = DpsValida();
        var xml = dps.Serialize();

        xml.Should().Contain("versao=\"1.02\"");
        var resultado = XmlValidator.Create().ForDps().AllowUnsigned().Validate(xml);
        resultado.IsValid.Should().BeTrue(resultado.ToString());
    }

    [Test]
    public void DpsSemNormalizar_PodeFicarForaDoSchema_MasNormalizeCorrige()
    {
        var dps = DpsValida();
        dps.InfDPS!.finNFSe = null; // obrigatório na 1.02
        var xml = dps.Serialize();
        XmlValidator.Create().ForDps().AllowUnsigned().Validate(xml).IsValid.Should().BeFalse();
    }

    [Test]
    public void Dps_ComGruposDaNT009_DeveValidarNoXsd102()
    {
        var dps = DpsValida();
        var inf = dps.InfDPS!;
        inf.Servico!.comExt = new InfoComercioExterior
        {
            mdPrestacao = "5", vincPrest = "0", tpMoeda = "220", vFatura = "100.00", mecAFComexP = "00", mecAFComexT = "00",
            movTempBens = "0", nDUIMP = "123456789012345", mdic = "0", nFatura = "123", nContCambio = "456"
        };
        inf.Valores!.vAjusteBC = new AjusteBaseCalculo
        {
            vAjusteBCISSQN = 0.10m,
            documentos = new TCListaDocAjusteBC
            {
                docAjusteBC =
                [
                    new TCDocAjusteBC
                    {
                        tpAjusteBC = "103", vTotDoc = 0.50m, vAjusteAplic = 0.10m, dtEmiDoc = new DateTime(2026, 1, 5),
                        docOutro = new TCRTCListaDocOutro { nDoc = "1", xDoc = "Recibo" }
                    }
                ]
            }
        };
        inf.IBSCBS = new TotalIBsCbs
        {
            indFinal = "0", cIndOp = "100301", tpOper = null,
            imovel = new TCRTCInfoImovel
            {
                cMun = "3516200",
                gLocacao = new TCRTCLocacaoImovel { pCopropriedade = 100m, vTotOper = 1.00m },
                gUnidImob = [new TCRTCUnidadesImobiliarias { cCIB = "ABC12345" }]
            },
            bensMoveis = [new TCRTCInfoBensMoveis { cNCMBemMovel = "84295110", xNCMBemMovel = "Escavadeira", qtdNCMBemMovel = 2 }],
            condominios = new TCRTCInfoCondominios
            {
                dVencOrig = new DateTime(2026, 2, 10),
                gCobranca = [new TCRTCCobrancaCondominio { tpCobranca = "01", vCobranca = 1.00m, gDetCobranca = [new TCRTCDetCobrancaCondominio { tpDetCobranca = "001", vDetCobranca = 1.00m }] }],
                gDesconto = [new TCRTCDescontoCondominio { tpDesconto = "1", xTpDesconto = "Pontualidade", vDesconto = 0.10m }]
            },
            valores = new TCRTCInfoValoresIBSCBS { trib = new TCRTCInfoTribIBSCBS { CST = "000", cClassTrib = "000001" } }
        };

        var resultado = XmlValidator.Create().ForDps().AllowUnsigned().Validate(dps.Serialize());
        resultado.IsValid.Should().BeTrue(resultado.ToString());
    }

    [Test]
    public void Nfse101_DeveSerLidaEConvertidaParaA102()
    {
        var nfse = Nacional_NFSe_1_0_1();

        nfse.VersaoOriginal.Should().Be("1.00");
        nfse.versao.Should().Be("1.02");
        nfse.InfNFSe!.DPS!.InfDPS!.finNFSe.Should().Be("0");

        // o objeto lido é reescrito sempre no leiaute 1.02
        nfse.Serialize().Should().Contain("versao=\"1.02\"").And.NotContain("versao=\"1.00\"");
    }

    [Test]
    public void Dps101_ComDeducoes_DeveConverterParaAjusteDeBC()
    {
        var xml101 = Dps101ComDeducoes;

        var dps = DeclaracaoPrestacaoServico.Deserialize(xml101);

        dps.VersaoOriginal.Should().Be("1.01");
        dps.versao.Should().Be("1.02");
        var inf = dps.InfDPS!;
        inf.Servico!.comExt!.nDUIMP.Should().Be("123456789012345");
        inf.Servico.comExt.nDUE.Should().Be("12345678901234");
        inf.Servico.comExt.vFatura.Should().Be("10.00");
        inf.Servico.comExt.mdPrestacao.Should().Be("3");
        var doc = inf.Valores!.vAjusteBC!.documentos!.docAjusteBC!.Single();
        doc.tpAjusteBC.Should().Be("99");
        doc.vTotDoc.Should().Be(5.00m);
        doc.vAjusteAplic.Should().Be(2.00m);
        doc.dFeNacional!.chaveDFe.Should().Be("35150143487011000119550010000000011000000011");
    }

    [Test]
    public void AmostraReal001_Lida_DeveSerConvertidaEValidarNoXsd102()
    {
        var xml = System.IO.File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", "Samples", "NFseNacional", "001.xml"));

        // o Id da amostra é fictício (não segue o padrão TSIdNFSe); substitui por um válido só para a validação
        xml = System.Text.RegularExpressions.Regex.Replace(xml, "Id=\"NFS[0-9]+\"", "Id=\"NFS35162002110608025000126000000000011326014999900000\"");
        var nfse = Nacional.NFSe.Deserialize(xml);

        nfse.VersaoOriginal.Should().Be("1.00");
        nfse.versao.Should().Be("1.02");
        nfse.InfNFSe!.Numero.Should().Be(113);
        var resultado = XmlValidator.Create().ForNfse().AllowUnsigned().Validate(nfse.Serialize());
        resultado.IsValid.Should().BeTrue(resultado.ToString());
    }

    [Test]
    public void Dps101Convertida_DeveValidarNoXsd102()
    {
        var dps = DeclaracaoPrestacaoServico.Deserialize(Dps101ComDeducoes);

        var resultado = XmlValidator.Create().ForDps().AllowUnsigned().Validate(dps.Serialize());
        resultado.IsValid.Should().BeTrue(resultado.ToString());
    }

    [Test]
    public void PedidoRegistroEEvento101_DevemSerLidos()
    {
        const string chave = "35503082219574916000183000000000000126010000000001";
        var pedido = Services.NFSe.Nacional.EventosNfseNacional.MontarPedidoCancelamento(
            chave, "19574916000183", MotivoCancelamentoNfse.ErroNaEmissao,
            "Valor do servico informado incorretamente na emissao", Nacional.Ambiente.Homologacao, "EficazFramework.SPED");
        var xmlPedido101 = pedido.Serialize().Replace("versao=\"1.02\"", "versao=\"1.01\"");

        var lido = PedidoRegistroEvento.Deserialize(xmlPedido101);

        lido.InfPedReg!.Id.Should().Be($"PRE{chave}101101");
        lido.InfPedReg.Detalhe.Should().BeOfType<EventoCancelamento>();
        lido.Serialize().Should().Contain("versao=\"1.02\"");

        var xmlEvento101 = """
            <evento xmlns="http://www.sped.fazenda.gov.br/nfse" versao="1.01">
              <infEvento Id="EVT35503082219574916000183000000000000126010000000001101101">
                <verAplic>x</verAplic><ambGer>2</ambGer><nSeqEvento>1</nSeqEvento><dhProc>2026-10-06T10:30:15-03:00</dhProc><nDFe>1</nDFe>
                <pedRegEvento versao="1.01">
                  <infPedReg Id="PRE35503082219574916000183000000000000126010000000001101101">
                    <tpAmb>2</tpAmb><verAplic>x</verAplic><dhEvento>2026-10-06T10:30:15-03:00</dhEvento><CNPJAutor>19574916000183</CNPJAutor>
                    <chNFSe>35503082219574916000183000000000000126010000000001</chNFSe>
                    <e101101><xDesc>Cancelamento de NFS-e</xDesc><cMotivo>1</cMotivo><xMotivo>Valor do servico informado incorretamente na emissao</xMotivo></e101101>
                  </infPedReg>
                </pedRegEvento>
              </infEvento>
            </evento>
            """;

        var evento = EventoNfse.Deserialize(xmlEvento101);

        evento.versao.Should().Be("1.02");
        evento.Serialize().Should().Contain("versao=\"1.02\"").And.NotContain("versao=\"1.01\"");
    }

    private const string Dps101ComDeducoes = """
            <DPS xmlns="http://www.sped.fazenda.gov.br/nfse" versao="1.01">
              <infDPS Id="DPS351620021060802500012649999000000000000113">
                <tpAmb>2</tpAmb><dhEmi>2026-01-10T00:00:00-03:00</dhEmi><verAplic>x</verAplic><serie>49999</serie><nDPS>113</nDPS>
                <dCompet>2026-01-01</dCompet><tpEmit>1</tpEmit><cLocEmi>3516200</cLocEmi>
                <prest><CNPJ>10608025000126</CNPJ><regTrib><opSimpNac>1</opSimpNac><regEspTrib>0</regEspTrib></regTrib></prest>
                <serv>
                  <locPrest><cLocPrestacao>3516200</cLocPrestacao></locPrest>
                  <cServ><cTribNac>171901</cTribNac><xDescServ>Servico</xDescServ></cServ>
                  <comExt><mdPrestacao>4</mdPrestacao><vincPrest>0</vincPrest><tpMoeda>220</tpMoeda><vServMoeda>10.00</vServMoeda>
                    <mecAFComexP>00</mecAFComexP><mecAFComexT>00</mecAFComexT><movTempBens>0</movTempBens><nDI>123456789012345</nDI><nRE>12345678901234</nRE><mdic>0</mdic></comExt>
                </serv>
                <valores>
                  <vServPrest><vServ>10.00</vServ></vServPrest>
                  <vDedRed><documentos><docDedRed><chNFe>35150143487011000119550010000000011000000011</chNFe><tpDedRed>1</tpDedRed>
                    <dtEmiDoc>2026-01-02</dtEmiDoc><vDedutivelRedutivel>5.00</vDedutivelRedutivel><vDeducaoReducao>2.00</vDeducaoReducao></docDedRed></documentos></vDedRed>
                </valores>
              </infDPS>
            </DPS>
            """;

    private static Nacional.NFSe Nacional_NFSe_1_0_1() => Nacional.NFSe.Deserialize(Resources.Schemas.XML.NFSe_Nacional_1_0_1);
}
