# NFe-ABI (modelo 77)

Nota Fiscal Eletrônica de Alienação de Bens Imóveis. Leiaute PL_NFeABI_1.00_v1.07 (NT 2026.001).
Namespace de código: `EficazFramework.SPED.Schemas.NFeABI`; namespace XML: `http://www.portalfiscal.inf.br/nfeabi`.

## Leitura

```csharp
var doc = await Operations.OpenAsync(stream);   // NFeABI, ProcessoNFeABI (nfeabiProc) ou ProcessoEventoNFeABI
var nota = (NFeABI)doc;                         // DocumentType: NFeABIWithoutProtocol / NFeABIWithProtocol / NFeABIEvent
```

## Escrita

```csharp
var nota = new NFeABI { /* InfNFeABI ... */ };
string xml = nota.Serialize();                  // sem assinatura: normaliza usando o XSD
await nota.SaveToAsync("nota.xml");
```

## Validação

```csharp
var r = XmlValidator.Create().ForNFeABI().Validate(xml);
XmlValidator.Create().ForNFeABIEvento().Validate(xmlEvento);   // envelope + detalhe por tpEvento
XmlValidator.Create().ForNFeABIConsultaSituacao();
XmlValidator.Create().ForNFeABIStatusServico();
```

`AllowUnsigned()` e `Normalize()` funcionam como na NF-e.

## Eventos

| tpEvento | Evento | Classe |
|---|---|---|
| 110111 | Cancelamento | `CancelamentoEventoABI` |
| 112310 | Pagamento de parcela | `PagamentoParcelaEventoABI` |
| 112320 | Desfazimento da alienação | `DesfazimentoAlienacaoEventoABI` |
| 211310 | Apropriação de créditos individuais | `ApropriacaoCreditoIndividualEventoABI` |

## Serviço (WebServices)

`EficazFramework.SPED.Services.NFeABI.NFeABIService` (SOAP 1.2, TLS com certificado de cliente, todos síncronos):

```csharp
var svc = new NFeABIService(certificado);
var ret = await svc.AutorizaAsync(nota);                       // assina infNFeABI, valida XSD, envia sem lote
var sit = await svc.ConsultaSituacaoAsync(chave);
var st  = await svc.ConsultaStatusServicoAsync(uf);
var can = await svc.CancelamentoAsync(chave, protocolo, justificativa);
```

- Apenas **Homologação** (`https://homologacao.nfeabi.fazenda.pr.gov.br/nfeabi/<Serviço>`). Produção ainda não foi
  publicada: `ambiente = Producao` lança `NotSupportedException`.
- O namespace/action SOAP dos contratos segue o padrão da NF-e e **ainda não foi confirmado contra o WSDL**.
- DANFE-ABI não está incluído.
