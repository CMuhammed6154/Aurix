import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import LogDetayModal from '../components/LogDetayModal'
import LogTablosu from '../components/LogTablosu'
import {
  Badge,
  Button,
  Card,
  CardBody,
  CardHeader,
  EmptyState,
  Loading,
} from '../components/ui'
import type { FirmaDetay as FirmaDetayVeri } from '../models/FirmaDetay'
import type { SistemLog } from '../models/SistemLog'
import SubeListesi from './SubeListesi'
import { CLIENT_TABAN_ADRESI } from '../services/apiAyarlari'
import { firmaAktifYap, firmaDetayGetir, firmaPasifYap } from '../services/FirmaServisi'
import { firmaLoglariGetir } from '../services/LogService'
import { sinifBirlestir } from '../utils/sinifBirlestir'
import { tarihGoster, tarihSaatGoster } from '../utils/tarihYardimcisi'

type Sekme = 'genel' | 'lisans' | 'subeler' | 'kullanicilar' | 'gecmis'

const SEKMELER: { id: Sekme; etiket: string }[] = [
  { id: 'genel', etiket: 'Genel Bilgi' },
  { id: 'lisans', etiket: 'Lisans' },
  { id: 'subeler', etiket: 'Şubeler' },
  { id: 'kullanicilar', etiket: 'Kullanıcılar' },
  { id: 'gecmis', etiket: 'İşlem Geçmişi' },
]

function sekmeGecerliMi(deger: string | null): deger is Sekme {
  return (
    deger === 'genel' ||
    deger === 'lisans' ||
    deger === 'subeler' ||
    deger === 'kullanicilar' ||
    deger === 'gecmis'
  )
}

function FirmaDetay() {
  const navigate = useNavigate()
  const { id } = useParams()
  const [searchParams, setSearchParams] = useSearchParams()
  const firmaId = id ? Number(id) : NaN

  const sekmeParam = searchParams.get('sekme')
  const baslangicSekme: Sekme = sekmeGecerliMi(sekmeParam) ? sekmeParam : 'genel'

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
    if (Number.isNaN(firmaId)) return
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
        if (!iptal) setFirma(veri)
      } catch {
        if (!iptal) {
          setHata('Firma detayı yüklenemedi.')
          setFirma(null)
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [firmaId])

  useEffect(() => {
    if (sekme === 'gecmis') void loglariYukle()
  }, [sekme, loglariYukle])

  useEffect(() => {
    if (sekmeGecerliMi(sekmeParam)) setSekme(sekmeParam)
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
    if (!firma) return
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
    if (!firma) return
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
      <div className="ax-page">
        <Loading blokMu metin="Firma detayı yükleniyor…" />
      </div>
    )
  }

  if (!firma) {
    return (
      <div className="ax-page">
        <Bildirim tip="hata" mesaj={hata || 'Firma bulunamadı.'} />
        <Link to="/yonetim/firmalar" className="ax-btn ax-btn--secondary">
          Firmalara Dön
        </Link>

      </div>
    )
  }

  const aktifLisans = firma.Lisanslar.find((l) => l.AktifMi) ?? firma.Lisanslar[0]

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <div className="ax-page__header">
        <div>
          <h1>{firma.FirmaAdi}</h1>
          <p>
            {firma.AltAlanAdi} ·{' '}
            <Badge variant={firma.AktifMi ? 'success' : 'neutral'}>
              {firma.AktifMi ? 'Aktif' : 'Pasif'}
            </Badge>
          </p>
        </div>
        <div className="ax-form-actions">
          <Link to="/yonetim/firmalar" className="ax-btn ax-btn--secondary">
            Geri
          </Link>
          <Button
            variant="secondary"
            onClick={() => navigate(`/yonetim/firmalar/duzenle/${firma.Id}`)}
          >
            Düzenle
          </Button>
          <a
            className="ax-btn ax-btn--secondary"
            href={`${CLIENT_TABAN_ADRESI}/login?altAlanAdi=${encodeURIComponent(firma.AltAlanAdi)}`}
            target="_blank"
            rel="noreferrer"
          >
            Firma Girişi
          </a>
          <Button
            variant={firma.AktifMi ? 'danger' : 'success'}
            loading={islemde}
            onClick={() => void (firma.AktifMi ? pasifYap() : aktifYap())}
          >
            {firma.AktifMi ? 'Pasif Yap' : 'Aktif Yap'}
          </Button>
        </div>
      </div>

      <div className="ax-tabs" role="tablist">
        {SEKMELER.map((s) => (
          <button
            key={s.id}
            type="button"
            role="tab"
            aria-selected={sekme === s.id}
            className={sinifBirlestir(
              'ax-tabs__btn',
              sekme === s.id && 'ax-tabs__btn--active',
            )}
            onClick={() => sekmeDegistir(s.id)}
          >
            {s.etiket}
          </button>
        ))}
      </div>

      {sekme === 'genel' && (
        <div className="ax-dash-grid">
          <Card>
            <CardHeader>
              <h2 className="ax-text-h3">Firma Bilgileri</h2>
            </CardHeader>
            <CardBody>
              <dl className="ax-info-grid">
                <div className="ax-info-item">
                  <dt>Firma Adı</dt>
                  <dd>{firma.FirmaAdi}</dd>
                </div>
                <div className="ax-info-item">
                  <dt>Alt Alan Adı</dt>
                  <dd>{firma.AltAlanAdi}</dd>
                </div>
                <div className="ax-info-item">
                  <dt>Durum</dt>
                  <dd>
                    <Badge variant={firma.AktifMi ? 'success' : 'neutral'}>
                      {firma.AktifMi ? 'Aktif' : 'Pasif'}
                    </Badge>
                  </dd>
                </div>
                <div className="ax-info-item">
                  <dt>Oluşturma Tarihi</dt>
                  <dd>{tarihSaatGoster(firma.OlusturmaTarihi)}</dd>
                </div>
                <div className="ax-info-item" style={{ gridColumn: '1 / -1' }}>
                  <dt>Guid</dt>
                  <dd>{firma.Guid}</dd>
                </div>
              </dl>
            </CardBody>
          </Card>

          <Card>
            <CardHeader>
              <h2 className="ax-text-h3">Veritabanı Bilgisi</h2>
            </CardHeader>
            <CardBody>
              <dl className="ax-info-grid">
                <div className="ax-info-item">
                  <dt>Veritabanı Adı</dt>
                  <dd>{firma.VeritabaniAdi}</dd>
                </div>
                <div className="ax-info-item">
                  <dt>Bağlantı Bilgisi</dt>
                  <dd>
                    <Badge variant={firma.BaglantiBilgisiVarMi ? 'success' : 'warning'}>
                      {firma.BaglantiBilgisiVarMi ? 'Kayıtlı' : 'Yok'}
                    </Badge>
                  </dd>
                </div>
                <div className="ax-info-item">
                  <dt>Aktif Lisans</dt>
                  <dd>{aktifLisans?.PaketAdi ?? '—'}</dd>
                </div>
                <div className="ax-info-item">
                  <dt>Şube Sayısı</dt>
                  <dd>{firma.Subeler?.length ?? '—'}</dd>
                </div>
              </dl>
            </CardBody>
          </Card>
        </div>
      )}

      {sekme === 'lisans' && (
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Lisans Kayıtları</h2>
          </CardHeader>
          <CardBody>
            {firma.Lisanslar.length === 0 ? (
              <EmptyState
                baslik="Lisans kaydı yok"
                aciklama="Bu firmaya henüz lisans tanımlanmamış."
                aksiyon={
                  <Link to="/yonetim/lisanslar/yeni" className="ax-btn ax-btn--primary ax-btn--sm">
                    Lisans Ekle
                  </Link>
                }
              />
            ) : (
              <div className="ax-table-wrap">
                <table className="ax-table">
                  <thead>
                    <tr>
                      <th>Paket</th>
                      <th>Başlangıç</th>
                      <th>Bitiş</th>
                      <th>Max Şube</th>
                      <th>Durum</th>
                    </tr>
                  </thead>
                  <tbody>
                    {firma.Lisanslar.map((lisans) => (
                      <tr key={lisans.Id}>
                        <td>{lisans.PaketAdi}</td>
                        <td>{tarihGoster(lisans.BaslangicTarihi)}</td>
                        <td>{tarihGoster(lisans.BitisTarihi)}</td>
                        <td>{lisans.MaxSubeSayisi}</td>
                        <td>
                          <Badge variant={lisans.AktifMi ? 'success' : 'neutral'}>
                            {lisans.AktifMi ? 'Aktif' : 'Pasif'}
                          </Badge>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </CardBody>
        </Card>
      )}

      {sekme === 'subeler' && <SubeListesi firmaId={firma.Id} />}

      {sekme === 'kullanicilar' && (
        <Card>
          <CardBody>
            <EmptyState
              baslik="Kullanıcı yönetimi firma panelinde"
              aciklama="Firma kullanıcıları ilgili firmanın kendi panelinden yönetilir. Admin panelinden ayrı bir kullanıcı API’si bulunmuyor."
              aksiyon={
                <a
                  className="ax-btn ax-btn--primary ax-btn--sm"
                  href={`${CLIENT_TABAN_ADRESI}/login?altAlanAdi=${encodeURIComponent(firma.AltAlanAdi)}`}
                  target="_blank"
                  rel="noreferrer"
                >
                  Firma Paneline Git
                </a>
              }
            />
          </CardBody>
        </Card>
      )}

      {sekme === 'gecmis' && (
        <Card>
          <CardHeader>
            <div>
              <h2 className="ax-text-h3">İşlem Geçmişi</h2>
              <p className="ax-text-muted">Bu firmaya ait sistem logları.</p>
            </div>
          </CardHeader>
          <CardBody>
            <LogTablosu
              kayitlar={loglar}
              yukleniyor={logYukleniyor}
              onDetay={setSeciliLog}
              firmaKolonuGizle
            />
            <LogDetayModal log={seciliLog} onKapat={() => setSeciliLog(null)} />
          </CardBody>
        </Card>
      )}
    </div>
  )
}

export default FirmaDetay
