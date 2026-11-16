using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

/// <summary>
/// Format bağımsız <see cref="RaporTablosuDto"/> modelinden CSV/XLSX/PDF ikili çıktısı üretir.
/// Uygulama (dosya üretim) detayları Infrastructure katmanındadır; bu arayüz Application'da
/// servis katmanının (RaporYonetimServisi) controller'a bağımlı olmadan kullanabilmesi içindir.
/// </summary>
public interface IRaporDisaAktarmaServisi
{
    byte[] Olustur(RaporTablosuDto tablo, string format);
    string IcerikTipiAl(string format);
}
