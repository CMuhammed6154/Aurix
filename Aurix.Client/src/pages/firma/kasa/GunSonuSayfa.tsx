import { useCallback, useEffect, useState } from 'react'
import { Badge, Button, Dialog, FormField, Input, Loading, Table, Textarea, useToast, type TableColumn } from '../../../components/ui'
import {
  gunSonuGetir,
  gunSonuKapat,
  gunSonuListele,
  gunSonuOnizleme,
  type GunSonu,
  type GunSonuKasa,
} from '../../../services/OperasyonServisleri'

const para = (n: number, pb: string) =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
const sayi = (s: string) => Number(s.replace(',', '.'))
const bugun = () => new Date(Date.now() - new Date().getTimezoneOffset() * 60000).toISOString().slice(0, 10)

/** Gün sonu: kasaların günlük hareket özeti, sayım ve fark kaydı. */
function GunSonuSayfa() {
  const toast = useToast()
  const [tarih, setTarih] = useState(bugun())
  const [kasalar, setKasalar] = useState<GunSonuKasa[]>([])
  const [sayilan, setSayilan] = useState<Record<number, string>>({})
  const [aciklama, setAciklama] = useState('')
  const [gecmis, setGecmis] = useState<GunSonu[]>([])
  const [detay, setDetay] = useState<GunSonu | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [onayAcik, setOnayAcik] = useState(false)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const [o, g] = await Promise.all([gunSonuOnizleme(tarih), gunSonuListele()])
      setKasalar(o)
      setGecmis(g)
      setSayilan({})
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Gün sonu özeti alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [tarih])

  useEffect(() => {
    void yukle()
  }, [yukle])

  const kapali = gecmis.some((g) => g.Tarih.slice(0, 10) === tarih)

  function dogrula(): { KasaId: number; SayilanTutar: number }[] | null {
    const satirlar: { KasaId: number; SayilanTutar: number }[] = []
    for (const k of kasalar) {
      const t = sayi(sayilan[k.KasaId] ?? '')
      if (!Number.isFinite(t) || t < 0 || (sayilan[k.KasaId] ?? '') === '') {
        toast.hata(`“${k.KasaAdi}” için sayılan tutarı girin.`)
        return null
      }
      satirlar.push({ KasaId: k.KasaId, SayilanTutar: t })
    }
    return satirlar
  }

  async function kapat() {
    const satirlar = dogrula()
    if (!satirlar) return
    setIslemde(true)
    try {
      await gunSonuKapat({ Tarih: tarih, Aciklama: aciklama, Satirlar: satirlar })
      toast.basari('Gün sonu kaydedildi.')
      setOnayAcik(false)
      setAciklama('')
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<GunSonuKasa>[] = [
    { id: 'kasa', baslik: 'Kasa', hucre: (k) => `${k.KasaAdi} (${k.ParaBirimi})` },
    { id: 'acilis', baslik: 'Açılış', hucre: (k) => para(k.AcilisBakiye, k.ParaBirimi) },
    { id: 'giris', baslik: 'Giriş', hucre: (k) => para(k.Giris, k.ParaBirimi) },
    { id: 'cikis', baslik: 'Çıkış', hucre: (k) => para(k.Cikis, k.ParaBirimi) },
    { id: 'sistem', baslik: 'Sistem bakiyesi', hucre: (k) => para(k.SistemBakiye, k.ParaBirimi) },
    {
      id: 'sayim',
      baslik: 'Sayılan',
      hucre: (k) =>
        kapali ? '—' : (
          <Input
            inputMode="decimal"
            value={sayilan[k.KasaId] ?? ''}
            onChange={(e) => setSayilan({ ...sayilan, [k.KasaId]: e.target.value })}
            aria-label={`${k.KasaAdi} sayılan tutar`}
          />
        ),
    },
    {
      id: 'fark',
      baslik: 'Fark',
      hucre: (k) => {
        const t = sayi(sayilan[k.KasaId] ?? '')
        if (kapali || (sayilan[k.KasaId] ?? '') === '' || !Number.isFinite(t)) return '—'
        const f = Math.round((t - k.SistemBakiye) * 100) / 100
        return <Badge variant={f === 0 ? 'success' : 'warning'}>{para(f, k.ParaBirimi)}</Badge>
      },
    },
  ]

  const gecmisKolonlar: TableColumn<GunSonu>[] = [
    { id: 'tarih', baslik: 'Gün', hucre: (g) => new Date(g.Tarih).toLocaleDateString('tr-TR') },
    { id: 'kapanis', baslik: 'Kapanış', hucre: (g) => new Date(g.KapanisTarihi).toLocaleString('tr-TR') },
    { id: 'acik', baslik: 'Not', hucre: (g) => g.Aciklama || '—' },
    {
      id: 'islem',
      baslik: '',
      hucre: (g) => (
        <Button size="sm" variant="outline" onClick={() => void gunSonuGetir(g.Id).then(setDetay).catch((e) => toast.hata(e instanceof Error ? e.message : 'Detay alınamadı.'))}>
          Detay
        </Button>
      ),
    },
  ]

  const detayKolonlar: TableColumn<GunSonuKasa>[] = [
    { id: 'kasa', baslik: 'Kasa', hucre: (k) => `${k.KasaAdi} (${k.ParaBirimi})` },
    { id: 'sistem', baslik: 'Sistem', hucre: (k) => para(k.SistemBakiye, k.ParaBirimi) },
    { id: 'sayilan', baslik: 'Sayılan', hucre: (k) => para(k.SayilanTutar ?? 0, k.ParaBirimi) },
    { id: 'fark', baslik: 'Fark', hucre: (k) => <Badge variant={(k.Fark ?? 0) === 0 ? 'success' : 'warning'}>{para(k.Fark ?? 0, k.ParaBirimi)}</Badge> },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Gün Sonu</h1>
          <p>Aktif şubenin kasalarını sayın, sistem bakiyesiyle farkı kaydedip günü kapatın.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button variant="primary" disabled={kapali || kasalar.length === 0} onClick={() => dogrula() && setOnayAcik(true)}>
            Günü Kapat
          </Button>
        </div>
      </div>
      {hata && <div className="hata">{hata}</div>}
      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Gün" htmlFor="gsTarih">
            <Input id="gsTarih" type="date" max={bugun()} value={tarih} onChange={(e) => setTarih(e.target.value)} />
          </FormField>
          <FormField label="Not" htmlFor="gsNot">
            <Textarea id="gsNot" value={aciklama} onChange={(e) => setAciklama(e.target.value)} />
          </FormField>
        </div>
      </div>
      {kapali && <p><Badge variant="success">Bu günün gün sonu alınmış</Badge></p>}
      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={kasalar} anahtar={(k) => k.KasaId} />}

      <h3 style={{ margin: '24px 0 8px' }}>Geçmiş gün sonları</h3>
      <Table kolonlar={gecmisKolonlar} veriler={gecmis} anahtar={(g) => g.Id} />

      <Dialog acik={onayAcik} onKapat={() => setOnayAcik(false)} baslik="Günü kapat" onKaydet={() => void kapat()} kaydetMetin="Kapat" kaydediliyorMu={islemde}>
        <p>{new Date(tarih).toLocaleDateString('tr-TR')} günü için sayım kaydedilecek ve gün tekrar kapatılamayacak. Devam edilsin mi?</p>
      </Dialog>

      <Dialog acik={detay != null} onKapat={() => setDetay(null)} baslik={detay ? `Gün sonu ${new Date(detay.Tarih).toLocaleDateString('tr-TR')}` : ''} boyut="lg">
        {detay && <Table kolonlar={detayKolonlar} veriler={detay.Kasalar} anahtar={(k) => k.KasaId} />}
      </Dialog>
    </div>
  )
}

export default GunSonuSayfa
