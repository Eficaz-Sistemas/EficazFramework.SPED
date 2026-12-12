using EficazFramework.SPED.Interfaces;

namespace EficazFramework.SPED.Services.NFeABI.Contracts;

// NOTA: namespace/action SOAP assumidos pelo padrão da NF-e (MOC NFe-ABI, método nfeConsulta); conferir com o WSDL do serviço.
[System.ServiceModel.ServiceContract(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIConsulta", ConfigurationName = "SPED.Services.NFeABI.NFeABIConsulta")]
public partial interface INFeABIConsultaSoap
{
    [System.ServiceModel.OperationContract(Action = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIConsulta/nfeConsulta", ReplyAction = "*")]
    [System.ServiceModel.XmlSerializerFormat(SupportFaults = true)]
    nfeABIConsultaResponse nfeConsulta(nfeABIConsultaRequest request);

    [System.ServiceModel.OperationContract(Action = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIConsulta/nfeConsulta", ReplyAction = "*")]
    Task<nfeABIConsultaResponse> nfeConsultaAsync(nfeABIConsultaRequest request);
}


/// <summary>Consulta da situação da NFe-ABI.</summary>
[System.ServiceModel.MessageContract(IsWrapped = false)]
public partial class nfeABIConsultaRequest : ISoapRequest
{
    [System.ServiceModel.MessageBodyMember(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIConsulta", Order = 0)]
    public XmlNode nfeDadosMsg;
}


[System.ServiceModel.MessageContract(IsWrapped = false)]
public partial class nfeABIConsultaResponse : ISoapResponse<Schemas.NFeABI.RetornoConsultaSituacaoNFeABI>
{
    [System.ServiceModel.MessageBodyMember(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIConsulta", Order = 0)]
    [XmlElement(IsNullable = true)]
    public XmlNode nfeResultMsg;

    public nfeABIConsultaResponse() : base() { }

    public nfeABIConsultaResponse(XmlNode nfeResultMsg) : base()
        => this.nfeResultMsg = nfeResultMsg;

    public Schemas.NFeABI.RetornoConsultaSituacaoNFeABI UnWrap()
        => Schemas.NFeABI.RetornoConsultaSituacaoNFeABI.Deserialize(nfeResultMsg.OuterXml);
}
