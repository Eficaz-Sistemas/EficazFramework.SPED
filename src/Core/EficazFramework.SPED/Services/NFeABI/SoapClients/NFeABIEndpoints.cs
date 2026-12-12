namespace EficazFramework.SPED.Services.NFeABI.SoapClients;

/// <summary>
/// Endereços dos Web Services da NFe-ABI (Ambiente Nacional, SVRS/PR).
/// </summary>
internal static class NFeABIEndpoints
{
    private const string Homologacao = "https://homologacao.nfeabi.fazenda.pr.gov.br/nfeabi/";

    /// <summary>
    /// URL do serviço. Os endereços de produção ainda não foram publicados no Portal da NFe-ABI:
    /// enquanto isso, o ambiente de produção não é suportado.
    /// </summary>
    internal static string Url(string servico, Schemas.NFe.Ambiente ambiente) => ambiente switch
    {
        Schemas.NFe.Ambiente.Homologacao => Homologacao + servico,
        _ => throw new NotSupportedException(
            "Os Web Services de produção da NFe-ABI ainda não foram publicados no Portal da NFe-ABI; utilize o ambiente de Homologação.")
    };
}
