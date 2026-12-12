using EficazFramework.SPED.Interfaces;
using EficazFramework.SPED.Services.NFeABI.Contracts;
using EficazFramework.SPED.Utilities;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace EficazFramework.SPED.Services.NFeABI.SoapClients;

public partial class NFeABIRecepcaoEventoSoapClient(Binding binding, EndpointAddress remoteAddress) : ClientBase<INFeABIRecepcaoEventoSoap>(binding, remoteAddress), INFeABIRecepcaoEventoSoap, ISoapClient
{
    public static NFeABIRecepcaoEventoSoapClient Create(Schemas.NFe.Ambiente ambiente = Schemas.NFe.Ambiente.Homologacao)
        => new(ConfigureBinding(), new(NFeABIEndpoints.Url("NFeABIRecepcaoEvento", ambiente)));


    public async Task<nfeABIRecepcaoEventoResponse> nfeRecepcaoEventoAsync(nfeABIRecepcaoEventoRequest request)
        => await Channel.nfeRecepcaoEventoAsync(request);

    public nfeABIRecepcaoEventoResponse nfeRecepcaoEvento(nfeABIRecepcaoEventoRequest request)
        => Channel.nfeRecepcaoEvento(request);


    private static Binding ConfigureBinding()
    {
        var binding = new CustomBinding
        {
            Name = "NFeABIRecepcaoEventoSoap",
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
        return (ISoapResponse<TMessage>)await Channel.nfeRecepcaoEventoAsync(request as nfeABIRecepcaoEventoRequest);
    }
}
