using System.Runtime.CompilerServices;
using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Schema;

namespace EficazFramework.SPED.Validators;

/// <summary>
/// Ajusta um XML gerado pelas classes do pacote para o que o XSD exige: ordem dos elementos (<c>xs:sequence</c>),
/// remoção de elementos vazios/<c>xsi:nil</c> e de elementos não declarados no schema, decimais com a escala do
/// tipo (ex.: <c>TDec_1302</c> = 2 casas) e quebras de linha/tabulação em textos.
/// </summary>
internal static partial class XmlNormalizer
{
    private sealed class TipoComplexo
    {
        public Dictionary<XName, (XmlSchemaElement Decl, int Indice)> Filhos = [];
        public bool TemAny;
        public bool NaoOrdenar;
    }

    private static readonly ConditionalWeakTable<XmlSchemaComplexType, TipoComplexo> CacheTipos = new();
    private static readonly ConcurrentDictionary<XmlSchemaType, (int Min, int Max)?> CacheDecimais = new();

    public static void Normalizar(XDocument doc, XmlSchemaSet schemas)
    {
        var raiz = doc.Root;
        if (raiz is null)
            return;
        if (schemas.GlobalElements[new XmlQualifiedName(raiz.Name.LocalName, raiz.Name.NamespaceName)] is not XmlSchemaElement decl)
            return;
        Normalizar(raiz, decl);
    }

    private static void Normalizar(XElement el, XmlSchemaElement decl)
    {
        var tipo = decl.ElementSchemaType;
        if (tipo is XmlSchemaComplexType ct && ct.ContentType is XmlSchemaContentType.ElementOnly or XmlSchemaContentType.Mixed or XmlSchemaContentType.Empty)
        {
            var info = ObterTipo(ct);
            if (ct.ContentType != XmlSchemaContentType.Mixed)
            {
                foreach (var filho in el.Elements().ToList())
                {
                    if (filho.Name.Namespace.NamespaceName == "http://www.w3.org/2000/09/xmldsig#")
                        continue;
                    if (!info.Filhos.ContainsKey(filho.Name) && !info.TemAny)
                        filho.Remove();
                }
            }

            foreach (var filho in el.Elements().ToList())
            {
                if (info.Filhos.TryGetValue(filho.Name, out var d))
                    Normalizar(filho, d.Decl);
            }

            if (!info.NaoOrdenar)
            {
                var elementos = el.Elements().ToList();
                var ordenados = elementos
                    .Select((e, i) => (e, i))
                    .OrderBy(x => info.Filhos.TryGetValue(x.e.Name, out var d) ? d.Indice : int.MaxValue)
                    .ThenBy(x => x.i)
                    .Select(x => x.e)
                    .ToList();
                if (!elementos.SequenceEqual(ordenados))
                {
                    foreach (var e in elementos)
                        e.Remove();
                    foreach (var e in ordenados)
                        el.Add(e);
                }
            }

            RemoverVazios(el, info);
        }
        else if (tipo is XmlSchemaSimpleType st)
        {
            NormalizarTexto(el, st);
        }
    }

    private static void RemoverVazios(XElement el, TipoComplexo info)
    {
        foreach (var filho in el.Elements().ToList())
        {
            if (!info.Filhos.TryGetValue(filho.Name, out var d))
                continue;
            var nil = filho.Attribute(XName.Get("nil", "http://www.w3.org/2001/XMLSchema-instance"));
            var semConteudo = !filho.HasElements && string.IsNullOrEmpty(filho.Value) && !filho.Attributes().Any(a => !a.IsNamespaceDeclaration && a != nil);
            if ((nil is not null || semConteudo) && d.Decl.MinOccurs == 0)
                filho.Remove();
            else if (nil is not null)
                nil.Remove();
        }
    }

    private static void NormalizarTexto(XElement el, XmlSchemaSimpleType st)
    {
        if (el.HasElements)
            return;
        var texto = el.Value;
        if (string.IsNullOrEmpty(texto))
            return;

        if (EnumeracaoNumerica(st, texto) is { } valorEnum)
        {
            el.Value = valorEnum;
            return;
        }

        var casas = CasasDecimais(st);
        if (casas is { } c && DecimalRegex().IsMatch(texto.Trim()) &&
            decimal.TryParse(texto.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var valor))
        {
            el.Value = EficazFramework.SPED.Schemas.DfeFormat.Decimal(valor, c.Min, c.Max)!;
            return;
        }

        if (texto.IndexOfAny(['\r', '\n', '\t']) >= 0 && st.Datatype?.TypeCode == XmlTypeCode.String)
            el.Value = EspacosRegex().Replace(texto, " ").Trim();
    }

    // tipo com enumeração de números (ex.: pICMSInter = 4.00|7.00|12.00): casa o valor numericamente
    private static string? EnumeracaoNumerica(XmlSchemaSimpleType st, string texto)
    {
        for (var x = st; x is not null; x = x.BaseXmlSchemaType as XmlSchemaSimpleType)
        {
            if (x.Content is not XmlSchemaSimpleTypeRestriction r)
                continue;
            var valores = r.Facets.OfType<XmlSchemaEnumerationFacet>().Select(f => f.Value!).ToList();
            if (valores.Count == 0)
                continue;
            if (valores.Contains(texto.Trim()) || !decimal.TryParse(texto.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
                return null;
            return valores.FirstOrDefault(s => decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var e) && e == v);
        }
        return null;
    }

    // escala (mín., máx.) quando o tipo é um decimal declarado por padrão (TDec_*), senão null
    private static (int Min, int Max)? CasasDecimais(XmlSchemaType tipo) =>
        CacheDecimais.GetOrAdd(tipo, t =>
        {
            var fracoes = new List<(int Min, int Max)>();
            for (var x = t as XmlSchemaSimpleType; x is not null && x.QualifiedName.Namespace != "http://www.w3.org/2001/XMLSchema"; x = x.BaseXmlSchemaType as XmlSchemaSimpleType)
            {
                if (x.Content is not XmlSchemaSimpleTypeRestriction r)
                    continue;
                foreach (var p in r.Facets.OfType<XmlSchemaPatternFacet>())
                    foreach (Match m in FracaoRegex().Matches(p.Value!))
                        fracoes.Add((int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Success ? m.Groups[2].Value : m.Groups[1].Value)));
                if (fracoes.Count > 0)
                    break;
            }
            if (fracoes.Count == 0)
                return null;
            var principal = fracoes.OrderByDescending(f => f.Max).ThenByDescending(f => f.Min).First();
            return principal;
        });

    private static TipoComplexo ObterTipo(XmlSchemaComplexType ct)
    {
        if (CacheTipos.TryGetValue(ct, out var existente))
            return existente;
        var info = new TipoComplexo();
        var indice = 0;
        Coletar(ct.ContentTypeParticle, info, ref indice);
        CacheTipos.AddOrUpdate(ct, info);
        return info;
    }

    private static void Coletar(XmlSchemaParticle? p, TipoComplexo info, ref int indice)
    {
        switch (p)
        {
            case XmlSchemaElement e:
                info.Filhos.TryAdd(XName.Get(e.QualifiedName.Name, e.QualifiedName.Namespace), (e, indice++));
                break;
            case XmlSchemaAny:
                info.TemAny = true;
                break;
            case XmlSchemaGroupRef g:
                Coletar(g.Particle, info, ref indice);
                break;
            case XmlSchemaGroupBase gb:
                // grupo repetido com mais de um elemento (A B A B): a ordem original deve ser preservada
                if (gb.MaxOccurs > 1 && gb.Items.Count > 1)
                    info.NaoOrdenar = true;
                foreach (XmlSchemaObject item in gb.Items)
                    Coletar(item as XmlSchemaParticle, info, ref indice);
                break;
        }
    }

    [GeneratedRegex(@"^-?\d+(\.\d+)?([eE][+-]?\d+)?$")]
    private static partial Regex DecimalRegex();

    [GeneratedRegex(@"\\\.\[0-9\]\{(\d+)(?:,(\d+))?\}")]
    private static partial Regex FracaoRegex();

    [GeneratedRegex(@"[\r\n\t]+")]
    private static partial Regex EspacosRegex();
}
