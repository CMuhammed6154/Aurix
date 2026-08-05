import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import type { Lisans } from '../models/Lisans'
import { lisansPasifYap, lisanslariGetir } from '../services/LisansServisi'
import { tarihGoster } from '../utils/tarihYardimcisi'

function Lisanslar() {
  const navigate = useNavigate()
  const [lisanslar, setLisanslar] = useState<Lisans[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')

  const listeyiYukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      const veri = await lisanslariGetir()
      setLisanslar(veri)
    } catch {
      setHata('Lisanslar yüklenemedi. API çalışıyor mu kontrol edin.')
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    void listeyiYukle()
  }, [listeyiYukle])

  async function pasifYap(id: number) {
    try {
      setHata('')
      await lisansPasifYap(id)
      await listeyiYukle()
    } catch {
      setHata('Lisans pasif yapılamadı.')
    }
  }

  return (
    <div className="sayfa">
      <div className="ust-araclar">
        <Link className="birincil-dugme" to="/yonetim/lisanslar/yeni">
          Yeni Lisans
        </Link>
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="tablo-sarici">
        <table>
          <thead>
            <tr>
              <th>Firma</th>
              <th>Paket Adı</th>
              <th>Başlangıç Tarihi</th>
              <th>Bitiş Tarihi</th>
              <th>Max Kullanıcı</th>
              <th>Max Şube</th>
              <th>Durum</th>
              <th>İşlemler</th>
            </tr>
          </thead>
          <tbody>
            {yukleniyor ? (
              <tr>
                <td colSpan={8} className="bos-satir">
                  Yükleniyor...
                </td>
              </tr>
            ) : lisanslar.length === 0 ? (
              <tr>
                <td colSpan={8} className="bos-satir">
                  Kayıt bulunamadı.
                </td>
              </tr>
            ) : (
              lisanslar.map((lisans) => (
                <tr key={lisans.Id}>
                  <td>{lisans.FirmaAdi}</td>
                  <td>{lisans.PaketAdi}</td>
                  <td>{tarihGoster(lisans.BaslangicTarihi)}</td>
                  <td>{tarihGoster(lisans.BitisTarihi)}</td>
                  <td>{lisans.MaksimumKullaniciSayisi}</td>
                  <td>{lisans.MaxSubeSayisi}</td>
                  <td>{lisans.AktifMi ? 'Aktif' : 'Pasif'}</td>
                  <td>
                    <div className="islem-grup">
                      <button
                        type="button"
                        onClick={() => navigate(`/yonetim/lisanslar/duzenle/${lisans.Id}`)}
                      >
                        Düzenle
                      </button>
                      <button
                        type="button"
                        onClick={() => void pasifYap(lisans.Id)}
                        disabled={!lisans.AktifMi}
                      >
                        Pasif Yap
                      </button>
                    </div>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </div>
  )
}

export default Lisanslar
