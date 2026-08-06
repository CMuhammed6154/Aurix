namespace Aurix.Domain.Common;

/// <summary>Firma DB kaydı — firma kapsamı zorunlu.</summary>
public interface IFirmaBaglamli
{
    int FirmaId { get; }
}

/// <summary>Şube kapsamlı ERP kaydı.</summary>
public interface ISubeBaglamli : IFirmaBaglamli
{
    int SubeId { get; }
}

/// <summary>Aktif / pasif durumu olan kayıt.</summary>
public interface IAktiflikDurumlu
{
    bool AktifMi { get; }
}

/// <summary>Oluşturma / güncelleme denetim bilgisi.</summary>
public interface IDenetimBilgili
{
    DateTime OlusturmaTarihi { get; }
    int? OlusturanKullaniciId { get; }
    DateTime? GuncellemeTarihi { get; }
    int? GuncelleyenKullaniciId { get; }
}
