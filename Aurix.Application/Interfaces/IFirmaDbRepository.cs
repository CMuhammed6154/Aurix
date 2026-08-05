namespace Aurix.Application.Interfaces;

/// <summary>
/// Firma DB repository sözleşmesi (işaretleyici + tip güvenliği).
/// Cari / Stok / Alış / Satış / Kasa repository'leri bunu uygular;
/// implementasyonlar Infrastructure.Data.FirmaDbRepositoryTemeli üzerinden bağlanır.
/// </summary>
/// <typeparam name="TVarlik">Ana varlık / satır DTO tipi.</typeparam>
public interface IFirmaDbRepository<TVarlik>
{
}

/// <summary>
/// Repository taban sınıfının ortak bağımlılıkları.
/// </summary>
public interface IFirmaDbRepositoryTemeli
{
    IFirmaDbBaglantiFabrikasi BaglantiFabrikasi { get; }
    IFirmaDbTransactionServisi TransactionServisi { get; }
}
