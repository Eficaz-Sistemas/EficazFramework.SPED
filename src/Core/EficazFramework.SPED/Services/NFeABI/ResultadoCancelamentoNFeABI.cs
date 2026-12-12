namespace EficazFramework.SPED.Services.NFeABI;

/// <summary>
/// Resultado do cancelamento de uma NFe-ABI: retorno do Web Service e, quando o evento foi homologado
/// (cStat 135 ou 155), o <c>procEventoNFeABI</c> (evento assinado + <c>retEventoNFeABI</c>) a ser guardado junto da nota.
/// </summary>
/// <param name="Retorno">Retorno do Web Service de recepção de eventos.</param>
/// <param name="ProcessoEventoXml">XML do <c>procEventoNFeABI</c>, ou <c>null</c> se o evento não foi homologado.</param>
public sealed record ResultadoCancelamentoNFeABI(Schemas.NFeABI.RetornoEventoABI Retorno, string ProcessoEventoXml);
