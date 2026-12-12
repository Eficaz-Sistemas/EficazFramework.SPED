using System.Globalization;

namespace EficazFramework.SPED.Schemas;

/// <summary>
/// Formatação e leitura de valores dos DF-e com cultura invariável e escala conforme o XSD
/// (ex.: <c>TDec_1302</c> = 2 casas, <c>TDec_1104</c> = 4 casas, <c>TDec_1302Opc</c> = 2 a 4 casas).
/// </summary>
public static class DfeFormat
{
    /// <summary>
    /// Formata o decimal com ponto e entre <paramref name="minDigits"/> e <paramref name="maxDigits"/> casas
    /// (zeros à direita acima do mínimo são removidos). Retorna <c>null</c> para valor nulo.
    /// </summary>
    public static string? Decimal(decimal? value, int minDigits, int maxDigits)
    {
        if (value is null)
            return null;
        var texto = Math.Round(value.Value, maxDigits, MidpointRounding.AwayFromZero)
            .ToString("F" + maxDigits, CultureInfo.InvariantCulture);
        if (maxDigits > minDigits)
        {
            var ponto = texto.IndexOf('.');
            var limite = ponto + 1 + minDigits;
            var fim = texto.Length;
            while (fim > limite && texto[fim - 1] == '0')
                fim--;
            texto = texto[..fim];
        }
        return texto;
    }

    /// <summary>Lê decimal com ponto (cultura invariável); aceita também vírgula. Vazio retorna <c>null</c>.</summary>
    public static decimal? ParseDecimal(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;
        text = text.Trim().Replace(',', '.');
        return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var valor) ? valor : null;
    }

    /// <summary>Data no formato <c>yyyy-MM-dd</c> (TData).</summary>
    public static string? Date(DateTime? value) =>
        value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Lê data <c>yyyy-MM-dd</c> (ignora hora/offset caso existam).</summary>
    public static DateTime? ParseDate(string? text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 10)
            return null;
        return DateTime.TryParseExact(text.AsSpan(0, 10), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var valor)
            ? valor
            : null;
    }

    /// <summary>
    /// Data e hora com fuso (TDateTimeUTC): <c>yyyy-MM-ddTHH:mm:sszzz</c>. Valores sem offset (Kind Unspecified)
    /// recebem o offset local.
    /// </summary>
    public static string? DateTimeOffset(DateTimeOffset? value) =>
        value?.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);

    /// <summary>
    /// Data e hora com fuso (TDateTimeUTC) a partir de um DateTime: <c>yyyy-MM-ddTHH:mm:sszzz</c>, sempre em cultura invariante.
    /// Valores sem fuso (Kind Unspecified, p.ex. de seletor de data) são tratados como horário local; valores UTC são convertidos
    /// para o horário local, de modo que o offset gravado corresponde sempre à hora escrita.
    /// </summary>
    public static string? DataHoraComFuso(DateTime? value)
    {
        if (value is not { } data)
            return null;
        data = data.Kind switch
        {
            DateTimeKind.Utc => data.ToLocalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(data, DateTimeKind.Local),
            _ => data
        };
        return data.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);
    }
}
