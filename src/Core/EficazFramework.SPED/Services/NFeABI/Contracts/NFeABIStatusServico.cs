using EficazFramework.SPED.Interfaces;

namespace EficazFramework.SPED.Services.NFeABI.Contracts;

// NOTA: namespace/action SOAP assumidos pelo padrão da NF-e (MOC NFe-ABI, método nfeStatusServico); conferir com o WSDL do serviço.
[System.ServiceModel.ServiceContract(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIStatusServico", ConfigurationName = "SPED.Services.NFeABI.NFeABIStatusServico")]
public partial interface INFeABIStatusServicoSoap
{
    [System.ServiceModel.OperationContract(Action = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIStatusServico/nfeStatusServico", ReplyAction = "*")]
    [System.ServiceModel.XmlSerializerFormat(SupportFaults = true)]
    nfeABIStatusServicoResponse nfeStatusServico(nfeABIStatusServicoRequest request);

    [System.ServiceModel.OperationContract(Action = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIStatusServico/nfeStatusServico", ReplyAction = "*")]
    Task<nfeABIStatusServicoResponse> nfeStatusServicoAsync(nfeABIStatusServicoRequest request);
}


/// <summary>Consulta do status do serviço.</summary>
[System.ServiceModel.MessageContract(IsWrapped = false)]
public partial class nfeABIStatusServicoRequest : ISoapRequest
{
    [System.ServiceModel.MessageBodyMember(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIStatusServico", Order = 0)]
    public XmlNode nfeDadosMsg;
}


[System.ServiceModel.MessageContract(IsWrapped = false)]
public partial class nfeABIStatusServicoResponse : ISoapResponse<Schemas.NFeABI.RetornoConsultaStatusServicoNFeABI>
{
    [System.ServiceModel.MessageBodyMember(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIStatusServico", Order = 0)]
    [XmlElement(IsNullable = true)]
    public XmlNode nfeResultMsg;

    public nfeABIStatusServicoResponse() : base() { }

    public nfeABIStatusServicoResponse(XmlNode nfeResultMsg) : base()
        => this.nfeResultMsg = nfeResultMsg;

    public Schemas.NFeABI.RetornoConsultaStatusServicoNFeABI UnWrap()
        => Schemas.NFeABI.RetornoConsultaStatusServicoNFeABI.Deserialize(nfeResultMsg.OuterXml);
}
