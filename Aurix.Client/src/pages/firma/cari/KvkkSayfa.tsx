import { useCallback, useEffect, useState } from 'react'
import { Badge, Button, Dialog, FormField, Input, Loading, Select, Table, Textarea, useToast, type TableColumn } from '../../../components/ui'
import {
  KVKK_KANAL_ETIKET,
  KVKK_TUR_ETIKET,
  kvkkCariOzet,
  kvkkGeriAl,
  kvkkListele,
  kvkkOlustur,
  type KvkkCariOzet,
  type KvkkOnay,
} from '../../../services/OperasyonServisleri'

const tarih = (t: string | null) => (t ? new Date(t).toLocaleDateString('tr-TR') : '—')
const Evet = ({ var: v }: { var: boolean }) => <Badge variant={v ? 'success' : 'neutral'}>{v ? 'Var' : 'Yok'}</Badge>

/** KVKK: cari bazlı aydınlatma, açık rıza ve ticari ileti onay kayıtları. */
function KvkkSayfa() {
  const toast = useToast()
  const [ozet, setOzet] = useState<KvkkCariOzet[]>([])
  const [kayitlar, setKayitlar] = useState<KvkkOnay[]>([])
  const [arama, setArama] = useState('')
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [yeni, setYeni] = useState<KvkkCariOzet | null>(null)
  const [detay, setDetay] = useState<KvkkCariOzet | null>(null)
  const [form, setForm] = useState({ Tur: 'AydinlatmaMetni', Kanal: 'Yazili', OnayTarihi: '', Aciklama: '' })
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setOzet(await kvkkCariOzet(arama))
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [arama])

  useEffect(() => {
    const t = setTimeout(() => void yukle(), 250)
    return () => clearTimeout(t)
  }, [yukle])

  async function detayAc(c: KvkkCariOzet) {
    setDetay(c)
    try {
      setKayitlar((await kvkkListele({ cariId: c.CariId })).Veriler)
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kayıtlar alınamadı.')
    }
  }

  async function kaydet() {
    if (!yeni) return
    setIslemde(true)
    try {
      await kvkkOlustur({ CariId: yeni.CariId, Tur: form.Tur, Kanal: form.Kanal, OnayTarihi: form.OnayTarihi || null, Aciklama: form.Aciklama })
      toast.basari('Onay kaydedildi.')
      setYeni(null)
      setForm({ Tur: 'AydinlatmaMetni', Kanal: 'Yazili', OnayTarihi: '', Aciklama: '' })
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function geriAl(k: KvkkOnay) {
    try {
      await kvkkGeriAl(k.Id)
      toast.basari('Onay geri alındı.')
      if (detay) await detayAc(detay)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Geri alınamadı.')
    }
  }

  const kolonlar: TableColumn<KvkkCariOzet>[] = [
    { id: 'cari', baslik: 'Cari', hucre: (c) => c.CariAdi },
    { id: 'ay', baslik: 'Aydınlatma metni', hucre: (c) => <Evet var={c.AydinlatmaMetniVar} /> },
    { id: 'riza', baslik: 'Açık rıza', hucre: (c) => <Evet var={c.AcikRizaVar} /> },
    { id: 'ileti', baslik: 'Ticari ileti izni', hucre: (c) => <Evet var={c.TicariIletiVar} /> },
    {
      id: 'islem',
      baslik: '',
      hucre: (c) => (
        <div className="ax-islem-grup">
          <Button size="sm" variant="primary" onClick={() => setYeni(c)}>
            Onay ekle
          </Button>
          <Button size="sm" variant="outline" onClick={() => void detayAc(c)}>
            Geçmiş
          </Button>
        </div>
      ),
    },
  ]

  const kayitKolonlari: TableColumn<KvkkOnay>[] = [
    { id: 'tur', baslik: 'Tür', hucre: (k) => KVKK_TUR_ETIKET[k.Tur] ?? k.Tur },
    { id: 'kanal', baslik: 'Kanal', hucre: (k) => KVKK_KANAL_ETIKET[k.Kanal] ?? k.Kanal },
    { id: 'tarih', baslik: 'Onay tarihi', hucre: (k) => tarih(k.OnayTarihi) },
    { id: 'durum', baslik: 'Durum', hucre: (k) => (k.Durum === 'Verildi' ? <Badge variant="success">Geçerli</Badge> : <Badge variant="neutral">Geri alındı {tarih(k.GeriAlmaTarihi)}</Badge>) },
    { id: 'not', baslik: 'Not', hucre: (k) => k.Aciklama || '—' },
    { id: 'islem', baslik: '', hucre: (k) => (k.Durum === 'Verildi' ? <Button size="sm" variant="outline" onClick={() => void geriAl(k)}>Geri al</Button> : null) },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>KVKK</h1>
          <p>Carilerin aydınlatma metni, açık rıza ve ticari elektronik ileti onaylarını kaydedin ve geri alma tarihini izleyin.</p>
        </div>
      </div>
      {hata && <div className="hata">{hata}</div>}
      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Cari ara" htmlFor="kvArama">
            <Input id="kvArama" placeholder="Ad veya cari no" value={arama} onChange={(e) => setArama(e.target.value)} />
          </FormField>
        </div>
      </div>
      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={ozet} anahtar={(c) => c.CariId} />}

      <Dialog acik={yeni != null} onKapat={() => setYeni(null)} baslik={yeni ? `Onay ekle — ${yeni.CariAdi}` : ''} onKaydet={() => void kaydet()} kaydetMetin="Kaydet" kaydediliyorMu={islemde}>
        <div className="ax-form-grid">
          <FormField label="Tür" htmlFor="kvTur">
            <Select id="kvTur" value={form.Tur} onChange={(e) => setForm({ ...form, Tur: e.target.value })} options={Object.entries(KVKK_TUR_ETIKET).map(([value, label]) => ({ value, label }))} />
          </FormField>
          <FormField label="Kanal" htmlFor="kvKanal">
            <Select id="kvKanal" value={form.Kanal} onChange={(e) => setForm({ ...form, Kanal: e.target.value })} options={Object.entries(KVKK_KANAL_ETIKET).map(([value, label]) => ({ value, label }))} />
          </FormField>
          <FormField label="Onay tarihi" htmlFor="kvTarih">
            <Input id="kvTarih" type="date" max={new Date().toISOString().slice(0, 10)} value={form.OnayTarihi} onChange={(e) => setForm({ ...form, OnayTarihi: e.target.value })} />
          </FormField>
          <FormField label="Not" htmlFor="kvNot">
            <Textarea id="kvNot" value={form.Aciklama} onChange={(e) => setForm({ ...form, Aciklama: e.target.value })} />
          </FormField>
        </div>
      </Dialog>

      <Dialog acik={detay != null} onKapat={() => setDetay(null)} baslik={detay ? `KVKK geçmişi — ${detay.CariAdi}` : ''} boyut="lg">
        <Table kolonlar={kayitKolonlari} veriler={kayitlar} anahtar={(k) => k.Id} />
      </Dialog>
    </div>
  )
}

export default KvkkSayfa
