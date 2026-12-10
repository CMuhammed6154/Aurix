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
import { kasalariGetir } from '../../../services/KasaService'
import {
  giderPusulasiIptal,
  giderPusulasiListele,
  giderPusulasiOlustur,
  type GiderPusulasi,
} from '../../../services/GiderPusulasiService'
import type { KasaListe } from '../../../models/Kasa'
import { csvIndir } from '../../../utils/csvDisaAktar'

const para = (n: number, pb = 'TRY') =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
const tarih = (iso: string) => new Date(iso).toLocaleDateString('tr-TR')

const BOS_FORM = {
  Tarih: new Date().toISOString().slice(0, 10),
  SahisAdi: '',
  TcKimlikNo: '',
  Adres: '',
  Telefon: '',
  MalHizmet: '',
  BrutTutar: '',
  StopajOrani: '0',
  KasaId: '',
  Aciklama: '',
}

/** Gider pusulası: vergi mükellefi olmayan kişiden mal/hizmet alım belgesi. */
function GiderPusulasiSayfa() {
  const toast = useToast()
  const { aktifSube } = useAuth()
  const [liste, setListe] = useState<GiderPusulasi[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [durum, setDurum] = useState('')
  const [arama, setArama] = useState('')
  const [yeniAcik, setYeniAcik] = useState(false)
  const [form, setForm] = useState(BOS_FORM)
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [iptalKayit, setIptalKayit] = useState<GiderPusulasi | null>(null)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const s = await giderPusulasiListele({ durum, arama })
      setListe(s.Veriler)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [durum, arama])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    void (async () => {
      try {
        const k = await kasalariGetir({ subeId: aktifSube?.SubeId ?? null, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 })
        setKasalar(k.veriler.filter((x) => x.ParaBirimi === 'TRY'))
      } catch {
        /* kasa seçimi opsiyonel */
      }
    })()
  }, [aktifSube?.SubeId])

  const brut = Number(form.BrutTutar.replace(',', '.'))
  const oran = Number(form.StopajOrani.replace(',', '.'))
  const stopaj = Number.isFinite(brut) && Number.isFinite(oran) ? Math.round(brut * oran) / 100 : 0
  const net = Number.isFinite(brut) ? brut - stopaj : 0

  async function kaydet() {
    if (!form.SahisAdi.trim()) return toast.hata('Ad soyad zorunludur.')
    if (!/^\d{11}$/.test(form.TcKimlikNo.trim())) return toast.hata('T.C. kimlik numarası 11 haneli olmalıdır.')
    if (!form.MalHizmet.trim()) return toast.hata('Mal/hizmet cinsi zorunludur.')
    if (!Number.isFinite(brut) || brut <= 0) return toast.hata('Brüt tutar sıfırdan büyük olmalıdır.')
    if (!Number.isFinite(oran) || oran < 0 || oran > 100) return toast.hata('Stopaj oranı 0 ile 100 arasında olmalıdır.')
    setIslemde(true)
    try {
      const k = await giderPusulasiOlustur({
        Tarih: form.Tarih,
        SahisAdi: form.SahisAdi,
        TcKimlikNo: form.TcKimlikNo.trim(),
        Adres: form.Adres,
        Telefon: form.Telefon,
        MalHizmet: form.MalHizmet,
        BrutTutar: brut,
        StopajOrani: oran,
        KasaId: form.KasaId ? Number(form.KasaId) : null,
        Aciklama: form.Aciklama,
      })
      toast.basari(`${k.BelgeNo} oluşturuldu.`)
      setYeniAcik(false)
      setForm({ ...BOS_FORM, Tarih: new Date().toISOString().slice(0, 10) })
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
      await giderPusulasiIptal(iptalKayit.Id)
      toast.basari('Gider pusulası iptal edildi.')
      setIptalKayit(null)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İptal edilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<GiderPusulasi>[] = [
    { id: 'no', baslik: 'Belge No', hucre: (g) => g.BelgeNo },
    { id: 'tarih', baslik: 'Tarih', hucre: (g) => tarih(g.Tarih) },
    { id: 'sahis', baslik: 'Ad Soyad', hucre: (g) => g.SahisAdi },
    { id: 'tc', baslik: 'T.C. Kimlik', hucre: (g) => g.TcKimlikNo },
    { id: 'mal', baslik: 'Mal / Hizmet', hucre: (g) => g.MalHizmet },
    { id: 'brut', baslik: 'Brüt', hucre: (g) => para(g.BrutTutar, g.ParaBirimi) },
    { id: 'stopaj', baslik: 'Stopaj', hucre: (g) => (g.StopajTutari > 0 ? `${para(g.StopajTutari, g.ParaBirimi)} (%${g.StopajOrani})` : '—') },
    { id: 'net', baslik: 'Net', hucre: (g) => para(g.NetTutar, g.ParaBirimi) },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (g) => <Badge variant={g.Durum === 'Aktif' ? 'success' : 'neutral'}>{g.Durum === 'Aktif' ? 'Aktif' : 'İptal'}</Badge>,
    },
    {
      id: 'islem',
      baslik: '',
      hucre: (g) =>
        g.Durum === 'Aktif' ? (
          <Button size="sm" variant="outline" onClick={() => setIptalKayit(g)}>
            İptal
          </Button>
        ) : null,
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Gider Pusulası</h1>
          <p>Vergi mükellefi olmayan kişilerden yapılan mal/hizmet alımları (stopaj dahil).</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={liste.length === 0}
            onClick={() =>
              csvIndir('gider-pusulasi', [
                { baslik: 'Belge No', deger: (g) => g.BelgeNo },
                { baslik: 'Tarih', deger: (g) => g.Tarih?.slice(0, 10) },
                { baslik: 'Ad Soyad', deger: (g) => g.SahisAdi },
                { baslik: 'T.C. Kimlik', deger: (g) => g.TcKimlikNo },
                { baslik: 'Mal/Hizmet', deger: (g) => g.MalHizmet },
                { baslik: 'Brüt', deger: (g) => g.BrutTutar },
                { baslik: 'Stopaj', deger: (g) => g.StopajTutari },
                { baslik: 'Net', deger: (g) => g.NetTutar },
                { baslik: 'Durum', deger: (g) => g.Durum },
              ], liste)
            }
          >
            Excel'e Aktar
          </Button>
          <Button variant="primary" onClick={() => setYeniAcik(true)}>
            Yeni Gider Pusulası
          </Button>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Durum" htmlFor="gpDurum">
            <Select
              id="gpDurum"
              value={durum}
              onChange={(e) => setDurum(e.target.value)}
              options={[
                { value: '', label: 'Tümü' },
                { value: 'Aktif', label: 'Aktif' },
                { value: 'Iptal', label: 'İptal' },
              ]}
            />
          </FormField>
          <FormField label="Ara" htmlFor="gpAra">
            <Input id="gpAra" placeholder="Belge no, ad, T.C., mal/hizmet" value={arama} onChange={(e) => setArama(e.target.value)} />
          </FormField>
        </div>
      </div>

      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(g) => g.Id} />}

      <Dialog
        acik={yeniAcik}
        onKapat={() => setYeniAcik(false)}
        baslik="Yeni gider pusulası"
        boyut="lg"
        onKaydet={() => void kaydet()}
        kaydetMetin="Kaydet"
        kaydediliyorMu={islemde}
      >
        <div className="ax-form-grid">
          <FormField label="Tarih" htmlFor="gpTarih" zorunluMu>
            <Input id="gpTarih" type="date" value={form.Tarih} onChange={(e) => setForm({ ...form, Tarih: e.target.value })} />
          </FormField>
          <FormField label="Ad soyad" htmlFor="gpAd" zorunluMu>
            <Input id="gpAd" value={form.SahisAdi} onChange={(e) => setForm({ ...form, SahisAdi: e.target.value })} />
          </FormField>
          <FormField label="T.C. kimlik no" htmlFor="gpTc" zorunluMu>
            <Input id="gpTc" inputMode="numeric" maxLength={11} value={form.TcKimlikNo} onChange={(e) => setForm({ ...form, TcKimlikNo: e.target.value })} />
          </FormField>
          <FormField label="Telefon" htmlFor="gpTel">
            <Input id="gpTel" value={form.Telefon} onChange={(e) => setForm({ ...form, Telefon: e.target.value })} />
          </FormField>
          <FormField label="Adres" htmlFor="gpAdres">
            <Input id="gpAdres" value={form.Adres} onChange={(e) => setForm({ ...form, Adres: e.target.value })} />
          </FormField>
          <FormField label="Mal / hizmet cinsi" htmlFor="gpMal" zorunluMu>
            <Input id="gpMal" value={form.MalHizmet} onChange={(e) => setForm({ ...form, MalHizmet: e.target.value })} />
          </FormField>
          <FormField label="Brüt tutar (TRY)" htmlFor="gpBrut" zorunluMu>
            <Input id="gpBrut" inputMode="decimal" value={form.BrutTutar} onChange={(e) => setForm({ ...form, BrutTutar: e.target.value })} />
          </FormField>
          <FormField label="Stopaj oranı (%)" htmlFor="gpOran">
            <Input id="gpOran" inputMode="decimal" value={form.StopajOrani} onChange={(e) => setForm({ ...form, StopajOrani: e.target.value })} />
          </FormField>
          <FormField label="Ödeme kasası (opsiyonel)" htmlFor="gpKasa">
            <Select
              id="gpKasa"
              placeholder="Kasa hareketi oluşturma"
              value={form.KasaId}
              onChange={(e) => setForm({ ...form, KasaId: e.target.value })}
              options={kasalar.map((k) => ({ value: String(k.Id), label: `${k.KasaAdi} (${k.ParaBirimi})` }))}
            />
          </FormField>
          <FormField label="Açıklama" htmlFor="gpAciklama">
            <Textarea id="gpAciklama" value={form.Aciklama} onChange={(e) => setForm({ ...form, Aciklama: e.target.value })} />
          </FormField>
        </div>
        <p>
          Stopaj: <strong>{para(stopaj)}</strong> · Net ödenecek: <strong>{para(net)}</strong>
        </p>
      </Dialog>

      <Dialog
        acik={iptalKayit != null}
        onKapat={() => setIptalKayit(null)}
        baslik="Gider pusulasını iptal et"
        onKaydet={() => void iptalEt()}
        kaydetMetin="İptal et"
        kaydediliyorMu={islemde}
      >
        <p>
          <strong>{iptalKayit?.BelgeNo}</strong> iptal edilecek.
          {iptalKayit?.KasaId ? ' Kasadan yapılan ödeme, kasa girişi olarak geri alınır.' : ''} Bu işlem geri alınamaz.
        </p>
      </Dialog>
    </div>
  )
}

export default GiderPusulasiSayfa
