namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Converte XML da NFS-e Nacional no leiaute 1.00/1.01 para a forma do leiaute 1.02, apenas para <b>leitura</b>
/// (retrocompatibilidade): as classes do pacote modelam a 1.02, e a escrita/emissão é sempre 1.02.
/// </summary>
/// <remarks>
/// A conversão é aproximada onde a 1.02 mudou a semântica: deduções/reduções (<c>vDedRed</c>) e reembolsos/repasses
/// (<c>gReeRepRes</c>) viram ajustes de base de cálculo (<c>vAjusteBC</c>), <c>tpDedRed</c> 1/3/4 são mapeados para
/// 99/103/199 e o imóvel passa a ser descrito como unidade imobiliária (<c>gUnidImob</c>). O documento original
/// (inclusive assinado) deve ser guardado como XML bruto.
/// </remarks>
internal static class NFSeV101Upgrader
{
    private static readonly XNamespace Ns = "http://www.sped.fazenda.gov.br/nfse";
    internal const string VersaoAtual = "1.02";

    /// <summary>
    /// Retorna o XML no leiaute 1.02; se já estiver na 1.02 (ou não for um documento da NFS-e Nacional) devolve o próprio texto.
    /// </summary>
    /// <param name="xml">XML lido.</param>
    /// <param name="versaoOriginal">Versão declarada no documento quando houve conversão; senão <c>null</c>.</param>
    public static string Upgrade(string xml, out string? versaoOriginal)
    {
        versaoOriginal = null;
        if (string.IsNullOrWhiteSpace(xml))
            return xml;

        var doc = XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
        var root = doc.Root;
        if (root is null || root.Name.Namespace != Ns)
            return xml;

        var versao = (string?)root.Attribute("versao");
        if (versao is not ("1.00" or "1.01"))
            return xml;

        versaoOriginal = versao;
        foreach (var el in doc.Descendants().Where(e => e.Name.Namespace == Ns && e.Attribute("versao") is { } a && a.Value is "1.00" or "1.01").ToList())
            el.SetAttributeValue("versao", VersaoAtual);

        foreach (var infDps in doc.Descendants(Ns + "infDPS").ToList())
            UpgradeInfDps(infDps);
        foreach (var infNfse in doc.Descendants(Ns + "infNFSe").ToList())
            UpgradeInfNfse(infNfse);

        return doc.Declaration is null ? doc.ToString(SaveOptions.DisableFormatting) : doc.Declaration + doc.ToString(SaveOptions.DisableFormatting);
    }

    private static void UpgradeInfNfse(XElement inf)
    {
        Rename(inf.Element(Ns + "valores"), "vCalcDR", "vCalcAjusteBCISSQN");
        Rename(inf.Element(Ns + "IBSCBS")?.Element(Ns + "valores"), "vCalcReeRepRes", "vCalcAjusteBCIBSCBS");
    }

    private static void UpgradeInfDps(XElement inf)
    {
        var ibscbs = inf.Element(Ns + "IBSCBS");

        // finNFSe, indDest e dest sobem do grupo IBSCBS para infDPS
        if (ibscbs is not null)
        {
            foreach (var nome in new[] { "finNFSe", "indDest", "dest" })
            {
                if (ibscbs.Element(Ns + nome) is { } e)
                {
                    e.Remove();
                    Inserir(inf, e);
                }
            }
        }

        // comércio exterior
        if (inf.Element(Ns + "serv")?.Element(Ns + "comExt") is { } comExt)
        {
            Rename(comExt, "nDI", "nDUIMP");
            Rename(comExt, "nRE", "nDUE");
            Rename(comExt, "vServMoeda", "vFatura");
            if (comExt.Element(Ns + "mdPrestacao") is { } md && md.Value.Trim() == "4")
                md.Value = "3"; // Movimento temporário de pessoas físicas (1.01: 4; 1.02: 3). O 3 da 1.01 (presença comercial) não existe na 1.02.
        }

        var vaj = inf.Element(Ns + "valores");
        if (vaj?.Element(Ns + "vDedRed") is { } dedRed)
        {
            dedRed.Name = Ns + "vAjusteBC";
            Rename(dedRed, "pDR", "pAjusteBCISSQN");
            Rename(dedRed, "vDR", "vAjusteBCISSQN");
            if (dedRed.Element(Ns + "documentos") is { } docs)
            {
                foreach (var d in docs.Elements(Ns + "docDedRed").ToList())
                    d.ReplaceWith(ConverterDocDedRed(d));
                foreach (var d in docs.Elements(Ns + "docDedRed").ToList())
                    d.Name = Ns + "docAjusteBC";
            }
        }

        if (ibscbs is null)
            return;

        // gReeRepRes -> vAjusteBC/documentos/docAjusteBC
        var valoresIbs = ibscbs.Element(Ns + "valores");
        if (valoresIbs?.Element(Ns + "gReeRepRes") is { } ree)
        {
            var docsAjuste = ree.Element(Ns + "documentos") is { } lista
                ? lista.Elements().Select(ConverterDocReeRepRes).ToList()
                : [];
            ree.Remove();
            if (docsAjuste.Count > 0)
            {
                var valoresDps = inf.Element(Ns + "valores") ?? Criar(inf, "valores");
                var ajuste = valoresDps.Element(Ns + "vAjusteBC") ?? Criar(valoresDps, "vAjusteBC");
                var documentos = ajuste.Element(Ns + "documentos") ?? Criar(ajuste, "documentos");
                foreach (var d in docsAjuste)
                    documentos.Add(d);
            }
        }

        // CST/cClassTrib sobem de gIBSCBS para trib
        if (valoresIbs?.Element(Ns + "trib") is { } trib && trib.Element(Ns + "gIBSCBS") is { } g)
        {
            foreach (var nome in new[] { "CST", "cClassTrib" })
            {
                if (g.Element(Ns + nome) is { } e)
                {
                    e.Remove();
                    trib.AddFirst(e);
                }
            }
            // preserva a ordem CST, cClassTrib
            if (trib.Element(Ns + "cClassTrib") is { } cc && trib.Element(Ns + "CST") is { } cst && cc.IsBefore(cst))
            {
                cc.Remove();
                cst.AddAfterSelf(cc);
            }
        }

        // imóvel: inscImobFisc/cCIB/end -> cMun? + gUnidImob
        if (ibscbs.Element(Ns + "imovel") is { } imovel && imovel.Element(Ns + "gUnidImob") is null)
        {
            var unidade = new XElement(Ns + "gUnidImob");
            foreach (var e in imovel.Elements().ToList())
            {
                e.Remove();
                if (e.Name == Ns + "end")
                    e.Elements(Ns + "endExt").Remove();
                unidade.Add(e);
            }
            imovel.Add(unidade);
        }
    }

    private static XElement ConverterDocDedRed(XElement d)
    {
        var novo = new XElement(Ns + "docDedRed");
        var tipo = Texto(d, "tpDedRed");
        novo.Add(new XElement(Ns + "tpAjusteBC", tipo switch { "1" => "99", "3" => "103", "4" => "199", _ => tipo }));
        Copiar(d, novo, "xDescOutDed", "xTpAjusteBC");
        Copiar(d, novo, "vDedutivelRedutivel", "vTotDoc");
        Copiar(d, novo, "vDeducaoReducao", "vAjusteAplic");
        Copiar(d, novo, "dtEmiDoc", "dtEmiDoc");

        if (Texto(d, "chNFSe") is { } chNfse)
            novo.Add(new XElement(Ns + "dFeNacional", new XElement(Ns + "tipoChaveDFe", "1"), new XElement(Ns + "chaveDFe", chNfse)));
        else if (Texto(d, "chNFe") is { } chNfe)
            novo.Add(new XElement(Ns + "dFeNacional", new XElement(Ns + "tipoChaveDFe", "2"), new XElement(Ns + "chaveDFe", chNfe)));
        else if (d.Element(Ns + "NFSeMun") is { } mun)
            novo.Add(new XElement(Ns + "docFiscalOutro",
                new XElement(Ns + "cMunDocFiscal", Texto(mun, "cMunNFSeMun")),
                new XElement(Ns + "nDocFiscal", Texto(mun, "nNFSeMun")),
                new XElement(Ns + "xDocFiscal", $"NFS-e municipal (cód. verificação {Texto(mun, "cVerifNFSeMun")})")));
        else if (d.Element(Ns + "NFNFS") is { } nf)
            novo.Add(new XElement(Ns + "docOutro",
                new XElement(Ns + "nDoc", Texto(nf, "nNFS")),
                new XElement(Ns + "xDoc", $"NF/NFS modelo {Texto(nf, "modNFS")} série {Texto(nf, "serieNFS")}")));
        else if (Texto(d, "nDocFisc") is { } docFisc)
            novo.Add(new XElement(Ns + "docOutro", new XElement(Ns + "nDoc", docFisc), new XElement(Ns + "xDoc", "Documento fiscal")));
        else if (Texto(d, "nDoc") is { } doc)
            novo.Add(new XElement(Ns + "docOutro", new XElement(Ns + "nDoc", doc), new XElement(Ns + "xDoc", "Documento não fiscal")));

        if (d.Element(Ns + "fornec") is { } fornec)
            novo.Add(new XElement(fornec));
        return novo;
    }

    private static XElement ConverterDocReeRepRes(XElement d)
    {
        var novo = new XElement(Ns + "docAjusteBC");
        var tipo = Texto(d, "tpReeRepRes");
        novo.Add(new XElement(Ns + "tpAjusteBC", tipo switch { "01" => "101", "02" => "102", "03" => "103", "04" => "104", "99" => "199", _ => tipo ?? "199" }));
        Copiar(d, novo, "xTpReeRepRes", "xTpAjusteBC");
        var valor = Texto(d, "vlrReeRepRes");
        novo.Add(new XElement(Ns + "vTotDoc", valor), new XElement(Ns + "vAjusteAplic", valor));
        Copiar(d, novo, "dtEmiDoc", "dtEmiDoc");
        Copiar(d, novo, "dtCompDoc", "dtCompDoc");
        foreach (var nome in new[] { "dFeNacional", "docFiscalOutro", "docOutro", "fornec" })
            if (d.Element(Ns + nome) is { } e)
                novo.Add(new XElement(e));
        return novo;
    }

    private static string? Texto(XElement pai, string nome) => pai.Element(Ns + nome)?.Value.Trim() is { Length: > 0 } t ? t : null;

    private static void Copiar(XElement origem, XElement destino, string de, string para)
    {
        if (Texto(origem, de) is { } v)
            destino.Add(new XElement(Ns + para, v));
    }

    private static void Rename(XElement? pai, string de, string para)
    {
        if (pai?.Element(Ns + de) is { } e)
            e.Name = Ns + para;
    }

    private static XElement Criar(XElement pai, string nome)
    {
        var e = new XElement(Ns + nome);
        pai.Add(e);
        return e;
    }

    // finNFSe/indDest/dest: antes de "serv" (a ordem exata é irrelevante para a leitura)
    private static void Inserir(XElement inf, XElement e)
    {
        if (inf.Element(Ns + "serv") is { } serv)
            serv.AddBeforeSelf(e);
        else
            inf.Add(e);
    }
}
