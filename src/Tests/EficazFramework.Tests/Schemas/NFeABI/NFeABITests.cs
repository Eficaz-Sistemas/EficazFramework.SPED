using System.Text;
using EficazFramework.SPED.Schemas.NFe;
using EficazFramework.SPED.Schemas.NFeABI;
using EficazFramework.SPED.Utilities.XML;
using EficazFramework.SPED.Validators;

namespace EficazFramework.SPED.Schemas.NFeABI;

public class NFeABITests
{
    private const string Chave = "41261012345678000195770010000000011123456785";

    internal static NFeABI Monta() => new()
    {
        InformacoesNFeABI = new()
        {
            Id = "NFeABI" + Chave,
            Identificacao = new()
            {
                UF = OrgaoIBGE.PR,
                CodigoNumerico = "12345678"[..7],
                Serie = 1,
                Numero = 1,
                DataHoraEmissao = new DateTime(2026, 12, 1, 10, 30, 0, DateTimeKind.Local),
                TipoDocumento = TipoDocumentoABI.Completo,
                TipoImpressao = TipoImpressaoABI.DanfeRetrato,
                ModalidadeNatureza = new() { Modalidade = "01", Natureza = "01" },
                FormaEmissao = FormaEmissaoABI.Normal,
                SiteAutorizador = "1",
                DigitoVerificador = "5",
                Ambiente = Ambiente.Homologacao,
                Finalidade = FinalidadeEmissaoABI.Normal,
                ProcessoDeEmissao = ProcessoEmissaoABI.AplicativoContribuinte,
                VersaoProcessoEmissao = "1.0.0"
            },
            Emitente = new()
            {
                CNPJ_CPF = "12345678000195",
                EmitentePersonalidadeJuridica = PersonalidadeJuridicaABI.CNPJ,
                RazaoSocial = "TABELIONATO DE NOTAS LTDA",
                Endereco = new() { Logradouro = "RUA A", Numero = "10", MunicipioCodigo = "4106902", MunicipioNome = "CURITIBA", UF = Estado.PR },
                TipoEmitente = "04"
            },
            Imovel = new()
            {
                Tipo = TipoImovelABI.Urbano,
                Cadastro = new() { CIB = "ABC123" },
                Especie = "01",
                Enquadramento = "01",
                Endereco = new() { Logradouro = "RUA B", Numero = "20", MunicipioCodigo = "4106902", MunicipioNome = "CURITIBA", UF = Estado.PR },
                AreaTotal = 120.5m,
                UnidadeAreaTotal = "m2"
            },
            Operacao = new()
            {
                ValorTotalOperacao = 500000m,
                Instrumento = new() { Tipo = "01", Data = new DateTime(2026, 11, 30) }
            },
            ResponsavelTecnico = new() { CNPJ = "12345678000195", Contato = "Fulano", Email = "a@b.com", Telefone = "4133334444" }
        },
        InformacoesSuplementares = new() { QrCode = "https://exemplo.fazenda.pr.gov.br/nfeabi/qrcode?p=" + Chave + "|2|1|" + new string((char)65, 30), UrlChave = "https://exemplo.fazenda.pr.gov.br/nfeabi/consulta" }
    };

    [Test]
    public void SerializaValidaNoXsdEDesserializa()
    {
        var nfe = Monta();
        var xml = nfe.Serialize();

        var resultado = XmlValidator.Create().ForNFeABI().AllowUnsigned().Validate(xml);
        resultado.IsValid.Should().BeTrue(resultado.ToString());

        var lida = NFeABI.Deserialize(xml);
        lida.Chave.Should().Be(Chave);
        lida.DocumentType.Should().Be(XmlDocumentType.NFeABIWithoutProtocol);
        lida.InformacoesNFeABI.Emitente.RazaoSocial.Should().Be("TABELIONATO DE NOTAS LTDA");
        lida.InformacoesNFeABI.Imovel.AreaTotal.Should().Be(120.5m);
        lida.InformacoesNFeABI.Operacao.ValorTotalOperacao.Should().Be(500000m);
        lida.InformacoesNFeABI.Identificacao.DataHoraEmissao.Should().NotBeNull();
    }

    [Test]
    public async Task OpenAsyncReconheceNFeABIEProcesso()
    {
        var nfe = Monta();
        using var s1 = new MemoryStream(Encoding.UTF8.GetBytes(nfe.Serialize()));
        var doc = await Operations.OpenAsync(s1);
        doc.Should().BeOfType<NFeABI>();

        var proc = new ProcessoNFeABI
        {
            NFeABI = nfe,
            ProtocoloAutorizacao = new()
            {
                InformacoesProtocolo = new()
                {
                    Ambiente = Ambiente.Homologacao,
                    VersaoAplicativo = "1",
                    Chave = Chave,
                    DataHoraRecebimento = DateTime.Now,
                    Protocolo = "141260000000001",
                    RetornoCodigo = "100",
                    RetornoDescricao = "Autorizado o uso da NFe-ABI"
                }
            }
        };
        using var s2 = new MemoryStream(Encoding.UTF8.GetBytes(proc.Serialize()));
        var lido = await Operations.OpenAsync(s2);
        lido.Should().BeOfType<ProcessoNFeABI>();
        lido.DocumentType.Should().Be(XmlDocumentType.NFeABIWithProtocol);
        lido.Chave.Should().Be(Chave);
    }

    [Test]
    public void XsdRejeitaNotaIncompleta()
    {
        var nfe = Monta();
        nfe.InformacoesNFeABI.Emitente = null;
        var resultado = XmlValidator.Create().ForNFeABI().AllowUnsigned().Validate(nfe.Serialize());
        resultado.IsValid.Should().BeFalse();
    }

    [Test]
    public async Task OpenAsyncReconheceEventoProcessado()
    {
        var proc = new ProcessoEventoNFeABI
        {
            Evento = MontaEvento(),
            Retorno = new()
            {
                InformacaoEvento = new() { Ambiente = Ambiente.Homologacao, VersaoAplicativo = "1", Orgao = OrgaoIBGE.PR, RetornoCodigo = "135", RetornoDescricao = "Evento registrado", Chave = Chave, Codigo = "110111", DescricaoEvento = "Cancelamento", NumeroSequencial = "1", DataHoraRegistro = DateTime.Now, Protocolo = "141260000000002" }
            }
        };
        using var s = new MemoryStream(Encoding.UTF8.GetBytes(proc.Serialize()));
        var lido = await Operations.OpenAsync(s);
        lido.Should().BeOfType<ProcessoEventoNFeABI>();
        lido.DocumentType.Should().Be(XmlDocumentType.NFeABIEvent);
        lido.Chave.Should().Be(Chave);
    }

    private static EventoNFeABI MontaEvento(string justificativa = "Cancelamento por erro de digitacao") => new()
    {
        InformacaoEvento = new()
        {
            Id = "ID110111" + Chave + "001",
            Orgao = OrgaoIBGE.PR,
            Ambiente = Ambiente.Homologacao,
            CNPJ_CPF = "12345678000195",
            AutorPersonalidadeJuridica = PersonalidadeJuridicaABI.CNPJ,
            Chave = Chave,
            DataHoraEvento = DateTime.Now,
            Codigo = CodigoEventoABI.Cancelamento,
            NumeroSequencial = 1,
            Detalhe = new() { Cancelamento = new() { Protocolo = "1412600000000001", Justificativa = justificativa } }
        }
    };

    [Test]
    public void EventoValidaEnvelopeEDetalhe()
    {
        var validator = XmlValidator.Create().ForNFeABIEvento().AllowUnsigned();
        var r = validator.Validate(MontaEvento().Serialize()); r.IsValid.Should().BeTrue(r.ToString());
        validator.Validate(MontaEvento("curta").Serialize()).IsValid.Should().BeFalse("xJust tem no mínimo 15 caracteres");
    }

    [Test]
    public void ConsultasValidamNoXsd()
    {
        var sit = new PedidoConsultaSituacaoNFeABI { Ambiente = Ambiente.Homologacao, Chave = Chave }.Serialize();
        XmlValidator.Create().ForNFeABIConsultaSituacao().Validate(sit).IsValid.Should().BeTrue();

        var status = new PedidoConsultaStatusServicoNFeABI { Ambiente = Ambiente.Homologacao, UF = OrgaoIBGE.PR }.Serialize();
        XmlValidator.Create().ForNFeABIStatusServico().Validate(status).IsValid.Should().BeTrue();
    }
}
