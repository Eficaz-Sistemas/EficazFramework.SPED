using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Schema;

namespace EficazFramework.SPED.Validators;

/// <summary>
/// Pacotes de schemas oficiais da NF-e embutidos no assembly (<c>XSD/NFe/&lt;pacote&gt;/...</c>).
/// </summary>
public static class NFeSchemaPackages
{
    /// <summary>Leiaute NF-e/NFC-e 4.00 (PL 010i v1.02 - NT 2025.002 v1.60 e NT 2026.011).</summary>
    public const string Leiaute = "PL_010i_v1.02/NFe";

    /// <summary>Schemas dos eventos específicos (detEvento), inclusive eventos RTC (PL 010i v1.02).</summary>
    public const string EventosDetalhe = "PL_010i_v1.02/Evento";

    /// <summary>Envelope de eventos: envEvento, retEnvEvento e procEventoNFe.</summary>
    public const string EventoEnvelope = "PL_Evento_010d_v1.01";

    /// <summary>Inutilização, consulta situação 4.00 e retConsReciNFe (PL 010d, NT 2026.004).</summary>
    public const string Servicos = "PL_010d_NT2026.004";

    /// <summary>Consulta Cadastro v2.00.</summary>
    public const string ConsultaCadastro = "ConsultaCadastro_NT2026.004";

    /// <summary>Distribuição DF-e v1.04.</summary>
    public const string DistribuicaoDFe = "DistDFe_v1.04";

    /// <summary>Consulta GTIN v1.00.</summary>
    public const string ConsultaGtin = "ConsultaGTIN_v1.00";
}

/// <summary>
/// Pacotes de schemas oficiais da NFe-ABI (Alienação de Bens Imóveis) embutidos no assembly (<c>XSD/NFeABI/&lt;pacote&gt;/...</c>).
/// </summary>
public static class NFeABISchemaPackages
{
    /// <summary>Pacote completo PL NFeABI 1.00 v1.07 (NT 2026.001): leiaute, consultas, eventos e retornos.</summary>
    public const string Leiaute = "PL_NFeABI_1.00_v1.07";
}


/// <summary>
/// Pacotes de schemas oficiais da NFS-e Nacional embutidos no assembly (<c>XSD/NFSe/&lt;pacote&gt;/...</c>).
/// </summary>
public static class NFSeSchemaPackages
{
    /// <summary>Leiaute NFS-e Nacional 1.02 (NT 009 SE/CGNFS-e): DPS, NFSe, pedRegEvento, evento e CNC.</summary>
    public const string Leiaute = "PL_v1.02";
}
/// <summary>
/// Carrega, compila e mantém em cache os <see cref="XmlSchemaSet"/> a partir dos XSDs embutidos.
/// </summary>
internal static partial class XmlSchemaCatalog
{
    private const string Scheme = "embedded";
    internal const string Root = "XSD/NFe/";
    internal const string RootNfse = "XSD/NFSe/";
    internal const string RootAbi = "XSD/NFeABI/";

    private static readonly Assembly Asm = typeof(XmlSchemaCatalog).Assembly;
    private static readonly EmbeddedResolver Resolver = new();
    private static readonly ConcurrentDictionary<string, Lazy<XmlSchemaSet>> Cache = new();
    private static readonly Lazy<IReadOnlyDictionary<string, string>> DetalhesEvento = new(IndexarDetalhesEvento);

    /// <summary>
    /// Conjunto compilado com os arquivos informados do pacote (e, opcionalmente, um XSD adicional em texto).
    /// </summary>
    public static XmlSchemaSet Get(string key, string package, string[] files, string? extraXsd = null, string root = Root) =>
        Cache.GetOrAdd(key, _ => new Lazy<XmlSchemaSet>(() => Build(root, package, files, extraXsd))).Value;

    /// <summary>
    /// Conjunto de schemas do detEvento de um evento (ex.: <c>110111</c>), ou <c>null</c> se não houver XSD embutido.
    /// </summary>
    public static XmlSchemaSet? GetDetalheEvento(string tpEvento)
    {
        if (!DetalhesEvento.Value.TryGetValue(tpEvento, out var resource))
            return null;
        var idx = resource.LastIndexOf('/');
        var package = resource[Root.Length..idx];
        var file = resource[(idx + 1)..];
        return Get($"evt:{package}/{file}", package, [file]);
    }

    private static XmlSchemaSet Build(string root, string package, string[] files, string? extraXsd)
    {
        var set = new XmlSchemaSet { XmlResolver = Resolver };
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        foreach (var file in files)
        {
            var uri = $"{Scheme}:///{root}{package}/{file}";
            using var stream = Open($"{root}{package}/{file}");
            using var reader = XmlReader.Create(stream, settings, uri);
            set.Add(null, reader);
        }

        if (extraXsd is not null)
        {
            using var reader = XmlReader.Create(new StringReader(extraXsd), settings, $"{Scheme}:///{root}{package}/_extra.xsd");
            set.Add(null, reader);
        }

        set.Compile();
        return set;
    }

    // tpEvento da NFe-ABI -> XSD do detEvento (NT 2026.001)
    private static readonly Dictionary<string, string> DetalhesEventoAbi = new()
    {
        ["110111"] = "evCancNFeABI_v1.00.xsd",
        ["112310"] = "evPagParcelaNFeABI_v1.00.xsd",
        ["112320"] = "evDesfazimAlienacNFeABI_v1.00.xsd",
        ["211310"] = "evApropCredIndNFeABI_v1.00.xsd",
    };

    /// <summary>Nome do elemento filho de detEvento esperado para o tpEvento da NFe-ABI (ex.: <c>evCancNFeABI</c>), ou <c>null</c>.</summary>
    public static string? GetElementoDetalheEventoAbi(string tpEvento) =>
        DetalhesEventoAbi.TryGetValue(tpEvento, out var file) ? ElementosEventoAbi[file] : null;

    private static readonly Dictionary<string, string> ElementosEventoAbi = new()
    {
        ["evCancNFeABI_v1.00.xsd"] = "evCancNFeABI",
        ["evPagParcelaNFeABI_v1.00.xsd"] = "evPagParcelaNFeABI",
        ["evDesfazimAlienacNFeABI_v1.00.xsd"] = "evDesfazimAlienac",
        ["evApropCredIndNFeABI_v1.00.xsd"] = "evApropCredIndNFeABI",
    };

    /// <summary>Conjunto de schemas do detEvento de um evento da NFe-ABI, ou <c>null</c> se o tpEvento não existir.</summary>
    public static XmlSchemaSet? GetDetalheEventoAbi(string tpEvento) =>
        DetalhesEventoAbi.TryGetValue(tpEvento, out var file)
            ? Get($"evtabi:{file}", NFeABISchemaPackages.Leiaute, [file], root: RootAbi)
            : null;

    private static Stream Open(string resource) =>
        Asm.GetManifestResourceStream(resource)
        ?? throw new FileNotFoundException($"Schema embutido não encontrado: {resource}");

    // e110111_v1.00.xsd -> tpEvento 110111. Prioriza o PL mais recente (PL_010i) sobre pacotes individuais.
    private static IReadOnlyDictionary<string, string> IndexarDetalhesEvento()
    {
        var map = new Dictionary<string, string>();
        var nomes = Asm.GetManifestResourceNames()
            .Where(n => n.StartsWith(Root, StringComparison.Ordinal))
            .OrderBy(n => n.StartsWith($"{Root}{NFeSchemaPackages.EventosDetalhe}/", StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(n => n, StringComparer.Ordinal);
        foreach (var nome in nomes)
        {
            var m = EventoDetalheRegex().Match(nome);
            if (m.Success)
                map.TryAdd(m.Groups[1].Value, nome);
        }
        return map;
    }

    [GeneratedRegex(@"/e(\d{6})_v\d+\.\d+\.xsd$", RegexOptions.IgnoreCase)]
    private static partial Regex EventoDetalheRegex();

    /// <summary>Resolve includes/imports (<c>embedded:///</c>) a partir dos recursos do assembly.</summary>
    private sealed class EmbeddedResolver : XmlResolver
    {
        public override object? GetEntity(Uri absoluteUri, string? role, Type? ofObjectToReturn)
        {
            if (!string.Equals(absoluteUri.Scheme, Scheme, StringComparison.Ordinal))
                throw new XmlException($"Resolução externa não permitida: {absoluteUri}");
            return Open(Uri.UnescapeDataString(absoluteUri.AbsolutePath).TrimStart('/'));
        }
    }
}
