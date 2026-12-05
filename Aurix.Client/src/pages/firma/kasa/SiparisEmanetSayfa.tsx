import { useCallback, useEffect, useState } from 'react'
import {
  Badge,
  Button,
  Dialog,
  FormField,
  Input,
  Loading,
  Select,
  Table,
  Textarea,
  useToast,
  type TableColumn,
} from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { carileriGetir } from '../../../services/CariService'
import { kasalariGetir } from '../../../services/KasaService'
import { siparisEmanetDurum, siparisEmanetListele, siparisEmanetOlustur } from '../../../services/TakipService'
import { SIPARIS_DURUM_ETIKET, type SiparisEmanet } from '../../../models/Takip'
import type { CariListe } from '../../../models/Cari'
import type { KasaListe } from '../../../models/Kasa'
import { csvIndir } from '../../../utils/csvDisaAktar'

const para = (n: number, pb: string) =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`

const BOS_FORM = {
  Tur: 'Siparis',
  CariId: '',
  UrunAciklama: '',
  Gram: '',
  ToplamTutar: '',
  Kapora: '',
  TeslimTarihi: '',
  KasaId: '',
  Aciklama: '',
}

const sayi = (s: string) => Number(s.replace(',', '.'))

/** Sipariş (kapora ile) ve emanet takibi. */
function SiparisEmanetSayfa() {
  const toast = useToast()
  const { aktifSube } = useAuth()
  const [liste, setListe] = useState<SiparisEmanet[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [tur, setTur] = useState('')
  const [durum, setDurum] = useState('Acik')
  const [yeniAcik, setYeniAcik] = useState(false)
  const [form, setForm] = useState(BOS_FORM)
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [islem, setIslem] = useState<{ kayit: SiparisEmanet; durum: string } | null>(null)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe((await siparisEmanetListele({ tur, durum })).Veriler)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [tur, durum])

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
    if (!form.CariId) return toast.hata('Cari seçin.')
    if (!form.UrunAciklama.trim()) return toast.hata('Ürün / açıklama zorunludur.')
    const toplam = form.ToplamTutar ? sayi(form.ToplamTutar) : 0
    const kapora = form.Kapora ? sayi(form.Kapora) : 0
    if (!Number.isFinite(toplam) || !Number.isFinite(kapora) || toplam < 0 || kapora < 0)
      return toast.hata('Tutarlar geçerli bir sayı olmalıdır.')
    setIslemde(true)
    try {
      await siparisEmanetOlustur({
        Tur: form.Tur,
        CariId: Number(form.CariId),
        UrunAciklama: form.UrunAciklama,
        Gram: form.Gram ? sayi(form.Gram) : null,
        ToplamTutar: toplam,
        Kapora: kapora,
        TeslimTarihi: form.TeslimTarihi || null,
        KasaId: form.KasaId ? Number(form.KasaId) : null,
        Aciklama: form.Aciklama,
      })
      toast.basari('Kayıt eklendi.')
      setYeniAcik(false)
      setForm(BOS_FORM)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function durumKaydet() {
    if (!islem) return
    setIslemde(true)
    try {
      await siparisEmanetDurum(islem.kayit.Id, islem.durum)
      toast.basari('Durum güncellendi.')
      setIslem(null)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Güncellenemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<SiparisEmanet>[] = [
    { id: 'tur', baslik: 'Tür', hucre: (k) => (k.Tur === 'Siparis' ? 'Sipariş' : 'Emanet') },
    { id: 'cari', baslik: 'Cari', hucre: (k) => k.CariAdi || '—' },
    { id: 'urun', baslik: 'Ürün / Açıklama', hucre: (k) => k.UrunAciklama },
    { id: 'gram', baslik: 'Gram', hucre: (k) => (k.Gram != null ? k.Gram : '—') },
    { id: 'teslim', baslik: 'Teslim', hucre: (k) => (k.TeslimTarihi ? new Date(k.TeslimTarihi).toLocaleDateString('tr-TR') : '—') },
    { id: 'toplam', baslik: 'Toplam', hucre: (k) => para(k.ToplamTutar, k.ParaBirimi) },
    { id: 'kapora', baslik: 'Kapora', hucre: (k) => para(k.Kapora, k.ParaBirimi) },
    { id: 'kalan', baslik: 'Kalan', hucre: (k) => para(k.Kalan, k.ParaBirimi) },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (k) => (
        <Badge variant={k.Durum === 'Acik' ? 'info' : k.Durum === 'Teslim' ? 'success' : 'neutral'}>
          {SIPARIS_DURUM_ETIKET[k.Durum] ?? k.Durum}
        </Badge>
      ),
    },
    {
      id: 'islem',
      baslik: '',
      hucre: (k) =>
        k.Durum === 'Acik' ? (
          <div className="ax-islem-grup">
            <Button size="sm" variant="primary" onClick={() => setIslem({ kayit: k, durum: 'Teslim' })}>
              Teslim et
            </Button>
            <Button size="sm" variant="outline" onClick={() => setIslem({ kayit: k, durum: 'Iptal' })}>
              İptal
            </Button>
          </div>
        ) : null,
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Sipariş / Emanet</h1>
          <p>Kapora alınan müşteri siparişleri ve emanet bırakılan/alınan ürünler.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={liste.length === 0}
            onClick={() =>
              csvIndir('siparis-emanet', [
                { baslik: 'Tür', deger: (k) => k.Tur },
                { baslik: 'Cari', deger: (k) => k.CariAdi },
                { baslik: 'Ürün', deger: (k) => k.UrunAciklama },
                { baslik: 'Toplam', deger: (k) => k.ToplamTutar },
                { baslik: 'Kapora', deger: (k) => k.Kapora },
                { baslik: 'Kalan', deger: (k) => k.Kalan },
                { baslik: 'Durum', deger: (k) => k.Durum },
              ], liste)
            }
          >
            Excel'e Aktar
          </Button>
          <Button variant="primary" onClick={() => setYeniAcik(true)}>
            Yeni Kayıt
          </Button>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Tür" htmlFor="seTur">
            <Select
              id="seTur"
              value={tur}
              onChange={(e) => setTur(e.target.value)}
              options={[
                { value: '', label: 'Tümü' },
                { value: 'Siparis', label: 'Sipariş' },
                { value: 'Emanet', label: 'Emanet' },
              ]}
            />
          </FormField>
          <FormField label="Durum" htmlFor="seDurum">
            <Select
              id="seDurum"
              value={durum}
              onChange={(e) => setDurum(e.target.value)}
              options={[
                { value: '', label: 'Tümü' },
                { value: 'Acik', label: 'Açık' },
                { value: 'Teslim', label: 'Teslim edildi' },
                { value: 'Iptal', label: 'İptal' },
              ]}
            />
          </FormField>
        </div>
      </div>

      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(k) => k.Id} />}

      <Dialog
        acik={yeniAcik}
        onKapat={() => setYeniAcik(false)}
        baslik="Yeni sipariş / emanet"
        boyut="lg"
        onKaydet={() => void kaydet()}
        kaydetMetin="Kaydet"
        kaydediliyorMu={islemde}
      >
        <div className="ax-form-grid">
          <FormField label="Tür" htmlFor="seFTur">
            <Select
              id="seFTur"
              value={form.Tur}
              onChange={(e) => setForm({ ...form, Tur: e.target.value })}
              options={[
                { value: 'Siparis', label: 'Sipariş' },
                { value: 'Emanet', label: 'Emanet' },
              ]}
            />
          </FormField>
          <FormField label="Cari" htmlFor="seCari" zorunluMu>
            <Select
              id="seCari"
              aranabilirMi
              placeholder="Cari seçin"
              value={form.CariId}
              onChange={(e) => setForm({ ...form, CariId: e.target.value })}
              options={cariler.map((c) => ({ value: String(c.Id), label: c.GorunenAd }))}
            />
          </FormField>
          <FormField label="Ürün / açıklama" htmlFor="seUrun" zorunluMu>
            <Input id="seUrun" value={form.UrunAciklama} onChange={(e) => setForm({ ...form, UrunAciklama: e.target.value })} />
          </FormField>
          <FormField label="Gram" htmlFor="seGram">
            <Input id="seGram" inputMode="decimal" value={form.Gram} onChange={(e) => setForm({ ...form, Gram: e.target.value })} />
          </FormField>
          <FormField label="Toplam tutar (TRY)" htmlFor="seToplam">
            <Input id="seToplam" inputMode="decimal" value={form.ToplamTutar} onChange={(e) => setForm({ ...form, ToplamTutar: e.target.value })} />
          </FormField>
          <FormField label="Kapora (TRY)" htmlFor="seKapora">
            <Input id="seKapora" inputMode="decimal" value={form.Kapora} onChange={(e) => setForm({ ...form, Kapora: e.target.value })} />
          </FormField>
          <FormField label="Kapora kasası (opsiyonel)" htmlFor="seKasa">
            <Select
              id="seKasa"
              placeholder="Kasa hareketi oluşturma"
              value={form.KasaId}
              onChange={(e) => setForm({ ...form, KasaId: e.target.value })}
              options={kasalar
                .filter((k) => k.ParaBirimi === 'TRY')
                .map((k) => ({ value: String(k.Id), label: k.KasaAdi }))}
            />
          </FormField>
          <FormField label="Teslim tarihi" htmlFor="seTeslim">
            <Input id="seTeslim" type="date" value={form.TeslimTarihi} onChange={(e) => setForm({ ...form, TeslimTarihi: e.target.value })} />
          </FormField>
          <FormField label="Not" htmlFor="seAciklama">
            <Textarea id="seAciklama" value={form.Aciklama} onChange={(e) => setForm({ ...form, Aciklama: e.target.value })} />
          </FormField>
        </div>
      </Dialog>

      <Dialog
        acik={islem != null}
        onKapat={() => setIslem(null)}
        baslik={islem?.durum === 'Teslim' ? 'Teslim edildi olarak işaretle' : 'Kaydı iptal et'}
        onKaydet={() => void durumKaydet()}
        kaydetMetin="Onayla"
        kaydediliyorMu={islemde}
      >
        <p>
          {islem?.durum === 'Teslim'
            ? `Kalan tutar: ${islem ? para(islem.kayit.Kalan, islem.kayit.ParaBirimi) : ''}. Kalan bakiye için ayrıca satış/tahsilat kaydı oluşturmayı unutmayın.`
            : 'Alınan kapora iadesi için Tahsilat / Ödeme ekranından ödeme kaydı girin. Devam edilsin mi?'}
        </p>
      </Dialog>
    </div>
  )
}

export default SiparisEmanetSayfa
