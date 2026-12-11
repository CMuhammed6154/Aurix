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
import {
  masrafIptal,
  masrafKategorileriGetir,
  masrafListele,
  masrafOlustur,
  masrafOzet,
  type Masraf,
  type MasrafKategorisi,
  type MasrafOzet,
} from '../../../services/MasrafService'
import type { CariListe } from '../../../models/Cari'
import type { KasaListe } from '../../../models/Kasa'
import { csvIndir } from '../../../utils/csvDisaAktar'

const para = (n: number, pb: string) =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
const sayi = (s: string) => Number(s.replace(',', '.'))

const BOS = { KategoriId: '', Tutar: '', ParaBirimi: 'TRY', KasaId: '', CariId: '', Tarih: '', Aciklama: '' }

/** Masraf / gider kayıtları; kasa seçilirse tutar kasadan ödeme olarak yazılır. */
function MasrafSayfa() {
  const toast = useToast()
  const { aktifSube } = useAuth()
  const [liste, setListe] = useState<Masraf[]>([])
  const [ozet, setOzet] = useState<MasrafOzet[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [kategoriId, setKategoriId] = useState('')
  const [durum, setDurum] = useState('Aktif')
  const [baslangic, setBaslangic] = useState('')
  const [bitis, setBitis] = useState('')
  const [kategoriler, setKategoriler] = useState<MasrafKategorisi[]>([])
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [yeniAcik, setYeniAcik] = useState(false)
  const [form, setForm] = useState(BOS)
  const [iptalKayit, setIptalKayit] = useState<Masraf | null>(null)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const [l, o] = await Promise.all([
        masrafListele({ durum, kategoriId: kategoriId ? Number(kategoriId) : null, baslangic, bitis }),
        masrafOzet({ baslangic, bitis }),
      ])
      setListe(l.Veriler)
      setOzet(o)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [durum, kategoriId, baslangic, bitis])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    void (async () => {
      try {
        const [k, c, ks] = await Promise.all([
          masrafKategorileriGetir(),
          carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
          kasalariGetir({ subeId: aktifSube?.SubeId ?? null, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 }),
        ])
        setKategoriler(k)
        setCariler(c.veriler)
        setKasalar(ks.veriler)
      } catch {
        /* seçim listeleri yüklenemezse form yine açılır */
      }
    })()
  }, [aktifSube?.SubeId])

  async function kaydet() {
    if (!form.KategoriId) return toast.hata('Masraf kategorisi seçin.')
    const tutar = sayi(form.Tutar)
    if (!Number.isFinite(tutar) || tutar <= 0) return toast.hata('Tutar sıfırdan büyük olmalıdır.')
    setIslemde(true)
    try {
      await masrafOlustur({
        Tarih: form.Tarih || null,
        MasrafKategorisiId: Number(form.KategoriId),
        Tutar: tutar,
        ParaBirimi: form.ParaBirimi,
        KasaId: form.KasaId ? Number(form.KasaId) : null,
        CariId: form.CariId ? Number(form.CariId) : null,
        Aciklama: form.Aciklama,
      })
      toast.basari('Masraf kaydedildi.')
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
    if (!iptalKayit) return
    setIslemde(true)
    try {
      await masrafIptal(iptalKayit.Id)
      toast.basari('Masraf iptal edildi.')
      setIptalKayit(null)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İptal edilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<Masraf>[] = [
    { id: 'no', baslik: 'No', hucre: (m) => m.MasrafNo },
    { id: 'tarih', baslik: 'Tarih', hucre: (m) => new Date(m.Tarih).toLocaleDateString('tr-TR') },
    { id: 'kat', baslik: 'Kategori', hucre: (m) => m.KategoriAdi || '—' },
    { id: 'cari', baslik: 'Cari', hucre: (m) => m.CariAdi || '—' },
    { id: 'tutar', baslik: 'Tutar', hucre: (m) => para(m.Tutar, m.ParaBirimi) },
    { id: 'acik', baslik: 'Açıklama', hucre: (m) => m.Aciklama || '—' },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (m) => <Badge variant={m.Durum === 'Aktif' ? 'success' : 'neutral'}>{m.Durum === 'Aktif' ? 'Aktif' : 'İptal'}</Badge>,
    },
    {
      id: 'islem',
      baslik: '',
      hucre: (m) =>
        m.Durum === 'Aktif' ? (
          <Button size="sm" variant="outline" onClick={() => setIptalKayit(m)}>
            İptal
          </Button>
        ) : null,
    },
  ]

  const ozetKolonlar: TableColumn<MasrafOzet>[] = [
    { id: 'kat', baslik: 'Kategori', hucre: (o) => o.KategoriAdi },
    { id: 'adet', baslik: 'Adet', hucre: (o) => o.Adet },
    { id: 'top', baslik: 'Toplam', hucre: (o) => para(o.Toplam, o.ParaBirimi) },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Masraf / Gider</h1>
          <p>İşletme masraflarını kategoriye göre kaydedin; kasa seçerseniz ödeme kasadan düşer.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={liste.length === 0}
            onClick={() =>
              csvIndir('masraf', [
                { baslik: 'No', deger: (m) => m.MasrafNo },
                { baslik: 'Tarih', deger: (m) => m.Tarih },
                { baslik: 'Kategori', deger: (m) => m.KategoriAdi },
                { baslik: 'Tutar', deger: (m) => m.Tutar },
                { baslik: 'Para birimi', deger: (m) => m.ParaBirimi },
                { baslik: 'Durum', deger: (m) => m.Durum },
              ], liste)
            }
          >
            Excel'e Aktar
          </Button>
          <Button variant="primary" onClick={() => setYeniAcik(true)}>
            Yeni Masraf
          </Button>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Kategori" htmlFor="msKat">
            <Select
              id="msKat"
              value={kategoriId}
              onChange={(e) => setKategoriId(e.target.value)}
              options={[{ value: '', label: 'Tümü' }, ...kategoriler.map((k) => ({ value: String(k.Id), label: k.Ad }))]}
            />
          </FormField>
          <FormField label="Durum" htmlFor="msDurum">
            <Select
              id="msDurum"
              value={durum}
              onChange={(e) => setDurum(e.target.value)}
              options={[
                { value: '', label: 'Tümü' },
                { value: 'Aktif', label: 'Aktif' },
                { value: 'Iptal', label: 'İptal' },
              ]}
            />
          </FormField>
          <FormField label="Başlangıç" htmlFor="msBas">
            <Input id="msBas" type="date" value={baslangic} onChange={(e) => setBaslangic(e.target.value)} />
          </FormField>
          <FormField label="Bitiş" htmlFor="msBit">
            <Input id="msBit" type="date" value={bitis} onChange={(e) => setBitis(e.target.value)} />
          </FormField>
        </div>
      </div>

      {ozet.length > 0 && <Table kolonlar={ozetKolonlar} veriler={ozet} anahtar={(o) => `${o.MasrafKategorisiId}-${o.ParaBirimi}`} />}

      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(m) => m.Id} />}

      <Dialog
        acik={yeniAcik}
        onKapat={() => setYeniAcik(false)}
        baslik="Yeni masraf"
        boyut="lg"
        onKaydet={() => void kaydet()}
        kaydetMetin="Kaydet"
        kaydediliyorMu={islemde}
      >
        <div className="ax-form-grid">
          <FormField label="Kategori" htmlFor="msFKat" zorunluMu>
            <Select
              id="msFKat"
              placeholder="Kategori seçin (Ayarlar > Tanımlamalar)"
              value={form.KategoriId}
              onChange={(e) => setForm({ ...form, KategoriId: e.target.value })}
              options={kategoriler.filter((k) => k.AktifMi).map((k) => ({ value: String(k.Id), label: k.Ad }))}
            />
          </FormField>
          <FormField label="Tutar" htmlFor="msFTutar" zorunluMu>
            <Input id="msFTutar" inputMode="decimal" value={form.Tutar} onChange={(e) => setForm({ ...form, Tutar: e.target.value })} />
          </FormField>
          <FormField label="Para birimi" htmlFor="msFPb">
            <Select
              id="msFPb"
              value={form.ParaBirimi}
              onChange={(e) => setForm({ ...form, ParaBirimi: e.target.value, KasaId: '' })}
              options={['TRY', 'USD', 'EUR'].map((p) => ({ value: p, label: p }))}
            />
          </FormField>
          <FormField label="Ödeme kasası (opsiyonel)" htmlFor="msFKasa">
            <Select
              id="msFKasa"
              placeholder="Kasa hareketi oluşturma"
              value={form.KasaId}
              onChange={(e) => setForm({ ...form, KasaId: e.target.value })}
              options={kasalar.filter((k) => k.ParaBirimi === form.ParaBirimi).map((k) => ({ value: String(k.Id), label: k.KasaAdi }))}
            />
          </FormField>
          <FormField label="Cari (opsiyonel)" htmlFor="msFCari">
            <Select
              id="msFCari"
              aranabilirMi
              placeholder="Cari seçin"
              value={form.CariId}
              onChange={(e) => setForm({ ...form, CariId: e.target.value })}
              options={cariler.map((c) => ({ value: String(c.Id), label: c.GorunenAd }))}
            />
          </FormField>
          <FormField label="Tarih" htmlFor="msFTarih">
            <Input id="msFTarih" type="date" value={form.Tarih} onChange={(e) => setForm({ ...form, Tarih: e.target.value })} />
          </FormField>
          <FormField label="Açıklama" htmlFor="msFAcik">
            <Textarea id="msFAcik" value={form.Aciklama} onChange={(e) => setForm({ ...form, Aciklama: e.target.value })} />
          </FormField>
        </div>
      </Dialog>

      <Dialog
        acik={iptalKayit != null}
        onKapat={() => setIptalKayit(null)}
        baslik="Masrafı iptal et"
        onKaydet={() => void iptalEt()}
        kaydetMetin="İptal et"
        kaydediliyorMu={islemde}
      >
        <p>
          {iptalKayit?.KasaId
            ? 'Masraf için kasadan düşülen tutar kasaya geri girilecek. Devam edilsin mi?'
            : 'Masraf kaydı iptal edilecek. Devam edilsin mi?'}
        </p>
      </Dialog>
    </div>
  )
}

export default MasrafSayfa
