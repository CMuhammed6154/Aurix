import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import LogDetayModal from '../components/LogDetayModal'
import LogTablosu from '../components/LogTablosu'
import type { FirmaDetay as FirmaDetayVeri } from '../models/FirmaDetay'
import type { SistemLog } from '../models/SistemLog'
import SubeListesi from './SubeListesi'
import { CLIENT_TABAN_ADRESI } from '../services/apiAyarlari'
import { firmaAktifYap, firmaDetayGetir, firmaPasifYap } from '../services/FirmaServisi'
import { firmaLoglariGetir } from '../services/LogService'
import { tarihGoster, tarihSaatGoster } from '../utils/tarihYardimcisi'

type Sekme = 'genel' | 'subeler' | 'gecmis'

function FirmaDetay() {
  const navigate = useNavigate()
  const { id } = useParams()
  const [searchParams, setSearchParams] = useSearchParams()
  const firmaId = id ? Number(id) : NaN

  const sekmeParam = searchParams.get('sekme')
  const baslangicSekme: Sekme =
    sekmeParam === 'subeler' || sekmeParam === 'gecmis' ? sekmeParam : 'genel'

  const [sekme, setSekme] = useState<Sekme>(baslangicSekme)
  const [firma, setFirma] = useState<FirmaDetayVeri | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [islemde, setIslemde] = useState(false)

  const [loglar, setLoglar] = useState<SistemLog[]>([])
  const [logYukleniyor, setLogYukleniyor] = useState(false)
  const [seciliLog, setSeciliLog] = useState<SistemLog | null>(null)

  const loglariYukle = useCallback(async () => {
    if (Number.isNaN(firmaId)) {
      return
    }
    try {
      setLogYukleniyor(true)
      setLoglar(await firmaLoglariGetir(firmaId, 200))
    } catch {
      setLoglar([])
    } finally {
      setLogYukleniyor(false)
    }
  }, [firmaId])

  useEffect(() => {
    if (Number.isNaN(firmaId)) {
      setHata('Geçersiz firma.')
      setYukleniyor(false)
      return
    }

    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const veri = await firmaDetayGetir(firmaId)
        if (!iptal) {
          setFirma(veri)
        }
      } catch {
        if (!iptal) {
          setHata('Firma detayı yüklenemedi.')
          setFirma(null)
        }
      } finally {
        if (!iptal) {
          setYukleniyor(false)
        }
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [firmaId])

  useEffect(() => {
    if (sekme === 'gecmis') {
      void loglariYukle()
    }
  }, [sekme, loglariYukle])

  useEffect(() => {
    if (sekmeParam === 'subeler' || sekmeParam === 'gecmis' || sekmeParam === 'genel') {
      setSekme(sekmeParam)
    }
  }, [sekmeParam])

  function sekmeDegistir(yeni: Sekme) {
    setSekme(yeni)
    setSearchParams(yeni === 'genel' ? {} : { sekme: yeni })
  }

  async function detayiYenile() {
    const yenilenen = await firmaDetayGetir(firmaId)
    setFirma(yenilenen)
  }

  async function pasifYap() {
    if (!firma) {
      return
    }

    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      await firmaPasifYap(firma.Id)
      await detayiYenile()
      setBasari('Firma pasif yapıldı.')
    } catch {
      setHata('Firma pasif yapılamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function aktifYap() {
    if (!firma) {
      return
    }

    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      await firmaAktifYap(firma.Id)
      await detayiYenile()
      setBasari('Firma aktif yapıldı.')
    } catch {
      setHata('Firma aktif yapılamadı.')
    } finally {
      setIslemde(false)
    }
  }

  if (yukleniyor) {
    return (
      <div className="sayfa">
        <p className="bolum-aciklama">Yükleniyor...</p>
      </div>
    )
  }

  if (!firma) {
    return (
      <div className="sayfa">
        <Bildirim tip="hata" mesaj={hata || 'Firma bulunamadı.'} />
        <Link className="ikincil-dugme" to="/yonetim/firmalar">
          Firmalara Dön
        </Link>
      </div>
    )
  }

  return (
    <div className="sayfa">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <div className="ust-araclar">
        <Link className="ikincil-dugme" to="/yonetim/firmalar">
          Geri
        </Link>
        <button
          type="button"
          className="ikincil-dugme"
          onClick={() => navigate(`/yonetim/firmalar/duzenle/${firma.Id}`)}
        >
          Düzenle
        </button>
        <a
          className="ikincil-dugme"
          href={`${CLIENT_TABAN_ADRESI}/login?altAlanAdi=${encodeURIComponent(firma.AltAlanAdi)}`}
          target="_blank"
          rel="noreferrer"
        >
          Firma Girişi
        </a>
        <button
          type="button"
          className="birincil-dugme"
          onClick={() => void (firma.AktifMi ? pasifYap() : aktifYap())}
          disabled={islemde}
        >
          {firma.AktifMi ? 'Pasif Yap' : 'Aktif Yap'}
        </button>
      </div>

      <div className="sekme-bar">
        <button
          type="button"
          className={sekme === 'genel' ? 'sekme-dugme aktif' : 'sekme-dugme'}
          onClick={() => sekmeDegistir('genel')}
        >
          Genel
        </button>
        <button
          type="button"
          className={sekme === 'subeler' ? 'sekme-dugme aktif' : 'sekme-dugme'}
          onClick={() => sekmeDegistir('subeler')}
        >
          Şubeler
        </button>
        <button
          type="button"
          className={sekme === 'gecmis' ? 'sekme-dugme aktif' : 'sekme-dugme'}
          onClick={() => sekmeDegistir('gecmis')}
        >
          İşlem Geçmişi
        </button>
      </div>

      {sekme === 'gecmis' ? (
        <section className="panel-bolum">
          <h2>İşlem Geçmişi</h2>
          <p className="bolum-aciklama">Bu firmaya ait sistem logları.</p>
          <LogTablosu
            kayitlar={loglar}
            yukleniyor={logYukleniyor}
            onDetay={setSeciliLog}
            firmaKolonuGizle
          />
          <LogDetayModal log={seciliLog} onKapat={() => setSeciliLog(null)} />
        </section>
      ) : sekme === 'subeler' ? (
        <SubeListesi firmaId={firma.Id} />
      ) : (
        <>
          <section className="panel-bolum">
            <h2>Firma Bilgileri</h2>
            <dl className="bilgi-listesi">
              <div>
                <dt>Firma Adı</dt>
                <dd>{firma.FirmaAdi}</dd>
              </div>
              <div>
                <dt>Alt Alan Adı</dt>
                <dd>{firma.AltAlanAdi}</dd>
              </div>
              <div>
                <dt>Durum</dt>
                <dd>{firma.AktifMi ? 'Aktif' : 'Pasif'}</dd>
              </div>
              <div>
                <dt>Oluşturma Tarihi</dt>
                <dd>{tarihSaatGoster(firma.OlusturmaTarihi)}</dd>
              </div>
              <div>
                <dt>Guid</dt>
                <dd>{firma.Guid}</dd>
              </div>
            </dl>
          </section>

          <section className="panel-bolum">
            <h2>Database Bilgisi</h2>
            <dl className="bilgi-listesi">
              <div>
                <dt>Veritabanı Adı</dt>
                <dd>{firma.VeritabaniAdi}</dd>
              </div>
              <div>
                <dt>Bağlantı Bilgisi</dt>
                <dd>{firma.BaglantiBilgisiVarMi ? 'Kayıtlı' : 'Yok'}</dd>
              </div>
            </dl>
          </section>

          <section className="panel-bolum">
            <h2>Lisans Bilgisi</h2>
            <div className="tablo-sarici">
              <table>
                <thead>
                  <tr>
                    <th>Paket Adı</th>
                    <th>Başlangıç Tarihi</th>
                    <th>Bitiş Tarihi</th>
                    <th>Max Şube</th>
                    <th>Durum</th>
                  </tr>
                </thead>
                <tbody>
                  {firma.Lisanslar.length === 0 ? (
                    <tr>
                      <td colSpan={5} className="bos-satir">
                        Lisans kaydı yok.
                      </td>
                    </tr>
                  ) : (
                    firma.Lisanslar.map((lisans) => (
                      <tr key={lisans.Id}>
                        <td>{lisans.PaketAdi}</td>
                        <td>{tarihGoster(lisans.BaslangicTarihi)}</td>
                        <td>{tarihGoster(lisans.BitisTarihi)}</td>
                        <td>{lisans.MaxSubeSayisi}</td>
                        <td>{lisans.AktifMi ? 'Aktif' : 'Pasif'}</td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </section>
        </>
      )}
    </div>
  )
}

export default FirmaDetay
