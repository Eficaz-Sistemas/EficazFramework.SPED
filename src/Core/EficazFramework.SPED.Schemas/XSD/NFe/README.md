# Schemas XSD oficiais da NF-e / NFC-e

Origem: Portal Nacional da NF-e, *Documentos > Esquemas XML*
(`https://www.nfe.fazenda.gov.br/portal/listaConteudo.aspx?tipoConteudo=BMPFMBoln3w=`), baixados em 08/12/2026.
Os arquivos são cópias **sem alteração** dos pacotes oficiais; cada pacote fica em sua própria pasta porque
`tiposBasico_v1.03.xsd` e `xmldsig-core-schema_v1.01.xsd` mudam de conteúdo entre pacotes (mesmo namespace)
e não podem ser carregados juntos no mesmo `XmlSchemaSet`.
Todos são embutidos na DLL (`EmbeddedResource`, nome lógico `XSD/NFe/<pacote>/<arquivo>.xsd`).

| Pasta | Pacote oficial |
|---|---|
| `PL_010i_v1.02/NFe` | PL 010i v1.02 - leiaute NF-e/NFC-e 4.00 (NT 2025.002 v1.60 e NT 2026.011 v1.00), publicado em 07/12/2026 |
| `PL_010i_v1.02/Evento` | PL 010i v1.02 - schemas dos eventos específicos (inclui eventos RTC e1xxxxx/e2xxxxx/e4xxxxx; substitui o pacote *Eventos RTC NT 2025.002 v1.40*) |
| `PL_010d_NT2026.004` | PL 010d v1.03 (NT 2026.004, CNPJ alfanumérico) - fornece `leiauteInutNFe`, `consSitNFe`, `retConsReciNFe`, `procInutNFe` que o PL 010i não reempacota |
| `PL_Evento_010d_v1.01` | Envelope de eventos (`envEvento`, `retEnvEvento`, `procEventoNFe`, `leiauteEvento_v1.00`) - PL 010d v1.01 |
| `ConsultaCadastro_NT2026.004` | Consulta Cadastro v2.00 (CNPJ alfanumérico) |
| `DistDFe_v1.04` | Distribuição DF-e v1.04 (o `xmldsig-core-schema_v1.01.xsd` não vem no ZIP oficial e foi copiado do PL 010i) |
| `ConsultaGTIN_v1.00` | Consulta GTIN (NT 2022.001) |
| `ConsSitNFe_v2.01` | Consulta situação NF-e v2.01 (legado) |
| `Eventos/*` | Pacotes individuais de eventos: Ator Interessado, Averbação, Cancelamento, Cancelamento por Substituição, CCe, Comprovante de Entrega, Conciliação Financeira, EPEC, EPEC NFC-e, Genérico, Insucesso na Entrega, Manifestação do Destinatário, Prorrogação/Industrialização, Suframa (Internaliza e Vistoria) |

Não incluídos: arquivos `.bak`, `tmp0000.xsd` (não referenciado) e XMLs de exemplo dos ZIPs.

Atualização: substituir a pasta do pacote por uma nova versão (ex.: `PL_010j_v1.00`) e ajustar
`EficazFramework.SPED.Validators.NFeSchemaPackages` para apontar para ela.
