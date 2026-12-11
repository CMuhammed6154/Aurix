import { useCallback, useEffect, useState } from 'react'
import { Badge, Button, Dialog, FormField, Input, Loading, Select, Table, Textarea, useToast, type TableColumn } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { carileriGetir } from '../../../services/CariService'
import { kasalariGetir } from '../../../services/KasaService'
import { karmaIslemIptal, karmaIslemListele, karmaIslemOlustur, type KarmaIslem } from '../../../services/OperasyonServisleri'
import type { CariListe } from '../../../models/Cari'
import type { KasaListe } from '../../../models/Kasa'

const para = (n: number, pb: string) =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
const sayi = (s: string) => Number(s.replace(',', '.'))
type Satir = { KasaId: string; Tutar: string }

/** Karma tahsilat/ödeme: aynı cariyle birden çok kasa/para biriminde tek belge. */
function KarmaIslemSayfa() {
  const toast = useToast()
  const { aktifSube } = useAuth()
  const [liste, setListe] = useState<KarmaIslem[]>([])
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [durum, setDurum] = useState('Aktif')
  const [yeniAcik, setYeniAcik] = useState(false)
  const [yon, setYon] = useState('Tahsilat')
  const [cariId, setCariId] = useState('')
  const [tarih, setTarih] = useState('')
  const [aciklama, setAciklama] = useState('')
  const [satirlar, setSatirlar] = useState<Satir[]>([{ KasaId: '', Tutar: '' }, { KasaId: '', Tutar: '' }])
  const [iptal, setIptal] = useState<KarmaIslem | null>(null)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe((await karmaIslemListele({ durum })).Veriler)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [durum])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    void (async () => {
      try {
        const [c, k] = await Promise.all([
          carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
          kasalariGetir({ subeId: aktifSube?.SubeId ?? null, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 }),
        ])
        setCariler(c.veriler)
        setKasalar(k.veriler)
      } catch {
        /* seçim listeleri yüklenemezse form yine açılır */
      }
    })()
  }, [aktifSube?.SubeId])

  async function kaydet() {
    if (!cariId) return toast.hata('Cari seçin.')
    const dolu = satirlar.filter((s) => s.KasaId || s.Tutar)
    if (dolu.length === 0) return toast.hata('En az bir kasa satırı girin.')
    const gonder: { KasaId: number; Tutar: number }[] = []
    for (const s of dolu) {
      const t = sayi(s.Tutar)
      if (!s.KasaId || !Number.isFinite(t) || t <= 0) return toast.hata('Her satırda kasa seçin ve tutar girin.')
      gonder.push({ KasaId: Number(s.KasaId), Tutar: t })
    }
    setIslemde(true)
    try {
      await karmaIslemOlustur({ Tarih: tarih || null, CariId: Number(cariId), Yon: yon, Aciklama: aciklama, Satirlar: gonder })
      toast.basari('Karma işlem kaydedildi.')
      setYeniAcik(false)
      setCariId('')
      setAciklama('')
      setSatirlar([{ KasaId: '', Tutar: '' }, { KasaId: '', Tutar: '' }])
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function iptalEt() {
    if (!iptal) return
    setIslemde(true)
    try {
      await karmaIslemIptal(iptal.Id)
      toast.basari('Karma işlem iptal edildi.')
      setIptal(null)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İptal edilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<KarmaIslem>[] = [
    { id: 'no', baslik: 'No', hucre: (k) => k.IslemNo },
    { id: 'tarih', baslik: 'Tarih', hucre: (k) => new Date(k.Tarih).toLocaleDateString('tr-TR') },
    { id: 'yon', baslik: 'Yön', hucre: (k) => (k.Yon === 'Tahsilat' ? 'Tahsilat' : 'Ödeme') },
    { id: 'cari', baslik: 'Cari', hucre: (k) => k.CariAdi || '—' },
    { id: 'satir', baslik: 'Tutarlar', hucre: (k) => k.Satirlar.map((s) => `${para(s.Tutar, s.ParaBirimi)} (${s.KasaAdi ?? ''})`).join(' + ') },
    { id: 'durum', baslik: 'Durum', hucre: (k) => <Badge variant={k.Durum === 'Aktif' ? 'success' : 'neutral'}>{k.Durum === 'Aktif' ? 'Aktif' : 'İptal'}</Badge> },
    {
      id: 'islem',
      baslik: '',
      hucre: (k) =>
        k.Durum === 'Aktif' ? (
          <Button size="sm" variant="outline" onClick={() => setIptal(k)}>
            İptal
          </Button>
        ) : null,
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Karma İşlem</h1>
          <p>Bir cariden/cariye nakit TL, döviz gibi birden çok kasada tek belgeyle tahsilat veya ödeme.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button variant="primary" onClick={() => setYeniAcik(true)}>
            Yeni Karma İşlem
          </Button>
        </div>
      </div>
      {hata && <div className="hata">{hata}</div>}
      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Durum" htmlFor="krDurum">
            <Select id="krDurum" value={durum} onChange={(e) => setDurum(e.target.value)} options={[{ value: '', label: 'Tümü' }, { value: 'Aktif', label: 'Aktif' }, { value: 'Iptal', label: 'İptal' }]} />
          </FormField>
        </div>
      </div>
      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(k) => k.Id} />}

      <Dialog acik={yeniAcik} onKapat={() => setYeniAcik(false)} baslik="Yeni karma işlem" boyut="lg" onKaydet={() => void kaydet()} kaydetMetin="Kaydet" kaydediliyorMu={islemde}>
        <div className="ax-form-grid">
          <FormField label="Yön" htmlFor="krYon">
            <Select id="krYon" value={yon} onChange={(e) => setYon(e.target.value)} options={[{ value: 'Tahsilat', label: 'Tahsilat (kasaya girer)' }, { value: 'Odeme', label: 'Ödeme (kasadan çıkar)' }]} />
          </FormField>
          <FormField label="Cari" htmlFor="krCari" zorunluMu>
            <Select id="krCari" aranabilirMi placeholder="Cari seçin" value={cariId} onChange={(e) => setCariId(e.target.value)} options={cariler.map((c) => ({ value: String(c.Id), label: c.GorunenAd }))} />
          </FormField>
          <FormField label="Tarih" htmlFor="krTarih">
            <Input id="krTarih" type="date" value={tarih} onChange={(e) => setTarih(e.target.value)} />
          </FormField>
        </div>
        <h3 style={{ margin: '16px 0 8px' }}>Kasa satırları</h3>
        {satirlar.map((s, i) => (
          <div key={i} className="ax-form-grid" style={{ marginBottom: 8 }}>
            <FormField label={i === 0 ? 'Kasa' : ''} htmlFor={`krK${i}`}>
              <Select id={`krK${i}`} placeholder="Kasa seçin" value={s.KasaId} onChange={(e) => setSatirlar(satirlar.map((x, j) => (j === i ? { ...x, KasaId: e.target.value } : x)))} options={kasalar.map((k) => ({ value: String(k.Id), label: `${k.KasaAdi} (${k.ParaBirimi})` }))} />
            </FormField>
            <FormField label={i === 0 ? 'Tutar' : ''} htmlFor={`krT${i}`}>
              <Input id={`krT${i}`} inputMode="decimal" value={s.Tutar} onChange={(e) => setSatirlar(satirlar.map((x, j) => (j === i ? { ...x, Tutar: e.target.value } : x)))} />
            </FormField>
            {satirlar.length > 1 && (
              <Button size="sm" variant="outline" onClick={() => setSatirlar(satirlar.filter((_, j) => j !== i))}>
                Satırı kaldır
              </Button>
            )}
          </div>
        ))}
        <Button size="sm" variant="outline" onClick={() => setSatirlar([...satirlar, { KasaId: '', Tutar: '' }])}>
          Satır ekle
        </Button>
        <div className="ax-form-grid" style={{ marginTop: 16 }}>
          <FormField label="Not" htmlFor="krNot">
            <Textarea id="krNot" value={aciklama} onChange={(e) => setAciklama(e.target.value)} />
          </FormField>
        </div>
      </Dialog>

      <Dialog acik={iptal != null} onKapat={() => setIptal(null)} baslik="Karma işlemi iptal et" onKaydet={() => void iptalEt()} kaydetMetin="İptal et" kaydediliyorMu={islemde}>
        <p>Tüm kasa hareketleri iade hareketiyle ters çevrilir. Devam edilsin mi?</p>
      </Dialog>
    </div>
  )
}

export default KarmaIslemSayfa
