using EficazFramework.SPED.Interfaces;

namespace EficazFramework.SPED.Services.NFeABI.Contracts;

// NOTA: namespace/action SOAP assumidos pelo padrão da NF-e (MOC NFe-ABI, método nfeRecepcaoEvento); conferir com o WSDL do serviço.
[System.ServiceModel.ServiceContract(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIRecepcaoEvento", ConfigurationName = "SPED.Services.NFeABI.NFeABIRecepcaoEvento")]
public partial interface INFeABIRecepcaoEventoSoap
{
    [System.ServiceModel.OperationContract(Action = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIRecepcaoEvento/nfeRecepcaoEvento", ReplyAction = "*")]
    [System.ServiceModel.XmlSerializerFormat(SupportFaults = true)]
    nfeABIRecepcaoEventoResponse nfeRecepcaoEvento(nfeABIRecepcaoEventoRequest request);

    [System.ServiceModel.OperationContract(Action = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIRecepcaoEvento/nfeRecepcaoEvento", ReplyAction = "*")]
    Task<nfeABIRecepcaoEventoResponse> nfeRecepcaoEventoAsync(nfeABIRecepcaoEventoRequest request);
}


/// <summary>Recepção de eventos da NFe-ABI.</summary>
[System.ServiceModel.MessageContract(IsWrapped = false)]
public partial class nfeABIRecepcaoEventoRequest : ISoapRequest
{
    [System.ServiceModel.MessageBodyMember(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIRecepcaoEvento", Order = 0)]
    public XmlNode nfeDadosMsg;
}


[System.ServiceModel.MessageContract(IsWrapped = false)]
public partial class nfeABIRecepcaoEventoResponse : ISoapResponse<Schemas.NFeABI.RetornoEventoABI>
{
    [System.ServiceModel.MessageBodyMember(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIRecepcaoEvento", Order = 0)]
    [XmlElement(IsNullable = true)]
    public XmlNode nfeResultMsg;

    public nfeABIRecepcaoEventoResponse() : base() { }

    public nfeABIRecepcaoEventoResponse(XmlNode nfeResultMsg) : base()
        => this.nfeResultMsg = nfeResultMsg;

    public Schemas.NFeABI.RetornoEventoABI UnWrap()
        => Schemas.NFeABI.RetornoEventoABI.Deserialize(nfeResultMsg.OuterXml);
}
