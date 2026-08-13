import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Badge, Button, Loading, useToast } from '../../../components/ui'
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

function AlisSatisCubuk({ alis, satis }: { alis: number | null; satis: number | null }) {
  const a = alis ?? 0
  const s = satis ?? a
  const max = Math.max(a, s, 1)
  return (
    <div className="ax-kur-cubuk" aria-hidden>
      <div className="ax-kur-cubuk__satir">
        <span>A</span>
        <div className="ax-kur-cubuk__iz">
          <div className="ax-kur-cubuk__dolgu ax-kur-cubuk__dolgu--alis" style={{ width: `${(a / max) * 100}%` }} />
        </div>
      </div>
      <div className="ax-kur-cubuk__satir">
        <span>S</span>
        <div className="ax-kur-cubuk__iz">
          <div className="ax-kur-cubuk__dolgu ax-kur-cubuk__dolgu--satis" style={{ width: `${(s / max) * 100}%` }} />
        </div>
      </div>
    </div>
  )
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

function KurKart({ k, fraksiyon }: { k: KurCanliKalem; fraksiyon: number }) {
  return (
    <article className="ax-kur-kart">
      <header className="ax-kur-kart__baslik">
        <div>
          <strong>{k.Ad}</strong>
          <div className="ax-kur-kart__kod">{k.Kod}</div>
        </div>
        <Badge variant="neutral">{k.Kaynak}</Badge>
      </header>
      <div className="ax-kur-kart__fiyatlar">
        <div>
          <span className="ax-kur-kart__etiket">Alış</span>
          <div className="ax-kur-kart__deger ax-kur-kart__deger--alis">{para(k.Alis, fraksiyon)}</div>
        </div>
        <div>
          <span className="ax-kur-kart__etiket">Satış</span>
          <div className="ax-kur-kart__deger ax-kur-kart__deger--satis">{para(k.Satis, fraksiyon)}</div>
        </div>
      </div>
      <AlisSatisCubuk alis={k.Alis} satis={k.Satis} />
      {k.DegisimYuzde != null && (
        <div
          className={
            k.DegisimYuzde >= 0 ? 'ax-kur-kart__degisim ax-kur-kart__degisim--up' : 'ax-kur-kart__degisim ax-kur-kart__degisim--down'
          }
        >
          {k.DegisimYuzde >= 0 ? '+' : ''}
          {k.DegisimYuzde.toLocaleString('tr-TR', { maximumFractionDigits: 2 })}%
        </div>
      )}
      {k.Aciklama && <p className="ax-kur-kart__not">{k.Aciklama}</p>}
    </article>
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

  const yukle = useCallback(async (sessiz = false) => {
    if (!sessiz) setYukleniyor(true)
    setHata(null)
    try {
      const s = await kurCanliGetir()
      setVeri(s)
    } catch (e) {
      const mesaj = e instanceof Error ? e.message : 'Canlı kurlar alınamadı.'
      setHata(mesaj)
      if (!sessiz) toast.error(mesaj)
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
          {yonetimGorebilir && (
            <Link to="/firma/kur/yonetim" className="ax-btn ax-btn--secondary ax-btn--sm">
              Firma kur yönetimi
            </Link>
          )}
        </div>
      </div>

      {veri && (
        <div className="ax-kur-canli__meta">
          <Badge variant="success">Canlı</Badge>
          <span>Çekilme: {zamanTr(veri.CekilmeZamaniUtc)}</span>
          {veri.BultenTarihi && <span>Bülten: {veri.BultenTarihi}</span>}
          {veri.BultenNo && <span>No: {veri.BultenNo}</span>}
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
          <section className="ax-form-section">
            <h2 className="ax-form-section__title">Döviz (TCMB alış / satış)</h2>
            <div className="ax-kur-grid">
              {veri.Dovizler.map((k) => (
                <KurKart key={k.Kod} k={k} fraksiyon={4} />
              ))}
            </div>
          </section>

          <section className="ax-form-section">
            <h2 className="ax-form-section__title">Altın — gram / ayar</h2>
            {veri.Altinlar.length === 0 ? (
              <p className="ax-text-muted">Altın verisi yok.</p>
            ) : (
              <div className="ax-kur-grid">
                {veri.Altinlar.map((k) => (
                  <KurKart key={k.Kod} k={k} fraksiyon={2} />
                ))}
              </div>
            )}
          </section>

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
