# Firma DB Transaction Standardı (V1 Sprint 0)

ERP modülü / Cari-Stok-Satış ekranı / iş kuralı eklenmedi. Yalnızca ortak transaction altyapısı.

## 1. Mevcut durum (önce)

- Firma DB: kısa ömürlü `NpgsqlConnection` (`IFirmaDatabaseBaglantiServisi` / `IFirmaOturumBaglantiServisi`)
- Transaction: servis içinde ad-hoc `BeginTransactionAsync` + `CommitAsync` (kullanıcı/rol)
- Ortak UoW / isolation standardı yoktu
- Explicit `RollbackAsync` yalnızca migrasyon yolunda tutarlıydı
- Hata → çoğunlukla tuple `(Kayit, Hata)` veya dispose ile örtük rollback

## 2. Yeni transaction yapısı

```
IFirmaDbTransactionServisi
  └─ CalistirAsync / CalistirOturumAsync / CalistirBaglantiAsync
       └─ FirmaDbTransactionYurutucu
            ├─ Begin (FirmaDbIslemKapsami)
            ├─ islem(kapsam)
            ├─ başarı → Commit
            └─ hata → Rollback + log → throw
                 └─ GlobalExceptionHandler → HataLog + ApiYanit
```

| Bileşen | Görev |
|---------|--------|
| `IFirmaDbIslemKapsami` | `Baglanti`, `Transaction`, `KomutOlustur`, `Commit`, `Rollback` |
| `FirmaDbIslemKapsami` | Npgsql async tx; dispose’ta commit yoksa rollback; bağlantı yaşam döngüsü |
| `FirmaDbTransactionYurutucu` | Commit/Rollback kararı (DB bağımsız, test edilebilir) |
| `IFirmaDbTransactionServisi` | DI girişi; şifreli / oturum / açık bağlantı |
| `FirmaDbKritikIslemler` | `CariHareket`, `StokHareket`, `Alis`, `Satis`, `Kasa` isimleri |

**Isolation:** varsayılan `ReadCommitted` (PostgreSQL default). İhtiyaçta `Serializable` vb. parametre ile.

**Bağlantı:** `Calistir*` scope sonunda connection’ı kapatır (oturum/şifreli). `CalistirBaglantiAsync` yalnızca transaction’ı dispose eder.

## 3. Değiştirilen / eklenen dosyalar

| Dosya | Değişiklik |
|-------|------------|
| `FirmaDatabase/Transaction/IFirmaDbIslemKapsami.cs` | Yeni |
| `FirmaDatabase/Transaction/FirmaDbIslemKapsami.cs` | Yeni |
| `FirmaDatabase/Transaction/FirmaDbTransactionYurutucu.cs` | Yeni |
| `FirmaDatabase/Transaction/FirmaDbTransactionServisi.cs` | Yeni |
| `Program.cs` | DI kaydı |
| `Aurix.Api.Tests/FirmaDbTransactionYurutucuTests.cs` | Yeni |
| `docs/firma-db-transaction.md` | Bu doküman |

Mevcut kullanıcı/rol servisleri bilinçli olarak **refactor edilmedi** (altyapı hazırlığı).

## 4. Kullanım örneği

```csharp
// V1 Satış (iş kuralı sonra eklenecek) — altyapı kullanımı:
await _tx.CalistirOturumAsync(
    User,
    FirmaDbKritikIslemler.Satis,
    async (kapsam, ct) =>
    {
        await using var cmd1 = kapsam.KomutOlustur("""INSERT INTO "Satis"...""");
        await cmd1.ExecuteNonQueryAsync(ct);

        await using var cmd2 = kapsam.KomutOlustur("""INSERT INTO "StokHareket"...""");
        await cmd2.ExecuteNonQueryAsync(ct);

        // hata → otomatik Rollback + log + AurixException/ApiYanit
    });
```

Şifreli bağlantı (admin/arka plan):

```csharp
await _tx.CalistirAsync(firma.SifreliBaglantiBilgisi!, FirmaDbKritikIslemler.Kasa, async (kapsam, ct) => { ... });
```

## 5. Test sonuçları

Birim testler (sahte kapsam, gerçek DB yok):

1. Başarılı transaction → Commit, veri kalıcı
2. Hata → Rollback, exception korunur, veri yazılmaz
3. Çoklu tablo (Satış+Stok+Kasa) hata → hiçbiri kalıcı değil
4. Çoklu tablo başarı → hepsi birlikte commit

`dotnet test` → **34/34 başarılı** (4 yeni transaction testi).
