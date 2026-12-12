using EficazFramework.SPED.Interfaces;

namespace EficazFramework.SPED.Services.NFeABI.Contracts;

// NOTA: namespace/action SOAP assumidos pelo padrão da NF-e (MOC NFe-ABI, método nfeAutorizacao); conferir com o WSDL do serviço.
[System.ServiceModel.ServiceContract(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIAutorizacao", ConfigurationName = "SPED.Services.NFeABI.NFeABIAutorizacao")]
public partial interface INFeABIAutorizacaoSoap
{
    [System.ServiceModel.OperationContract(Action = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIAutorizacao/nfeAutorizacao", ReplyAction = "*")]
    [System.ServiceModel.XmlSerializerFormat(SupportFaults = true)]
    nfeABIAutorizacaoResponse nfeAutorizacao(nfeABIAutorizacaoRequest request);

    [System.ServiceModel.OperationContract(Action = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIAutorizacao/nfeAutorizacao", ReplyAction = "*")]
    Task<nfeABIAutorizacaoResponse> nfeAutorizacaoAsync(nfeABIAutorizacaoRequest request);
}


/// <summary>Envio da NFe-ABI (elemento NFeABI, sem lote; processamento síncrono).</summary>
[System.ServiceModel.MessageContract(IsWrapped = false)]
public partial class nfeABIAutorizacaoRequest : ISoapRequest
{
    [System.ServiceModel.MessageBodyMember(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIAutorizacao", Order = 0)]
    public XmlNode nfeDadosMsg;
}


[System.ServiceModel.MessageContract(IsWrapped = false)]
public partial class nfeABIAutorizacaoResponse : ISoapResponse<Schemas.NFeABI.RetornoAutorizacaoNFeABI>
{
    [System.ServiceModel.MessageBodyMember(Namespace = "http://www.portalfiscal.inf.br/nfeabi/wsdl/NFeABIAutorizacao", Order = 0)]
    [XmlElement(IsNullable = true)]
    public XmlNode nfeResultMsg;

    public nfeABIAutorizacaoResponse() : base() { }

    public nfeABIAutorizacaoResponse(XmlNode nfeResultMsg) : base()
        => this.nfeResultMsg = nfeResultMsg;

    public Schemas.NFeABI.RetornoAutorizacaoNFeABI UnWrap()
        => Schemas.NFeABI.RetornoAutorizacaoNFeABI.Deserialize(nfeResultMsg.OuterXml);
}
