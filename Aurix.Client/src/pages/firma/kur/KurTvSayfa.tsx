import { useCallback, useEffect, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import { kurCanliGetir, type KurCanliKalem, type KurCanliSonuc } from '../../../services/KurCanliService'
import { useAuth } from '../../../auth/AuthContext'
import { useFirmaMarka } from '../../../hooks/useFirmaMarka'
import './kur-tv.css'

const YENILE_MS = 30_000

type Yon = 'up' | 'down'

function para(n: number | null | undefined, fraksiyon: number) {
  if (n == null || Number.isNaN(n)) return '—'
  return n.toLocaleString('tr-TR', { minimumFractionDigits: fraksiyon, maximumFractionDigits: fraksiyon })
}

function Pano({
  baslik,
  kalemler,
  fraksiyon,
  yonler,
}: {
  baslik: string
  kalemler: KurCanliKalem[]
  fraksiyon: number
  yonler: Record<string, Yon>
}) {
  return (
    <section className="ax-tv-pano" aria-label={baslik}>
      <header className="ax-tv-pano__ust">
        <h2>{baslik}</h2>
        <span>ALIŞ</span>
        <span>SATIŞ</span>
        <span>FARK</span>
      </header>
      <ul className="ax-tv-pano__liste">
        {kalemler.map((k) => {
          const yon = yonler[k.Kod]
          const d = k.DegisimYuzde
          return (
            <li key={k.Kod} className="ax-tv-satir">
              <div className="ax-tv-satir__ad">
                <strong>{k.Ad}</strong>
                <small>{k.Kod}</small>
              </div>
              <span key={`a-${k.Alis}`} className={`ax-tv-satir__fiyat${yon ? ` ax-tv-flas--${yon}` : ''}`}>
                {para(k.Alis, fraksiyon)}
              </span>
              <span
                key={`s-${k.Satis}`}
                className={`ax-tv-satir__fiyat ax-tv-satir__fiyat--satis${yon ? ` ax-tv-flas--${yon}` : ''}`}
              >
                {para(k.Satis, fraksiyon)}
              </span>
              <span
                className={`ax-tv-satir__fark${
                  d == null ? '' : d >= 0 ? ' ax-tv-satir__fark--up' : ' ax-tv-satir__fark--down'
                }`}
              >
                {d == null ? '—' : `${d >= 0 ? '▲' : '▼'} ${Math.abs(d).toLocaleString('tr-TR', { maximumFractionDigits: 2 })}%`}
              </span>
            </li>
          )
        })}
      </ul>
    </section>
  )
}

/** Mağaza TV'si için tam ekran canlı kur panosu. */
function KurTvSayfa() {
  const { oturum } = useAuth()
  const marka = useFirmaMarka()
  const firmaAdi = marka?.FirmaAdi || oturum?.FirmaAdi || 'Canlı Kurlar'
  const [veri, setVeri] = useState<KurCanliSonuc | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [yonler, setYonler] = useState<Record<string, Yon>>({})
  const [saat, setSaat] = useState(() => new Date())
  const [imlecGizli, setImlecGizli] = useState(false)
  const oncekiRef = useRef<Record<string, number>>({})
  const imlecZamanRef = useRef<number | undefined>(undefined)

  useEffect(() => {
    const id = window.setInterval(() => setSaat(new Date()), 1000)
    return () => window.clearInterval(id)
  }, [])

  const yukle = useCallback(async () => {
    try {
      const s = await kurCanliGetir()
      const yeni: Record<string, Yon> = {}
      const simdiki: Record<string, number> = {}
      for (const k of [...s.Dovizler, ...s.Altinlar]) {
        if (k.Alis == null) continue
        simdiki[k.Kod] = k.Alis
        const onceki = oncekiRef.current[k.Kod]
        if (onceki != null && onceki !== k.Alis) yeni[k.Kod] = k.Alis > onceki ? 'up' : 'down'
      }
      oncekiRef.current = simdiki
      setYonler(yeni)
      setVeri(s)
      setHata(null)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Canlı kurlar alınamadı.')
    }
  }, [])

  useEffect(() => {
    void yukle()
    const id = window.setInterval(() => void yukle(), YENILE_MS)
    return () => window.clearInterval(id)
  }, [yukle])

  /** TV'de fare imleci 3 sn hareketsizlikten sonra gizlenir. */
  useEffect(() => {
    function hareket() {
      setImlecGizli(false)
      window.clearTimeout(imlecZamanRef.current)
      imlecZamanRef.current = window.setTimeout(() => setImlecGizli(true), 3000)
    }
    hareket()
    window.addEventListener('mousemove', hareket)
    return () => {
      window.removeEventListener('mousemove', hareket)
      window.clearTimeout(imlecZamanRef.current)
    }
  }, [])

  function tamEkranDegistir() {
    if (document.fullscreenElement) void document.exitFullscreen()
    else void document.documentElement.requestFullscreen?.()
  }

  useEffect(() => {
    function klavye(e: KeyboardEvent) {
      if (e.key === 'f' || e.key === 'F') tamEkranDegistir()
    }
    window.addEventListener('keydown', klavye)
    return () => window.removeEventListener('keydown', klavye)
  }, [])

  const bant = [...(veri?.Altinlar ?? []), ...(veri?.Dovizler ?? [])].filter((k) => k.Satis != null)

  return (
    <div className={`ax-tv${imlecGizli ? ' ax-tv--imlec-gizli' : ''}`}>
      <header className="ax-tv__ust">
        <div className="ax-tv__firma">
          {marka?.LogoBlobUrl ? (
            <img className="ax-tv__logo" src={marka.LogoBlobUrl} alt="" />
          ) : (
            <span className="ax-tv__isaret" aria-hidden>
              {firmaAdi.trim().charAt(0).toLocaleUpperCase('tr-TR')}
            </span>
          )}
          <div>
            <h1>{firmaAdi}</h1>
            <p>
              <i aria-hidden /> CANLI ALTIN &amp; DÖVİZ KURLARI
            </p>
          </div>
        </div>
        <div className="ax-tv__zaman">
          <time dateTime={saat.toISOString()}>{saat.toLocaleTimeString('tr-TR')}</time>
          <span>
            {saat.toLocaleDateString('tr-TR', { weekday: 'long', day: '2-digit', month: 'long', year: 'numeric' })}
          </span>
        </div>
      </header>

      <main className="ax-tv__govde">
        {veri ? (
          <>
            <Pano baslik="Altın" kalemler={veri.Altinlar} fraksiyon={2} yonler={yonler} />
            <Pano baslik="Döviz" kalemler={veri.Dovizler} fraksiyon={4} yonler={yonler} />
          </>
        ) : (
          <p className="ax-tv__mesaj">{hata ?? 'Kurlar yükleniyor…'}</p>
        )}
      </main>

      {bant.length > 0 && (
        <footer className="ax-tv__bant" aria-hidden>
          <div className="ax-tv__bant-iz">
            {[0, 1].map((k) => (
              <div key={k} className="ax-tv__bant-grup">
                {bant.map((b) => (
                  <span key={`${k}-${b.Kod}`}>
                    <b>{b.Kod}</b> {para(b.Satis, b.Kod.length === 3 && b.Satis != null && b.Satis < 100 ? 4 : 2)}
                  </span>
                ))}
              </div>
            ))}
          </div>
        </footer>
      )}

      <div className="ax-tv__araclar">
        <Link to="/firma/kur" className="ax-tv__arac">
          ← Kurlar
        </Link>
        <button type="button" className="ax-tv__arac" onClick={tamEkranDegistir}>
          Tam ekran (F)
        </button>
      </div>
    </div>
  )
}

export default KurTvSayfa
