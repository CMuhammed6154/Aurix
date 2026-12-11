import { useCallback, useEffect, useMemo, useState } from 'react'
import { Button, FormField, Input, Loading, Select, useToast } from '../../../components/ui'
import { urunleriGetir } from '../../../services/UrunService'
import type { UrunListe } from '../../../models/Urun'
import { code39Barlar } from '../../../utils/barkodCode39'

type Boyut = { ad: string; en: number; boy: number }
const BOYUTLAR: Boyut[] = [
  { ad: '50 × 25 mm', en: 50, boy: 25 },
  { ad: '40 × 20 mm', en: 40, boy: 20 },
  { ad: '60 × 30 mm', en: 60, boy: 30 },
  { ad: '30 × 15 mm (küpe)', en: 30, boy: 15 },
]

function BarkodSvg({ deger }: { deger: string }) {
  const c = code39Barlar(deger)
  if (!c) return <span style={{ fontSize: 8 }}>Barkod yok</span>
  return (
    <svg viewBox={`0 0 ${c.genislik} 10`} preserveAspectRatio="none" style={{ width: '100%', height: '100%' }} aria-label={deger}>
      {c.barlar.map((b, i) => (
        <rect key={i} x={b.x} y={0} width={b.w} height={10} fill="#000" />
      ))}
    </svg>
  )
}

/** Barkod etiketi yazdırma: ürün seç, adet ve boyutu belirle, yazdır. */
function BarkodEtiketSayfa() {
  const toast = useToast()
  const [urunler, setUrunler] = useState<UrunListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [arama, setArama] = useState('')
  const [adetler, setAdetler] = useState<Record<number, number>>({})
  const [boyutIdx, setBoyutIdx] = useState('0')
  const [fiyatGoster, setFiyatGoster] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    try {
      setUrunler((await urunleriGetir({ arama, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 })).veriler)
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Ürünler alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [arama, toast])

  useEffect(() => {
    const t = setTimeout(() => void yukle(), 250)
    return () => clearTimeout(t)
  }, [yukle])

  const [secili, setSecili] = useState<Record<number, UrunListe>>({})
  const boyut = BOYUTLAR[Number(boyutIdx)]

  function degistir(u: UrunListe, adet: number) {
    setAdetler((a) => ({ ...a, [u.Id]: adet }))
    setSecili((s) => {
      const y = { ...s }
      if (adet > 0) y[u.Id] = u
      else delete y[u.Id]
      return y
    })
  }

  const etiketler = useMemo(
    () => Object.values(secili).flatMap((u) => Array.from({ length: adetler[u.Id] ?? 0 }, () => u)),
    [secili, adetler],
  )

  function yazdir() {
    if (etiketler.length === 0) return toast.hata('Yazdırmak için en az bir ürün için adet girin.')
    window.print()
  }

  return (
    <div className="ax-page">
      <style>{`
        .ax-etiket-alan { display:flex; flex-wrap:wrap; gap:2mm; }
        .ax-etiket { box-sizing:border-box; border:1px dashed #999; padding:1mm; display:flex; flex-direction:column; justify-content:space-between; overflow:hidden; background:#fff; color:#000; }
        .ax-etiket__ad { font-size:7pt; font-weight:600; line-height:1.1; max-height:2.4em; overflow:hidden; }
        .ax-etiket__bar { flex:1; min-height:0; margin:1mm 0; }
        .ax-etiket__alt { font-size:6.5pt; display:flex; justify-content:space-between; }
        @media print {
          body * { visibility:hidden !important; }
          .ax-etiket-alan, .ax-etiket-alan * { visibility:visible !important; }
          .ax-etiket-alan { position:absolute; left:0; top:0; gap:0; }
          .ax-etiket { border:none; page-break-inside:avoid; }
          @page { margin: 3mm; }
        }
      `}</style>

      <div className="ax-page__header">
        <div>
          <h1>Barkod / Etiket</h1>
          <p>Ürün seçip adet girin, etiket boyutunu belirleyin ve yazdırın (Code 39; ürünün barkodu yoksa ürün numarası kullanılır).</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button variant="primary" onClick={yazdir}>
            Yazdır ({etiketler.length})
          </Button>
        </div>
      </div>

      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Ürün ara" htmlFor="bkArama">
            <Input id="bkArama" placeholder="Ürün adı, no veya barkod" value={arama} onChange={(e) => setArama(e.target.value)} />
          </FormField>
          <FormField label="Etiket boyutu" htmlFor="bkBoyut">
            <Select
              id="bkBoyut"
              value={boyutIdx}
              onChange={(e) => setBoyutIdx(e.target.value)}
              options={BOYUTLAR.map((b, i) => ({ value: String(i), label: b.ad }))}
            />
          </FormField>
          <FormField label="Gramı etikette göster" htmlFor="bkGram">
            <input id="bkGram" type="checkbox" checked={fiyatGoster} onChange={(e) => setFiyatGoster(e.target.checked)} />
          </FormField>
        </div>
      </div>

      {yukleniyor ? (
        <Loading />
      ) : (
        <table className="ax-table" style={{ width: '100%' }}>
          <thead>
            <tr>
              <th>Ürün no</th>
              <th>Ürün</th>
              <th>Barkod</th>
              <th style={{ width: 110 }}>Etiket adedi</th>
            </tr>
          </thead>
          <tbody>
            {urunler.map((u) => (
              <tr key={u.Id}>
                <td>{u.UrunNo}</td>
                <td>{u.UrunAdi}</td>
                <td>{u.AnaBarkod || '—'}</td>
                <td>
                  <Input
                    type="number"
                    min={0}
                    max={500}
                    value={String(adetler[u.Id] ?? 0)}
                    onChange={(e) => degistir(u, Math.max(0, Math.min(500, Math.floor(Number(e.target.value) || 0))))}
                    aria-label={`${u.UrunAdi} etiket adedi`}
                  />
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      <h3 style={{ margin: '20px 0 8px' }}>Önizleme</h3>
      <div className="ax-etiket-alan">
        {etiketler.map((u, i) => (
          <div key={`${u.Id}-${i}`} className="ax-etiket" style={{ width: `${boyut.en}mm`, height: `${boyut.boy}mm` }}>
            <div className="ax-etiket__ad">{u.UrunAdi}</div>
            <div className="ax-etiket__bar">
              <BarkodSvg deger={u.AnaBarkod || u.UrunNo} />
            </div>
            <div className="ax-etiket__alt">
              <span>{u.AnaBarkod || u.UrunNo}</span>
              {fiyatGoster && u.Gram != null && <span>{u.Gram} gr</span>}
            </div>
          </div>
        ))}
      </div>
    </div>
  )
}

export default BarkodEtiketSayfa
