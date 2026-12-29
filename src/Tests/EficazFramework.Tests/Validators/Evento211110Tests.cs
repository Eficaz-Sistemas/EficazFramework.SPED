using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using NUnit.Framework;
using AwesomeAssertions;
using EficazFramework.SPED.Schemas.NFe;

namespace EficazFramework.SPED.Validators;

/// <summary>Solicitação de apropriação de crédito presumido (211110): leiaute por item (<c>gCredPresOper</c>) do XSD oficial.</summary>
public class Evento211110Tests
{
    private const string Chave = "31270100000000000191550010000000011000000011";

    [OneTimeSetUp]
    public void Cultura() => CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

    private static Evento Monta(params CreditoPresumidoOperacao[] itens) => new()
    {
        Versao = "1.00",
        InformacaoEvento = new()
        {
            Ambiente = Ambiente.Homologacao,
            ChaveNFe = Chave,
            CNPJ_CPF = "00000000000191",
            PersonalidadeJuridica = PersonalidadeJuridica.CNPJ,
            EventoDetalhe = new ev211110
            {
                cOrgaoAutor = OrgaoIBGE.MG,
                tpAutor = "2",
                verAplic = "EficazERP",
                CreditosPresumidos = [.. itens]
            },
            EventoCodigo = CodigoEvento.SolicitacaoApropriacaoCreditoPresumido,
            EventoData = DateTime.Now,
            EventoNumeroSequencial = "1",
            Orgao = OrgaoIBGE.SefazNacional_SVCRS,
            EventoVersao = "1.00",
        }
    };

    private static CreditoPresumidoOperacao Item(int numero, bool ibs = true, bool cbs = true) => new()
    {
        NumeroItem = numero,
        BaseCalculo = 1000m,
        Codigo = "04",
        Ibs = ibs ? new() { Percentual = 1.5m, Valor = 15m } : null,
        Cbs = cbs ? new() { Percentual = 10.1234m, Valor = 101.23m } : null
    };

    private static (bool Valido, string Erros) Valida(string xml)
    {
        var validador = XmlValidator.Create().ForEvento().AllowUnsigned();
        var resultado = validador.Validate(validador.Normalize(xml));
        return (resultado.IsValid, string.Join(Environment.NewLine, resultado.Take(8)));
    }

    [TestCase(true, true)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    public void EventoPorItem_ValidaNoXsd(bool ibs, bool cbs)
    {
        var (valido, erros) = Valida(Monta(Item(1, ibs, cbs), Item(2, ibs, cbs)).Serialize());
        valido.Should().BeTrue(erros);
    }

    [Test]
    public void Decimais_SaemNoFormatoDoLeiaute()
    {
        var xml = Monta(Item(1)).Serialize();

        xml.Should().Contain("Solicitação de Apropriação de crédito presumido")
            .And.Contain(">1000.00<")
            .And.Contain(">1.50<")
            .And.Contain(">15.00<")
            .And.Contain(">10.1234<");
    }

    [Test]
    public void Leitura_DevolveOsItens()
    {
        var serializer = new XmlSerializer(typeof(Evento));
        using var texto = new StringReader(Monta(Item(1), Item(7, cbs: false)).Serialize());

        var evento = (Evento)serializer.Deserialize(texto)!;

        var detalhe = evento.InformacaoEvento.EventoDetalhe.Should().BeOfType<ev211110>().Subject;
        detalhe.CreditosPresumidos.Select(c => c.NumeroItem).Should().Equal(1, 7);
        detalhe.CreditosPresumidos[0].BaseCalculo.Should().Be(1000m);
        detalhe.CreditosPresumidos[0].Codigo.Should().Be("04");
        detalhe.CreditosPresumidos[0].Ibs!.Valor.Should().Be(15m);
        detalhe.CreditosPresumidos[0].Cbs!.Percentual.Should().Be(10.1234m);
        detalhe.CreditosPresumidos[1].Cbs.Should().BeNull();
    }
}
