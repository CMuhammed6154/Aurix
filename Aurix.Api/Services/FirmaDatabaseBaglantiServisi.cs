using Aurix.Api.Helpers;
using Npgsql;

namespace Aurix.Api.Services;

public interface IFirmaDatabaseBaglantiServisi
{
    Task<NpgsqlConnection> AcAsync(string sifreliBaglantiBilgisi);
}

public class FirmaDatabaseBaglantiServisi : IFirmaDatabaseBaglantiServisi
{
    public async Task<NpgsqlConnection> AcAsync(string sifreliBaglantiBilgisi)
    {
        if (string.IsNullOrWhiteSpace(sifreliBaglantiBilgisi))
        {
            throw new InvalidOperationException("Firma bağlantı bilgisi bulunamadı.");
        }

        var baglantiDizesi = BaglantiSifrelemeYardimcisi.Coz(sifreliBaglantiBilgisi);
        var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();
        return baglanti;
    }
}
