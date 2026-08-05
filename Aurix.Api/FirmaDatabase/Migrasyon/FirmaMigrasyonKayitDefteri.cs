namespace Aurix.Api.FirmaDatabase.Migrasyon;

public sealed record FirmaMigrasyonTanimi(
    int Versiyon,
    string MigrationAdi,
    string Sql);

/// <summary>Sıralı firma DB migration tanımları (embedded).</summary>
public static class FirmaMigrasyonKayitDefteri
{
    /// <summary>Yeni firma oluşturma sonrası baseline (SistemVersiyon tablosu şemada kurulur).</summary>
    public const int BaselineVersiyon = 1;
    public const string BaselineMigrationAdi = "20260805_001_SistemVersiyon";

    public static IReadOnlyList<FirmaMigrasyonTanimi> Tum { get; } =
    [
        new(
            1,
            BaselineMigrationAdi,
            """
            CREATE TABLE IF NOT EXISTS "SistemVersiyon"
            (
                "Id" SERIAL PRIMARY KEY,
                "Versiyon" INTEGER NOT NULL,
                "MigrationAdi" VARCHAR(200) NOT NULL,
                "UygulamaVersiyonu" VARCHAR(50) NOT NULL DEFAULT '',
                "BasariliMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "HataMesaji" TEXT NULL
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_SistemVersiyon_Versiyon_Basarili"
                ON "SistemVersiyon" ("Versiyon")
                WHERE "BasariliMi" = TRUE;

            CREATE INDEX IF NOT EXISTS "IX_SistemVersiyon_OlusturmaTarihi"
                ON "SistemVersiyon" ("OlusturmaTarihi" DESC);
            """)
        // V1 ERP migration'ları buraya eklenecek (Cari/Stok/... Sprint 0 dışı).
    ];

    public static IReadOnlyList<FirmaMigrasyonTanimi> EksikleriBul(int mevcutVersiyon) =>
        Tum.Where(m => m.Versiyon > mevcutVersiyon).OrderBy(m => m.Versiyon).ToList();

    public static int HedefVersiyon => Tum.Count == 0 ? 0 : Tum.Max(m => m.Versiyon);
}
