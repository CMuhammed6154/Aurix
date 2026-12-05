import { useEffect, useMemo, useRef, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import {
  Button,
  Card,
  CardBody,
  CardHeader,
  FormField,
  Input,
  Select,
  Table,
  useToast,
  type TableColumn,
} from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { carileriGetir } from '../../../services/CariService'
import { kasalariGetir } from '../../../services/KasaService'
import { urunleriGetir } from '../../../services/UrunService'
import { fiyatiBelirle } from '../../../services/FiyatListesiService'
import { satisOlustur } from '../../../services/SatisService'
import { ODEME_TIPLERI } from '../../../utils/odemeTipleri'
import type { CariListe } from '../../../models/Cari'
import type { KasaListe } from '../../../models/Kasa'
import type { UrunListe } from '../../../models/Urun'

type Sepet = {
  UrunId: number
  Ad: string
  No: string
  Gram?: number | null
  Miktar: string
  BirimFiyat: string
}

const sayi = (s: string) => Number(String(s).replace(',', '.')) || 0
const para = (n: number) =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ₺`

/** Hızlı satış: barkod/ürün okut → sepete ekle → tek ödemeyle tamamla (klavye kısayolları hariç). */
function HizliSatisSayfa() {
  const navigate = useNavigate()
  const toast = useToast()
  const { aktifSube } = useAuth()
  const aramaRef = useRef<HTMLInputElement>(null)

  const [arama, setArama] = useState('')
  const [adaylar, setAdaylar] = useState<UrunListe[]>([])
  const [sepet, setSepet] = useState<Sepet[]>([])
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [cariId, setCariId] = useState('')
  const [kasaId, setKasaId] = useState('')
  const [odemeTipi, setOdemeTipi] = useState('Nakit')
  const [indirim, setIndirim] = useState('')
  const [islemde, setIslemde] = useState(false)

  useEffect(() => {
    void (async () => {
      try {
        const [c, k] = await Promise.all([
          carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
          kasalariGetir({ subeId: aktifSube?.SubeId ?? null, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 }),
        ])
        setCariler(c.veriler)
        const tryKasalar = k.veriler.filter((x) => x.ParaBirimi === 'TRY')
        setKasalar(tryKasalar)
        setKasaId((o) => o || (tryKasalar[0] ? String(tryKasalar[0].Id) : ''))
      } catch (e) {
        toast.hata(e instanceof Error ? e.message : 'Veriler yüklenemedi.')
      }
    })()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [aktifSube?.SubeId])

  async function sepeteEkle(u: UrunListe) {
    let fiyat = ''
    try {
      const f = await fiyatiBelirle({ UrunId: u.Id, CariId: cariId ? Number(cariId) : null })
      fiyat = String(f.Fiyat)
    } catch {
      toast.bilgi(`${u.UrunAdi} için otomatik fiyat bulunamadı; fiyatı elle girin.`)
    }
    setSepet((s) => {
      const var_ = s.findIndex((x) => x.UrunId === u.Id)
      if (var_ >= 0) {
        return s.map((x, i) => (i === var_ ? { ...x, Miktar: String(sayi(x.Miktar) + 1) } : x))
      }
      return [...s, { UrunId: u.Id, Ad: u.UrunAdi, No: u.UrunNo, Gram: u.Gram ?? null, Miktar: '1', BirimFiyat: fiyat }]
    })
    setAdaylar([])
    setArama('')
    aramaRef.current?.focus()
  }

  async function ara() {
    const q = arama.trim()
    if (!q) return
    try {
      const s = await urunleriGetir({ arama: q, aktifMi: true, sayfa: 1, sayfaBoyutu: 8 })
      const tam = s.veriler.filter((u) => u.AnaBarkod === q || u.UrunNo === q)
      if (tam.length === 1 || s.veriler.length === 1) {
        await sepeteEkle(tam[0] ?? s.veriler[0])
      } else if (s.veriler.length === 0) {
        toast.hata('Ürün bulunamadı.')
      } else {
        setAdaylar(s.veriler)
      }
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Arama başarısız.')
    }
  }

  const ara_toplam = useMemo(() => sepet.reduce((t, k) => t + sayi(k.Miktar) * sayi(k.BirimFiyat), 0), [sepet])
  const indirimTutar = Math.min(sayi(indirim), ara_toplam)
  const toplam = ara_toplam - indirimTutar

  async function tamamla() {
    if (sepet.length === 0) return toast.hata('Sepet boş.')
    if (!aktifSube) return toast.hata('Aktif şube bulunamadı.')
    if (!kasaId) return toast.hata('Tahsilat için kasa seçin.')
    if (sepet.some((k) => sayi(k.Miktar) <= 0 || sayi(k.BirimFiyat) < 0))
      return toast.hata('Miktar ve fiyatları kontrol edin.')
    setIslemde(true)
    try {
      const s = await satisOlustur({
        SubeId: aktifSube.SubeId,
        CariId: cariId ? Number(cariId) : null,
        SatisTarihi: new Date().toISOString().slice(0, 10),
        ParaBirimi: 'TRY',
        IndirimTutari: indirimTutar,
        Aciklama: 'Hızlı satış',
        Tamamla: true,
        Kalemler: sepet.map((k) => ({
          UrunId: k.UrunId,
          Miktar: sayi(k.Miktar),
          Gram: k.Gram ?? null,
          BirimFiyat: sayi(k.BirimFiyat),
          IndirimTutari: 0,
        })),
        Odemeler: toplam > 0 ? [{ OdemeTipi: odemeTipi, KasaId: Number(kasaId), Tutar: toplam }] : [],
      })
      toast.basari(`Satış tamamlandı: ${s.SatisNo}`)
      navigate(`/firma/satis/${s.Id}`)
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Satış tamamlanamadı.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<Sepet>[] = [
    { id: 'ad', baslik: 'Ürün', hucre: (k) => `${k.Ad} (${k.No})` },
    {
      id: 'miktar',
      baslik: 'Adet',
      hucre: (k) => (
        <Input
          aria-label={`${k.Ad} adet`}
          inputMode="decimal"
          style={{ maxWidth: 80 }}
          value={k.Miktar}
          onChange={(e) =>
            setSepet((s) => s.map((x) => (x.UrunId === k.UrunId ? { ...x, Miktar: e.target.value } : x)))
          }
        />
      ),
    },
    {
      id: 'fiyat',
      baslik: 'Birim fiyat',
      hucre: (k) => (
        <Input
          aria-label={`${k.Ad} birim fiyat`}
          inputMode="decimal"
          style={{ maxWidth: 130 }}
          value={k.BirimFiyat}
          onChange={(e) =>
            setSepet((s) => s.map((x) => (x.UrunId === k.UrunId ? { ...x, BirimFiyat: e.target.value } : x)))
          }
        />
      ),
    },
    { id: 'tutar', baslik: 'Tutar', hucre: (k) => para(sayi(k.Miktar) * sayi(k.BirimFiyat)) },
    {
      id: 'sil',
      baslik: '',
      hucre: (k) => (
        <Button size="sm" variant="outline" onClick={() => setSepet((s) => s.filter((x) => x.UrunId !== k.UrunId))}>
          Kaldır
        </Button>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Hızlı Satış</h1>
          <p>Barkodu okutun ya da ürün arayın; sepeti tek ödemeyle tamamlayın.</p>
        </div>
        <Button variant="outline" onClick={() => navigate('/firma/satis')}>
          Satış listesi
        </Button>
      </div>

      <Card>
        <CardBody>
          <form
            onSubmit={(e) => {
              e.preventDefault()
              void ara()
            }}
            className="ax-islem-grup ax-hizli-ara"
          >
            <Input
              ref={aramaRef}
              autoFocus
              aria-label="Barkod veya ürün ara"
              placeholder="Barkod / ürün no / ürün adı"
              value={arama}
              onChange={(e) => setArama(e.target.value)}
            />
            <Button type="submit" variant="primary">
              Ekle
            </Button>
          </form>
          {adaylar.length > 0 && (
            <div className="ax-global-arama__panel" style={{ position: 'static', marginTop: 8, width: '100%' }}>
              {adaylar.map((u) => (
                <button
                  key={u.Id}
                  type="button"
                  className="ax-global-arama__oge"
                  onClick={() => void sepeteEkle(u)}
                >
                  <strong>{u.UrunAdi}</strong>
                  <small>
                    {u.UrunNo}
                    {u.AyarAdi ? ` · ${u.AyarAdi}` : ''}
                    {u.Gram != null ? ` · ${u.Gram} gr` : ''}
                  </small>
                </button>
              ))}
            </div>
          )}
        </CardBody>
      </Card>

      <Table kolonlar={kolonlar} veriler={sepet} anahtar={(k) => k.UrunId} />

      <Card>
        <CardHeader>
          <h2 className="ax-text-h3">Ödeme</h2>
        </CardHeader>
        <CardBody>
          <div className="ax-form-grid">
            <FormField label="Cari (opsiyonel)" htmlFor="hsCari">
              <Select
                id="hsCari"
                aranabilirMi
                placeholder="Peşin müşteri"
                value={cariId}
                onChange={(e) => setCariId(e.target.value)}
                options={cariler.map((c) => ({ value: String(c.Id), label: c.GorunenAd }))}
              />
            </FormField>
            <FormField label="Ödeme tipi" htmlFor="hsTip">
              <Select
                id="hsTip"
                value={odemeTipi}
                onChange={(e) => setOdemeTipi(e.target.value)}
                options={ODEME_TIPLERI.map((o) => ({ value: o.value, label: o.label }))}
              />
            </FormField>
            <FormField label="Kasa" htmlFor="hsKasa">
              <Select
                id="hsKasa"
                placeholder="Kasa seçin"
                value={kasaId}
                onChange={(e) => setKasaId(e.target.value)}
                options={kasalar.map((k) => ({ value: String(k.Id), label: k.KasaAdi }))}
              />
            </FormField>
            <FormField label="İndirim (₺)" htmlFor="hsIndirim">
              <Input id="hsIndirim" inputMode="decimal" value={indirim} onChange={(e) => setIndirim(e.target.value)} />
            </FormField>
          </div>
          <p style={{ fontSize: '1.4rem', fontWeight: 700, margin: '1rem 0' }}>Toplam: {para(toplam)}</p>
          <Button variant="primary" disabled={islemde || sepet.length === 0} onClick={() => void tamamla()}>
            {islemde ? 'Kaydediliyor…' : 'Satışı Tamamla'}
          </Button>
        </CardBody>
      </Card>
    </div>
  )
}

export default HizliSatisSayfa
