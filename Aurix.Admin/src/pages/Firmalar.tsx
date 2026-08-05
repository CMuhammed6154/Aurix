import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import type { Firma } from '../models/Firma'
import { CLIENT_TABAN_ADRESI } from '../services/apiAyarlari'
import { firmaAktifYap, firmaPasifYap, firmalariGetir } from '../services/FirmaServisi'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

function firmaGirisAdresi(altAlanAdi: string): string {
  return `${CLIENT_TABAN_ADRESI}/login?altAlanAdi=${encodeURIComponent(altAlanAdi)}`
}

type DurumFiltresi = 'tumu' | 'aktif' | 'pasif'

function Firmalar() {
  const navigate = useNavigate()
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [arama, setArama] = useState('')
  const [durumFiltresi, setDurumFiltresi] = useState<DurumFiltresi>('tumu')

  const listeyiYukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      const veri = await firmalariGetir()
      setFirmalar(veri)
    } catch {
      setHata('Firmalar yüklenemedi. API çalışıyor mu kontrol edin.')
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
      setBasari('')
      await firmaPasifYap(id)
      setBasari('Firma pasif yapıldı.')
      await listeyiYukle()
    } catch {
      setHata('Firma pasif yapılamadı.')
    }
  }

  async function aktifYap(id: number) {
    try {
      setHata('')
      setBasari('')
      await firmaAktifYap(id)
      setBasari('Firma aktif yapıldı.')
      await listeyiYukle()
    } catch {
      setHata('Firma aktif yapılamadı.')
    }
  }

  const filtrelenmis = firmalar.filter((firma) => {
    const aramaMetni = arama.trim().toLowerCase()
    const aramaUyuyor =
      aramaMetni === '' ||
      firma.FirmaAdi.toLowerCase().includes(aramaMetni) ||
      firma.AltAlanAdi.toLowerCase().includes(aramaMetni) ||
      firma.VeritabaniAdi.toLowerCase().includes(aramaMetni)

    const durumUyuyor =
      durumFiltresi === 'tumu' ||
      (durumFiltresi === 'aktif' && firma.AktifMi) ||
      (durumFiltresi === 'pasif' && !firma.AktifMi)

    return aramaUyuyor && durumUyuyor
  })

  return (
    <div className="sayfa">
      <div className="ust-araclar">
        <input
          className="arama-alani"
          type="search"
          placeholder="Firma Ara"
          value={arama}
          onChange={(e) => setArama(e.target.value)}
          aria-label="Firma Ara"
        />

        <select
          className="filtre-secim"
          value={durumFiltresi}
          onChange={(e) => setDurumFiltresi(e.target.value as DurumFiltresi)}
          aria-label="Aktif/Pasif Filtre"
        >
          <option value="tumu">Tümü</option>
          <option value="aktif">Aktif</option>
          <option value="pasif">Pasif</option>
        </select>

        <Link className="birincil-dugme" to="/yonetim/firmalar/yeni">
          Yeni Firma
        </Link>
      </div>

      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <div className="tablo-sarici">
        <table>
          <thead>
              <tr>
                <th>Firma Adı</th>
                <th>Alt Alan Adı</th>
                <th>Veritabanı Adı</th>
                <th>Durum</th>
                <th>Oluşturma Tarihi</th>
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
            ) : filtrelenmis.length === 0 ? (
              <tr>
                <td colSpan={6} className="bos-satir">
                  Kayıt bulunamadı.
                </td>
              </tr>
            ) : (
              filtrelenmis.map((firma) => (
                <tr key={firma.Id}>
                  <td>{firma.FirmaAdi}</td>
                  <td>{firma.AltAlanAdi}</td>
                  <td>{firma.VeritabaniAdi}</td>
                  <td>{firma.AktifMi ? 'Aktif' : 'Pasif'}</td>
                  <td>{tarihSaatGoster(firma.OlusturmaTarihi)}</td>
                  <td>
                    <div className="islem-grup">
                      <button
                        type="button"
                        onClick={() => {
                          window.open(firmaGirisAdresi(firma.AltAlanAdi), '_blank', 'noopener,noreferrer')
                        }}
                      >
                        Firma Girişi
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate(`/yonetim/firmalar/detay/${firma.Id}`)}
                      >
                        Detay
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate(`/yonetim/firmalar/duzenle/${firma.Id}`)}
                      >
                        Düzenle
                      </button>
                      {firma.AktifMi ? (
                        <button type="button" onClick={() => void pasifYap(firma.Id)}>
                          Pasif Yap
                        </button>
                      ) : (
                        <button type="button" onClick={() => void aktifYap(firma.Id)}>
                          Aktif Yap
                        </button>
                      )}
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

export default Firmalar
