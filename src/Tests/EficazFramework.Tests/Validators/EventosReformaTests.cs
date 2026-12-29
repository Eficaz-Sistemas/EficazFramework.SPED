using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using NUnit.Framework;
using AwesomeAssertions;
using EficazFramework.SPED.Schemas.DFeBase;
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Validators;

/// <summary>Eventos da reforma tributária: valores, quantidades e datas no formato dos XSDs oficiais.</summary>
public class EventosReformaTests
{
    private const string Chave = "31270100000000000191550010000000011000000011";

    [OneTimeSetUp]
    public void Cultura() => CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

    private static Evento Monta(CodigoEvento codigo, IbsCbsEventoBase detalhe, string descricao, string autor)
    {
        detalhe.Descricao = descricao;
        detalhe.cOrgaoAutor = OrgaoIBGE.MG;
        detalhe.tpAutor = autor;
        detalhe.verAplic = "EficazERP";
        return new()
        {
            Versao = "1.00",
            InformacaoEvento = new()
            {
                Ambiente = Ambiente.Homologacao,
                ChaveNFe = Chave,
                CNPJ_CPF = "00000000000191",
                PersonalidadeJuridica = PersonalidadeJuridica.CNPJ,
                EventoDetalhe = detalhe,
                EventoCodigo = codigo,
                EventoData = DateTime.Now,
                EventoNumeroSequencial = "1",
                Orgao = OrgaoIBGE.SefazNacional_SVCRS,
                EventoVersao = "1.00",
            }
        };
    }

    // 10.5 e 3 exercitam o preenchimento das casas decimais; 0 é o limite inferior do tipo
    private static IEnumerable<TestCaseData> Casos()
    {
        static TestCaseData Caso(CodigoEvento codigo, string autor, string descricao, Func<IbsCbsEventoBase> detalhe) =>
            new TestCaseData(codigo, autor, descricao, detalhe).SetName($"{{m}}({(int)codigo})");

        yield return Caso(CodigoEvento.ImportacaoALCZFMNaoConvertidaIsencao, "1", "Importação em ALC/ZFM não convertida em isenção",
            () => new ev112120 { Consumos = [new() { NItem = "1", VIBS = 10.5m, VCBS = 3, ControleEstoque = new() { Qtde = 1.5m, Unidade = "UN" } }, new() { NItem = "2", VIBS = 1, VCBS = 1, ControleEstoque = new() { Qtde = 1, Unidade = "UN" } }] });
        yield return Caso(CodigoEvento.PerecimentoPerdaRouboFurtoTransporteFornecedor, "1", "Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor",
            () => new ev112130 { Perecimentos = [new() { NItem = "1", VIBS = 10.5m, VCBS = 0, ControleEstoque = new() { QPerecimento = 2, UPerecimento = "UN", VIBS = 10.5m, VCBS = 3 } }, new() { NItem = "2", VIBS = 1, VCBS = 1, ControleEstoque = new() { QPerecimento = 1, UPerecimento = "UN", VIBS = 1, VCBS = 1 } }] });
        yield return Caso(CodigoEvento.FornecimentoNaoRealizadoPagamentoAntecipado, "1", "Fornecimento não realizado com pagamento antecipado",
            () => new ev112140 { ItensNaoFornecidos = [new() { NItem = "1", VIBS = 10.5m, VCBS = 3, ControleEstoque = new() { QNaoFornecida = 1.25m, UNaoFornecida = "UN" } }] });
        yield return Caso(CodigoEvento.AtualizacaoDataPrevisaoEntrega, "1", "Atualização da Data de Previsão de Entrega",
            () => new ev112150 { DataPrevisaoEntrega = new DateTime(2027, 3, 15) });
#pragma warning disable CS0618 // eliminado pela NT, mas o XML antigo continua legível
        yield return Caso(CodigoEvento.DestinacaoItemConsumoPessoal, "2", "Destinação de item para consumo pessoal",
            () => new ev211120
            {
                Consumo = [new() { NItem = 1, VIBS = 10.5m, VCBS = 3, ControleEstoque = new() { QConsumo = 1.5m, UConsumo = "UN" }, DFeReferenciado = new() { ChaveAcesso = Chave, NItem = 1 } }]
            });
#pragma warning restore CS0618
        yield return Caso(CodigoEvento.PerecimentoPerdaRouboFurtoTransporteAdquirente, "2", "Perecimento, perda, roubo ou furto durante o transporte contratado pelo adquirente",
            () => new ev211124 { Perecimento = [new() { NItem = 1, VIBS = 10.5m, VCBS = 3, ControleEstoque = new() { QPerecimento = 1.5m, UPerecimento = "UN" } }] });
        yield return Caso(CodigoEvento.ImobilizacaoItem, "2", "Imobilização de Item",
            () => new ev211130 { Imobilizacoes = [new() { NumeroItem = 1, ValorIBS = 10.5m, ValorCBS = 3, ControleEstoque = new() { QuantidadeImobilizado = 1.5m, UnidadeImobilizado = "UN" } }] });
        yield return Caso(CodigoEvento.SolicitacaoApropriacaoCreditoCombustivel, "2", "Solicitação de Apropriação de Crédito de Combustível",
            () => new ev211140 { ConsumosCombustivel = [new() { NumeroItem = 1, ValorIBS = 10.5m, ValorCBS = 3, ControleEstoque = new() { QuantidadeCombustivel = 100.5m, UnidadeCombustivel = "L" } }] });
        yield return Caso(CodigoEvento.SolicitacaoApropriacaoCreditoBensServicosAtividadeAdquirente, "2", "Solicitação de Apropriação de Crédito para bens e serviços que dependem de atividade do adquirente",
            () => new ev211150 { Creditos = [new() { NumeroItem = 1, ValorCreditoIBS = 10.5m, ValorCreditoCBS = 3 }] });
    }

    private static (bool Valido, string Erros) Valida(string xml)
    {
        var validador = XmlValidator.Create().ForEvento().AllowUnsigned();
        var resultado = validador.Validate(validador.Normalize(xml));
        return (resultado.IsValid, string.Join(Environment.NewLine, resultado.Take(6)));
    }

    [TestCaseSource(nameof(Casos))]
    public void Evento_ValidaNoXsd(CodigoEvento codigo, string autor, string descricao, Func<IbsCbsEventoBase> detalhe)
    {
        var (valido, erros) = Valida(Monta(codigo, detalhe(), descricao, autor).Serialize());
        valido.Should().BeTrue(erros);
    }

    [TestCaseSource(nameof(Casos))]
    public void Evento_LidoEReescrito_MantemOsValores(CodigoEvento codigo, string autor, string descricao, Func<IbsCbsEventoBase> detalhe)
    {
        var original = Monta(codigo, detalhe(), descricao, autor);
        var serializer = new XmlSerializer(typeof(Evento));
        using var texto = new StringReader(original.Serialize());

        var lido = (Evento)serializer.Deserialize(texto)!;

        lido.InformacaoEvento.EventoDetalhe.Should().BeEquivalentTo(original.InformacaoEvento.EventoDetalhe, o => o.PreferringRuntimeMemberTypes());
    }
}
