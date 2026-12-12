# XSDs da NFe-ABI (Nota Fiscal Eletrônica de Alienação de Bens Imóveis, modelo 77)

Origem: Portal SVRS — https://dfe-portal.svrs.rs.gov.br/NFABI/Documentos (baixado em 12/12/2026).

| Pasta | Pacote | Observação |
|---|---|---|
| `PL_NFeABI_1.00_v1.07` | PL_NFeABI_1.00_v1.07 (NT 2026.001) | Arquivos copiados sem alteração do pacote oficial |

- Namespace XML: `http://www.portalfiscal.inf.br/nfeabi`.
- Raízes: `NFeABI`, `nfeabiProc`, `retNFeABI`, `evento`, `procEventoNFeABI`, `retEventoNFeABI`,
  `consSitNFeABI`/`retConsSitNFeABI`, `consStatServNFeABI`/`retConsStatServNFeABI`.
- `detEvento` usa `xs:any` (skip): o detalhe é validado em segunda etapa por `tpEvento`
  (110111, 112310, 112320, 211310), validando o **elemento filho** (`evCancNFeABI`, ...).
- Os arquivos são embutidos como recurso (`XSD/NFeABI/PL_NFeABI_1.00_v1.07/<arquivo>`) e usados por
  `XmlValidator.Create().ForNFeABI()` / `ForNFeABIEvento()` / `ForNFeABIConsultaSituacao()` / `ForNFeABIStatusServico()`.
