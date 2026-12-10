namespace Aurix.Application.Interfaces;

public interface IUyariRepository
{
    /// <summary>Aktif stok kaydı olup miktarı sıfıra düşmüş ürün sayısı.</summary>
    Task<int> TukenenStokSayisiAsync(int firmaId, IReadOnlyList<int> subeIdleri, CancellationToken ct = default);

    /// <summary>Miktarı ürün kartındaki kritik eşiğe inmiş ama henüz tükenmemiş stok satırı sayısı.</summary>
    Task<int> KritikStokSayisiAsync(int firmaId, IReadOnlyList<int> subeIdleri, CancellationToken ct = default);

    /// <summary>Bekleyen çek/senetlerden vadesi geçmiş ve 7 gün içinde dolacak olanların sayısı ve tutarı (TRY varsayımı yok; ham toplam).</summary>
    Task<(int Geciken, int Yaklasan)> CekVadeOzetiAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, CancellationToken ct = default);
}
