using EficazFramework.SPED.Utilities.XML;
using System.Runtime.CompilerServices;

namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Informações relativas a bens imóveis IBSCBS (`TCRTCInfoImovel`).
/// </summary>
[XmlType("TCRTCInfoImovel", Namespace = "http://www.sped.fazenda.gov.br/nfse")]
public class TCRTCInfoImovel : NFSeNacionalBase
{
    private string? _inscImobFisc;
    private string? _cCIB;
    private TCEnderObraEvento? _end;

    [XmlElement("inscImobFisc")]
    public string? inscImobFisc
    {
        get => _inscImobFisc;
        set { _inscImobFisc = value; OnPropertyChanged(); }
    }

    [XmlElement("cCIB")]
    public string? cCIB
    {
        get => _cCIB;
        set { _cCIB = value; OnPropertyChanged(); }
    }

    [XmlElement("end")]
    public TCEnderObraEvento? end
    {
        get => _end;
        set { _end = value; OnPropertyChanged(); }
    }
}
