using EficazFramework.SPED.Interfaces;
using EficazFramework.SPED.Services.NFeABI.Contracts;
using EficazFramework.SPED.Utilities;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace EficazFramework.SPED.Services.NFeABI.SoapClients;

public partial class NFeABIStatusServicoSoapClient(Binding binding, EndpointAddress remoteAddress) : ClientBase<INFeABIStatusServicoSoap>(binding, remoteAddress), INFeABIStatusServicoSoap, ISoapClient
{
    public static NFeABIStatusServicoSoapClient Create(Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Homologacao)
        => new(ConfigureBinding(), new(NFeABIEndpoints.Url("NFeABIStatusServico", ambiente)));


    public async Task<nfeABIStatusServicoResponse> nfeStatusServicoAsync(nfeABIStatusServicoRequest request)
        => await Channel.nfeStatusServicoAsync(request);

    public nfeABIStatusServicoResponse nfeStatusServico(nfeABIStatusServicoRequest request)
        => Channel.nfeStatusServico(request);


    private static Binding ConfigureBinding()
    {
        var binding = new CustomBinding
        {
            Name = "NFeABIStatusServicoSoap",
        };
        binding.Elements.Add(new TextMessageEncodingBindingElement
        {
            MessageVersion = MessageVersion.CreateVersion(System.ServiceModel.EnvelopeVersion.Soap12, AddressingVersion.None),
        });
        binding.Elements.Add((BindingElement)new HttpsTransportBindingElement
        {
            RequireClientCertificate = true,
            MaxReceivedMessageSize = 524288,
        });
        return binding;
    }


    static ISoapClient ISoapClient.Create(params string[] args)
    {
        var client = Create(Enum.Parse<Schemas.NFe.Ambiente>(args[0]));
#if DEBUG

        client.Endpoint.EndpointBehaviors.Add(new Utilities.WCF.SoapInspectorBehavior());
#endif
        return client;
    }

    async Task<ISoapResponse<TMessage>> ISoapClient.ExecuteAsync<TMessage>(ISoapRequest request, IcpBrasilX509Certificate2 certificate)
    {
        ClientCredentials.ClientCertificate.Certificate = certificate.PrivateInstance;
        ClientCredentials.ServiceCertificate.SslCertificateAuthentication = new()
        {
            CertificateValidationMode = System.ServiceModel.Security.X509CertificateValidationMode.None
        };
        return (ISoapResponse<TMessage>)await Channel.nfeStatusServicoAsync(request as nfeABIStatusServicoRequest);
    }
}
