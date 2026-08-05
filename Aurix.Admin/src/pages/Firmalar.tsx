import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import {
  Badge,
  Dropdown,
  Input,
  Select,
  Table,
  type TableColumn,
} from '../components/ui'
import type { Firma } from '../models/Firma'
import { CLIENT_TABAN_ADRESI } from '../services/apiAyarlari'
import { firmaAktifYap, firmaPasifYap, firmalariSayfaliGetir } from '../services/FirmaServisi'
import { tarihGoster, tarihSaatGoster } from '../utils/tarihYardimcisi'

function firmaGirisAdresi(altAlanAdi: string): string {
  return `${CLIENT_TABAN_ADRESI}/login?altAlanAdi=${encodeURIComponent(altAlanAdi)}`
}

type DurumFiltresi = 'tumu' | 'aktif' | 'pasif'

const SAYFA_BOYUTU = 20

function Firmalar() {
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [arama, setArama] = useState(searchParams.get('q') ?? '')
  const [aramaGecikmeli, setAramaGecikmeli] = useState(arama)
  const [durumFiltresi, setDurumFiltresi] = useState<DurumFiltresi>('tumu')
  const [sayfa, setSayfa] = useState(1)

  useEffect(() => {
    const t = window.setTimeout(() => setAramaGecikmeli(arama), 300)
    return () => window.clearTimeout(t)
  }, [arama])

  useEffect(() => {
    const q = searchParams.get('q')
    if (q !== null) setArama(q)
  }, [searchParams])

  useEffect(() => {
    setSayfa(1)
  }, [aramaGecikmeli, durumFiltresi])

  const listeyiYukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      const aktifMi =
        durumFiltresi === 'aktif' ? true : durumFiltresi === 'pasif' ? false : undefined
      const sonuc = await firmalariSayfaliGetir({
        sayfa,
        sayfaBoyutu: SAYFA_BOYUTU,
        arama: aramaGecikmeli.trim() || undefined,
        aktifMi,
      })
      setFirmalar(sonuc.veriler)
      setToplamKayit(sonuc.toplamKayit)
    } catch {
      setHata('Firmalar yüklenemedi. API çalışıyor mu kontrol edin.')
    } finally {
      setYukleniyor(false)
    }
  }, [sayfa, aramaGecikmeli, durumFiltresi])

  useEffect(() => {
    let iptal = false
    void (async () => {
      try {
        setYukleniyor(true)
        setHata('')
        const aktifMi =
          durumFiltresi === 'aktif' ? true : durumFiltresi === 'pasif' ? false : undefined
        const sonuc = await firmalariSayfaliGetir({
          sayfa,
          sayfaBoyutu: SAYFA_BOYUTU,
          arama: aramaGecikmeli.trim() || undefined,
          aktifMi,
        })
        if (!iptal) {
          setFirmalar(sonuc.veriler)
          setToplamKayit(sonuc.toplamKayit)
        }
      } catch {
        if (!iptal) {
          setHata('Firmalar yüklenemedi. API çalışıyor mu kontrol edin.')
        }
      } finally {
        if (!iptal) {
          setYukleniyor(false)
        }
      }
    })()
    return () => {
      iptal = true
    }
  }, [sayfa, aramaGecikmeli, durumFiltresi])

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

  const kolonlar: TableColumn<Firma>[] = [
    {
      id: 'firma',
      baslik: 'Firma',
      hucre: (f) => <strong>{f.FirmaAdi}</strong>,
    },
    {
      id: 'altAlan',
      baslik: 'Alt Alan',
      hucre: (f) => f.AltAlanAdi,
    },
    {
      id: 'db',
      baslik: 'Veritabanı',
      gizle: 'md',
      hucre: (f) => f.VeritabaniAdi,
    },
    {
      id: 'durum',
      baslik: 'Durum',
      genislik: '100px',
      hucre: (f) => (
        <Badge variant={f.AktifMi ? 'success' : 'neutral'}>
          {f.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
    {
      id: 'lisans',
      baslik: 'Lisans',
      gizle: 'md',
      hucre: (f) => {
        if (!f.LisansPaketAdi) {
          return <span className="ax-text-muted">Yok</span>
        }

        return (
          <div className="ax-lisans-ozet">
            <strong>{f.LisansPaketAdi}</strong>
            <span className="ax-text-muted">
              {f.LisansBitisTarihi
                ? `Bitiş: ${tarihGoster(f.LisansBitisTarihi)}`
                : '—'}
              {f.LisansAktifMi === false ? ' · Süresi dolmuş' : ''}
            </span>
          </div>
        )
      },
    },
    {
      id: 'tarih',
      baslik: 'Oluşturma Tarihi',
      gizle: 'sm',
      hucre: (f) => tarihSaatGoster(f.OlusturmaTarihi),
    },
  ]

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <Table
        baslik="Firma Listesi"
        kolonlar={kolonlar}
        veriler={firmalar}
        anahtar={(f) => f.Id}
        yukleniyorMu={yukleniyor}
        sayfa={sayfa}
        sayfaBoyutu={SAYFA_BOYUTU}
        toplamKayit={toplamKayit}
        onSayfaDegisti={setSayfa}
        satirAksiyon={(f) => (
          <Dropdown
            ariaLabel={`${f.FirmaAdi} işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'giris',
                label: 'Firma Girişi',
                onClick: () => {
                  window.open(firmaGirisAdresi(f.AltAlanAdi), '_blank', 'noopener,noreferrer')
                },
              },
              {
                id: 'detay',
                label: 'Detay',
                onClick: () => navigate(`/yonetim/firmalar/detay/${f.Id}`),
              },
              {
                id: 'duzenle',
                label: 'Düzenle',
                onClick: () => navigate(`/yonetim/firmalar/duzenle/${f.Id}`),
              },
              { id: 'sep', label: '', ayiriciMi: true },
              f.AktifMi
                ? {
                    id: 'pasif',
                    label: 'Pasif Yap',
                    dangerMi: true,
                    onClick: () => void pasifYap(f.Id),
                  }
                : {
                    id: 'aktif',
                    label: 'Aktif Yap',
                    onClick: () => void aktifYap(f.Id),
                  },
            ]}
          />
        )}
        filtreAlani={
          <div className="ax-filtre-satir">
            <Input
              type="search"
              placeholder="Firma, alt alan veya veritabanı ara…"
              value={arama}
              onChange={(e) => setArama(e.target.value)}
              aria-label="Firma Ara"
            />
            <Select
              value={durumFiltresi}
              onChange={(e) => setDurumFiltresi(e.target.value as DurumFiltresi)}
              aria-label="Durum filtresi"
              options={[
                { value: 'tumu', label: 'Tümü' },
                { value: 'aktif', label: 'Aktif' },
                { value: 'pasif', label: 'Pasif' },
              ]}
            />
          </div>
        }
        ustAksiyon={
          <Link to="/yonetim/firmalar/yeni" className="ax-btn ax-btn--primary">
            Yeni Firma
          </Link>
        }
        bosBaslik="Firma bulunamadı"
        bosAciklama="Arama veya filtre kriterlerini değiştirin."
      />
    </div>
  )
}

export default Firmalar
