using System.Xml.Schema;

namespace EficazFramework.SPED.Schemas.NFe;

[Serializable()]
[XmlType(TypeName = "envEvento", Namespace = "http://www.portalfiscal.inf.br/nfe")]
[XmlRoot(Namespace = "http://www.portalfiscal.inf.br/nfe", IsNullable = true)]
public partial class PedidoEnvioEvento
{

    private static XmlSerializer sSerializer;

    /// <summary>
    /// ATENÇÃO:
    /// Identificador de controle do Lote de Envio do Evento.
    /// Número sequencial autoincremental único para identificação do Lote. A responsabilidade de gerar e controlar o
    /// identificador é exclusiva do autor do evento. O Web Service não faz qualquer uso ou controle deste identificador.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("idLote")]
    public string Lote { get; set; }


    /// <summary>
    /// Máximo de eventos suportados por Lote: 20;
    /// Cada evento deve ser assinado digitalmente na tag 'infEvento'.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("evento")]
    public List<Evento> Eventos { get; set; }

    [XmlAttribute(AttributeName = "versao")]
    public string Versao { get; set; }  

    private static XmlSerializer Serializer
    {
        get
        {
            sSerializer ??= new XmlSerializer(typeof(PedidoEnvioEvento));
            return sSerializer;
        }
    }


    /// <summary>
    /// Serializes current TEnvEvento object into an XML document
    /// </summary>
    /// <returns>string XML value</returns>
    public virtual string Serialize()
    {
        System.IO.StreamReader streamReader = null;
        System.IO.MemoryStream memoryStream = null;
        try
        {
            memoryStream = new System.IO.MemoryStream();
            Serializer.Serialize(memoryStream, this);
            memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
            streamReader = new System.IO.StreamReader(memoryStream);
            return streamReader.ReadToEnd();
        }
        finally
        {
            streamReader?.Dispose();
            memoryStream?.Dispose();
        }
    }

    /// <summary>
    /// Semelhante À Function Serialize, porém já retorna o resultado
    /// em uma instância de XmlDocument, agilizando o processo de assinatura
    /// digital dos eventos.
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public virtual XmlDocument SerializeToXMLDocument()
    {
        string str = Serialize();
        if (!string.IsNullOrEmpty(str) | string.IsNullOrWhiteSpace(str))
        {
            var doc = new XmlDocument();
            doc.LoadXml(str);
            return doc;
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Deserializes workflow markup into an TEnvEvento object
    /// </summary>
    /// <param name="xml">string workflow markup to deserialize</param>
    /// <param name="obj">Output TEnvEvento object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanDeserialize(string xml, ref PedidoEnvioEvento obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = Deserialize(xml);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanDeserialize(string xml, ref PedidoEnvioEvento obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static PedidoEnvioEvento Deserialize(string xml)
    {
        System.IO.StringReader stringReader = null;
        try
        {
            stringReader = new System.IO.StringReader(xml);
            return (PedidoEnvioEvento)Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader));
        }
        finally
        {
            stringReader?.Dispose();
        }
    }

    public static PedidoEnvioEvento Deserialize(System.IO.Stream s) =>
        (PedidoEnvioEvento)Serializer.Deserialize(s);

    /// <summary>
    /// Serializes current TNfeProc object into file
    /// </summary>
    /// <param name="target">target stream of outupt xml file</param>
    /// <param name="exception">output Exception value if failed</param>
    /// <returns>true if can serialize and save into file; otherwise, false</returns>
    public virtual bool CanSaveTo(System.IO.Stream target, ref Exception exception)
    {
        exception = null;
        try
        {
            SaveTo(target);
            return true;
        }
        catch (Exception e)
        {
            exception = e;
            return false;
        }
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            streamWriter.WriteLine(xmlString);
            streamWriter.Flush();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            await streamWriter.WriteLineAsync(xmlString);
            await streamWriter.FlushAsync();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }


    /// <summary>
    /// Deserializes xml markup from file into an TEnvEvento object
    /// </summary>
    /// <param name="source">target stream of outupt xml file</param>
    /// <param name="obj">Output TEnvEvento object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanLoadFrom(System.IO.Stream source, ref PedidoEnvioEvento obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = LoadFrom(source, false);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanLoadFrom(System.IO.Stream source, ref PedidoEnvioEvento obj)
    {
        Exception exception = null;
        return CanLoadFrom(source, ref obj, ref exception);
    }

    public static PedidoEnvioEvento LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        // Dim file As System.IO.FileStream = Nothing
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            // file = New System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read)
            sr = new System.IO.StreamReader(source);
            string xmlString = sr.ReadToEnd();
            // sr.Close()
            // file.Close()
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }

    public static async Task<PedidoEnvioEvento> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            string xmlString = await sr.ReadToEndAsync();
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }
}

[Serializable()]
[XmlType(TypeName = "evento", Namespace = "http://www.portalfiscal.inf.br/nfe")]
[XmlRoot(Namespace = "http://www.portalfiscal.inf.br/nfe", IsNullable = true)]
public partial class Evento
{
    private string versaoField;
    private static XmlSerializer sSerializer;


    [XmlElement("infEvento")]
    public InformacaoEvento InformacaoEvento { get; set; }

    [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public SignatureType Signature { get; set; }

    [XmlAttribute(AttributeName = "versao")]
    public string Versao
    {
        get => versaoField;
        set
        {
            if (versaoField is null || versaoField.Equals(value) != true)
            {
                versaoField = value;
                OnPropertyChanged(nameof(Versao));
                if (InformacaoEvento is not null)
                    InformacaoEvento.EventoVersao = value;
            }
        }
    }


    public virtual void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public event PropertyChangedEventHandler PropertyChanged;


    private static XmlSerializer Serializer
    {
        get
        {
            sSerializer ??= new XmlSerializer(typeof(Evento));
            return sSerializer;
        }
    }


    /// <summary>
    /// Serializes current TEnvEvento object into an XML document
    /// </summary>
    /// <returns>string XML value</returns>
    public virtual string Serialize()
    {
        System.IO.StreamReader streamReader = null;
        System.IO.MemoryStream memoryStream = null;
        try
        {
            memoryStream = new System.IO.MemoryStream();
            Serializer.Serialize(memoryStream, this);
            memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
            streamReader = new System.IO.StreamReader(memoryStream);
            return streamReader.ReadToEnd();
        }
        finally
        {
            streamReader?.Dispose();
            memoryStream?.Dispose();
        }
    }

    /// <summary>
    /// Semelhante À Function Serialize, porém já retorna o resultado
    /// em uma instância de XmlDocument, agilizando o processo de assinatura
    /// digital dos eventos.
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public virtual XmlDocument SerializeToXMLDocument()
    {
        string str = Serialize();
        if (!string.IsNullOrEmpty(str) | string.IsNullOrWhiteSpace(str))
        {
            var doc = new XmlDocument();
            doc.LoadXml(str);
            return doc;
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Deserializes workflow markup into an TEnvEvento object
    /// </summary>
    /// <param name="xml">string workflow markup to deserialize</param>
    /// <param name="obj">Output TEnvEvento object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanDeserialize(string xml, ref Evento obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = Deserialize(xml);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanDeserialize(string xml, ref Evento obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static Evento Deserialize(string xml)
    {
        System.IO.StringReader stringReader = null;
        try
        {
            stringReader = new System.IO.StringReader(xml);
            return (Evento)Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader));
        }
        finally
        {
            stringReader?.Dispose();
        }
    }

    public static Evento Deserialize(System.IO.Stream s) =>
        (Evento)Serializer.Deserialize(s);

    /// <summary>
    /// Serializes current TNfeProc object into file
    /// </summary>
    /// <param name="target">target stream of outupt xml file</param>
    /// <param name="exception">output Exception value if failed</param>
    /// <returns>true if can serialize and save into file; otherwise, false</returns>
    public virtual bool CanSaveTo(System.IO.Stream target, ref Exception exception)
    {
        exception = null;
        try
        {
            SaveTo(target);
            return true;
        }
        catch (Exception e)
        {
            exception = e;
            return false;
        }
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            streamWriter.WriteLine(xmlString);
            streamWriter.Flush();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            await streamWriter.WriteLineAsync(xmlString);
            await streamWriter.FlushAsync();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }


    /// <summary>
    /// Deserializes xml markup from file into an TEnvEvento object
    /// </summary>
    /// <param name="source">target stream of outupt xml file</param>
    /// <param name="obj">Output TEnvEvento object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanLoadFrom(System.IO.Stream source, ref Evento obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = LoadFrom(source, false);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanLoadFrom(System.IO.Stream source, ref Evento obj)
    {
        Exception exception = null;
        return CanLoadFrom(source, ref obj, ref exception);
    }

    public static Evento LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        // Dim file As System.IO.FileStream = Nothing
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            // file = New System.IO.FileStream(fileName, FileMode.Open, FileAccess.Read)
            sr = new System.IO.StreamReader(source);
            string xmlString = sr.ReadToEnd();
            // sr.Close()
            // file.Close()
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }

    public static async Task<Evento> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            string xmlString = await sr.ReadToEndAsync();
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }
}

public partial class InformacaoEvento : IXmlSerializable

{
    private string chNFeField;
    private CodigoEvento tpEventoField;
    private string nSeqEventoField;

    [XmlElement("cOrgao")]
    public OrgaoIBGE Orgao { get; set; }

    [XmlElement("tpAmb")]
    public Ambiente Ambiente { get; set; }

    [XmlElement("CNPJ", typeof(string))]
    [XmlElement("CPF", typeof(string))]
    [XmlChoiceIdentifier("PersonalidadeJuridica")]
    public string CNPJ_CPF { get; set; }

    [XmlIgnore()]
    public PersonalidadeJuridica PersonalidadeJuridica { get; set; }

    [XmlElement("chNFe")]
    public string ChaveNFe
    {
        get => chNFeField;
        set
        {
            if (chNFeField is null || chNFeField.Equals(value) != true)
            {
                chNFeField = value;
                Regenerate_ID();
            }
        }
    }

    [XmlIgnore]
    public DateTime? EventoData { get; set; }

    [XmlElement("dhEvento")]
    public string EventoDataString
    {
        get
        {
            if (EventoData.HasValue == true)
            {
                return DfeFormat.DataHoraComFuso(EventoData);
            }
            else
            {
                return DfeFormat.DataHoraComFuso(DateTime.Now);
            }
        }
        set => EventoData = DateTime.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
    }

    [XmlElement("tpEvento")]
    public CodigoEvento EventoCodigo
    {
        get => tpEventoField;
        set
        {
            tpEventoField = value;
            //EventoTipoChoice = value switch
            //{
            //    CodigoEvento.Correcao => [TipoEventoChoice.ev110110],
            //    CodigoEvento.Cancelamento => [TipoEventoChoice.ev110111],
            //    CodigoEvento.EfetivoPgLiberacaoCredPresAdq => [TipoEventoChoice.ev112110],
            //    CodigoEvento.ImportacaoALCZFMNaoConvertidaIsencao => [TipoEventoChoice.ev112120],
            //    CodigoEvento.PerecimentoPerdaRouboFurtoTransporteFornecedor => [TipoEventoChoice.ev112130],
            //    CodigoEvento.FornecimentoNaoRealizadoPagamentoAntecipado => [TipoEventoChoice.ev112140],
            //    CodigoEvento.AtualizacaoDataPrevisaoEntrega => [TipoEventoChoice.ev112150],
            //    CodigoEvento.SolicitacaoApropriacaoCreditoPresumido => [TipoEventoChoice.ev211110],
            //    CodigoEvento.DestinacaoItemConsumoPessoal => [TipoEventoChoice.ev211120],
            //    CodigoEvento.PerecimentoPerdaRouboFurtoTransporteAdquirente => [TipoEventoChoice.ev211124],
            //    CodigoEvento.AceiteDebitoApuracaoNotaCredito => [TipoEventoChoice.ev211128],
            //    CodigoEvento.ImobilizacaoItem => [TipoEventoChoice.ev211130],
            //    CodigoEvento.SolicitacaoApropriacaoCreditoCombustivel => [TipoEventoChoice.ev211140],
            //    CodigoEvento.SolicitacaoApropriacaoCreditoBensServicosAtividadeAdquirente => [TipoEventoChoice.ev211150],
            //    CodigoEvento.ManifestacaoTransferenciaCreditoIBSSucessao => [TipoEventoChoice.ev212110],
            //    CodigoEvento.ManifestacaoTransferenciaCreditoCBSSucessao => [TipoEventoChoice.ev212120],
            //    CodigoEvento.ManifestacaoFiscoTransferenciaCreditoIBSSucessao => [TipoEventoChoice.ev412120],
            //    CodigoEvento.ManifestacaoFiscoTransferenciaCreditoCBSSucessao => [TipoEventoChoice.ev412130],
            //    _ => [TipoEventoChoice.DetalheEventoNaoMapeado]
            //};
        }
    }

    /// <summary>
    /// Sequencial do evento. INFORMAR 1.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement("nSeqEvento")]
    public string EventoNumeroSequencial
    {
        get => nSeqEventoField;
        set
        {
            if (nSeqEventoField is null || nSeqEventoField.Equals(value) != true)
            {
                nSeqEventoField = value;
                Regenerate_ID();
            }
        }
    }

    [XmlElement("verEvento")]
    public string EventoVersao { get; set; } = "1.00";

    [XmlAnyElement("detEvento")]
    public XmlElement? EventoDetalheXml { get; set; }

    [XmlIgnore]
    public DetalheEvento? EventoDetalhe { get; set; }


    /// <summary>
    /// Identificador da TAG a ser assinada.
    /// A regra de formação do ID é:
    /// "ID" + tpEvento + chave da NFe + nSeqEvento.
    /// É gerado automaticamente.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlAttribute(DataType = "ID")]
    public string Id { get; set; } = "";


    public void Regenerate_ID()
    {
        var buider = new System.Text.StringBuilder();
        buider.Append("ID");
        buider.Append((int)EventoCodigo);

        if (!string.IsNullOrEmpty(ChaveNFe) | string.IsNullOrWhiteSpace(ChaveNFe))
            buider.Append(ChaveNFe);

        buider.Append("01");
        Id = buider.ToString();
    }

    // ---------------- IXmlSerializable ----------------
    private const string Ns = "http://www.portalfiscal.inf.br/nfe";

    public XmlSchema? GetSchema() => null;

    public void WriteXml(XmlWriter writer)
    {
        // escrever atributo Id no elemento infEvento
        if (!string.IsNullOrEmpty(Id))
            writer.WriteAttributeString("Id", Id);

        // cOrgao
        writer.WriteElementString("cOrgao", Ns, ((int)Orgao).ToString());

        // tpAmb
        writer.WriteElementString("tpAmb", Ns, ((int)Ambiente).ToString());

        // CNPJ ou CPF conforme PersonalidadeJuridica
        if (!string.IsNullOrEmpty(CNPJ_CPF))
        {
            if (PersonalidadeJuridica == PersonalidadeJuridica.CNPJ)
                writer.WriteElementString("CNPJ", Ns, CNPJ_CPF);
            else
                writer.WriteElementString("CPF", Ns, CNPJ_CPF);
        }

        // chNFe
        if (!string.IsNullOrEmpty(ChaveNFe))
            writer.WriteElementString("chNFe", Ns, ChaveNFe);

        // dhEvento
        writer.WriteElementString("dhEvento", Ns, EventoDataString);

        // tpEvento
        writer.WriteElementString("tpEvento", Ns, ((int)EventoCodigo).ToString());

        // nSeqEvento
        writer.WriteElementString("nSeqEvento", Ns, EventoNumeroSequencial);

        // verEvento
        writer.WriteElementString("verEvento", Ns, EventoVersao);

        // detEvento: se temos objeto forte, serializa-o forçando root "detEvento"
        if (EventoDetalhe != null)
        {
            var root = new XmlRootAttribute("detEvento") { Namespace = Ns };
            var ser = new XmlSerializer(EventoDetalhe.GetType(), root);

            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, Ns); // namespace padrão; NÃO adicionar xsi

            // serializa diretamente no writer
            ser.Serialize(writer, EventoDetalhe, ns);
        }
        else if (EventoDetalheXml != null)
        {
            // se já temos XmlElement pronto, escreve-o
            EventoDetalheXml.WriteTo(writer);
        }
    }

    public void ReadXml(XmlReader reader)
    {
        // reader está posicionado em <infEvento ...>
        // ler atributo Id
        if (reader.MoveToAttribute("Id"))
        {
            Id = reader.Value;
        }
        reader.MoveToElement();

        if (reader.IsEmptyElement)
        {
            reader.ReadStartElement(); // sai do infEvento vazio
            return;
        }

        reader.ReadStartElement(); // entra em infEvento

        while (reader.NodeType == XmlNodeType.Whitespace) reader.Read();

        // ler elementos filhos na ordem que aparecerem
        while (reader.NodeType == XmlNodeType.Element)
        {
            var local = reader.LocalName;
            switch (local)
            {
                case "cOrgao":
                    var org = reader.ReadElementContentAsString();
                    if (int.TryParse(org, out var orgInt))
                        Orgao = (OrgaoIBGE)orgInt;
                    break;

                case "tpAmb":
                    var amb = reader.ReadElementContentAsString();
                    if (int.TryParse(amb, out var ambInt))
                        Ambiente = (Ambiente)ambInt;
                    break;

                case "CNPJ":
                    CNPJ_CPF = reader.ReadElementContentAsString();
                    PersonalidadeJuridica = PersonalidadeJuridica.CNPJ;
                    break;

                case "CPF":
                    CNPJ_CPF = reader.ReadElementContentAsString();
                    PersonalidadeJuridica = PersonalidadeJuridica.CPF;
                    break;

                case "chNFe":
                    ChaveNFe = reader.ReadElementContentAsString();
                    break;

                case "dhEvento":
                    EventoDataString = reader.ReadElementContentAsString();
                    break;

                case "tpEvento":
                    var tp = reader.ReadElementContentAsString();
                    if (int.TryParse(tp, out var tpInt))
                        EventoCodigo = (CodigoEvento)tpInt;
                    break;

                case "nSeqEvento":
                    EventoNumeroSequencial = reader.ReadElementContentAsString();
                    break;

                case "verEvento":
                    EventoVersao = reader.ReadElementContentAsString();
                    break;

                case "detEvento":
                    // capturar o XmlElement bruto
                    var doc = new XmlDocument();
                    var subtree = reader.ReadSubtree();
                    subtree.MoveToContent();
                    doc.Load(subtree);
                    EventoDetalheXml = doc.DocumentElement;
                    if (EventoDetalheXml is null)
                        break;

                    // desserializar para tipo concreto baseado em tpEvento
                    var targetType = MapCodigoParaTipo(EventoCodigo) ?? typeof(DetalheEvento);
                    var root = new XmlRootAttribute("detEvento") { Namespace = Ns };
                    var ser = new XmlSerializer(targetType, root);
                    using (var nodeReader = new XmlNodeReader(EventoDetalheXml!))
                    {
                        EventoDetalhe = (DetalheEvento?)ser.Deserialize(nodeReader);
                    }

                    // posiciona reader após o end element detEvento
                    reader.ReadEndElement();
                    break;

                default:
                    // pular elementos desconhecidos
                    reader.Skip();
                    break;
            }

            while (reader.NodeType == XmlNodeType.Whitespace) reader.Read();
        }

        // sair do infEvento
        if (reader.NodeType == XmlNodeType.EndElement)
            reader.ReadEndElement();
    }

    // Mapeie todos os CodigoEvento para os tipos concretos correspondentes
    private static Type? MapCodigoParaTipo(CodigoEvento codigo)
    {
        return codigo switch
        {
            CodigoEvento.Correcao => typeof(ev110110),
            CodigoEvento.Cancelamento => typeof(ev110111),
            CodigoEvento.EfetivoPgLiberacaoCredPresAdq => typeof(ev112110),
            CodigoEvento.ImportacaoALCZFMNaoConvertidaIsencao => typeof(ev112120),
            CodigoEvento.PerecimentoPerdaRouboFurtoTransporteFornecedor => typeof(ev112130),
            CodigoEvento.FornecimentoNaoRealizadoPagamentoAntecipado => typeof(ev112140),
            CodigoEvento.AtualizacaoDataPrevisaoEntrega => typeof(ev112150),
            CodigoEvento.SolicitacaoApropriacaoCreditoPresumido => typeof(ev211110),
#pragma warning disable CS0618 // leitura de XML anterior à eliminação do evento
            CodigoEvento.DestinacaoItemConsumoPessoal => typeof(ev211120),
#pragma warning restore CS0618
            CodigoEvento.PerecimentoPerdaRouboFurtoTransporteAdquirente => typeof(ev211124),
            CodigoEvento.AceiteDebitoApuracaoNotaCredito => typeof(ev211128),
            CodigoEvento.ImobilizacaoItem => typeof(ev211130),
            CodigoEvento.SolicitacaoApropriacaoCreditoCombustivel => typeof(ev211140),
            CodigoEvento.SolicitacaoApropriacaoCreditoBensServicosAtividadeAdquirente => typeof(ev211150),
            CodigoEvento.ManifestacaoTransferenciaCreditoIBSSucessao => typeof(ev212110),
            CodigoEvento.ManifestacaoTransferenciaCreditoCBSSucessao => typeof(ev212120),
            CodigoEvento.ManifestacaoFiscoTransferenciaCreditoIBSSucessao => typeof(ev412120),
            CodigoEvento.ManifestacaoFiscoTransferenciaCreditoCBSSucessao => typeof(ev412130),
            _ => typeof(DetalheEventoNaoMapeado)
        };
    }


}


// # Retorno #

[Serializable()]
[XmlType(TypeName = "retEnvEvento", Namespace = "http://www.portalfiscal.inf.br/nfe")]
[XmlRoot(Namespace = "http://www.portalfiscal.inf.br/nfe", IsNullable = true)]
public partial class RetornoEnvioEvento : IXmlSpedDocument
{
    private static XmlSerializer sSerializer;

    [XmlElement("idLote")]
    public string Lote { get; set; }

    [XmlElement("tpAmb")]
    public Ambiente Ambiente { get; set; }

    [XmlElement("verAplic")]
    public string VersaoAplicativo { get; set; }

    [XmlElement("cOrgao")]
    public OrgaoIBGE Orgao { get; set; }

    [XmlElement("cStat")]
    public string RespostaCodigo { get; set; }

    [XmlElement("xMotivo")]
    public string RespostaDescricao { get; set; }

    [XmlElement("retEvento")]
    public List<EventoRetorno> ResultadoEventos { get; set; }

    [XmlAttribute(AttributeName = "versao")]
    public string Versao { get; set; }

    private static XmlSerializer Serializer
    {
        get
        {
            sSerializer ??= new XmlSerializer(typeof(RetornoEnvioEvento));
            return sSerializer;
        }
    }

    public XmlDocumentType DocumentType => XmlDocumentType.NFeRetEvent;

    public DateTime? DataEmissao => ResultadoEventos.FirstOrDefault()?.InformacaoEventoRetorno.EventoDataRegistro;

    public string Chave => ResultadoEventos.FirstOrDefault()?.InformacaoEventoRetorno.ChaveNFe;

    public override string ToString()
    {
        var b = new System.Text.StringBuilder();
        foreach (EventoRetorno ev in ResultadoEventos)
            b.AppendLine(ev.InformacaoEventoRetorno.ToString());
        return b.ToString();
    }


    /// <summary>
    /// Serializes current TEnvEvento object into an XML document
    /// </summary>
    /// <returns>string XML value</returns>
    public virtual string Serialize()
    {
        System.IO.StreamReader streamReader = null;
        System.IO.MemoryStream memoryStream = null;
        try
        {
            memoryStream = new System.IO.MemoryStream();
            Serializer.Serialize(memoryStream, this);
            memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
            streamReader = new System.IO.StreamReader(memoryStream);
            return streamReader.ReadToEnd();
        }
        finally
        {
            streamReader?.Dispose();

            memoryStream?.Dispose();
        }
    }

    /// <summary>
    /// Semelhante À Function Serialize, porém já retorna o resultado
    /// em uma instância de XmlDocument, agilizando o processo de assinatura
    /// digital dos eventos.
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public virtual XDocument SerializeToXMLDocument()
    {
        string str = Serialize();
        if (!string.IsNullOrEmpty(str) | string.IsNullOrWhiteSpace(str))
        {
            var doc = XDocument.Load(Serialize());
            return doc;
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Deserializes workflow markup into an TEnvEvento object
    /// </summary>
    /// <param name="xml">string workflow markup to deserialize</param>
    /// <param name="obj">Output TEnvEvento object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanDeserialize(string xml, ref RetornoEnvioEvento obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = Deserialize(xml);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanDeserialize(string xml, ref RetornoEnvioEvento obj)
    {
        Exception exception = null;
        return CanDeserialize(xml, ref obj, ref exception);
    }

    public static RetornoEnvioEvento Deserialize(string xml)
    {
        System.IO.StringReader stringReader = null;
        try
        {
            stringReader = new System.IO.StringReader(xml);
            return (RetornoEnvioEvento)Serializer.Deserialize(System.Xml.XmlReader.Create(stringReader));
        }
        finally
        {
            stringReader?.Dispose();
        }
    }

    public static RetornoEnvioEvento Deserialize(System.IO.Stream s) =>
        (RetornoEnvioEvento)Serializer.Deserialize(s);

    /// <summary>
    /// Serializes current TNfeProc object into file
    /// </summary>
    /// <param name="target">target stream of outupt xml file</param>
    /// <param name="exception">output Exception value if failed</param>
    /// <returns>true if can serialize and save into file; otherwise, false</returns>
    public virtual bool CanSaveTo(System.IO.Stream target, ref Exception exception)
    {
        exception = null;
        try
        {
            SaveTo(target);
            return true;
        }
        catch (Exception e)
        {
            exception = e;
            return false;
        }
    }

    public virtual void SaveTo(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            streamWriter.WriteLine(xmlString);
            streamWriter.Flush();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }

    public virtual async Task SaveToAsync(System.IO.Stream target)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        var streamWriter = new System.IO.StreamWriter(target);
        try
        {
            string xmlString = Serialize();
            await streamWriter.WriteLineAsync(xmlString);
            await streamWriter.FlushAsync();
        }
        finally
        {
            streamWriter?.Dispose();
        }
    }


    /// <summary>
    /// Deserializes xml markup from file into an TEnvEvento object
    /// </summary>
    /// <param name="source">target stream of outupt xml file</param>
    /// <param name="obj">Output TEnvEvento object</param>
    /// <param name="exception">output Exception value if deserialize failed</param>
    /// <returns>true if this XmlSerializer can deserialize the object; otherwise, false</returns>
    public static bool CanLoadFrom(System.IO.Stream source, ref RetornoEnvioEvento obj, ref Exception exception)
    {
        exception = null;
        obj = default;
        try
        {
            obj = LoadFrom(source, false);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }

    public static bool CanLoadFrom(System.IO.Stream source, ref RetornoEnvioEvento obj)
    {
        Exception exception = null;
        return CanLoadFrom(source, ref obj, ref exception);
    }

    public static RetornoEnvioEvento LoadFrom(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            string xmlString = sr.ReadToEnd();
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }

    public static async Task<RetornoEnvioEvento> LoadFromAsync(System.IO.Stream source, bool close_stream = true)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        System.IO.StreamReader sr = null;
        try
        {
            sr = new System.IO.StreamReader(source);
            string xmlString = await sr.ReadToEndAsync();
            return Deserialize(xmlString);
        }
        finally
        {
            if (sr != null & close_stream == true)
            {
                sr.Dispose();
            }
        }
    }
}

public partial class EventoRetorno
{
    [XmlElement("infEvento")]
    public InformacaoEventoRetorno InformacaoEventoRetorno { get; set; }

    /// <summary>
    /// Assinatura digital do documento XML. Deverá ser aplicada no elemento infEvento.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public SignatureType Signature { get; set; }

    [XmlAttribute(AttributeName = "versao")]
    public string Versao { get; set; }

    public override string ToString() =>
        InformacaoEventoRetorno.ToString();
}

public partial class InformacaoEventoRetorno
{
    private DateTime? dhRegEventoField;

    [XmlElement("tpAmb")]
    public Ambiente Ambiente { get; set; }

    [XmlElement("verAplic")]
    public string VersaoAplicativo { get; set; }

    [XmlElement("cOrgao")]
    public OrgaoIBGE Orgao { get; set; }

    [XmlElement("cStat")]
    public string RespostaCodigo { get; set; }

    [XmlElement("xMotivo")]
    public string RespostaDescricao { get; set; }

    [XmlElement("chNFe")]
    public string ChaveNFe { get; set; }

    [XmlElement("tpEvento")]
    public CodigoEvento EventoCodigo { get; set; }

    [XmlElement("nSeqEvento")]
    public string EventoNumeroSequencial { get; set; }

    [XmlIgnore()]
    public DateTime? EventoDataRegistro { get; set; }

    [XmlElement("dhRegEvento")]
    public string EventoDataRegistro_XML
    {
        get => DfeFormat.DataHoraComFuso(dhRegEventoField);
        set
        {
            var result = default(DateTime);
            if (dhRegEventoField is null || DateTime.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out result) || dhRegEventoField.Equals(value) != true)
            {
                dhRegEventoField = result;
            }
        }
    }

    [XmlElement("nProt")]
    public string Protocolo { get; set; }

    [XmlAttribute(DataType = "ID")]
    public string Id { get; set; }


    public override string ToString()
    {
        var b = new System.Text.StringBuilder();
        b.AppendLine("NF-e: " + ChaveNFe);
        b.Append("Resultado: ");
        b.Append(RespostaCodigo);
        b.Append(" - ");
        b.Append(RespostaDescricao);
        return b.ToString();
    }

    public void Regenerate_ID()
    {
        var buider = new System.Text.StringBuilder();
        buider.Append("ID");
        buider.Append((int)EventoCodigo);
        if (!string.IsNullOrEmpty(ChaveNFe) | string.IsNullOrWhiteSpace(ChaveNFe))
        {
            buider.Append(ChaveNFe);
        }
        buider.Append("01");
        Id = buider.ToString();
    }
}

public enum TipoEventoChoice
{
    ev110110,
    ev110111, 
    ev112110,
    ev112120,
    ev112130,
    ev112140,
    ev112150,
    ev211110,
    ev211120,
    ev211124,
    ev211128,
    ev211130,
    ev211140,
    ev211150,
    ev212110,
    ev212120,
    ev412120,
    ev412130,
    DetalheEventoNaoMapeado
}
