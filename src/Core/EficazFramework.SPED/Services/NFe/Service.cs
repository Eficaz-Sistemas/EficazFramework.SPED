using EficazFramework.SPED.Extensions;
using EficazFramework.SPED.Schemas.CTe;
using EficazFramework.SPED.Services.Primitives;
using EficazFramework.SPED.Utilities.XML;
using System.Net;

namespace EficazFramework.SPED.Services.NFe;

public sealed class NFeService : SoapServiceBase
{
    /// <summary>
    /// Efetua a transmissão de NF-e / NFC-e na versão 4.00 para autorização.
    /// NOTA: No nomento, opera apenas no modelo síncroni, com um único documento por lote
    /// </summary>
    /// <param name="chave">Chave da NF-e ou NFC-e para consulta</param>
    /// <param name="ambiente">Produção ou Homologação</param>
    public async Task<Schemas.NFe.RetornoAutorizacaoNFe> Autoriza4Async(
        Schemas.NFe.NFe nfe,
        string identificadorLote,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao)
    {
        if (nfe.Chave?.Length != 44)
            throw new ArgumentException("A chave informada não é válida");

        //! o Serialize() já normaliza conforme o XSD 4.00 (ordem, casas decimais, opcionais vazios)
        var xml = nfe.Serialize().RemoveW3CNamespaces();

        XmlDocument nfeXml = new() { PreserveWhitespace = true };
        nfeXml.LoadXml(xml);
        return await Autoriza4Async(nfeXml, identificadorLote, ambiente);
    }

    /// <summary>
    /// Efetua a transmissão de uma NF-e / NFC-e 4.00 já montada em XML (elemento raiz &lt;NFe&gt;).
    /// O infNFe é assinado caso ainda não haja &lt;Signature&gt;; o conteúdo é enviado como recebido, sem nova serialização.
    /// O documento recebido é alterado (recebe a assinatura).
    /// </summary>
    public async Task<Schemas.NFe.RetornoAutorizacaoNFe> Autoriza4Async(
        XmlDocument nfe,
        string identificadorLote,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao)
    {
        ArgumentNullException.ThrowIfNull(nfe);

        //! validações iniciais:
        var infNFe = nfe.GetElementsByTagName("infNFe").Item(0) as XmlElement
            ?? throw new ArgumentException("O XML informado não contém o elemento infNFe.", nameof(nfe));
        var chave = infNFe.GetAttribute("Id");
        chave = chave.StartsWith("NFe", StringComparison.Ordinal) ? chave[3..] : chave;
        if (chave.Length != 44)
            throw new ArgumentException("A chave informada não é válida");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");

        //! montagem dos argumentos:
        string uf = ((Schemas.NFe.OrgaoIBGE)int.Parse(chave[..2])).ToString();
        var modelo = Enum.Parse<Schemas.NFe.ModeloDocumento>(chave[20..22]);

        //! Assinatura (somente se ainda não assinado)
        if (nfe.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#").Count == 0)
            Certificado.SignXml(nfe, "NFe", "infNFe", false, false);

        //! execução:
        var request = new Contracts.nfeAutorizacaoLoteRequest();
        var dados = new Schemas.NFe.PedidoAutorizacaoNFe()
        {
            IdentificadorLote = identificadorLote,
            IndicadorAutorizacao = Schemas.NFe.IndicadorAutorizacao.Sincrono,
            Versao = "4.00"
        };
        XmlDocument dadosXml = new();
        dadosXml.LoadXml(dados.Serialize().RemoveW3CNamespaces());
        dadosXml.GetElementsByTagName("enviNFe").Item(0).AppendChild(dadosXml.ImportNode(nfe.DocumentElement, true));

        request.nfeDadosMsg = dadosXml.DocumentElement;

        return await ExecuteAsync<SoapClients.NFeAutorizacao4SoapClient, Schemas.NFe.RetornoAutorizacaoNFe>(request, uf, modelo.ToString(), ambiente.ToString());
    }



    /// <summary>
    /// Efetua a consulta de cadastro de contribuintes, na versão 4.00
    /// </summary>
    /// <param name="cnpjCpfIe">CNPJ, CPF ou Inscrição Estadual para pesquisa</param>
    /// <param name="documento">Informa qual tipo de documento o número fornecido em <paramref name="cnpjCpfIe"/> corresponde</param>
    /// <param name="uf">Estado do contribuinte pesquisado</param>
    public async Task<Schemas.NFe.RetornoConsultaCadastro> ConsultaCadastro4Async(
        string cnpjCpfIe,
        Schemas.NFe.TipoPesquisaCadastro documento,
        Schemas.NFe.OrgaoIBGE uf,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao)
    {
        //! validações iniciais:
        if (!cnpjCpfIe.IsValidCNPJ() && !cnpjCpfIe.IsValidCPF())
            throw new ArgumentException("O CNPJ ou CPF informado para buscas não é válido");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");


        //! execução:
        var request = new Contracts.consultaCadastroRequest();
        var dados = new Schemas.NFe.PedidoConsultaCadastro()
        {
            Informacoes = new()
            {
                Item = cnpjCpfIe,
                ItemElementName = documento,
                UF = uf.ToString()
            }
        };
        request.nfeDadosMsg = dados.SerializeToXMLDocument().DocumentElement;
        return await ExecuteAsync<SoapClients.CadConsultaCadastro4SoapClient, Schemas.NFe.RetornoConsultaCadastro>(request, uf.ToString(), ambiente.ToString()); ;
    }



    /// <summary>
    /// Efetua a consulta de protocolo de NF-e / NFC-e na versão 4.00
    /// </summary>
    /// <param name="chave">Chave da NF-e ou NFC-e para consulta</param>
    /// <param name="ambiente">Produção ou Homologação</param>
    public async Task<Schemas.NFe.RetornoConsultaSituacaoNFe> ConsultaProtocolo4Async(
        string chave,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao)
    {
        //! validações iniciais:
        if (chave?.Length != 44)
            throw new ArgumentException("A chave informada não é válida");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");


        //! montagem dos argumentos:
        string uf = ((Schemas.NFe.OrgaoIBGE)int.Parse(chave[..2])).ToString();
        var modelo = Enum.Parse<Schemas.NFe.ModeloDocumento>(chave[20..22]);


        //! execução:
        var request = new Contracts.nfeConsultaNFRequest();
        var dados = new Schemas.NFe.PedidoConsultaSituacaoNFe()
        {
            Ambiente = ambiente,
            ChaveNFe = chave,
            Versao = Schemas.NFe.VersaoServicoConsSitNFe.Versao_4_00
        };
        request.nfeDadosMsg = dados.SerializeToXMLDocument().DocumentElement;
        return await ExecuteAsync<SoapClients.NFeConsultaProtocolo4SoapClient, Schemas.NFe.RetornoConsultaSituacaoNFe>(request, uf, modelo.ToString(), ambiente.ToString()); ;
    }



    /// <summary>
    /// Consulta a situação de funcionamento dos serviços da NF-e e NFC-e
    /// </summary>
    /// <param name="uf">Unidade Federativa para verificação</param>
    /// <param name="modelo">55 para NF-e ou 65 para NFC-e</param>
    /// <param name="ambiente">Produção ou Homologação</param>
    public async Task<Schemas.NFe.RetornoConsultaStatusServicoNFe> ConsultaStatusServicoAsync(
        Schemas.NFe.OrgaoIBGE uf,
        Schemas.NFe.ModeloDocumento modelo = Schemas.NFe.ModeloDocumento.NFe,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao)
    {
        //! validações iniciais:
        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");


        //! execução:
        var request = new Contracts.nfeStatusServicoRequest();
        var dados = new Schemas.NFe.PedidoConsultaStatusServicoNFe()
        {
            Ambiente = ambiente,
            UF = uf,
            Versao = Schemas.NFe.VersaoServicoConsSitNFe.Versao_4_00
        };
        request.nfeDadosMsg = dados.SerializeToXMLDocument().DocumentElement;
        return await ExecuteAsync<SoapClients.NFeStatusServicoSoapClient, Schemas.NFe.RetornoConsultaStatusServicoNFe>(request, uf.ToString(), modelo.ToString(), ambiente.ToString()); ;
    }



    /// <summary>
    /// Executa o serviço de distribuição de DF-e e visa retornar as informações sobre NF-e dos últimos 90 dias. <br/>
    /// Pode incluir: NF-e completa, resumo de NF-e e/ou eventos da NF-e.
    /// </summary>
    /// <param name="uf">Utilizar a UF do destinatário até que se conheça a real aplicação deste parâmetro</param>
    /// <param name="cnpjCpf">CNPJ ou CPF do interessado pela busca</param>
    /// <param name="ultimoNsu">NSU para início das buscas, ou 0 para mais antigo possível</param>
    /// <param name="chave">Pesquisar por uma chave em particular</param>
    public async Task<Schemas.NFe.RetornoDistribuicaoDFe> DistribuicaoDFeAsync(
        Schemas.NFe.OrgaoIBGE uf,
        string cnpjCpf,
        int ultimoNsu = 0,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao,
        string chave = null)
    {
        //! validações iniciais:
        if (chave?.Length != 44 && !string.IsNullOrEmpty(chave))
            throw new ArgumentException("A chave informada não é válida");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");


        //! execução:
        var request = new Contracts.NFeDistribuicaoDFeRequest();
        Schemas.NFe.PedidoDistribuicaoDFe dados = new()
        {
            Ambiente = ambiente,
            CNPJ_CPF = cnpjCpf,
            ItemElementName = cnpjCpf.IsValidCNPJ() ? Schemas.NFe.PersonalidadeJuridica.CNPJ : Schemas.NFe.PersonalidadeJuridica.CPF,
            UF_Autor = uf,
            versao = Schemas.NFe.VersaoServicoDistribuicaoDF.Versao1_01,
            NSUObject = string.IsNullOrEmpty(chave) ? new Schemas.NFe.distDFeIntDistNSU { ultNSU = $"{ultimoNsu:000000000000000}" } : null,
            consChNFe = !string.IsNullOrEmpty(chave) ? new Schemas.NFe.distDFeIntconsChNFe { chNFe = chave } : null
        };
        request.nfeDistDFeInteresse = new() { nfeDadosMsg = dados.SerializeToXMLDocument().DocumentElement };
        return await ExecuteAsync<SoapClients.NFeDistribuicaoDFeSoapClient, Schemas.NFe.RetornoDistribuicaoDFe>(request, [ambiente.ToString()]); ;
    }



    /// <summary>
    /// Executa a chamada ao WebService de envio de eventos para uma NF-e
    /// </summary>
    /// <param name="cnpjCpf">CNPJ ou CPF do Autor do Evento</param>
    /// <param name="chave">Informar chave da NF-e</param>
    /// <param name="tpEvento">Cancelamento, Ciência, Confirmação, Recusa, etc.</param>
    /// <param name="justificativa">Utilize este parâmetro para eventos de Cancelamento, Operação Não Realizada, etc</param>
    /// <param name="protocolo">Cancelamento: número do protocolo de autorização da NF-e (nProt), exigido pela SEFAZ.</param>
    public async Task<Schemas.NFe.RetornoEnvioEvento> EnvioEventoAsync(
        string cnpjCpf,
        string chave,
        Schemas.NFe.CodigoEvento tpEvento,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao,
        string justificativa = null,
        string protocolo = null)
    {
        (Schemas.NFe.RetornoEnvioEvento retorno, _) = await EnvioEventoInternoAsync(cnpjCpf, chave, tpEvento, ambiente, justificativa, protocolo);
        return retorno;
    }

    /// <summary>
    /// Cancela uma NF-e / NFC-e autorizada (evento 110111) e, homologado o evento (cStat 135 ou 155), devolve também o
    /// <c>procEventoNFe</c> (evento assinado + <c>retEvento</c>), que deve ser guardado junto da NF-e.
    /// </summary>
    /// <param name="cnpjCpf">CNPJ ou CPF do emitente (autor do evento)</param>
    /// <param name="chave">Chave da NF-e</param>
    /// <param name="protocolo">Número do protocolo de autorização da NF-e (nProt)</param>
    /// <param name="justificativa">Justificativa do cancelamento (15 a 255 caracteres)</param>
    /// <param name="ambiente">Produção ou Homologação</param>
    public async Task<ResultadoCancelamentoNFe> CancelamentoAsync(
        string cnpjCpf,
        string chave,
        string protocolo,
        string justificativa,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao)
    {
        if (string.IsNullOrWhiteSpace(protocolo))
            throw new ArgumentException("Informe o protocolo de autorização da NF-e.", nameof(protocolo));

        int tamanho = justificativa?.Trim().Length ?? 0;
        if (tamanho < 15 || tamanho > 255)
            throw new ArgumentException("A justificativa do cancelamento deve ter de 15 a 255 caracteres.", nameof(justificativa));

        (Schemas.NFe.RetornoEnvioEvento retorno, XmlDocument eventoAssinado) = await EnvioEventoInternoAsync(
            cnpjCpf, chave, Schemas.NFe.CodigoEvento.Cancelamento, ambiente, justificativa.Trim(), protocolo.Trim());

        Schemas.NFe.EventoRetorno resultado = retorno?.ResultadoEventos?.FirstOrDefault();
        string processo = resultado?.InformacaoEventoRetorno?.RespostaCodigo is "135" or "155"
            ? ProcessoEventoXml(eventoAssinado.OuterXml, resultado)
            : null;

        return new ResultadoCancelamentoNFe(retorno, processo);
    }

    /// <summary>
    /// Monta o <c>procEventoNFe</c> (versão 1.00) a partir do XML do evento assinado, como enviado, e do <c>retEvento</c> devolvido pela SEFAZ.
    /// </summary>
    public static string ProcessoEventoXml(string eventoAssinado, Schemas.NFe.EventoRetorno retorno)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventoAssinado);
        ArgumentNullException.ThrowIfNull(retorno);

        const string ns = "http://www.portalfiscal.inf.br/nfe";
        XmlDocument doc = new() { PreserveWhitespace = true };
        XmlElement raiz = doc.CreateElement("procEventoNFe", ns);
        raiz.SetAttribute("versao", "1.00");
        doc.AppendChild(raiz);

        // o evento entra exatamente como foi assinado (qualquer alteração invalida a assinatura)
        XmlDocument evento = new() { PreserveWhitespace = true };
        evento.LoadXml(eventoAssinado);
        raiz.AppendChild(doc.ImportNode(evento.DocumentElement!, true));

        System.Xml.Serialization.XmlSerializer serializer = new(typeof(Schemas.NFe.EventoRetorno),
            new System.Xml.Serialization.XmlRootAttribute("retEvento") { Namespace = ns });
        System.Xml.Serialization.XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, ns);
        using System.IO.StringWriter texto = new();
        serializer.Serialize(texto, retorno, namespaces);
        XmlDocument retEvento = new();
        retEvento.LoadXml(texto.ToString().RemoveW3CNamespaces());
        raiz.AppendChild(doc.ImportNode(retEvento.DocumentElement!, true));

        return doc.OuterXml;
    }

    private async Task<(Schemas.NFe.RetornoEnvioEvento Retorno, XmlDocument EventoAssinado)> EnvioEventoInternoAsync(
        string cnpjCpf,
        string chave,
        Schemas.NFe.CodigoEvento tpEvento,
        Schemas.NFe.Ambiente ambiente,
        string justificativa,
        string protocolo)
    {
        //! validações iniciais:
        if (chave?.Length != 44)
            throw new ArgumentException("A chave informada não é válida");

        if (tpEvento == Schemas.NFe.CodigoEvento.Cancelamento && string.IsNullOrWhiteSpace(protocolo))
            throw new ArgumentException("O protocolo de autorização (nProt) é obrigatório para o cancelamento.", nameof(protocolo));

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");


        //! montagem dos argumentos:
        var uf = ((Schemas.NFe.OrgaoIBGE)int.Parse(chave[..2]));

        if (tpEvento == Schemas.NFe.CodigoEvento.Confirmacao ||
            tpEvento == Schemas.NFe.CodigoEvento.Ciencia ||
            tpEvento == Schemas.NFe.CodigoEvento.Desconhecimento ||
            tpEvento == Schemas.NFe.CodigoEvento.NaoRealizada)
            uf = Schemas.NFe.OrgaoIBGE.SefazNacional_AN;

        var modelo = Enum.Parse<Schemas.NFe.ModeloDocumento>(chave[20..22]);


        //! execução
        var request = new Contracts.RecepcaoEvento4Request();

        Schemas.NFe.Evento evento = new()
        {
            InformacaoEvento = new()
            {
                Ambiente = ambiente,
                ChaveNFe = chave,
                CNPJ_CPF = cnpjCpf,
                PersonalidadeJuridica = cnpjCpf.IsValidCNPJ() ? Schemas.NFe.PersonalidadeJuridica.CNPJ : Schemas.NFe.PersonalidadeJuridica.CPF,
                EventoDetalhe = tpEvento switch
                {
                    Schemas.NFe.CodigoEvento.Cancelamento => new Schemas.NFe.ev110111
                    {
                        Versao = Schemas.NFe.VersaoServicoEvento.Versao_1_00,
                        Descricao = "Cancelamento",
                        Protocolo = protocolo,
                        Justificativa = justificativa
                    },
                    Schemas.NFe.CodigoEvento.Ciencia => new Schemas.NFe.DetalheEventoNaoMapeado
                    {
                        Versao = Schemas.NFe.VersaoServicoEvento.Versao_1_00,
                        Descricao = "Ciencia da Operacao"
                    },
                    Schemas.NFe.CodigoEvento.Confirmacao => new Schemas.NFe.DetalheEventoNaoMapeado
                    {
                        Versao = Schemas.NFe.VersaoServicoEvento.Versao_1_00,
                        Descricao = "Confirmacao da Operacao"
                    },
                    Schemas.NFe.CodigoEvento.Desconhecimento => new Schemas.NFe.DetalheEventoNaoMapeado
                    {
                        Versao = Schemas.NFe.VersaoServicoEvento.Versao_1_00,
                        Descricao = "Desconhecimento da Operacao"
                    },
                    Schemas.NFe.CodigoEvento.NaoRealizada => new Schemas.NFe.DetalheEventoNaoMapeado
                    {
                        Versao = Schemas.NFe.VersaoServicoEvento.Versao_1_00,
                        Descricao = "Operacao nao Realizada",
                        Justificativa = justificativa
                    },
                    _ => new Schemas.NFe.DetalheEventoNaoMapeado
                    {
                        Versao = Schemas.NFe.VersaoServicoEvento.Versao_1_00,
                        Descricao = "Evento não mapeado pelo Eficaz Framework"
                    }
                },
                EventoCodigo = tpEvento,
                EventoData = DateTime.Now,
                EventoNumeroSequencial = "1",
                Orgao = uf == Schemas.NFe.OrgaoIBGE.SefazNacional_AN ? Schemas.NFe.OrgaoIBGE.SefazNacional_SVCRS : uf,
                EventoVersao = "1.00",
            },
            Versao = "1.00"
        };



        //! valida no XSD antes de assinar e chamar o WebService
        var eventoTexto = ValidaXmlAntesDoEnvio(evento.Serialize().RemoveW3CNamespaces(), v => v.ForEvento());
        XmlDocument eventoXml = new();
        eventoXml.LoadXml(eventoTexto);
        Certificado.SignXml(eventoXml, "evento", "infEvento", false, false);

        Schemas.NFe.PedidoEnvioEvento dados = new()
        {
            Lote = "000000000000001",
            Versao = "1.00"
        };
        XmlDocument dadosXml = new();
        dadosXml.LoadXml(dados.Serialize().RemoveW3CNamespaces());
        dadosXml.GetElementsByTagName("envEvento").Item(0).AppendChild(dadosXml.ImportNode(eventoXml.DocumentElement, true));

        request.nfeDadosMsg = dadosXml.DocumentElement;
        Schemas.NFe.RetornoEnvioEvento retorno = await ExecuteAsync<SoapClients.RecepcaoEvento4SoapClient, Schemas.NFe.RetornoEnvioEvento>(request, uf.ToString(), modelo.ToString(), ambiente.ToString());
        return (retorno, eventoXml);
    }


    /// <summary>
    /// Executa a chamada ao WebService de envio de eventos da RTC para uma NF-e
    /// </summary>
    /// <param name="cnpjCpf">CNPJ ou CPF do Autor do Evento</param>
    /// <param name="chave">Informar chave da NF-e</param>
    /// <param name="tpEvento">Código do Evento</param>
    /// <param name="evento">Conteúdo do evento (instância)</param>
    public async Task<Schemas.NFe.RetornoEnvioEvento> EnvioEventoRtcAsync(
        string cnpjCpf,
        string chave,
        Schemas.NFe.CodigoEvento tpEvento,
        Schemas.DFeBase.IbsCbsEventoBase evento,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao,
        string justificativa = null)
    {
        //! validações iniciais:
        if (chave?.Length != 44)
            throw new ArgumentException("A chave informada não é válida");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");

        //! montagem dos argumentos:
        var uf = ((Schemas.NFe.OrgaoIBGE)int.Parse(chave[..2]));
        var modelo = Enum.Parse<Schemas.NFe.ModeloDocumento>(chave[20..22]);


        //! execução
        var request = new Contracts.RecepcaoEvento4Request();

        Schemas.NFe.Evento evt = new()
        {
            InformacaoEvento = new()
            {
                Ambiente = ambiente,
                ChaveNFe = chave,
                CNPJ_CPF = cnpjCpf,
                PersonalidadeJuridica = cnpjCpf.IsValidCNPJ() ? Schemas.NFe.PersonalidadeJuridica.CNPJ : Schemas.NFe.PersonalidadeJuridica.CPF,
                EventoDetalhe = evento,
                EventoCodigo = tpEvento,
                EventoData = DateTime.Now,
                EventoNumeroSequencial = "1",
                Orgao = uf == Schemas.NFe.OrgaoIBGE.SefazNacional_AN ? Schemas.NFe.OrgaoIBGE.SefazNacional_SVCRS : uf,
                EventoVersao = "1.00",
            },
            Versao = "1.00"
        };



        //! valida no XSD antes de assinar e chamar o WebService
        var eventoTexto = ValidaXmlAntesDoEnvio(evt.Serialize().RemoveW3CNamespaces(), v => v.ForEvento());
        XmlDocument eventoXml = new();
        eventoXml.LoadXml(eventoTexto);
        Certificado.SignXml(eventoXml, "evento", "infEvento", false, false);

        Schemas.NFe.PedidoEnvioEvento dados = new()
        {
            Lote = "000000000000001",
            Versao = "1.00"
        };
        XmlDocument dadosXml = new();
        dadosXml.LoadXml(dados.Serialize().RemoveW3CNamespaces());
        dadosXml.GetElementsByTagName("envEvento").Item(0).AppendChild(dadosXml.ImportNode(eventoXml.DocumentElement, true));

        request.nfeDadosMsg = dadosXml.DocumentElement;
        return await ExecuteAsync<SoapClients.RecepcaoEvento4SoapClient, Schemas.NFe.RetornoEnvioEvento>(request, uf.ToString(), modelo.ToString(), ambiente.ToString()); ;
    }


    private static string ValidaXmlAntesDoEnvio(string xml, Func<Validators.XmlValidator, Validators.XmlValidator> perfil)
    {
        // ainda sem Signature: a assinatura é aplicada logo após a validação
        var validator = perfil(Validators.XmlValidator.Create()).AllowUnsigned();
        xml = validator.Normalize(xml);
        var resultado = validator.Validate(xml);
        if (!resultado.IsValid)
            throw new System.Xml.Schema.XmlSchemaValidationException($"XML fora do schema oficial; nada foi enviado ao WebService:{Environment.NewLine}{resultado}");
        return xml;
    }


    /// <summary>
    /// Efetua a inutilização de uma faixa de numeração de NF-e / NFC-e.
    /// </summary>
    /// <param name="cnpj">CNPJ do emitente</param>
    /// <param name="uf">UF do emitente</param>
    /// <param name="modelo">55 para NF-e ou 65 para NFC-e</param>
    /// <param name="serie">55 para NF-e ou 65 para NFC-e</param>
    /// <param name="ambiente">Produção ou Homologação</param>
    public async Task<Schemas.NFe.InutilizacaoRetorno> InutilizaAsync(
        string cnpj,
        Schemas.NFe.OrgaoIBGE uf,
        long[] numeracao,
        int serie,
        string justificativa,
        Schemas.NFe.ModeloDocumento modelo = Schemas.NFe.ModeloDocumento.NFe,
        Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Producao)
    {
        //! validações iniciais:
        if (numeracao.Length != 2)
            throw new ArgumentException("A faixa de numeração deve contém dois elementos, onde o primeiro corresponde ao número inicial e o último ao número final da faixa que deve ser inutilizada.");

        if (string.IsNullOrEmpty(justificativa))
            throw new ArgumentException("A justificativa é obrigatória para este serviço.");

        if (!ValidaCertificado())
            throw new ArgumentNullException("Certificado", "Nenhum certificado digital foi fornecido para a requisição.");


        //! Assinatura
        XmlDocument inutXml = new();
        inutXml.LoadXml(ValidaXmlAntesDoEnvio(new Schemas.NFe.InutilizacaoNFe()
        {
            versao = "4.00",
            InformacoesInutilizacao = new()
            {
                Ambiente = ambiente,
                cUF =  uf,   
                ano = DateTime.Now.Year % 100, // Tano: 2 dígitos
                CNPJ = cnpj,
                Modelo = modelo,
                serie = serie.ToString(System.Globalization.CultureInfo.InvariantCulture), // TSerie: sem zeros à esquerda
                NumeroNFInicial = numeracao[0],
                NumeroNFFinal = numeracao[1],
                Justificativa = justificativa,
                Id = $"ID{(int)uf}{DateTime.Now.Year % 100:00}{cnpj}{(int)modelo}{serie:000}{numeracao[0]:000000000}{numeracao[1]:000000000}"

            }
        }.Serialize().RemoveW3CNamespaces(), v => v.ForInutilizacao()));
        Certificado.SignXml(inutXml, "inutNFe", "infInut", false, false);


        //! execução:
        var request = new Contracts.nfeInutilizacaoRequest()
        {
            nfeDadosMsg = inutXml.DocumentElement
        };

        var result = await ExecuteAsync<SoapClients.NFeInutilizacaoSoapClient, Schemas.NFe.InutilizacaoRetorno>(request, uf.ToString(), modelo.ToString(), ambiente.ToString());
        return result;
    }

}
