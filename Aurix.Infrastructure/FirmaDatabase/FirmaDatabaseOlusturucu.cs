using Npgsql;

namespace Aurix.Infrastructure.FirmaDatabase;

public class FirmaDatabaseOlusturucu
{
    private readonly string _yoneticiBaglanti;
    private readonly NpgsqlConnectionStringBuilder _merkezBuilder;

    public FirmaDatabaseOlusturucu(IConfiguration configuration)
    {
        var merkez = configuration["BaglantiDizeleri:MerkezVeritabani"]
            ?? throw new InvalidOperationException("Merkez veritabanı bağlantı dizesi bulunamadı.");

        _merkezBuilder = new NpgsqlConnectionStringBuilder(merkez);
        _yoneticiBaglanti = configuration["BaglantiDizeleri:YoneticiBaglanti"]
            ?? new NpgsqlConnectionStringBuilder(merkez) { Database = "postgres" }.ConnectionString;
    }

    public async Task OlusturAsync(string veritabaniAdi)
    {
        GuvenliAdiDogrula(veritabaniAdi);

        await using var baglanti = new NpgsqlConnection(_yoneticiBaglanti);
        await baglanti.OpenAsync();

        await using (var kontrol = new NpgsqlCommand(
            "SELECT 1 FROM pg_database WHERE datname = @ad", baglanti))
        {
            kontrol.Parameters.AddWithValue("ad", veritabaniAdi);
            var varMi = await kontrol.ExecuteScalarAsync();
            if (varMi is not null)
            {
                throw new InvalidOperationException($"'{veritabaniAdi}' veritabanı zaten mevcut.");
            }
        }

        await using var komut = new NpgsqlCommand(
            $"CREATE DATABASE \"{veritabaniAdi}\" WITH ENCODING 'UTF8' TEMPLATE template0",
            baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    public async Task BaglantiTestiYapAsync(string baglantiDizesi)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();
        await using var komut = new NpgsqlCommand("SELECT 1", baglanti);
        await komut.ExecuteScalarAsync();
    }

    public async Task SilAsync(string veritabaniAdi)
    {
        GuvenliAdiDogrula(veritabaniAdi);

        await using var baglanti = new NpgsqlConnection(_yoneticiBaglanti);
        await baglanti.OpenAsync();

        await using (var kes = new NpgsqlCommand(
            """
            SELECT pg_terminate_backend(pid)
            FROM pg_stat_activity
            WHERE datname = @ad AND pid <> pg_backend_pid()
            """, baglanti))
        {
            kes.Parameters.AddWithValue("ad", veritabaniAdi);
            await kes.ExecuteNonQueryAsync();
        }

        await using var komut = new NpgsqlCommand(
            $"DROP DATABASE IF EXISTS \"{veritabaniAdi}\"", baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    public string BaglantiDizesiOlustur(string veritabaniAdi)
    {
        GuvenliAdiDogrula(veritabaniAdi);

        return new NpgsqlConnectionStringBuilder
        {
            Host = _merkezBuilder.Host,
            Port = _merkezBuilder.Port,
            Database = veritabaniAdi,
            Username = _merkezBuilder.Username,
            Password = _merkezBuilder.Password
        }.ConnectionString;
    }

    private static void GuvenliAdiDogrula(string veritabaniAdi)
    {
        if (string.IsNullOrWhiteSpace(veritabaniAdi) ||
            veritabaniAdi.Length > 63 ||
            !System.Text.RegularExpressions.Regex.IsMatch(veritabaniAdi, "^[a-z][a-z0-9_]*$"))
        {
            throw new InvalidOperationException("Geçersiz veritabanı adı.");
        }
    }
}
