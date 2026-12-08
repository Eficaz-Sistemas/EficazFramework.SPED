using System.Runtime.Serialization;

namespace EficazFramework.SPED.Schemas.NFe;

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum TipoArma
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_TipoArma_UsoPermitido")]
    [System.Xml.Serialization.XmlEnum("0")]
    UsoPermitido = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_TipoArma_UsoRestrito")]
    [System.Xml.Serialization.XmlEnum("1")]
    UsoRestrito = 1,
    [System.ComponentModel.Description("Enum_NotAnOption")]
    [System.Xml.Serialization.XmlIgnore()]
    NA = 999
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VeiculoTipoOperacao
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoTipoOperacao_VendaConc")]
    [System.Xml.Serialization.XmlEnum("1")]
    VendaConcessionaria = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoTipoOperacao_FatConsFinal")]
    [System.Xml.Serialization.XmlEnum("2")]
    FatConsFinal = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoTipoOperacao_VendaDirGrandesCons")]
    [System.Xml.Serialization.XmlEnum("3")]
    GrandesConsumidores = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoTipoOperacao_Outros")]
    [System.Xml.Serialization.XmlEnum("0")]
    Outros = 0
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VeiculoTipoCombustivel
{
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_Alcool")]
    [System.Xml.Serialization.XmlEnum("01")]
    Alcool = 1,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_Alcool")]
    [System.Xml.Serialization.XmlEnum("1")]
    Alcool_v3 = 1,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_Gasolina")]
    [System.Xml.Serialization.XmlEnum("02")]
    Gasolina = 2,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_Gasolina")]
    [System.Xml.Serialization.XmlEnum("2")]
    Gasolina_v3 = 2,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_Diesel")]
    [System.Xml.Serialization.XmlEnum("03")]
    Diesel = 3,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_Diesel")]
    [System.Xml.Serialization.XmlEnum("3")]
    Diesel_v3 = 3,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_Gasogenio")]
    [System.Xml.Serialization.XmlEnum("04")]
    Gasogenio = 4,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_GasMetano")]
    [System.Xml.Serialization.XmlEnum("05")]
    GasMetano = 5,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_ElfontIN")]
    [System.Xml.Serialization.XmlEnum("06")]
    ElfontIN = 6,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_ElfontEX")]
    [System.Xml.Serialization.XmlEnum("07")]
    ElfontEX = 7,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_GasolinaGNC")]
    [System.Xml.Serialization.XmlEnum("08")]
    Gasolina_GNV = 8,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_AlcoolGNC")]
    [System.Xml.Serialization.XmlEnum("09")]
    Alcool_GNC = 9,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_DieselGNC")]
    [System.Xml.Serialization.XmlEnum("10")]
    Diesel_GNC = 10,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_AlcoolGasolina")]
    [System.Xml.Serialization.XmlEnum("12")]
    Alcool_Gasolina = 12,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_AlcoolGasolinaGNV")]
    [System.Xml.Serialization.XmlEnum("13")]
    Alcool_Gasolina_GNV = 13,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_AlcoolGasolina")]
    [System.Xml.Serialization.XmlEnum("16")]
    Alcool_Gasolina_v3 = 16,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_AlcoolGasolinaGNV")]
    [System.Xml.Serialization.XmlEnum("17")]
    Alcool_Gasolina_GNV_v3 = 17,
    [System.ComponentModel.Description("Enum_VeiculoTipoCombustivel_GasolinaEletrico")]
    [System.Xml.Serialization.XmlEnum("18")]
    GasolinaEletrico = 18,
    [System.ComponentModel.Description("Enum_NotAnOption")]
    [System.Xml.Serialization.XmlIgnore()]
    NA = 999
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VeiculoCondicaoChassi
{
    [System.ComponentModel.Description("Enum_VeiculoCondicaoChassi_Remarcado")]
    [System.Xml.Serialization.XmlEnum("R")]
    R,
    [System.ComponentModel.Description("Enum_VeiculoCondicaoChassi_Normal")]
    [System.Xml.Serialization.XmlEnum("N")]
    N
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VeiculoCondicao
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoCondicao_Acabado")]
    [System.Xml.Serialization.XmlEnum("1")]
    Acabad0 = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoCondicao_Inacabado")]
    [System.Xml.Serialization.XmlEnum("2")]
    Inacabado = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoCondicao_SemiAcabado")]
    [System.Xml.Serialization.XmlEnum("3")]
    SemiAcabado = 3
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VeiculoRestricao
{

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoRestricao_None")]
    [System.Xml.Serialization.XmlEnum("0")]
    NaoHa = 0,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoRestricao_AlienacaoFiduciaria")]
    [System.Xml.Serialization.XmlEnum("1")]
    AlienacaoFiduciaria = 1,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoRestricao_ArrendMercantil")]
    [System.Xml.Serialization.XmlEnum("2")]
    ArrendamentoMercantil = 2,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoRestricao_ReservaDominio")]
    [System.Xml.Serialization.XmlEnum("3")]
    ReservaDominio = 3,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoRestricao_Penhor")]
    [System.Xml.Serialization.XmlEnum("4")]
    PenhorVeiculos = 4,

    /// <remarks/>
    [System.ComponentModel.Description("Enum_VeiculoRestricao_Outras")]
    [System.Xml.Serialization.XmlEnum("9")]
    Outras = 9
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VeiculoTipo
{
    [System.ComponentModel.Description("Enum_VeiculoTipo_Bicicleta")]
    [System.Xml.Serialization.XmlEnum("1")]
    Bicicleta = 1,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Bicicleta")]
    [System.Xml.Serialization.XmlEnum("01")]
    Bicicleta_v3 = 1,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Ciclomoto")]
    [System.Xml.Serialization.XmlEnum("2")]
    Ciclomoto = 2,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Motoneta")]
    [System.Xml.Serialization.XmlEnum("3")]
    Motoneta = 3,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Motociclo")]
    [System.Xml.Serialization.XmlEnum("4")]
    Motociclo = 4,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Motociclo")]
    [System.Xml.Serialization.XmlEnum("04")]
    Motociclo_v3 = 4,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Triciclo")]
    [System.Xml.Serialization.XmlEnum("5")]
    Triciclo = 5,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Automovel")]
    [System.Xml.Serialization.XmlEnum("6")]
    Automovel = 6,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Automovel")]
    [System.Xml.Serialization.XmlEnum("06")]
    Automovel_v3 = 6,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Microonibus")]
    [System.Xml.Serialization.XmlEnum("7")]
    Microonibus = 7,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Microonibus")]
    [System.Xml.Serialization.XmlEnum("07")]
    Microonibus_v3 = 7,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Onibus")]
    [System.Xml.Serialization.XmlEnum("8")]
    Onibus = 8,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Bonde")]
    [System.Xml.Serialization.XmlEnum("9")]
    Bonde = 9,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Reboque")]
    [System.Xml.Serialization.XmlEnum("10")]
    Reboque = 10,
    [System.ComponentModel.Description("Enum_VeiculoTipo_SemiReboque")]
    [System.Xml.Serialization.XmlEnum("11")]
    SemiReboque = 11,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Charrete")]
    [System.Xml.Serialization.XmlEnum("12")]
    Charrete = 12,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Caminhoneta")]
    [System.Xml.Serialization.XmlEnum("13")]
    Caminhoneta = 13,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Caminhao")]
    [System.Xml.Serialization.XmlEnum("14")]
    Caminhao = 14,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Carroca")]
    [System.Xml.Serialization.XmlEnum("15")]
    Carroça = 15,
    [System.ComponentModel.Description("Enum_VeiculoTipo_CarroDeMao")]
    [System.Xml.Serialization.XmlEnum("16")]
    CarrodeMao = 16,
    [System.ComponentModel.Description("Enum_VeiculoTipo_CTrator")]
    [System.Xml.Serialization.XmlEnum("17")]
    CTrator = 17,
    [System.ComponentModel.Description("Enum_VeiculoTipo_TratorRodas")]
    [System.Xml.Serialization.XmlEnum("18")]
    TratordeRodas = 18,
    [System.ComponentModel.Description("Enum_VeiculoTipo_TratorMisto")]
    [System.Xml.Serialization.XmlEnum("19")]
    TratorMisto = 19,
    [System.ComponentModel.Description("Enum_VeiculoTipo_TratorEsteira")]
    [System.Xml.Serialization.XmlEnum("20")]
    TratordeEsteiras = 20,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Quadriciclo")]
    [System.Xml.Serialization.XmlEnum("21")]
    Quadriciclo = 21,
    [System.ComponentModel.Description("Enum_VeiculoTipo_EspOnibus")]
    [System.Xml.Serialization.XmlEnum("22")]
    EspOnibus = 22,
    [System.ComponentModel.Description("Enum_VeiculoTipo_MistoCAM")]
    [System.Xml.Serialization.XmlEnum("23")]
    MistoCAM = 23,
    [System.ComponentModel.Description("Enum_VeiculoTipo_CargaCAM")]
    [System.Xml.Serialization.XmlEnum("24")]
    CargaCAM = 24,
    [System.ComponentModel.Description("Enum_VeiculoTipo_Utilitario")]
    [System.Xml.Serialization.XmlEnum("25")]
    Utilitario = 25,
    [System.ComponentModel.Description("Enum_VeiculoTipo_MotorCasa")]
    [System.Xml.Serialization.XmlEnum("26")]
    MotorCasa = 26,
    [System.ComponentModel.Description("Enum_NotAnOption")]
    [System.Xml.Serialization.XmlIgnore()]
    NA = 999
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VeiculoEspecie
{
    [System.ComponentModel.Description("Enum_VeciculoEspecie_Desconhecido")]
    [System.Xml.Serialization.XmlEnum("0")]
    Desconhecido = 0,
    [System.ComponentModel.Description("Enum_VeciculoEspecie_Passageiro")]
    [System.Xml.Serialization.XmlEnum("1")]
    Passageiro = 1,
    [System.ComponentModel.Description("Enum_VeciculoEspecie_Carga")]
    [System.Xml.Serialization.XmlEnum("2")]
    Carga = 2,
    [System.ComponentModel.Description("Enum_VeciculoEspecie_Misto")]
    [System.Xml.Serialization.XmlEnum("3")]
    Misto = 3,
    [System.ComponentModel.Description("Enum_VeciculoEspecie_Corrida")]
    [System.Xml.Serialization.XmlEnum("4")]
    Corrida = 4,
    [System.ComponentModel.Description("Enum_VeciculoEspecie_Tracao")]
    [System.Xml.Serialization.XmlEnum("5")]
    Tracao = 5,
    [System.ComponentModel.Description("Enum_VeciculoEspecie_Especial")]
    [System.Xml.Serialization.XmlEnum("6")]
    Especial = 6,
    [System.ComponentModel.Description("Enum_NotAnOption")]
    [System.Xml.Serialization.XmlIgnore()]
    NA = 999
}

[Serializable()]
[System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://www.portalfiscal.inf.br/nfe")]
public enum VeiculoCorDENATRAN
{
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Amarelo")]
    [System.Xml.Serialization.XmlEnum("1")]
    Amarelo = 1,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Amarelo")]
    [System.Xml.Serialization.XmlEnum("01")]
    Amarelo_V4 = 1,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Azul")]
    [System.Xml.Serialization.XmlEnum("2")]
    Azul = 2,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Azul")]
    [System.Xml.Serialization.XmlEnum("02")]
    Azul_V4 = 2,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Bege")]
    [System.Xml.Serialization.XmlEnum("3")]
    Bege = 3,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Bege")]
    [System.Xml.Serialization.XmlEnum("03")]
    Bege_V4 = 3,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Branca")]
    [System.Xml.Serialization.XmlEnum("4")]
    Branca = 4,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Branca")]
    [System.Xml.Serialization.XmlEnum("04")]
    Branca_v3 = 4,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Cinza")]
    [System.Xml.Serialization.XmlEnum("5")]
    Cinza = 5,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Cinza")]
    [System.Xml.Serialization.XmlEnum("05")]
    Cinza_V4 = 5,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Dourada")]
    [System.Xml.Serialization.XmlEnum("6")]
    Dourada = 6,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Dourada")]
    [System.Xml.Serialization.XmlEnum("06")]
    Dourada_V4 = 6,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Grena")]
    [System.Xml.Serialization.XmlEnum("7")]
    Grena = 7,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Grena")]
    [System.Xml.Serialization.XmlEnum("07")]
    Grena_V4 = 7,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Laranja")]
    [System.Xml.Serialization.XmlEnum("8")]
    Laranja = 8,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Laranja")]
    [System.Xml.Serialization.XmlEnum("08")]
    Laranja_V4 = 8,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Marrom")]
    [System.Xml.Serialization.XmlEnum("9")]
    Marrom = 9,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Marrom")]
    [System.Xml.Serialization.XmlEnum("09")]
    Marrom_V4 = 9,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Prata")]
    [System.Xml.Serialization.XmlEnum("10")]
    Prata = 10,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Preta")]
    [System.Xml.Serialization.XmlEnum("11")]
    Preta = 11,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Rosa")]
    [System.Xml.Serialization.XmlEnum("12")]
    Rosa = 12,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Roxa")]
    [System.Xml.Serialization.XmlEnum("13")]
    Roxa = 13,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Verde")]
    [System.Xml.Serialization.XmlEnum("14")]
    Verde = 14,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Vermelha")]
    [System.Xml.Serialization.XmlEnum("15")]
    Vermelha = 15,
    [System.ComponentModel.Description("Enum_VeiculoCorDenatran_Fantasia")]
    [System.Xml.Serialization.XmlEnum("16")]
    Fantasia = 16
}
