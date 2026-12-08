using System.Collections;
using System.Xml.Schema;

namespace EficazFramework.SPED.Validators;

/// <summary>
/// Uma ocorrência (erro ou aviso) encontrada na validação de um XML contra um schema XSD.
/// </summary>
public sealed class XmlValidationError
{
    internal XmlValidationError(XmlSeverityType severity, string message, int lineNumber, int linePosition, string? path)
    {
        Severity = severity;
        Message = message;
        LineNumber = lineNumber;
        LinePosition = linePosition;
        Path = path;
    }

    /// <summary>Gravidade (erro ou aviso).</summary>
    public XmlSeverityType Severity { get; }

    /// <summary>Mensagem do validador XSD.</summary>
    public string Message { get; }

    /// <summary>Linha no XML de origem (0 quando desconhecida).</summary>
    public int LineNumber { get; }

    /// <summary>Posição na linha (0 quando desconhecida).</summary>
    public int LinePosition { get; }

    /// <summary>Caminho do elemento/atributo com a ocorrência, ex.: <c>/NFe/infNFe/det[1]/prod/NCM</c>.</summary>
    public string? Path { get; }

    public override string ToString()
    {
        var local = LineNumber > 0 ? $" (linha {LineNumber}, posição {LinePosition})" : string.Empty;
        var caminho = string.IsNullOrEmpty(Path) ? string.Empty : $" [{Path}]";
        return $"{Severity}: {Message}{caminho}{local}";
    }
}

/// <summary>
/// Resultado da validação de um XML contra schemas XSD.
/// </summary>
public sealed class XmlValidationResult : IReadOnlyList<XmlValidationError>
{
    private readonly List<XmlValidationError> _items;

    internal XmlValidationResult(List<XmlValidationError> items) => _items = items;

    /// <summary>Resultado válido, sem ocorrências.</summary>
    public static XmlValidationResult Valid => new([]);

    /// <summary><c>true</c> quando não há ocorrências de gravidade <see cref="XmlSeverityType.Error"/>.</summary>
    public bool IsValid => !_items.Any(i => i.Severity == XmlSeverityType.Error);

    /// <summary>Ocorrências de gravidade erro.</summary>
    public IEnumerable<XmlValidationError> Errors => _items.Where(i => i.Severity == XmlSeverityType.Error);

    /// <summary>Ocorrências de gravidade aviso.</summary>
    public IEnumerable<XmlValidationError> Warnings => _items.Where(i => i.Severity == XmlSeverityType.Warning);

    /// <summary>Mensagens formatadas de todas as ocorrências.</summary>
    public IEnumerable<string> Messages => _items.Select(i => i.ToString());

    /// <summary>Lança <see cref="XmlSchemaValidationException"/> quando o XML é inválido.</summary>
    public void ThrowIfInvalid()
    {
        if (!IsValid)
            throw new XmlSchemaValidationException(ToString());
    }

    public override string ToString() => string.Join(Environment.NewLine, Messages);

    public int Count => _items.Count;
    public XmlValidationError this[int index] => _items[index];
    public IEnumerator<XmlValidationError> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public static implicit operator bool(XmlValidationResult result) => result.IsValid;
}
