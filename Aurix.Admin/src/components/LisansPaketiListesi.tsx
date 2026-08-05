import type { LisansPaketi } from '../models/LisansPaketi'

type Props = {
  paketler: LisansPaketi[]
  yukleniyor: boolean
  onDuzenle: (paket: LisansPaketi) => void
  onPasifYap: (paket: LisansPaketi) => void
  onSil: (paket: LisansPaketi) => void
}

function LisansPaketiListesi({ paketler, yukleniyor, onDuzenle, onPasifYap, onSil }: Props) {
  return (
    <div className="tablo-sarici">
      <table>
        <thead>
          <tr>
            <th>Paket Adı</th>
            <th>Max Kullanıcı</th>
            <th>Max Şube</th>
            <th>Modüller</th>
            <th>Durum</th>
            <th>İşlemler</th>
          </tr>
        </thead>
        <tbody>
          {yukleniyor ? (
            <tr>
              <td colSpan={6} className="bos-satir">
                Yükleniyor...
              </td>
            </tr>
          ) : paketler.length === 0 ? (
            <tr>
              <td colSpan={6} className="bos-satir">
                Kayıt bulunamadı.
              </td>
            </tr>
          ) : (
            paketler.map((paket) => (
              <tr key={paket.Id}>
                <td>
                  <strong>{paket.PaketAdi}</strong>
                  {paket.Aciklama ? (
                    <div className="bolum-aciklama" style={{ margin: 0 }}>
                      {paket.Aciklama}
                    </div>
                  ) : null}
                </td>
                <td>{paket.MaksimumKullaniciSayisi}</td>
                <td>{paket.MaksimumSubeSayisi}</td>
                <td>{paket.ModulListesi.length > 0 ? paket.ModulListesi.join(', ') : '—'}</td>
                <td>{paket.AktifMi ? 'Aktif' : 'Pasif'}</td>
                <td>
                  <div className="islem-grup">
                    <button type="button" onClick={() => onDuzenle(paket)}>
                      Düzenle
                    </button>
                    <button
                      type="button"
                      onClick={() => onPasifYap(paket)}
                      disabled={!paket.AktifMi}
                    >
                      Pasif Yap
                    </button>
                    <button type="button" onClick={() => onSil(paket)}>
                      Sil
                    </button>
                  </div>
                </td>
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  )
}

export default LisansPaketiListesi
