import { useEffect, useRef, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { carileriGetir } from '../services/CariService'
import { urunleriGetir } from '../services/UrunService'
import { SayfaKodlari, firmaYoneticiMi, sayfaGorebilirMi } from '../utils/yetkiYardimcisi'

type Sonuc = { anahtar: string; etiket: string; alt: string; yol: string }

/** Üst çubuk genel arama: cari ve ürünlerde (yetkiye göre) arar, sonuca gider. */
function GlobalArama() {
  const navigate = useNavigate()
  const { oturum } = useAuth()
  const [metin, setMetin] = useState('')
  const [sonuclar, setSonuclar] = useState<Sonuc[]>([])
  const [acik, setAcik] = useState(false)
  const [yukleniyor, setYukleniyor] = useState(false)
  const kokRef = useRef<HTMLDivElement>(null)

  const yonetici = firmaYoneticiMi(oturum?.Roller)
  const cariGorur = yonetici || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.CARI)
  const urunGorur = yonetici || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.URUN)

  useEffect(() => {
    const q = metin.trim()
    if (q.length < 2) {
      setSonuclar([])
      return
    }
    let iptal = false
    const zamanlayici = window.setTimeout(async () => {
      setYukleniyor(true)
      try {
        const [cariler, urunler] = await Promise.all([
          cariGorur ? carileriGetir({ arama: q, sayfa: 1, sayfaBoyutu: 5 }) : null,
          urunGorur ? urunleriGetir({ arama: q, sayfa: 1, sayfaBoyutu: 5 }) : null,
        ])
        if (iptal) return
        const liste: Sonuc[] = []
        cariler?.veriler.forEach((c) =>
          liste.push({ anahtar: `c${c.Id}`, etiket: c.GorunenAd, alt: `Cari · ${c.CariNo}`, yol: `/firma/cari/${c.Id}` }),
        )
        urunler?.veriler.forEach((u) =>
          liste.push({ anahtar: `u${u.Id}`, etiket: u.UrunAdi, alt: `Ürün · ${u.UrunNo}`, yol: `/firma/urunler/${u.Id}` }),
        )
        setSonuclar(liste)
      } catch {
        if (!iptal) setSonuclar([])
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }, 300)
    return () => {
      iptal = true
      window.clearTimeout(zamanlayici)
    }
  }, [metin, cariGorur, urunGorur])

  useEffect(() => {
    function disari(e: MouseEvent) {
      if (kokRef.current && !kokRef.current.contains(e.target as Node)) setAcik(false)
    }
    document.addEventListener('mousedown', disari)
    return () => document.removeEventListener('mousedown', disari)
  }, [])

  if (!cariGorur && !urunGorur) return null

  return (
    <div className="ax-global-arama" ref={kokRef}>
      <input
        type="search"
        className="ax-input"
        placeholder="Cari veya ürün ara…"
        aria-label="Genel arama"
        value={metin}
        onChange={(e) => {
          setMetin(e.target.value)
          setAcik(true)
        }}
        onFocus={() => setAcik(true)}
        onKeyDown={(e) => {
          if (e.key === 'Escape') setAcik(false)
        }}
      />
      {acik && metin.trim().length >= 2 && (
        <div className="ax-global-arama__panel" role="listbox">
          {yukleniyor && sonuclar.length === 0 ? (
            <p className="ax-global-arama__bos">Aranıyor…</p>
          ) : sonuclar.length === 0 ? (
            <p className="ax-global-arama__bos">Sonuç bulunamadı.</p>
          ) : (
            sonuclar.map((s) => (
              <button
                key={s.anahtar}
                type="button"
                role="option"
                aria-selected={false}
                className="ax-global-arama__oge"
                onClick={() => {
                  setAcik(false)
                  setMetin('')
                  navigate(s.yol)
                }}
              >
                <strong>{s.etiket}</strong>
                <small>{s.alt}</small>
              </button>
            ))
          )}
        </div>
      )}
    </div>
  )
}

export default GlobalArama
