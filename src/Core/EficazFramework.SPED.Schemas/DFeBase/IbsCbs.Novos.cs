namespace EficazFramework.SPED.Schemas.DFeBase;

// Grupos adicionados a partir dos XSDs do PL 010i (NT 2025.002 v1.60 e NT 2026.011).

[Serializable]
public partial class TALCZFMCBS_NFe
{
    [XmlElement("tpALCZFMCBS")]
    public string tpALCZFMCBS { get; set; }

    [XmlElement("nProcSuframa")]
    public string nProcSuframa { get; set; }

    [XmlIgnore]
    public decimal? pAliqEfetRegCBS { get; set; }

    [XmlElement("pAliqEfetRegCBS")]
    public string pAliqEfetRegCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pAliqEfetRegCBS, 2, 4);
        set => pAliqEfetRegCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepAliqEfetRegCBS_XML() => pAliqEfetRegCBS.HasValue;

    [XmlIgnore]
    public decimal? vTribRegCBS { get; set; }

    [XmlElement("vTribRegCBS")]
    public string vTribRegCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vTribRegCBS, 2, 2);
        set => vTribRegCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevTribRegCBS_XML() => vTribRegCBS.HasValue;
}

[Serializable]
public partial class IbsCbs_gRedBC
{
    [XmlIgnore]
    public decimal? vRedBCIBS { get; set; }

    [XmlElement("vRedBCIBS")]
    public string vRedBCIBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vRedBCIBS, 2, 2);
        set => vRedBCIBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevRedBCIBS_XML() => vRedBCIBS.HasValue;

    [XmlIgnore]
    public decimal? vRedBCCBS { get; set; }

    [XmlElement("vRedBCCBS")]
    public string vRedBCCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vRedBCCBS, 2, 2);
        set => vRedBCCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevRedBCCBS_XML() => vRedBCCBS.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdRem_gMonoPadrao
{
    [XmlIgnore]
    public decimal? qBCMono { get; set; }

    [XmlElement("qBCMono")]
    public string qBCMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCMono, 4, 4);
        set => qBCMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCMono_XML() => qBCMono.HasValue;

    [XmlIgnore]
    public decimal? adRemIBS { get; set; }

    [XmlElement("adRemIBS")]
    public string adRemIBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(adRemIBS, 2, 4);
        set => adRemIBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeadRemIBS_XML() => adRemIBS.HasValue;

    [XmlIgnore]
    public decimal? vIBSMono { get; set; }

    [XmlElement("vIBSMono")]
    public string vIBSMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSMono, 2, 2);
        set => vIBSMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSMono_XML() => vIBSMono.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdRem_gMonoReten
{
    [XmlIgnore]
    public decimal? qBCMonoReten { get; set; }

    [XmlElement("qBCMonoReten")]
    public string qBCMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCMonoReten, 4, 4);
        set => qBCMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCMonoReten_XML() => qBCMonoReten.HasValue;

    [XmlIgnore]
    public decimal? adRemIBSReten { get; set; }

    [XmlElement("adRemIBSReten")]
    public string adRemIBSReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(adRemIBSReten, 2, 4);
        set => adRemIBSReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeadRemIBSReten_XML() => adRemIBSReten.HasValue;

    [XmlIgnore]
    public decimal? vIBSMonoReten { get; set; }

    [XmlElement("vIBSMonoReten")]
    public string vIBSMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSMonoReten, 2, 2);
        set => vIBSMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSMonoReten_XML() => vIBSMonoReten.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdRem_gMonoRet
{
    [XmlIgnore]
    public decimal? vIBSMonoRet { get; set; }

    [XmlElement("vIBSMonoRet")]
    public string vIBSMonoRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSMonoRet, 2, 2);
        set => vIBSMonoRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSMonoRet_XML() => vIBSMonoRet.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdRem_gpBioDiferenca
{
    [XmlIgnore]
    public decimal? qBCBioComb { get; set; }

    [XmlElement("qBCBioComb")]
    public string qBCBioComb_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCBioComb, 4, 4);
        set => qBCBioComb = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCBioComb_XML() => qBCBioComb.HasValue;

    [XmlIgnore]
    public decimal? vIBSDiferenca { get; set; }

    [XmlElement("vIBSDiferenca")]
    public string vIBSDiferenca_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSDiferenca, 2, 2);
        set => vIBSDiferenca = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSDiferenca_XML() => vIBSDiferenca.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdRem
{
    [XmlElement("gMonoPadrao")]
    public TMonofasia_gIBSMonoAdRem_gMonoPadrao gMonoPadrao { get; set; }

    [XmlElement("gMonoReten")]
    public TMonofasia_gIBSMonoAdRem_gMonoReten gMonoReten { get; set; }

    [XmlElement("gMonoRet")]
    public TMonofasia_gIBSMonoAdRem_gMonoRet gMonoRet { get; set; }

    [XmlElement("gpBioDiferenca")]
    public TMonofasia_gIBSMonoAdRem_gpBioDiferenca gpBioDiferenca { get; set; }
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdValorem_gMonoPadrao
{
    [XmlIgnore]
    public decimal? vBCMono { get; set; }

    [XmlElement("vBCMono")]
    public string vBCMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vBCMono, 2, 2);
        set => vBCMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevBCMono_XML() => vBCMono.HasValue;

    [XmlIgnore]
    public decimal? pAliqMonoUF { get; set; }

    [XmlElement("pAliqMonoUF")]
    public string pAliqMonoUF_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pAliqMonoUF, 2, 4);
        set => pAliqMonoUF = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepAliqMonoUF_XML() => pAliqMonoUF.HasValue;

    [XmlIgnore]
    public decimal? vIBSMonoUF { get; set; }

    [XmlElement("vIBSMonoUF")]
    public string vIBSMonoUF_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSMonoUF, 2, 2);
        set => vIBSMonoUF = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSMonoUF_XML() => vIBSMonoUF.HasValue;

    [XmlIgnore]
    public decimal? pAliqMonoMun { get; set; }

    [XmlElement("pAliqMonoMun")]
    public string pAliqMonoMun_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pAliqMonoMun, 2, 4);
        set => pAliqMonoMun = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepAliqMonoMun_XML() => pAliqMonoMun.HasValue;

    [XmlIgnore]
    public decimal? vIBSMonoMun { get; set; }

    [XmlElement("vIBSMonoMun")]
    public string vIBSMonoMun_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSMonoMun, 2, 2);
        set => vIBSMonoMun = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSMonoMun_XML() => vIBSMonoMun.HasValue;

    [XmlIgnore]
    public decimal? vIBSMono { get; set; }

    [XmlElement("vIBSMono")]
    public string vIBSMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSMono, 2, 2);
        set => vIBSMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSMono_XML() => vIBSMono.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdValorem_gMonoReten
{
    [XmlIgnore]
    public decimal? vBCMonoReten { get; set; }

    [XmlElement("vBCMonoReten")]
    public string vBCMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vBCMonoReten, 2, 2);
        set => vBCMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevBCMonoReten_XML() => vBCMonoReten.HasValue;

    [XmlIgnore]
    public decimal? pAliqMonoReten { get; set; }

    [XmlElement("pAliqMonoReten")]
    public string pAliqMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pAliqMonoReten, 2, 4);
        set => pAliqMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepAliqMonoReten_XML() => pAliqMonoReten.HasValue;

    [XmlIgnore]
    public decimal? vIBSMonoReten { get; set; }

    [XmlElement("vIBSMonoReten")]
    public string vIBSMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSMonoReten, 2, 2);
        set => vIBSMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSMonoReten_XML() => vIBSMonoReten.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdValorem_gMonoRet
{
    [XmlIgnore]
    public decimal? vIBSMonoRet { get; set; }

    [XmlElement("vIBSMonoRet")]
    public string vIBSMonoRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSMonoRet, 2, 2);
        set => vIBSMonoRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSMonoRet_XML() => vIBSMonoRet.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdValorem_gpBioDiferenca
{
    [XmlIgnore]
    public decimal? qBCBioComb { get; set; }

    [XmlElement("qBCBioComb")]
    public string qBCBioComb_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCBioComb, 4, 4);
        set => qBCBioComb = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCBioComb_XML() => qBCBioComb.HasValue;

    [XmlIgnore]
    public decimal? vIBSDiferenca { get; set; }

    [XmlElement("vIBSDiferenca")]
    public string vIBSDiferenca_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSDiferenca, 2, 2);
        set => vIBSDiferenca = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSDiferenca_XML() => vIBSDiferenca.HasValue;
}

[Serializable]
public partial class TMonofasia_gIBSMonoAdValorem
{
    [XmlElement("gMonoPadrao")]
    public TMonofasia_gIBSMonoAdValorem_gMonoPadrao gMonoPadrao { get; set; }

    [XmlElement("gMonoReten")]
    public TMonofasia_gIBSMonoAdValorem_gMonoReten gMonoReten { get; set; }

    [XmlElement("gMonoRet")]
    public TMonofasia_gIBSMonoAdValorem_gMonoRet gMonoRet { get; set; }

    [XmlElement("gpBioDiferenca")]
    public TMonofasia_gIBSMonoAdValorem_gpBioDiferenca gpBioDiferenca { get; set; }
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdRem_gMonoPadrao
{
    [XmlIgnore]
    public decimal? qBCMono { get; set; }

    [XmlElement("qBCMono")]
    public string qBCMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCMono, 4, 4);
        set => qBCMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCMono_XML() => qBCMono.HasValue;

    [XmlIgnore]
    public decimal? adRemCBS { get; set; }

    [XmlElement("adRemCBS")]
    public string adRemCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(adRemCBS, 2, 4);
        set => adRemCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeadRemCBS_XML() => adRemCBS.HasValue;

    [XmlIgnore]
    public decimal? vCBSMono { get; set; }

    [XmlElement("vCBSMono")]
    public string vCBSMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSMono, 2, 2);
        set => vCBSMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSMono_XML() => vCBSMono.HasValue;
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdRem_gMonoReten
{
    [XmlIgnore]
    public decimal? qBCMonoReten { get; set; }

    [XmlElement("qBCMonoReten")]
    public string qBCMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCMonoReten, 4, 4);
        set => qBCMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCMonoReten_XML() => qBCMonoReten.HasValue;

    [XmlIgnore]
    public decimal? adRemCBSReten { get; set; }

    [XmlElement("adRemCBSReten")]
    public string adRemCBSReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(adRemCBSReten, 2, 4);
        set => adRemCBSReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeadRemCBSReten_XML() => adRemCBSReten.HasValue;

    [XmlIgnore]
    public decimal? vCBSMonoReten { get; set; }

    [XmlElement("vCBSMonoReten")]
    public string vCBSMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSMonoReten, 2, 2);
        set => vCBSMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSMonoReten_XML() => vCBSMonoReten.HasValue;
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdRem_gMonoRet
{
    [XmlIgnore]
    public decimal? vCBSMonoRet { get; set; }

    [XmlElement("vCBSMonoRet")]
    public string vCBSMonoRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSMonoRet, 2, 2);
        set => vCBSMonoRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSMonoRet_XML() => vCBSMonoRet.HasValue;
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdRem_gpBioDiferenca
{
    [XmlIgnore]
    public decimal? qBCBioComb { get; set; }

    [XmlElement("qBCBioComb")]
    public string qBCBioComb_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCBioComb, 4, 4);
        set => qBCBioComb = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCBioComb_XML() => qBCBioComb.HasValue;

    [XmlIgnore]
    public decimal? vCBSDiferenca { get; set; }

    [XmlElement("vCBSDiferenca")]
    public string vCBSDiferenca_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSDiferenca, 2, 2);
        set => vCBSDiferenca = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSDiferenca_XML() => vCBSDiferenca.HasValue;
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdRem
{
    [XmlElement("gMonoPadrao")]
    public TMonofasia_gCBSMonoAdRem_gMonoPadrao gMonoPadrao { get; set; }

    [XmlElement("gMonoReten")]
    public TMonofasia_gCBSMonoAdRem_gMonoReten gMonoReten { get; set; }

    [XmlElement("gMonoRet")]
    public TMonofasia_gCBSMonoAdRem_gMonoRet gMonoRet { get; set; }

    [XmlElement("gpBioDiferenca")]
    public TMonofasia_gCBSMonoAdRem_gpBioDiferenca gpBioDiferenca { get; set; }
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdValorem_gMonoPadrao
{
    [XmlIgnore]
    public decimal? vBCMono { get; set; }

    [XmlElement("vBCMono")]
    public string vBCMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vBCMono, 2, 2);
        set => vBCMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevBCMono_XML() => vBCMono.HasValue;

    [XmlIgnore]
    public decimal? pAliqMonoCBS { get; set; }

    [XmlElement("pAliqMonoCBS")]
    public string pAliqMonoCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pAliqMonoCBS, 2, 4);
        set => pAliqMonoCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepAliqMonoCBS_XML() => pAliqMonoCBS.HasValue;

    [XmlIgnore]
    public decimal? vCBSMono { get; set; }

    [XmlElement("vCBSMono")]
    public string vCBSMono_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSMono, 2, 2);
        set => vCBSMono = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSMono_XML() => vCBSMono.HasValue;
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdValorem_gMonoReten
{
    [XmlIgnore]
    public decimal? vBCMonoReten { get; set; }

    [XmlElement("vBCMonoReten")]
    public string vBCMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vBCMonoReten, 2, 2);
        set => vBCMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevBCMonoReten_XML() => vBCMonoReten.HasValue;

    [XmlIgnore]
    public decimal? pAliqMonoReten { get; set; }

    [XmlElement("pAliqMonoReten")]
    public string pAliqMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pAliqMonoReten, 2, 4);
        set => pAliqMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepAliqMonoReten_XML() => pAliqMonoReten.HasValue;

    [XmlIgnore]
    public decimal? vCBSMonoReten { get; set; }

    [XmlElement("vCBSMonoReten")]
    public string vCBSMonoReten_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSMonoReten, 2, 2);
        set => vCBSMonoReten = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSMonoReten_XML() => vCBSMonoReten.HasValue;
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdValorem_gMonoRet
{
    [XmlIgnore]
    public decimal? vCBSMonoRet { get; set; }

    [XmlElement("vCBSMonoRet")]
    public string vCBSMonoRet_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSMonoRet, 2, 2);
        set => vCBSMonoRet = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSMonoRet_XML() => vCBSMonoRet.HasValue;
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdValorem_gpBioDiferenca
{
    [XmlIgnore]
    public decimal? qBCBioComb { get; set; }

    [XmlElement("qBCBioComb")]
    public string qBCBioComb_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(qBCBioComb, 4, 4);
        set => qBCBioComb = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializeqBCBioComb_XML() => qBCBioComb.HasValue;

    [XmlIgnore]
    public decimal? vCBSDiferenca { get; set; }

    [XmlElement("vCBSDiferenca")]
    public string vCBSDiferenca_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSDiferenca, 2, 2);
        set => vCBSDiferenca = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSDiferenca_XML() => vCBSDiferenca.HasValue;
}

[Serializable]
public partial class TMonofasia_gCBSMonoAdValorem
{
    [XmlElement("gMonoPadrao")]
    public TMonofasia_gCBSMonoAdValorem_gMonoPadrao gMonoPadrao { get; set; }

    [XmlElement("gMonoReten")]
    public TMonofasia_gCBSMonoAdValorem_gMonoReten gMonoReten { get; set; }

    [XmlElement("gMonoRet")]
    public TMonofasia_gCBSMonoAdValorem_gMonoRet gMonoRet { get; set; }

    [XmlElement("gpBioDiferenca")]
    public TMonofasia_gCBSMonoAdValorem_gpBioDiferenca gpBioDiferenca { get; set; }
}

[Serializable]
public partial class TotaisIbsCbsMonofasico_gEstornoCred
{
    [XmlIgnore]
    public decimal? vIBSEstCred { get; set; }

    [XmlElement("vIBSEstCred")]
    public string vIBSEstCred_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSEstCred, 2, 2);
        set => vIBSEstCred = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSEstCred_XML() => vIBSEstCred.HasValue;

    [XmlIgnore]
    public decimal? vCBSEstCred { get; set; }

    [XmlElement("vCBSEstCred")]
    public string vCBSEstCred_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSEstCred, 2, 2);
        set => vCBSEstCred = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSEstCred_XML() => vCBSEstCred.HasValue;
}

[Serializable]
public partial class TotaisIbsCbsMonofasico_gTribSN
{
    [XmlIgnore]
    public decimal? vIBSSN { get; set; }

    [XmlElement("vIBSSN")]
    public string vIBSSN_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSSN, 2, 2);
        set => vIBSSN = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSSN_XML() => vIBSSN.HasValue;

    [XmlIgnore]
    public decimal? vCBSSN { get; set; }

    [XmlElement("vCBSSN")]
    public string vCBSSN_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSSN, 2, 2);
        set => vCBSSN = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSSN_XML() => vCBSSN.HasValue;
}

[Serializable]
public partial class TAjusteCompet
{
    [XmlElement("competApur")]
    public string competApur { get; set; }

    [XmlIgnore]
    public decimal? vIBS { get; set; }

    [XmlElement("vIBS")]
    public string vIBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBS, 2, 2);
        set => vIBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBS_XML() => vIBS.HasValue;

    [XmlIgnore]
    public decimal? vCBS { get; set; }

    [XmlElement("vCBS")]
    public string vCBS_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBS, 2, 2);
        set => vCBS = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBS_XML() => vCBS.HasValue;
}

[Serializable]
public partial class TTribSN_gIBSSN
{
    [XmlIgnore]
    public decimal? pIBSSN { get; set; }

    [XmlElement("pIBSSN")]
    public string pIBSSN_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pIBSSN, 2, 4);
        set => pIBSSN = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepIBSSN_XML() => pIBSSN.HasValue;

    [XmlIgnore]
    public decimal? vIBSSN { get; set; }

    [XmlElement("vIBSSN")]
    public string vIBSSN_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSSN, 2, 2);
        set => vIBSSN = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSSN_XML() => vIBSSN.HasValue;
}

[Serializable]
public partial class TTribSN_gCBSSN
{
    [XmlIgnore]
    public decimal? pCBSSN { get; set; }

    [XmlElement("pCBSSN")]
    public string pCBSSN_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pCBSSN, 2, 4);
        set => pCBSSN = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepCBSSN_XML() => pCBSSN.HasValue;

    [XmlIgnore]
    public decimal? vCBSSN { get; set; }

    [XmlElement("vCBSSN")]
    public string vCBSSN_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSSN, 2, 2);
        set => vCBSSN = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSSN_XML() => vCBSSN.HasValue;
}

[Serializable]
public partial class TTribSN
{
    [XmlElement("gIBSSN")]
    public TTribSN_gIBSSN gIBSSN { get; set; }

    [XmlElement("gCBSSN")]
    public TTribSN_gCBSSN gCBSSN { get; set; }
}

[Serializable]
public partial class TEstornoCred_NFe
{
    [XmlIgnore]
    public decimal? vIBSEstCred { get; set; }

    [XmlElement("vIBSEstCred")]
    public string vIBSEstCred_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vIBSEstCred, 2, 2);
        set => vIBSEstCred = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevIBSEstCred_XML() => vIBSEstCred.HasValue;

    [XmlIgnore]
    public decimal? vCBSEstCred { get; set; }

    [XmlElement("vCBSEstCred")]
    public string vCBSEstCred_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCBSEstCred, 2, 2);
        set => vCBSEstCred = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCBSEstCred_XML() => vCBSEstCred.HasValue;

    [XmlElement("dPerda")]
    public string dPerda { get; set; }
}

[Serializable]
public partial class TCredPres
{
    [XmlIgnore]
    public decimal? pCredPres { get; set; }

    [XmlElement("pCredPres")]
    public string pCredPres_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(pCredPres, 2, 4);
        set => pCredPres = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializepCredPres_XML() => pCredPres.HasValue;

    [XmlIgnore]
    public decimal? vCredPres { get; set; }

    [XmlElement("vCredPres")]
    public string vCredPres_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCredPres, 2, 2);
        set => vCredPres = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCredPres_XML() => vCredPres.HasValue;

    [XmlIgnore]
    public decimal? vCredPresCondSus { get; set; }

    [XmlElement("vCredPresCondSus")]
    public string vCredPresCondSus_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vCredPresCondSus, 2, 2);
        set => vCredPresCondSus = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevCredPresCondSus_XML() => vCredPresCondSus.HasValue;
}

[Serializable]
public partial class TCredPresOper
{
    [XmlIgnore]
    public decimal? vBCCredPres { get; set; }

    [XmlElement("vBCCredPres")]
    public string vBCCredPres_XML
    {
        get => EficazFramework.SPED.Schemas.DfeFormat.Decimal(vBCCredPres, 2, 2);
        set => vBCCredPres = EficazFramework.SPED.Schemas.DfeFormat.ParseDecimal(value);
    }

    public bool ShouldSerializevBCCredPres_XML() => vBCCredPres.HasValue;

    [XmlElement("cCredPres")]
    public string cCredPres { get; set; }

    [XmlElement("xDecPag")]
    public string xDecPag { get; set; }

    [XmlElement("gIBSCredPres")]
    public TCredPres gIBSCredPres { get; set; }

    [XmlElement("gCBSCredPres")]
    public TCredPres gCBSCredPres { get; set; }
}
