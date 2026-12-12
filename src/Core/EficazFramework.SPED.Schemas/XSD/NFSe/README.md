# Schemas XSD oficiais da NFS-e Nacional (ADN / Sefin Nacional)

Origem: Portal da NFS-e, *Documentação Técnica > Documentação atual*
(`https://www.gov.br/nfse/pt-br/biblioteca/documentacao-tecnica/documentacao-atual`), pacote
`esquemas-xsd-v1.02-20261208.zip` (NT 009 SE/CGNFS-e v1.02), baixado em 12/12/2026. Cópias **sem alteração**,
embutidas na DLL (`EmbeddedResource`, nome lógico `XSD/NFSe/<pacote>/<arquivo>.xsd`).

| Pasta | Conteúdo |
|---|---|
| `PL_v1.02` | `DPS`, `NFSe`, `pedRegEvento`, `evento` v1.02 (+ `tiposSimples/Complexos/Eventos` v1.02), `CNC` v1.00 e `xmldsig-core-schema` |

O leiaute 1.01 (`esquemas-xsd-v1.01-20260209.zip`) **não** é embutido: é suportado apenas na leitura
(desserialização), por conversão para a forma 1.02. Atualização: substituir a pasta por uma nova versão e
ajustar `EficazFramework.SPED.Validators.NFSeSchemaPackages`.
