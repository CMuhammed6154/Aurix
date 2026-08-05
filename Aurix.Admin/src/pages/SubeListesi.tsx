import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import type { FirmaSube } from '../models/FirmaSube'
import {
  firmaSubeAktifYap,
  firmaSubeleriniGetir,
  firmaSubePasifYap,
} from '../services/FirmaSubeServisi'
import { tarihGoster } from '../utils/tarihYardimcisi'

type Props = {
  firmaId: number
}

function SubeListesi({ firmaId }: Props) {
  const navigate = useNavigate()
  const [subeler, setSubeler] = useState<FirmaSube[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      setSubeler(await firmaSubeleriniGetir(firmaId))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şubeler yüklenemedi.')
      setSubeler([])
    } finally {
      setYukleniyor(false)
    }
  }, [firmaId])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function durumDegistir(sube: FirmaSube) {
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      if (sube.AktifMi) {
        await firmaSubePasifYap(sube.Id)
        setBasari('Şube pasif yapıldı.')
      } else {
        await firmaSubeAktifYap(sube.Id)
        setBasari('Şube aktif yapıldı.')
      }
      await yukle()
    } catch (err) {
      const mesaj = err instanceof Error ? err.message : ''
      setHata(mesaj && !mesaj.startsWith('{') ? mesaj : 'Şube durumu güncellenemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const taban = `/yonetim/firmalar/detay/${firmaId}/subeler`

  return (
    <section className="panel-bolum">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <div className="ust-araclar">
        <h2>Şubeler</h2>
        <button
          type="button"
          className="birincil-dugme"
          onClick={() => navigate(`${taban}/yeni`)}
          disabled={islemde}
        >
          Yeni Şube
        </button>
      </div>

      <p className="bolum-aciklama">
        Şube silinmez; yalnızca aktif / pasif yapılır. Pasif şubeye kullanıcı atanamaz.
      </p>

      <div className="tablo-sarici">
        <table>
          <thead>
            <tr>
              <th>Şube Adı</th>
              <th>Şube Kodu</th>
              <th>Yetkili Kişi</th>
              <th>Telefon</th>
              <th>İl / İlçe</th>
              <th>Durum</th>
              <th>Oluşturma Tarihi</th>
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
            ) : subeler.length === 0 ? (
              <tr>
                <td colSpan={8} className="bos-satir">
                  Şube kaydı yok.
                </td>
              </tr>
            ) : (
              subeler.map((sube) => (
                <tr key={sube.Id}>
                  <td>{sube.SubeAdi}</td>
                  <td>{sube.SubeKodu || '-'}</td>
                  <td>{sube.YetkiliKisi || '-'}</td>
                  <td>{sube.Telefon || '-'}</td>
                  <td>
                    {[sube.Il, sube.Ilce].filter(Boolean).join(' / ') || '-'}
                  </td>
                  <td>{sube.AktifMi ? 'Aktif' : 'Pasif'}</td>
                  <td>{tarihGoster(sube.OlusturmaTarihi)}</td>
                  <td>
                    <div className="islem-grup">
                      <Link to={`${taban}/${sube.Id}`}>Detay</Link>
                      <button
                        type="button"
                        onClick={() => navigate(`${taban}/${sube.Id}/duzenle`)}
                      >
                        Düzenle
                      </button>
                      <button
                        type="button"
                        onClick={() => void durumDegistir(sube)}
                        disabled={islemde}
                      >
                        {sube.AktifMi ? 'Pasif Yap' : 'Aktif Yap'}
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
  )
}

export default SubeListesi
