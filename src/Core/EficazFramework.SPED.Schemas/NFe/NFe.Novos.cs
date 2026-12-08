namespace EficazFramework.SPED.Schemas.NFe;

// Grupos adicionados a partir dos XSDs do PL 010i (NT 2025.002 v1.60 e NT 2026.011).

[Serializable]
public partial class TIdentificacaoAdicional
{
    [XmlElement("CPFAdicional")]
    public string CPFAdicional { get; set; }

    [XmlElement("CNPJAdicional")]
    public string CNPJAdicional { get; set; }
}

[Serializable]
public partial class DetalhamentoICMS_ICMSPrevistoPagtoAntecip
{
    [XmlIgnore]
    public decimal? vICMSPrevisto { get; set; }

    [XmlElement("vICMSPrevisto")]
    public string vICMSPrevisto_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vICMSPrevisto, 2, 2);
        set => vICMSPrevisto = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevICMSPrevisto_XML() => vICMSPrevisto.HasValue;
}

[Serializable]
public partial class DetalhamentoItemCombustivel_origComb
{
    [XmlElement("indImport")]
    public string indImport { get; set; }

    [XmlElement("cUFOrig")]
    public string cUFOrig { get; set; }

    [XmlIgnore]
    public decimal? pOrig { get; set; }

    [XmlElement("pOrig")]
    public string pOrig_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pOrig, 1, 4);
        set => pOrig = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepOrig_XML() => pOrig.HasValue;
}

[Serializable]
public partial class Emitente_gContranotaPR
{
    [XmlElement("cIndOpCN")]
    public string cIndOpCN { get; set; }
}

[Serializable]
public partial class TCompraGov
{
    [XmlElement("tpEnteGov")]
    public string tpEnteGov { get; set; }

    [XmlIgnore]
    public decimal? pRedutor { get; set; }

    [XmlElement("pRedutor")]
    public string pRedutor_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pRedutor, 2, 4);
        set => pRedutor = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepRedutor_XML() => pRedutor.HasValue;

    [XmlElement("tpOperGov")]
    public string tpOperGov { get; set; }

    [XmlElement("refDFeAnt")]
    public List<string> refDFeAnt { get; set; } = [];
}

[Serializable]
public partial class IdentificacaoNFe_gPagAntecipado
{
    [XmlElement("refNFe")]
    public List<string> refNFe { get; set; } = [];
}

[Serializable]
public partial class InformacoesNFe_autXML
{
    [XmlElement("CNPJ")]
    public string CNPJ { get; set; }

    [XmlElement("CPF")]
    public string CPF { get; set; }
}

[Serializable]
public partial class InformacoesNFe_infIntermed
{
    [XmlElement("CNPJ")]
    public string CNPJ { get; set; }

    [XmlElement("idCadIntTran")]
    public string idCadIntTran { get; set; }
}

[Serializable]
public partial class TPgtoVinc_gPgto
{
    [XmlAttribute("nPag")]
    public string nPag { get; set; }

    [XmlAttribute("idTransacao")]
    public string idTransacao { get; set; }

    [XmlElement("tpMeioPgto")]
    public string tpMeioPgto { get; set; }

    [XmlElement("CNPJReceb")]
    public string CNPJReceb { get; set; }

    [XmlElement("CNPJBasePSP")]
    public string CNPJBasePSP { get; set; }
}

[Serializable]
public partial class TPgtoVinc
{
    [XmlElement("gPgto")]
    public List<TPgtoVinc_gPgto> gPgto { get; set; } = [];
}

[Serializable]
public partial class TInfRespTec
{
    [XmlElement("CNPJ")]
    public string CNPJ { get; set; }

    [XmlElement("xContato")]
    public string xContato { get; set; }

    [XmlElement("email")]
    public string email { get; set; }

    [XmlElement("fone")]
    public string fone { get; set; }

    [XmlElement("idCSRT")]
    public string idCSRT { get; set; }

    [XmlElement("hashCSRT")]
    public string hashCSRT { get; set; }
}

[Serializable]
public partial class InformacoesNFe_infSolicNFF
{
    [XmlElement("xSolic")]
    public string xSolic { get; set; }
}

[Serializable]
public partial class InformacoesNFe_agropecuario_defensivo
{
    [XmlElement("nReceituario")]
    public string nReceituario { get; set; }

    [XmlElement("CPFRespTec")]
    public string CPFRespTec { get; set; }
}

[Serializable]
public partial class InformacoesNFe_agropecuario_guiaTransito
{
    [XmlElement("tpGuia")]
    public string tpGuia { get; set; }

    [XmlElement("UFGuia")]
    public string UFGuia { get; set; }

    [XmlElement("serieGuia")]
    public string serieGuia { get; set; }

    [XmlElement("nGuia")]
    public string nGuia { get; set; }
}

[Serializable]
public partial class InformacoesNFe_agropecuario
{
    [XmlElement("defensivo")]
    public List<InformacoesNFe_agropecuario_defensivo> defensivo { get; set; } = [];

    [XmlElement("guiaTransito")]
    public InformacoesNFe_agropecuario_guiaTransito guiaTransito { get; set; }
}

[Serializable]
public partial class TRSAKeyValueType
{
    [XmlElement("Modulus")]
    public string Modulus { get; set; }

    [XmlElement("Exponent")]
    public string Exponent { get; set; }
}

[Serializable]
public partial class InformacoesNFe_infPAA_PAASignature
{
    [XmlElement("SignatureValue")]
    public string SignatureValue { get; set; }

    [XmlElement("RSAKeyValue")]
    public TRSAKeyValueType RSAKeyValue { get; set; }
}

[Serializable]
public partial class InformacoesNFe_infPAA
{
    [XmlElement("CNPJPAA")]
    public string CNPJPAA { get; set; }

    [XmlElement("PAASignature")]
    public InformacoesNFe_infPAA_PAASignature PAASignature { get; set; }
}

[Serializable]
public partial class Item_obsItem_obsCont
{
    [XmlAttribute("xCampo")]
    public string xCampo { get; set; }

    [XmlElement("xTexto")]
    public string xTexto { get; set; }
}

[Serializable]
public partial class Item_obsItem_obsFisco
{
    [XmlAttribute("xCampo")]
    public string xCampo { get; set; }

    [XmlElement("xTexto")]
    public string xTexto { get; set; }
}

[Serializable]
public partial class Item_obsItem
{
    [XmlElement("obsCont")]
    public Item_obsItem_obsCont obsCont { get; set; }

    [XmlElement("obsFisco")]
    public Item_obsItem_obsFisco obsFisco { get; set; }
}

[Serializable]
public partial class Item_DFeReferenciado
{
    [XmlElement("chaveAcesso")]
    public string chaveAcesso { get; set; }

    [XmlElement("nItem")]
    public string nItem { get; set; }

    [XmlElement("indRefPerda")]
    public string indRefPerda { get; set; }
}

[Serializable]
public partial class Item_gPagAntecipado_gRefNFe
{
    [XmlElement("refNFe")]
    public string refNFe { get; set; }
}

[Serializable]
public partial class Item_gPagAntecipado
{
    [XmlElement("gRefNFe")]
    public List<Item_gPagAntecipado_gRefNFe> gRefNFe { get; set; } = [];
}

[Serializable]
public partial class Produto_gCred
{
    [XmlElement("cCredPresumido")]
    public string cCredPresumido { get; set; }

    [XmlIgnore]
    public decimal? pCredPresumido { get; set; }

    [XmlElement("pCredPresumido")]
    public string pCredPresumido_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pCredPresumido, 2, 4);
        set => pCredPresumido = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepCredPresumido_XML() => pCredPresumido.HasValue;

    [XmlIgnore]
    public decimal? vCredPresumido { get; set; }

    [XmlElement("vCredPresumido")]
    public string vCredPresumido_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCredPresumido, 2, 2);
        set => vCredPresumido = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCredPresumido_XML() => vCredPresumido.HasValue;
}

[Serializable]
public partial class Produto_detExport_exportInd
{
    [XmlElement("nRE")]
    public string nRE { get; set; }

    [XmlElement("chNFe")]
    public string chNFe { get; set; }

    [XmlIgnore]
    public decimal? qExport { get; set; }

    [XmlElement("qExport")]
    public string qExport_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qExport, 1, 4);
        set => qExport = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqExport_XML() => qExport.HasValue;
}

[Serializable]
public partial class Produto_detExport
{
    [XmlElement("nDraw")]
    public string nDraw { get; set; }

    [XmlElement("exportInd")]
    public Produto_detExport_exportInd exportInd { get; set; }
}

[Serializable]
public partial class Produto_infProdNFF
{
    [XmlElement("cProdFisco")]
    public string cProdFisco { get; set; }

    [XmlElement("cOperNFF")]
    public string cOperNFF { get; set; }
}

[Serializable]
public partial class Produto_infProdEmb
{
    [XmlElement("xEmb")]
    public string xEmb { get; set; }

    [XmlIgnore]
    public decimal? qVolEmb { get; set; }

    [XmlElement("qVolEmb")]
    public string qVolEmb_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qVolEmb, 1, 3);
        set => qVolEmb = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqVolEmb_XML() => qVolEmb.HasValue;

    [XmlElement("uEmb")]
    public string uEmb { get; set; }
}

[Serializable]
public partial class Produto_identProd
{
    [XmlElement("tpIdentProd")]
    public string tpIdentProd { get; set; }

    [XmlElement("cIdentProd")]
    public string cIdentProd { get; set; }

    [XmlElement("indAutomotor")]
    public string indAutomotor { get; set; }
}
