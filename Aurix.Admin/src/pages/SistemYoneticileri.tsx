import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import type { SistemYoneticisi } from '../models/SistemYoneticisi'
import {
  sistemYoneticisiPasifYap,
  sistemYoneticileriniGetir,
} from '../services/SistemYoneticisiServisi'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

function SistemYoneticileri() {
  const navigate = useNavigate()
  const [yoneticiler, setYoneticiler] = useState<SistemYoneticisi[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')

  const listeyiYukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      const veri = await sistemYoneticileriniGetir()
      setYoneticiler(veri)
    } catch {
      setHata('Sistem yöneticileri yüklenemedi. API çalışıyor mu kontrol edin.')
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
      await sistemYoneticisiPasifYap(id)
      await listeyiYukle()
    } catch {
      setHata('Yönetici pasif yapılamadı.')
    }
  }

  return (
    <div className="sayfa">
      <div className="ust-araclar">
        <Link className="birincil-dugme" to="/yonetim/sistem-yoneticileri/yeni">
          Yeni Yönetici
        </Link>
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="tablo-sarici">
        <table>
          <thead>
            <tr>
              <th>Ad Soyad</th>
              <th>Email</th>
              <th>Durum</th>
              <th>Oluşturma Tarihi</th>
              <th>İşlemler</th>
            </tr>
          </thead>
          <tbody>
            {yukleniyor ? (
              <tr>
                <td colSpan={5} className="bos-satir">
                  Yükleniyor...
                </td>
              </tr>
            ) : yoneticiler.length === 0 ? (
              <tr>
                <td colSpan={5} className="bos-satir">
                  Kayıt bulunamadı.
                </td>
              </tr>
            ) : (
              yoneticiler.map((yonetici) => (
                <tr key={yonetici.Id}>
                  <td>{yonetici.AdSoyad}</td>
                  <td>{yonetici.Email}</td>
                  <td>{yonetici.AktifMi ? 'Aktif' : 'Pasif'}</td>
                  <td>{tarihSaatGoster(yonetici.OlusturmaTarihi)}</td>
                  <td>
                    <div className="islem-grup">
                      <button
                        type="button"
                        onClick={() =>
                          navigate(`/yonetim/sistem-yoneticileri/duzenle/${yonetici.Id}`)
                        }
                      >
                        Düzenle
                      </button>
                      <button
                        type="button"
                        onClick={() => void pasifYap(yonetici.Id)}
                        disabled={!yonetici.AktifMi}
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

export default SistemYoneticileri
