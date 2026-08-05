using Aurix.Application.DTOs;
using Aurix.Application.SubeContext;

namespace Aurix.Api.Tests;

public class SubeContextKurucuTests
{
    private static readonly Guid SubeGuid = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
    private static readonly Guid DigerGuid = Guid.Parse("11111111-2222-3333-4444-555555555555");

    private static SubeKayitOzeti Kayit(int firmaId = 10, bool aktif = true, Guid? guid = null) => new()
    {
        Id = 5,
        Guid = guid ?? SubeGuid,
        FirmaId = firmaId,
        AktifMi = aktif
    };

    [Fact]
    public void Gecerli_sube_context_olusturur()
    {
        var sonuc = SubeContextKurucu.Kur(
            firmaId: 10,
            kullaniciId: 3,
            yetkiliSubeIdleri: [5, 7],
            headerGuid: SubeGuid,
            kayit: Kayit());

        Assert.True(sonuc.Basarili);
        Assert.NotNull(sonuc.Context);
        Assert.Equal(10, sonuc.Context!.FirmaId);
        Assert.Equal(3, sonuc.Context.KullaniciId);
        Assert.Equal(5, sonuc.Context.SubeId);
        Assert.Equal(SubeGuid, sonuc.Context.SubeGuid);
    }

    [Fact]
    public void Baska_firmanin_subesi_ERR_SUBE_YETKI()
    {
        var sonuc = SubeContextKurucu.Kur(
            firmaId: 10,
            kullaniciId: 3,
            yetkiliSubeIdleri: [5],
            headerGuid: SubeGuid,
            kayit: Kayit(firmaId: 99));

        Assert.False(sonuc.Basarili);
        Assert.Equal(HataKodlari.SubeYetki, sonuc.HataKodu);
        Assert.Equal(403, sonuc.StatusCode);
    }

    [Fact]
    public void Yetkisiz_kullanici_subesi_ERR_SUBE_YETKI()
    {
        var sonuc = SubeContextKurucu.Kur(
            firmaId: 10,
            kullaniciId: 3,
            yetkiliSubeIdleri: [7, 8],
            headerGuid: SubeGuid,
            kayit: Kayit());

        Assert.False(sonuc.Basarili);
        Assert.Equal(HataKodlari.SubeYetki, sonuc.HataKodu);
    }

    [Fact]
    public void Pasif_sube_ERR_SUBE_PASIF()
    {
        var sonuc = SubeContextKurucu.Kur(
            firmaId: 10,
            kullaniciId: 3,
            yetkiliSubeIdleri: [5],
            headerGuid: SubeGuid,
            kayit: Kayit(aktif: false));

        Assert.False(sonuc.Basarili);
        Assert.Equal(HataKodlari.SubePasif, sonuc.HataKodu);
        Assert.Equal(403, sonuc.StatusCode);
    }

    [Fact]
    public void Bulunamayan_sube_ERR_SUBE_YETKI()
    {
        var sonuc = SubeContextKurucu.Kur(
            firmaId: 10,
            kullaniciId: 3,
            yetkiliSubeIdleri: [5],
            headerGuid: SubeGuid,
            kayit: null);

        Assert.False(sonuc.Basarili);
        Assert.Equal(HataKodlari.SubeYetki, sonuc.HataKodu);
    }

    [Fact]
    public void Guid_uyusmazligi_ERR_SUBE_YETKI()
    {
        var sonuc = SubeContextKurucu.Kur(
            firmaId: 10,
            kullaniciId: 3,
            yetkiliSubeIdleri: [5],
            headerGuid: DigerGuid,
            kayit: Kayit());

        Assert.False(sonuc.Basarili);
        Assert.Equal(HataKodlari.SubeYetki, sonuc.HataKodu);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void Header_guid_parse_basarisiz(string? ham)
    {
        Assert.False(SubeContextKurucu.HeaderGuidParseEt(ham, out _));
    }

    [Fact]
    public void Header_guid_parse_basarili()
    {
        Assert.True(SubeContextKurucu.HeaderGuidParseEt(SubeGuid.ToString(), out var g));
        Assert.Equal(SubeGuid, g);
    }

    [Fact]
    public void Accessor_gerekli_header_yoksa_ERR_SUBE_REQUIRED()
    {
        var accessor = new SubeContextAccessor();
        var ex = Assert.Throws<Aurix.Application.Exceptions.AurixSubeException>(() => accessor.Gerekli());
        Assert.Equal(HataKodlari.SubeRequired, ex.Kod);
        Assert.Equal(400, ex.StatusCode);
    }
}
