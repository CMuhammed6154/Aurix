import { useCallback, useEffect, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import { Button, Loading, useToast } from '../../../components/ui'
import {
  kurCanliGetir,
  type KurCanliKalem,
  type KurCanliGecmisNokta,
  type KurCanliSonuc,
} from '../../../services/KurCanliService'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'
import { useAuth } from '../../../auth/AuthContext'
import './kur-canli.css'

const YENILE_MS = 60_000

function para(n: number | null | undefined, fraksiyon = 2) {
  if (n == null || Number.isNaN(n)) return '—'
  return n.toLocaleString('tr-TR', {
    minimumFractionDigits: fraksiyon,
    maximumFractionDigits: fraksiyon,
  })
}

function zamanTr(iso: string) {
  try {
    return new Intl.DateTimeFormat('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
    }).format(new Date(iso))
  } catch {
    return iso
  }
}

function Sparkline({ noktalar, kod }: { noktalar: KurCanliGecmisNokta[]; kod: string }) {
  const seri = noktalar.filter((n) => n.Kod === kod)
  if (seri.length < 2) return <p className="ax-text-muted">Geçmiş veri yok</p>
  const degerler = seri.map((n) => n.Alis)
  const min = Math.min(...degerler)
  const max = Math.max(...degerler)
  const span = Math.max(max - min, 0.0001)
  const w = 280
  const h = 72
  const pts = degerler
    .map((v, i) => {
      const x = (i / (degerler.length - 1)) * w
      const y = h - ((v - min) / span) * (h - 8) - 4
      return `${x},${y}`
    })
    .join(' ')

  return (
    <div className="ax-kur-spark">
      <svg viewBox={`0 0 ${w} ${h}`} width="100%" height={h} role="img" aria-label={`${kod} kur grafiği`}>
        <polyline
          fill="none"
          stroke="var(--ax-primary, #1e3a5f)"
          strokeWidth="2.5"
          points={pts}
        />
      </svg>
      <div className="ax-kur-spark__etiket">
        <span>{seri[0]?.Tarih}</span>
        <span>
          {para(min, 4)} – {para(max, 4)}
        </span>
        <span>{seri[seri.length - 1]?.Tarih}</span>
      </div>
    </div>
  )
}

type Yon = 'up' | 'down'

function KurTahta({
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
    <section className="ax-kur-tahta" aria-label={baslik}>
      <header className="ax-kur-tahta__ust">
        <h2>{baslik}</h2>
        <span>ALIŞ</span>
        <span>SATIŞ</span>
        <span>DEĞİŞİM</span>
      </header>
      {kalemler.length === 0 ? (
        <p className="ax-kur-tahta__bos">Veri yok.</p>
      ) : (
        <ul className="ax-kur-tahta__liste">
          {kalemler.map((k) => {
            const yon = yonler[k.Kod]
            const d = k.DegisimYuzde
            return (
              <li key={k.Kod} className="ax-kur-satir">
                <div className="ax-kur-satir__ad">
                  <strong>{k.Ad}</strong>
                  <small>{k.Kod}</small>
                </div>
                <span
                  key={`a-${k.Alis}`}
                  className={`ax-kur-satir__fiyat${yon ? ` ax-kur-flas--${yon}` : ''}`}
                >
                  {para(k.Alis, fraksiyon)}
                </span>
                <span
                  key={`s-${k.Satis}`}
                  className={`ax-kur-satir__fiyat ax-kur-satir__fiyat--satis${yon ? ` ax-kur-flas--${yon}` : ''}`}
                >
                  {para(k.Satis, fraksiyon)}
                </span>
                <span
                  className={`ax-kur-satir__degisim${
                    d == null ? '' : d >= 0 ? ' ax-kur-satir__degisim--up' : ' ax-kur-satir__degisim--down'
                  }`}
                >
                  {d == null ? '—' : `${d >= 0 ? '▲' : '▼'} ${Math.abs(d).toLocaleString('tr-TR', { maximumFractionDigits: 2 })}%`}
                </span>
              </li>
            )
          })}
        </ul>
      )}
    </section>
  )
}
function KurSayfa() {
  const toast = useToast()
  const { oturum, yetkiKontrol } = useAuth()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)
  const yonetimGorebilir =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Kur.Ekle) ||
    yetkiKontrol(YetkiKodlari.Kur.Guncelle)

  const [veri, setVeri] = useState<KurCanliSonuc | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState<string | null>(null)
  const [canliMi, setCanliMi] = useState(true)

  const [yonler, setYonler] = useState<Record<string, Yon>>({})
  const oncekiRef = useRef<Record<string, number>>({})
  const [saat, setSaat] = useState(() => new Date())

  useEffect(() => {
    const id = window.setInterval(() => setSaat(new Date()), 1000)
    return () => window.clearInterval(id)
  }, [])

  const yukle = useCallback(async (sessiz = false) => {
    if (!sessiz) setYukleniyor(true)
    setHata(null)
    try {
      const s = await kurCanliGetir()
      // Önceki çekime göre yön: yeşil yukarı, kırmızı aşağı (kısa süreli yanıp söner).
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
    } catch (e) {
      const mesaj = e instanceof Error ? e.message : 'Canlı kurlar alınamadı.'
      setHata(mesaj)
      if (!sessiz) toast.hata(mesaj)
    } finally {
      setYukleniyor(false)
    }
  }, [toast])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    if (!canliMi) return
    const id = window.setInterval(() => void yukle(true), YENILE_MS)
    return () => window.clearInterval(id)
  }, [canliMi, yukle])

  const altinGrafik = (veri?.Altinlar ?? [])
    .filter((k) => ['HAS', 'A24', 'A22', 'A18', 'A14', 'GRA'].includes(k.Kod) && k.Alis != null)
    .map((k) => ({ etiket: k.Ad.replace(' (Gram)', '').replace(' / 24 Ayar', ''), deger: k.Alis as number }))

  const maxAltin = Math.max(...altinGrafik.map((x) => x.deger), 1)

  return (
    <div className="ax-page ax-kur-canli">
      <div className="ax-page__header">
        <div>
          <h1>Canlı Kurlar</h1>
          <p>Merkez Bankası döviz kurları ve kuyumcu tarzı altın (gram / ayar).</p>
        </div>
        <div className="ax-kur-canli__aksiyonlar">
          <label className="ax-kur-canli__canli-toggle">
            <input
              type="checkbox"
              checked={canliMi}
              onChange={(e) => setCanliMi(e.target.checked)}
            />
            Otomatik yenile ({YENILE_MS / 1000}sn)
          </label>
          <Button variant="secondary" size="sm" onClick={() => void yukle()} disabled={yukleniyor}>
            Yenile
          </Button>
          <Link to="/firma/kur/tv" className="ax-btn ax-btn--primary ax-btn--sm">
            TV ekranı
          </Link>
          {yonetimGorebilir && (
            <Link to="/firma/kur/yonetim" className="ax-btn ax-btn--secondary ax-btn--sm">
              Firma kur yönetimi
            </Link>
          )}
        </div>
      </div>

      {veri && (
        <div className="ax-kur-serit">
          <span className="ax-kur-serit__canli">
            <i aria-hidden /> CANLI
          </span>
          <time className="ax-kur-serit__saat" dateTime={saat.toISOString()}>
            {saat.toLocaleTimeString('tr-TR')}
          </time>
          <span>Son çekim: {zamanTr(veri.CekilmeZamaniUtc)}</span>
          {veri.BultenTarihi && <span>Bülten: {veri.BultenTarihi}</span>}
          <span>Döviz: {veri.DovizKaynak}</span>
          <span>Altın: {veri.AltinKaynak}</span>
        </div>
      )}
      {veri?.Uyari && (
        <div className="ax-kur-canli__uyari" role="status">
          {veri.Uyari}
        </div>
      )}

      {yukleniyor && !veri ? (
        <Loading />
      ) : hata && !veri ? (
        <div className="ax-form-card" style={{ padding: '1.25rem' }}>
          <p>{hata}</p>
          <Button onClick={() => void yukle()}>Tekrar dene</Button>
        </div>
      ) : veri ? (
        <>
          <div className="ax-kur-vitrin">
            {['HAS', 'USD', 'EUR', 'A22']
              .map((kod) => [...veri.Altinlar, ...veri.Dovizler].find((k) => k.Kod === kod))
              .filter((k): k is KurCanliKalem => k != null)
              .map((k) => {
                const d = k.DegisimYuzde
                const yon = yonler[k.Kod]
                return (
                  <article key={k.Kod} className="ax-kur-vitrin__kart">
                    <header>
                      <span>{k.Ad}</span>
                      <small>{k.Kod}</small>
                    </header>
                    <strong key={`v-${k.Satis}`} className={yon ? `ax-kur-flas--${yon}` : undefined}>
                      {para(k.Satis, k.Kod === 'USD' || k.Kod === 'EUR' ? 4 : 2)}
                    </strong>
                    <footer>
                      <span>Alış {para(k.Alis, k.Kod === 'USD' || k.Kod === 'EUR' ? 4 : 2)}</span>
                      <em
                        className={
                          d == null ? '' : d >= 0 ? 'ax-kur-vitrin__fark--up' : 'ax-kur-vitrin__fark--down'
                        }
                      >
                        {d == null
                          ? '—'
                          : `${d >= 0 ? '▲' : '▼'} ${Math.abs(d).toLocaleString('tr-TR', { maximumFractionDigits: 2 })}%`}
                      </em>
                    </footer>
                  </article>
                )
              })}
          </div>
          <div className="ax-kur-tahtalar">
            <KurTahta baslik="Altın — gram / ayar" kalemler={veri.Altinlar} fraksiyon={2} yonler={yonler} />
            <KurTahta baslik="Döviz — TCMB" kalemler={veri.Dovizler} fraksiyon={4} yonler={yonler} />
          </div>
          <section className="ax-kur-grafik-grid">
            <div className="ax-form-card ax-kur-panel">
              <h3 className="ax-form-section__title">Altın karşılaştırması</h3>
              {altinGrafik.length === 0 ? (
                <p className="ax-text-muted">Grafik için veri yok</p>
              ) : (
                <div className="ax-kur-barlar">
                  {altinGrafik.map((n) => (
                    <div key={n.etiket} className="ax-kur-bar">
                      <div className="ax-kur-bar__ust">
                        <span>{n.etiket}</span>
                        <span>{para(n.deger, 2)}</span>
                      </div>
                      <div className="ax-kur-bar__iz">
                        <div
                          className="ax-kur-bar__dolgu"
                          style={{ width: `${Math.round((n.deger / maxAltin) * 100)}%` }}
                        />
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>

            <div className="ax-form-card ax-kur-panel">
              <h3 className="ax-form-section__title">USD — son iş günleri</h3>
              <Sparkline noktalar={veri.Gecmis} kod="USD" />
            </div>

            <div className="ax-form-card ax-kur-panel">
              <h3 className="ax-form-section__title">EUR — son iş günleri</h3>
              <Sparkline noktalar={veri.Gecmis} kod="EUR" />
            </div>
          </section>
        </>
      ) : null}
    </div>
  )
}

export default KurSayfa
