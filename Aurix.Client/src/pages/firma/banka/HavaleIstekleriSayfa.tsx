import { useCallback, useEffect, useState } from 'react'
import { Badge, Button, Dialog, FormField, Input, Loading, Select, Table, Textarea, useToast, type TableColumn } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { carileriGetir } from '../../../services/CariService'
import { bankaHesaplariGetir } from '../../../services/BankaService'
import {
  havaleIstegiListele,
  havaleIstegiOlustur,
  havaleIstegiOnayla,
  havaleIstegiReddet,
  type HavaleIstegi,
} from '../../../services/OperasyonServisleri'
import type { CariListe } from '../../../models/Cari'
import type { BankaHesapListe } from '../../../models/Banka'

const para = (n: number, pb: string) =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
const sayi = (s: string) => Number(s.replace(',', '.'))
const DURUM_ETIKET: Record<string, string> = { Bekliyor: 'Bekliyor', Onaylandi: 'Onaylandı', Reddedildi: 'Reddedildi' }
const BOS = { Yon: 'Gelen', BankaHesapId: '', CariId: '', Tutar: '', GonderenAlici: '', Aciklama: '' }

/** Havale istekleri: bekleyen havaleleri onayla (banka hareketi oluşur) veya reddet. */
function HavaleIstekleriSayfa() {
  const toast = useToast()
  const { aktifSube } = useAuth()
  const [liste, setListe] = useState<HavaleIstegi[]>([])
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [hesaplar, setHesaplar] = useState<BankaHesapListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [durum, setDurum] = useState('Bekliyor')
  const [yon, setYon] = useState('')
  const [yeniAcik, setYeniAcik] = useState(false)
  const [form, setForm] = useState(BOS)
  const [islem, setIslem] = useState<{ kayit: HavaleIstegi; onay: boolean } | null>(null)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe((await havaleIstegiListele({ durum, yon })).Veriler)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [durum, yon])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    void (async () => {
      try {
        const [c, h] = await Promise.all([
          carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
          bankaHesaplariGetir({ subeId: aktifSube?.SubeId ?? null, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 }),
        ])
        setCariler(c.veriler)
        setHesaplar(h.veriler)
      } catch {
        /* seçim listeleri yüklenemezse form yine açılır */
      }
    })()
  }, [aktifSube?.SubeId])

  async function kaydet() {
    if (!form.BankaHesapId) return toast.hata('Banka hesabı seçin.')
    const tutar = sayi(form.Tutar)
    if (!Number.isFinite(tutar) || tutar <= 0) return toast.hata('Tutar sıfırdan büyük olmalıdır.')
    setIslemde(true)
    try {
      await havaleIstegiOlustur({
        Yon: form.Yon,
        BankaHesapId: Number(form.BankaHesapId),
        CariId: form.CariId ? Number(form.CariId) : null,
        Tutar: tutar,
        GonderenAlici: form.GonderenAlici,
        Aciklama: form.Aciklama,
      })
      toast.basari('Havale isteği oluşturuldu.')
      setYeniAcik(false)
      setForm(BOS)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function sonuclandir() {
    if (!islem) return
    setIslemde(true)
    try {
      if (islem.onay) await havaleIstegiOnayla(islem.kayit.Id)
      else await havaleIstegiReddet(islem.kayit.Id)
      toast.basari(islem.onay ? 'Havale onaylandı; banka hareketi oluşturuldu.' : 'Havale isteği reddedildi.')
      setIslem(null)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İşlem uygulanamadı.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<HavaleIstegi>[] = [
    { id: 'no', baslik: 'No', hucre: (h) => h.IstekNo },
    { id: 'tarih', baslik: 'Tarih', hucre: (h) => new Date(h.OlusturmaTarihi).toLocaleDateString('tr-TR') },
    { id: 'yon', baslik: 'Yön', hucre: (h) => (h.Yon === 'Gelen' ? 'Gelen havale' : 'Giden havale') },
    { id: 'hesap', baslik: 'Banka hesabı', hucre: (h) => h.HesapAdi || '—' },
    { id: 'cari', baslik: 'Cari', hucre: (h) => h.CariAdi || h.GonderenAlici || '—' },
    { id: 'tutar', baslik: 'Tutar', hucre: (h) => para(h.Tutar, h.ParaBirimi ?? 'TRY') },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (h) => <Badge variant={h.Durum === 'Bekliyor' ? 'info' : h.Durum === 'Onaylandi' ? 'success' : 'neutral'}>{DURUM_ETIKET[h.Durum] ?? h.Durum}</Badge>,
    },
    {
      id: 'islem',
      baslik: '',
      hucre: (h) =>
        h.Durum === 'Bekliyor' ? (
          <div className="ax-islem-grup">
            <Button size="sm" variant="primary" onClick={() => setIslem({ kayit: h, onay: true })}>
              Onayla
            </Button>
            <Button size="sm" variant="outline" onClick={() => setIslem({ kayit: h, onay: false })}>
              Reddet
            </Button>
          </div>
        ) : null,
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Havale İstekleri</h1>
          <p>Gelen/giden havale taleplerini kaydedin; onaylanınca banka hesabına hareket yazılır.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button variant="primary" onClick={() => setYeniAcik(true)}>
            Yeni İstek
          </Button>
        </div>
      </div>
      {hata && <div className="hata">{hata}</div>}
      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Durum" htmlFor="hvDurum">
            <Select id="hvDurum" value={durum} onChange={(e) => setDurum(e.target.value)} options={[{ value: '', label: 'Tümü' }, { value: 'Bekliyor', label: 'Bekliyor' }, { value: 'Onaylandi', label: 'Onaylandı' }, { value: 'Reddedildi', label: 'Reddedildi' }]} />
          </FormField>
          <FormField label="Yön" htmlFor="hvYon">
            <Select id="hvYon" value={yon} onChange={(e) => setYon(e.target.value)} options={[{ value: '', label: 'Tümü' }, { value: 'Gelen', label: 'Gelen' }, { value: 'Giden', label: 'Giden' }]} />
          </FormField>
        </div>
      </div>
      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(h) => h.Id} />}

      <Dialog acik={yeniAcik} onKapat={() => setYeniAcik(false)} baslik="Yeni havale isteği" boyut="lg" onKaydet={() => void kaydet()} kaydetMetin="Kaydet" kaydediliyorMu={islemde}>
        <div className="ax-form-grid">
          <FormField label="Yön" htmlFor="hvFYon">
            <Select id="hvFYon" value={form.Yon} onChange={(e) => setForm({ ...form, Yon: e.target.value })} options={[{ value: 'Gelen', label: 'Gelen havale (hesaba girer)' }, { value: 'Giden', label: 'Giden havale (hesaptan çıkar)' }]} />
          </FormField>
          <FormField label="Banka hesabı" htmlFor="hvFHesap" zorunluMu>
            <Select id="hvFHesap" placeholder="Hesap seçin" value={form.BankaHesapId} onChange={(e) => setForm({ ...form, BankaHesapId: e.target.value })} options={hesaplar.map((h) => ({ value: String(h.Id), label: `${h.BankaAdi} — ${h.HesapAdi}` }))} />
          </FormField>
          <FormField label="Cari (opsiyonel)" htmlFor="hvFCari">
            <Select id="hvFCari" aranabilirMi placeholder="Cariye bağlama" value={form.CariId} onChange={(e) => setForm({ ...form, CariId: e.target.value })} options={cariler.map((c) => ({ value: String(c.Id), label: c.GorunenAd }))} />
          </FormField>
          <FormField label="Tutar" htmlFor="hvFTutar" zorunluMu>
            <Input id="hvFTutar" inputMode="decimal" value={form.Tutar} onChange={(e) => setForm({ ...form, Tutar: e.target.value })} />
          </FormField>
          <FormField label="Gönderen / alıcı" htmlFor="hvFGon">
            <Input id="hvFGon" value={form.GonderenAlici} onChange={(e) => setForm({ ...form, GonderenAlici: e.target.value })} maxLength={200} />
          </FormField>
          <FormField label="Not" htmlFor="hvFNot">
            <Textarea id="hvFNot" value={form.Aciklama} onChange={(e) => setForm({ ...form, Aciklama: e.target.value })} />
          </FormField>
        </div>
      </Dialog>

      <Dialog acik={islem != null} onKapat={() => setIslem(null)} baslik={islem?.onay ? 'Havaleyi onayla' : 'Havale isteğini reddet'} onKaydet={() => void sonuclandir()} kaydetMetin="Onayla" kaydediliyorMu={islemde}>
        <p>
          {islem?.onay
            ? `${para(islem.kayit.Tutar, islem.kayit.ParaBirimi ?? 'TRY')} tutarında banka hareketi oluşturulacak. Devam edilsin mi?`
            : 'İstek reddedilecek; banka hareketi oluşmaz. Devam edilsin mi?'}
        </p>
      </Dialog>
    </div>
  )
}

export default HavaleIstekleriSayfa
