import type { FirmaRolSayfaYetki } from '../models/FirmaAyarlar'

type Props = {
  baslik: string
  sayfaYetkileri: FirmaRolSayfaYetki[]
  kaydediliyor: boolean
  onDegistir: (sayfaId: number, alan: 'GorebilirMi' | 'DegistirebilirMi', deger: boolean) => void
  onKaydet: () => void
  onIptal: () => void
}

function YetkiSecimPaneli({
  baslik,
  sayfaYetkileri,
  kaydediliyor,
  onDegistir,
  onKaydet,
  onIptal,
}: Props) {
  return (
    <div className="form-kutu firma-form firma-form-genis">
      <h3>{baslik}</h3>
      <p className="bolum-aciklama">
        Her sayfa için görüntüleme ve düzenleme yetkisini ayrı ayrı seçin.
      </p>

      <div className="tablo-sarici">
        <table>
          <thead>
            <tr>
              <th>Sayfa</th>
              <th>Görebilir</th>
              <th>Değiştirebilir</th>
            </tr>
          </thead>
          <tbody>
            {sayfaYetkileri.map((satir) => (
              <tr key={satir.SayfaId}>
                <td>
                  <strong>{satir.SayfaAdi}</strong>
                  <div className="yetki-kod-etiket">{satir.SayfaKodu}</div>
                </td>
                <td>
                  <input
                    type="checkbox"
                    checked={satir.GorebilirMi}
                    onChange={(e) => {
                      onDegistir(satir.SayfaId, 'GorebilirMi', e.target.checked)
                      if (!e.target.checked) {
                        onDegistir(satir.SayfaId, 'DegistirebilirMi', false)
                      }
                    }}
                  />
                </td>
                <td>
                  <input
                    type="checkbox"
                    checked={satir.DegistirebilirMi}
                    onChange={(e) => {
                      onDegistir(satir.SayfaId, 'DegistirebilirMi', e.target.checked)
                      if (e.target.checked) {
                        onDegistir(satir.SayfaId, 'GorebilirMi', true)
                      }
                    }}
                  />
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="form-aksiyonlar">
        <button
          type="button"
          className="birincil-dugme"
          onClick={onKaydet}
          disabled={kaydediliyor}
        >
          {kaydediliyor ? 'Kaydediliyor...' : 'Kaydet'}
        </button>
        <button type="button" className="ikincil-dugme" onClick={onIptal}>
          İptal
        </button>
      </div>
    </div>
  )
}

export default YetkiSecimPaneli
