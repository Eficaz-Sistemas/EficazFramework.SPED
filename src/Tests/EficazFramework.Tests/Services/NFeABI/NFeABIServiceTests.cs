using EficazFramework.SPED.Services.NFeABI.SoapClients;

namespace EficazFramework.SPED.Services.NFeABI;

public class NFeABIServiceTests
{
    [Test]
    public void HomologacaoUsaUrlsDoPortal()
    {
        NFeABIStatusServicoSoapClient.Create(Schemas.NFe.Ambiente.Homologacao).Endpoint.Address.Uri.ToString()
            .Should().Be("https://homologacao.nfeabi.fazenda.pr.gov.br/nfeabi/NFeABIStatusServico");
        NFeABIAutorizacaoSoapClient.Create(Schemas.NFe.Ambiente.Homologacao).Endpoint.Address.Uri.AbsolutePath
            .Should().EndWith("/NFeABIAutorizacao");
        NFeABIConsultaSoapClient.Create(Schemas.NFe.Ambiente.Homologacao).Endpoint.Address.Uri.AbsolutePath
            .Should().EndWith("/NFeABIConsulta");
        NFeABIRecepcaoEventoSoapClient.Create(Schemas.NFe.Ambiente.Homologacao).Endpoint.Address.Uri.AbsolutePath
            .Should().EndWith("/NFeABIRecepcaoEvento");
    }

    [Test]
    public void ProducaoAindaNaoSuportada()
    {
        var act = () => NFeABIStatusServicoSoapClient.Create(Schemas.NFe.Ambiente.Producao);
        act.Should().Throw<NotSupportedException>();
    }

    [Test]
    public async Task SemCertificadoNaoEnviaNada()
    {
        var service = new NFeABIService();
        var act = async () => await service.ConsultaStatusServicoAsync(Schemas.NFe.OrgaoIBGE.PR);
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
