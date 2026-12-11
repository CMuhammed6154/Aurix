import { useCallback, useEffect, useState } from 'react'
import { Badge, Button, Dialog, FormField, Input, Loading, Select, Table, Textarea, useToast, type TableColumn } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { kasalariGetir } from '../../../services/KasaService'
import { dovizCevrimIptal, dovizCevrimListele, dovizCevrimOlustur, type DovizCevrim } from '../../../services/OperasyonServisleri'
import type { KasaListe } from '../../../models/Kasa'

const para = (n: number, pb: string) =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
const sayi = (s: string) => Number(s.replace(',', '.'))
const BOS = { Yon: 'Alis', DovizKasaId: '', TlKasaId: '', DovizTutar: '', Kur: '', Tarih: '', Aciklama: '' }

/** Döviz alış-satış: döviz kasası ile TL kasası arasında kurlu çevrim. */
function DovizCevrimSayfa() {
  const toast = useToast()
  const { aktifSube } = useAuth()
  const [liste, setListe] = useState<DovizCevrim[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [durum, setDurum] = useState('Aktif')
  const [yeniAcik, setYeniAcik] = useState(false)
  const [form, setForm] = useState(BOS)
  const [iptal, setIptal] = useState<DovizCevrim | null>(null)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe((await dovizCevrimListele({ durum })).Veriler)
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
        setKasalar((await kasalariGetir({ subeId: aktifSube?.SubeId ?? null, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 })).veriler)
      } catch {
        /* kasa listesi yüklenemezse form yine açılır */
      }
    })()
  }, [aktifSube?.SubeId])

  const dovizKasalari = kasalar.filter((k) => k.ParaBirimi !== 'TRY')
  const tlKasalari = kasalar.filter((k) => k.ParaBirimi === 'TRY')
  const tl = sayi(form.DovizTutar) * sayi(form.Kur)

  async function kaydet() {
    const doviz = sayi(form.DovizTutar)
    const kur = sayi(form.Kur)
    if (!form.DovizKasaId || !form.TlKasaId) return toast.hata('Döviz ve TL kasasını seçin.')
    if (!Number.isFinite(doviz) || doviz <= 0 || !Number.isFinite(kur) || kur <= 0)
      return toast.hata('Döviz tutarı ve kur sıfırdan büyük olmalıdır.')
    setIslemde(true)
    try {
      await dovizCevrimOlustur({
        Tarih: form.Tarih || null,
        Yon: form.Yon,
        DovizTutar: doviz,
        Kur: kur,
        DovizKasaId: Number(form.DovizKasaId),
        TlKasaId: Number(form.TlKasaId),
        Aciklama: form.Aciklama,
      })
      toast.basari('Döviz işlemi kaydedildi; kasalar güncellendi.')
      setYeniAcik(false)
      setForm(BOS)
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
      await dovizCevrimIptal(iptal.Id)
      toast.basari('Döviz işlemi iptal edildi.')
      setIptal(null)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İptal edilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<DovizCevrim>[] = [
    { id: 'no', baslik: 'No', hucre: (d) => d.CevrimNo },
    { id: 'tarih', baslik: 'Tarih', hucre: (d) => new Date(d.Tarih).toLocaleDateString('tr-TR') },
    { id: 'yon', baslik: 'İşlem', hucre: (d) => (d.Yon === 'Alis' ? 'Döviz alış' : 'Döviz satış') },
    { id: 'doviz', baslik: 'Döviz', hucre: (d) => para(d.DovizTutar, d.DovizParaBirimi) },
    { id: 'kur', baslik: 'Kur', hucre: (d) => d.Kur.toLocaleString('tr-TR', { maximumFractionDigits: 6 }) },
    { id: 'tl', baslik: 'TL karşılığı', hucre: (d) => para(d.TlTutar, 'TRY') },
    { id: 'durum', baslik: 'Durum', hucre: (d) => <Badge variant={d.Durum === 'Aktif' ? 'success' : 'neutral'}>{d.Durum === 'Aktif' ? 'Aktif' : 'İptal'}</Badge> },
    {
      id: 'islem',
      baslik: '',
      hucre: (d) =>
        d.Durum === 'Aktif' ? (
          <Button size="sm" variant="outline" onClick={() => setIptal(d)}>
            İptal
          </Button>
        ) : null,
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Döviz Alış-Satış</h1>
          <p>Döviz kasası ile TL kasası arasında kurlu çevrim; her iki kasaya hareket yazılır.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button variant="primary" onClick={() => setYeniAcik(true)}>
            Yeni İşlem
          </Button>
        </div>
      </div>
      {hata && <div className="hata">{hata}</div>}
      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Durum" htmlFor="dcDurum">
            <Select
              id="dcDurum"
              value={durum}
              onChange={(e) => setDurum(e.target.value)}
              options={[{ value: '', label: 'Tümü' }, { value: 'Aktif', label: 'Aktif' }, { value: 'Iptal', label: 'İptal' }]}
            />
          </FormField>
        </div>
      </div>
      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(d) => d.Id} />}

      <Dialog acik={yeniAcik} onKapat={() => setYeniAcik(false)} baslik="Yeni döviz işlemi" boyut="lg" onKaydet={() => void kaydet()} kaydetMetin="Kaydet" kaydediliyorMu={islemde}>
        <div className="ax-form-grid">
          <FormField label="İşlem" htmlFor="dcYon">
            <Select
              id="dcYon"
              value={form.Yon}
              onChange={(e) => setForm({ ...form, Yon: e.target.value })}
              options={[{ value: 'Alis', label: 'Döviz alış (TL çıkar, döviz girer)' }, { value: 'Satis', label: 'Döviz satış (döviz çıkar, TL girer)' }]}
            />
          </FormField>
          <FormField label="Döviz kasası" htmlFor="dcDK" zorunluMu>
            <Select id="dcDK" placeholder="Seçin" value={form.DovizKasaId} onChange={(e) => setForm({ ...form, DovizKasaId: e.target.value })} options={dovizKasalari.map((k) => ({ value: String(k.Id), label: `${k.KasaAdi} (${k.ParaBirimi})` }))} />
          </FormField>
          <FormField label="TL kasası" htmlFor="dcTK" zorunluMu>
            <Select id="dcTK" placeholder="Seçin" value={form.TlKasaId} onChange={(e) => setForm({ ...form, TlKasaId: e.target.value })} options={tlKasalari.map((k) => ({ value: String(k.Id), label: k.KasaAdi }))} />
          </FormField>
          <FormField label="Döviz tutarı" htmlFor="dcTutar" zorunluMu>
            <Input id="dcTutar" inputMode="decimal" value={form.DovizTutar} onChange={(e) => setForm({ ...form, DovizTutar: e.target.value })} />
          </FormField>
          <FormField label="Kur (1 döviz = ? TL)" htmlFor="dcKur" zorunluMu>
            <Input id="dcKur" inputMode="decimal" value={form.Kur} onChange={(e) => setForm({ ...form, Kur: e.target.value })} />
          </FormField>
          <FormField label="TL karşılığı" htmlFor="dcTl">
            <Input id="dcTl" readOnly value={Number.isFinite(tl) && tl > 0 ? para(Math.round(tl * 100) / 100, 'TRY') : ''} />
          </FormField>
          <FormField label="Tarih" htmlFor="dcTarih">
            <Input id="dcTarih" type="date" value={form.Tarih} onChange={(e) => setForm({ ...form, Tarih: e.target.value })} />
          </FormField>
          <FormField label="Not" htmlFor="dcNot">
            <Textarea id="dcNot" value={form.Aciklama} onChange={(e) => setForm({ ...form, Aciklama: e.target.value })} />
          </FormField>
        </div>
      </Dialog>

      <Dialog acik={iptal != null} onKapat={() => setIptal(null)} baslik="Döviz işlemini iptal et" onKaydet={() => void iptalEt()} kaydetMetin="İptal et" kaydediliyorMu={islemde}>
        <p>İki kasadaki hareket ters çevrilir (kasa bakiyesi yetersizse iptal edilemez). Devam edilsin mi?</p>
      </Dialog>
    </div>
  )
}

export default DovizCevrimSayfa
