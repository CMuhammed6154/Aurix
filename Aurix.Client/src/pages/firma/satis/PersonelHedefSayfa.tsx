import { useCallback, useEffect, useState } from 'react'
import { Badge, Button, Dialog, FormField, Input, Loading, Table, useToast, type TableColumn } from '../../../components/ui'
import { personelHedefKaydet, personelHedefListele, type PersonelHedef } from '../../../services/OperasyonServisleri'

const para = (n: number) => `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} TRY`
const sayi = (s: string) => Number(s.replace(',', '.'))
const buAy = () => new Date().toISOString().slice(0, 7)

/** Personel satış hedefi, gerçekleşen satış ve prim. Gerçekleşen: tamamlanmış TRY satışlar. */
function PersonelHedefSayfa() {
  const toast = useToast()
  const [donem, setDonem] = useState(buAy())
  const [liste, setListe] = useState<PersonelHedef[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [duzenle, setDuzenle] = useState<PersonelHedef | null>(null)
  const [hedef, setHedef] = useState('')
  const [prim, setPrim] = useState('')
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe(await personelHedefListele(donem))
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [donem])

  useEffect(() => {
    void yukle()
  }, [yukle])

  function ac(p: PersonelHedef) {
    setDuzenle(p)
    setHedef(p.HedefTutar != null ? String(p.HedefTutar) : '')
    setPrim(p.PrimOrani != null ? String(p.PrimOrani) : '')
  }

  async function kaydet() {
    if (!duzenle) return
    const h = sayi(hedef || '0')
    const p = sayi(prim || '0')
    if (!Number.isFinite(h) || h < 0) return toast.hata('Hedef tutar geçerli olmalıdır.')
    if (!Number.isFinite(p) || p < 0 || p > 100) return toast.hata('Prim oranı 0 ile 100 arasında olmalıdır.')
    setIslemde(true)
    try {
      setListe(await personelHedefKaydet({ KullaniciId: duzenle.KullaniciId, Donem: donem, HedefTutar: h, PrimOrani: p }))
      toast.basari('Hedef kaydedildi.')
      setDuzenle(null)
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<PersonelHedef>[] = [
    { id: 'ad', baslik: 'Personel', hucre: (p) => p.AdSoyad },
    { id: 'hedef', baslik: 'Hedef', hucre: (p) => (p.HedefTutar != null ? para(p.HedefTutar) : '—') },
    { id: 'gercek', baslik: 'Gerçekleşen', hucre: (p) => para(p.GerceklesenTutar) },
    { id: 'adet', baslik: 'Satış adedi', hucre: (p) => p.SatisAdedi },
    {
      id: 'yuzde',
      baslik: 'Hedef %',
      hucre: (p) => (p.HedefYuzdesi == null ? '—' : <Badge variant={p.HedefYuzdesi >= 100 ? 'success' : 'info'}>%{p.HedefYuzdesi}</Badge>),
    },
    { id: 'oran', baslik: 'Prim oranı', hucre: (p) => (p.PrimOrani != null ? `%${p.PrimOrani}` : '—') },
    { id: 'prim', baslik: 'Prim (hedef tutunca)', hucre: (p) => para(p.PrimTutari) },
    {
      id: 'islem',
      baslik: '',
      hucre: (p) => (
        <Button size="sm" variant="outline" onClick={() => ac(p)}>
          Hedef belirle
        </Button>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Personel Hedef / Prim</h1>
          <p>Aylık satış hedefi belirleyin; gerçekleşen satış ve prim, satışı yapan personele göre hesaplanır.</p>
        </div>
      </div>
      {hata && <div className="hata">{hata}</div>}
      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Dönem" htmlFor="phDonem">
            <Input id="phDonem" type="month" value={donem} onChange={(e) => e.target.value && setDonem(e.target.value)} />
          </FormField>
        </div>
      </div>
      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(p) => p.KullaniciId} />}

      <Dialog acik={duzenle != null} onKapat={() => setDuzenle(null)} baslik={duzenle ? `${duzenle.AdSoyad} — ${donem}` : ''} onKaydet={() => void kaydet()} kaydetMetin="Kaydet" kaydediliyorMu={islemde}>
        <div className="ax-form-grid">
          <FormField label="Hedef tutar (TRY)" htmlFor="phHedef">
            <Input id="phHedef" inputMode="decimal" value={hedef} onChange={(e) => setHedef(e.target.value)} />
          </FormField>
          <FormField label="Prim oranı (%)" htmlFor="phPrim">
            <Input id="phPrim" inputMode="decimal" value={prim} onChange={(e) => setPrim(e.target.value)} />
          </FormField>
        </div>
      </Dialog>
    </div>
  )
}

export default PersonelHedefSayfa
