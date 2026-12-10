import { useState } from 'react'
import { Badge, Button, FormField, Input, Loading, Table, useToast, type TableColumn } from '../../../components/ui'
import { apiIstek } from '../../../services/apiIstemci'
import { apiGovdeOku, apiHataOku } from '../../../services/apiGovde'
import { csvIndir } from '../../../utils/csvDisaAktar'

type MasakSatir = {
  Yon: string
  BelgeId: number
  BelgeNo: string
  Tarih: string
  KarsiTaraf: string
  KimlikNo: string
  Telefon: string
  Tutar: number
  ParaBirimi: string
  HurdaMi: boolean
  KimlikEksik: boolean
}

type MasakSonuc = {
  Esik: number
  ToplamIslem: number
  KimlikEksikSayisi: number
  ToplamTutar: number
  Satirlar: MasakSatir[]
}

function pascal<T>(deger: unknown): T {
  if (Array.isArray(deger)) return deger.map((d) => pascal(d)) as T
  if (deger && typeof deger === 'object') {
    const sonuc: Record<string, unknown> = {}
    for (const [k, v] of Object.entries(deger as Record<string, unknown>)) {
      sonuc[k.charAt(0).toUpperCase() + k.slice(1)] = pascal(v)
    }
    return sonuc as T
  }
  return deger as T
}

const para = (n: number, pb = 'TRY') =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
const bugun = () => new Date().toISOString().slice(0, 10)
const otuzGunOnce = () => new Date(Date.now() - 29 * 86400000).toISOString().slice(0, 10)

/** MASAK incelemesi için eşik tutarı aşan alış/satış işlemleri. */
function RaporMasakSayfa() {
  const toast = useToast()
  const [baslangic, setBaslangic] = useState(otuzGunOnce())
  const [bitis, setBitis] = useState(bugun())
  const [esik, setEsik] = useState('0')
  const [sonuc, setSonuc] = useState<MasakSonuc | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  async function sorgula() {
    const e = Number(esik.replace(',', '.'))
    if (!Number.isFinite(e) || e < 0) return toast.hata('Eşik tutar 0 veya daha büyük olmalıdır.')
    setYukleniyor(true)
    try {
      const q = new URLSearchParams({ baslangic, bitis, esik: String(e) })
      const y = await apiIstek(`/api/rapor/masak?${q.toString()}`)
      if (!y.ok) throw new Error(await apiHataOku(y, 'Rapor alınamadı.'))
      setSonuc(pascal<MasakSonuc>(await apiGovdeOku(y)))
    } catch (err) {
      toast.hata(err instanceof Error ? err.message : 'Rapor alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }

  const kolonlar: TableColumn<MasakSatir>[] = [
    { id: 'yon', baslik: 'Yön', hucre: (s) => (s.Yon === 'Satis' ? 'Satış' : s.HurdaMi ? 'Alış (Hurda)' : 'Alış') },
    { id: 'no', baslik: 'Belge No', hucre: (s) => s.BelgeNo },
    { id: 'tarih', baslik: 'Tarih', hucre: (s) => new Date(s.Tarih).toLocaleDateString('tr-TR') },
    { id: 'taraf', baslik: 'Karşı Taraf', hucre: (s) => s.KarsiTaraf || '—' },
    {
      id: 'kimlik',
      baslik: 'Kimlik No',
      hucre: (s) => (s.KimlikEksik ? <Badge variant="danger">Eksik</Badge> : s.KimlikNo),
    },
    { id: 'tel', baslik: 'Telefon', hucre: (s) => s.Telefon || '—' },
    { id: 'tutar', baslik: 'Tutar', hucre: (s) => para(s.Tutar, s.ParaBirimi) },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>MASAK İşlem Raporu</h1>
          <p>
            Belirlediğiniz eşik tutarı aşan tamamlanmış alış/satışlar ve kimlik bilgisi eksik işlemler. Eşik tutarı
            güncel mevzuata göre siz belirlersiniz.
          </p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={!sonuc || sonuc.Satirlar.length === 0}
            onClick={() =>
              sonuc &&
              csvIndir('masak-islemleri', [
                { baslik: 'Yön', deger: (s) => s.Yon },
                { baslik: 'Belge No', deger: (s) => s.BelgeNo },
                { baslik: 'Tarih', deger: (s) => s.Tarih?.slice(0, 10) },
                { baslik: 'Karşı Taraf', deger: (s) => s.KarsiTaraf },
                { baslik: 'Kimlik No', deger: (s) => s.KimlikNo },
                { baslik: 'Telefon', deger: (s) => s.Telefon },
                { baslik: 'Tutar', deger: (s) => s.Tutar },
                { baslik: 'Para Birimi', deger: (s) => s.ParaBirimi },
                { baslik: 'Hurda', deger: (s) => (s.HurdaMi ? 'Evet' : 'Hayır') },
              ], sonuc.Satirlar)
            }
          >
            Excel'e Aktar
          </Button>
        </div>
      </div>

      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Başlangıç" htmlFor="mkBas">
            <Input id="mkBas" type="date" value={baslangic} onChange={(e) => setBaslangic(e.target.value)} />
          </FormField>
          <FormField label="Bitiş" htmlFor="mkBit">
            <Input id="mkBit" type="date" value={bitis} onChange={(e) => setBitis(e.target.value)} />
          </FormField>
          <FormField label="Eşik tutar (TRY, ≥)" htmlFor="mkEsik">
            <Input id="mkEsik" inputMode="decimal" value={esik} onChange={(e) => setEsik(e.target.value)} />
          </FormField>
          <FormField label=" " htmlFor="mkSorgula">
            <Button id="mkSorgula" variant="primary" onClick={() => void sorgula()}>
              Sorgula
            </Button>
          </FormField>
        </div>
      </div>

      {yukleniyor ? (
        <Loading />
      ) : sonuc ? (
        <>
          <p>
            <strong>{sonuc.ToplamIslem}</strong> işlem · toplam <strong>{para(sonuc.ToplamTutar)}</strong> ·{' '}
            <strong>{sonuc.KimlikEksikSayisi}</strong> işlemde kimlik bilgisi eksik
            {sonuc.ToplamIslem >= 2000 ? ' (ilk 2000 kayıt gösteriliyor, aralığı daraltın)' : ''}
          </p>
          <Table kolonlar={kolonlar} veriler={sonuc.Satirlar} anahtar={(s) => `${s.Yon}-${s.BelgeId}`} />
        </>
      ) : null}
    </div>
  )
}

export default RaporMasakSayfa
