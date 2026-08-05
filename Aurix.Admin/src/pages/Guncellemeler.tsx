import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import type { Guncelleme } from '../models/Guncelleme'
import { guncellemePasifYap, guncellemeleriGetir } from '../services/GuncellemeServisi'
import { tarihGoster } from '../utils/tarihYardimcisi'

function Guncellemeler() {
  const navigate = useNavigate()
  const [kayitlar, setKayitlar] = useState<Guncelleme[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')

  const yukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await guncellemeleriGetir())
    } catch {
      setHata('Güncellemeler yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function pasifYap(id: number) {
    try {
      setHata('')
      setBasari('')
      await guncellemePasifYap(id)
      setBasari('Güncelleme pasif yapıldı.')
      await yukle()
    } catch {
      setHata('Güncelleme pasif yapılamadı.')
    }
  }

  const sonAktif = kayitlar.find((k) => k.AktifMi)

  return (
    <div className="sayfa">
      <div className="ust-araclar">
        <Link className="birincil-dugme" to="/yonetim/guncellemeler/yeni">
          Yeni Güncelleme
        </Link>
      </div>

      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <section className="panel-bolum">
        <h2>Son Yayınlanan Sürüm</h2>
        {sonAktif ? (
          <dl className="bilgi-listesi">
            <div>
              <dt>Sürüm</dt>
              <dd>{sonAktif.Versiyon}</dd>
            </div>
            <div>
              <dt>Yayın Tarihi</dt>
              <dd>{tarihGoster(sonAktif.YayinTarihi)}</dd>
            </div>
            <div>
              <dt>Notlar</dt>
              <dd>{sonAktif.Aciklama || '—'}</dd>
            </div>
          </dl>
        ) : (
          <p className="bolum-aciklama">Henüz aktif sürüm kaydı yok.</p>
        )}
      </section>

      <section className="panel-bolum">
        <h2>Tüm Güncellemeler</h2>
        <div className="tablo-sarici">
          <table>
            <thead>
              <tr>
                <th>Versiyon</th>
                <th>Yayın Tarihi</th>
                <th>Açıklama</th>
                <th>Durum</th>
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
              ) : kayitlar.length === 0 ? (
                <tr>
                  <td colSpan={5} className="bos-satir">
                    Kayıt bulunamadı.
                  </td>
                </tr>
              ) : (
                kayitlar.map((kayit) => (
                  <tr key={kayit.Id}>
                    <td>{kayit.Versiyon}</td>
                    <td>{tarihGoster(kayit.YayinTarihi)}</td>
                    <td>{kayit.Aciklama}</td>
                    <td>{kayit.AktifMi ? 'Aktif' : 'Pasif'}</td>
                    <td>
                      <div className="islem-grup">
                        <button
                          type="button"
                          onClick={() => navigate(`/yonetim/guncellemeler/duzenle/${kayit.Id}`)}
                        >
                          Düzenle
                        </button>
                        <button
                          type="button"
                          disabled={!kayit.AktifMi}
                          onClick={() => void pasifYap(kayit.Id)}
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
      </section>
    </div>
  )
}

export default Guncellemeler
