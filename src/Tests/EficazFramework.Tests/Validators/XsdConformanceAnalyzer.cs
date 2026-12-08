using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace EficazFramework.SPED.Validators;

/// <summary>
/// Compara, por reflection, a estrutura de uma classe serializável (XmlSerializer) com a de um elemento do XSD:
/// elementos ausentes/extras, ordem (xs:sequence), atributos, enumerações e ocorrências.
/// </summary>
public sealed class XsdConformanceAnalyzer
{
    private readonly XmlSchemaSet _schemas;
    private readonly HashSet<string> _visitados = [];
    private readonly List<string> _divergencias = [];

    public XsdConformanceAnalyzer(XmlSchemaSet schemas) => _schemas = schemas;

    public IReadOnlyList<string> Divergencias => _divergencias;

    public IReadOnlyList<string> Analisar(string ns, string elementoRaiz, Type tipoRaiz)
    {
        var el = (XmlSchemaElement?)_schemas.GlobalElements[new XmlQualifiedName(elementoRaiz, ns)]
                 ?? throw new ArgumentException($"Elemento global {elementoRaiz} não encontrado.");
        Comparar(el.ElementSchemaType!, tipoRaiz, elementoRaiz);
        return _divergencias;
    }

    private void Report(string caminho, string mensagem) => _divergencias.Add($"{caminho}: {mensagem}");

    // ---------- XSD ----------

    private sealed record FilhoXsd(string Nome, XmlSchemaType? Tipo, bool Obrigatorio, bool Multiplo, bool EhAny);

    private static void Coletar(XmlSchemaParticle? p, List<FilhoXsd> lista, bool obrigatorioContexto)
    {
        switch (p)
        {
            case XmlSchemaElement e:
                lista.Add(new FilhoXsd(e.QualifiedName.Name, e.ElementSchemaType, obrigatorioContexto && e.MinOccurs >= 1, e.MaxOccurs > 1, false));
                break;
            case XmlSchemaAny a:
                lista.Add(new FilhoXsd("#any", null, false, a.MaxOccurs > 1, true));
                break;
            case XmlSchemaGroupRef g:
                Coletar(g.Particle, lista, obrigatorioContexto);
                break;
            case XmlSchemaChoice c:
                foreach (XmlSchemaObject i in c.Items)
                    Coletar(i as XmlSchemaParticle, lista, false);
                break;
            case XmlSchemaGroupBase gb: // sequence / all
                foreach (XmlSchemaObject i in gb.Items)
                    Coletar(i as XmlSchemaParticle, lista, obrigatorioContexto && gb.MinOccurs >= 1);
                break;
        }
    }

    private static List<FilhoXsd> Filhos(XmlSchemaComplexType ct)
    {
        var lista = new List<FilhoXsd>();
        Coletar(ct.ContentTypeParticle, lista, true);
        return lista;
    }

    private static List<(string Nome, bool Obrigatorio, XmlSchemaSimpleType? Tipo)> Atributos(XmlSchemaComplexType ct) =>
        ct.AttributeUses.Values.Cast<XmlSchemaAttribute>()
            .Select(a => (a.QualifiedName.Name, a.Use == XmlSchemaUse.Required, a.AttributeSchemaType))
            .ToList();

    // ---------- C# ----------

    private sealed record MembroCs(PropertyInfo Prop, int Ordem, List<(string Nome, Type Tipo)> Elementos, string? Atributo, bool Texto);

    private static IEnumerable<Type> CadeiaBase(Type t)
    {
        var pilha = new Stack<Type>();
        for (var x = t; x is not null && x != typeof(object); x = x.BaseType!)
            pilha.Push(x);
        return pilha;
    }

    private static List<MembroCs> Membros(Type tipo)
    {
        var lista = new List<MembroCs>();
        var ordem = 0;
        foreach (var t in CadeiaBase(tipo))
        {
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).OrderBy(p => p.MetadataToken))
            {
                if (p.GetIndexParameters().Length > 0 || p.GetCustomAttribute<XmlIgnoreAttribute>() is not null)
                    continue;
                if (!p.CanRead || (!p.CanWrite && !typeof(IEnumerable).IsAssignableFrom(p.PropertyType)))
                    continue;

                var attr = p.GetCustomAttribute<XmlAttributeAttribute>();
                if (attr is not null)
                {
                    lista.Add(new MembroCs(p, ordem++, [], string.IsNullOrEmpty(attr.AttributeName) ? p.Name : attr.AttributeName, false));
                    continue;
                }
                if (p.GetCustomAttribute<XmlTextAttribute>() is not null)
                {
                    lista.Add(new MembroCs(p, ordem++, [], null, true));
                    continue;
                }
                if (p.GetCustomAttribute<XmlAnyElementAttribute>() is not null || p.GetCustomAttribute<XmlAnyAttributeAttribute>() is not null)
                    continue;

                var elementos = new List<(string, Type)>();
                var tipoItem = TipoElemento(p.PropertyType);
                var xmlElements = p.GetCustomAttributes<XmlElementAttribute>().ToList();
                if (xmlElements.Count == 0)
                {
                    var array = p.GetCustomAttribute<XmlArrayAttribute>();
                    elementos.Add((array is { ElementName.Length: > 0 } ? array.ElementName : p.Name, tipoItem));
                }
                else
                {
                    foreach (var xe in xmlElements)
                        elementos.Add((string.IsNullOrEmpty(xe.ElementName) ? p.Name : xe.ElementName, xe.Type ?? tipoItem));
                }
                lista.Add(new MembroCs(p, ordem++, elementos, null, false));
            }
        }
        return lista;
    }

    private static Type TipoElemento(Type t)
    {
        t = Nullable.GetUnderlyingType(t) ?? t;
        if (t.IsArray)
            return t.GetElementType()!;
        if (t != typeof(string) && t.IsGenericType && typeof(IEnumerable).IsAssignableFrom(t))
            return t.GetGenericArguments()[0];
        return t;
    }

    private static bool EhColecao(Type t) =>
        t.IsArray || (t != typeof(string) && typeof(IEnumerable).IsAssignableFrom(t));

    // ---------- comparação ----------

    private void Comparar(XmlSchemaType tipoXsd, Type tipoCs, string caminho)
    {
        tipoCs = Nullable.GetUnderlyingType(tipoCs) ?? tipoCs;
        if (tipoXsd is not XmlSchemaComplexType ct)
            return;
        if (!_visitados.Add($"{ct.QualifiedName}|{ct.GetHashCode()}|{tipoCs.FullName}"))
            return;

        var membros = Membros(tipoCs);
        var filhos = Filhos(ct);
        var atributosXsd = Atributos(ct);

        // atributos
        foreach (var (nome, obrigatorio, tipo) in atributosXsd)
        {
            var m = membros.FirstOrDefault(x => x.Atributo == nome);
            if (m is null)
                Report(caminho, $"atributo @{nome}{(obrigatorio ? " (obrigatório)" : string.Empty)} ausente em {tipoCs.Name}");
            else if (tipo is not null)
                CompararEnum(tipo, m.Prop.PropertyType, $"{caminho}/@{nome}");
        }
        foreach (var m in membros.Where(x => x.Atributo is not null))
            if (atributosXsd.All(a => a.Nome != m.Atributo))
                Report(caminho, $"atributo @{m.Atributo} de {tipoCs.Name}.{m.Prop.Name} não existe no XSD");

        if (ct.ContentType is XmlSchemaContentType.TextOnly)
        {
            if (!membros.Any(x => x.Texto))
                Report(caminho, $"conteúdo de texto sem [XmlText] em {tipoCs.Name}");
            return;
        }

        // elementos: presença
        var indicePorNome = new Dictionary<string, int>();
        for (var i = 0; i < filhos.Count; i++)
            indicePorNome.TryAdd(filhos[i].Nome, i);

        var membrosElemento = membros.Where(m => m.Atributo is null && !m.Texto).ToList();
        var nomesCs = membrosElemento.SelectMany(m => m.Elementos.Select(e => e.Nome)).ToHashSet();

        foreach (var f in filhos.Where(f => !f.EhAny))
            if (!nomesCs.Contains(f.Nome))
                Report(caminho, $"elemento <{f.Nome}>{(f.Obrigatorio ? " (obrigatório)" : string.Empty)} ausente em {tipoCs.Name}");

        foreach (var m in membrosElemento)
            foreach (var (nome, _) in m.Elementos)
                if (!indicePorNome.ContainsKey(nome) && !filhos.Any(f => f.EhAny))
                    Report(caminho, $"elemento <{nome}> de {tipoCs.Name}.{m.Prop.Name} não existe no XSD");

        // ordem
        var anterior = -1;
        string? nomeAnterior = null;
        foreach (var m in membrosElemento)
        {
            var idx = m.Elementos.Where(e => indicePorNome.ContainsKey(e.Nome)).Select(e => indicePorNome[e.Nome]).DefaultIfEmpty(-1).Min();
            if (idx < 0)
                continue;
            if (idx < anterior)
                Report(caminho, $"ordem: <{m.Elementos[0].Nome}> (posição XSD {idx + 1}) declarado após <{nomeAnterior}> (posição XSD {anterior + 1}) em {tipoCs.Name}");
            else
            {
                anterior = idx;
                nomeAnterior = m.Elementos[0].Nome;
            }
        }

        // filhos: tipo, ocorrência, enumeração, recursão
        foreach (var f in filhos.Where(f => !f.EhAny && f.Tipo is not null))
        {
            var m = membrosElemento.FirstOrDefault(x => x.Elementos.Any(e => e.Nome == f.Nome));
            if (m is null)
                continue;
            var (_, tipoFilhoCs) = m.Elementos.First(e => e.Nome == f.Nome);
            var caminhoFilho = $"{caminho}/{f.Nome}";

            if (f.Multiplo && !EhColecao(m.Prop.PropertyType))
                Report(caminhoFilho, $"maxOccurs>1 mas {tipoCs.Name}.{m.Prop.Name} não é coleção");

            if (f.Tipo is XmlSchemaSimpleType st)
                CompararEnum(st, tipoFilhoCs, caminhoFilho);
            else if (f.Tipo is XmlSchemaComplexType filhoCt)
            {
                if (filhoCt.ContentType == XmlSchemaContentType.TextOnly)
                    Comparar(filhoCt, tipoFilhoCs, caminhoFilho);
                else if (tipoFilhoCs == typeof(string) || tipoFilhoCs == typeof(object) || tipoFilhoCs.IsPrimitive)
                    Report(caminhoFilho, $"tipo complexo no XSD mas {tipoFilhoCs.Name} em {tipoCs.Name}.{m.Prop.Name}");
                else
                    Comparar(filhoCt, tipoFilhoCs, caminhoFilho);
            }
        }
    }

    private void CompararEnum(XmlSchemaSimpleType tipoXsd, Type tipoCs, string caminho)
    {
        var valoresXsd = (tipoXsd.Content as XmlSchemaSimpleTypeRestriction)?.Facets.OfType<XmlSchemaEnumerationFacet>().Select(f => f.Value!).ToList();
        if (valoresXsd is not { Count: > 0 })
            return;
        var t = TipoElemento(tipoCs);
        if (!t.IsEnum)
            return;
        var valoresCs = t.GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(f => f.GetCustomAttribute<XmlEnumAttribute>()?.Name ?? f.Name)
            .ToHashSet();
        var faltando = valoresXsd.Where(v => !valoresCs.Contains(v)).ToList();
        if (faltando.Count > 0)
            Report(caminho, $"enum {t.Name} sem os valores do XSD: {string.Join(", ", faltando)}");
        var extras = valoresCs.Where(v => !valoresXsd.Contains(v)).ToList();
        if (extras.Count > 0)
            Report(caminho, $"enum {t.Name} com valores fora do XSD: {string.Join(", ", extras)}");
    }
}
