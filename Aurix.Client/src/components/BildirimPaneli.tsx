import { useCallback, useEffect, useRef, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import type { Bildirim } from '../models/Bildirim'
import { uyarilariGetir, type Uyari } from '../services/UyariService'
import {
  bildirimleriGetir,
  bildirimOkunduYap,
  bildirimTumuOkundu,
} from '../services/BildirimService'
import { IkonBildirim } from './layout/MenuIkonlari'
import { sinifBirlestir } from '../utils/sinifBirlestir'

function turSinifi(tur: string): string {
  const t = tur.toLocaleLowerCase('tr-TR')
  if (t.includes('basari') || t.includes('başar')) return 'ax-bildirim-oge--basari'
  if (t.includes('uyari') || t.includes('uyarı')) return 'ax-bildirim-oge--uyari'
  if (t.includes('hata')) return 'ax-bildirim-oge--hata'
  if (t.includes('sistem')) return 'ax-bildirim-oge--sistem'
  return 'ax-bildirim-oge--bilgi'
}

function tarihKisa(deger: string): string {
  try {
    return new Intl.DateTimeFormat('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
    }).format(new Date(deger))
  } catch {
    return deger
  }
}

const GORULEN_UYARI_ANAHTARI = 'aurix_gorulen_uyarilar'

/** Uyarılar sunucuda kayıtlı değildir; "görüldü" bilgisi tarayıcıda tutulur, metin değişince yeniden okunmamış olur. */
function uyariAnahtari(u: Uyari): string {
  return `${u.Tur}|${u.Baslik}|${u.Mesaj}`
}

function gorulenleriOku(): string[] {
  try {
    const ham = window.localStorage.getItem(GORULEN_UYARI_ANAHTARI)
    const dizi = ham ? (JSON.parse(ham) as unknown) : []
    return Array.isArray(dizi) ? dizi.filter((x): x is string => typeof x === 'string') : []
  } catch {
    return []
  }
}

function BildirimPaneli() {
  const [gorulenUyarilar, setGorulenUyarilar] = useState<string[]>(gorulenleriOku)
  const [acik, setAcik] = useState(false)
  const [liste, setListe] = useState<Bildirim[]>([])
  const [okunmamis, setOkunmamis] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(false)
  const [hata, setHata] = useState('')
  const [uyarilar, setUyarilar] = useState<Uyari[]>([])
  const navigate = useNavigate()
  const kokRef = useRef<HTMLDivElement>(null)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const [veri, uyari] = await Promise.all([
        bildirimleriGetir(),
        uyarilariGetir().catch(() => [] as Uyari[]),
      ])
      setListe(veri.Ogeler)
      setOkunmamis(veri.OkunmamisSayisi)
      setUyarilar(uyari)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Bildirimler alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    void yukle()
    const zamanlayici = window.setInterval(() => void yukle(), 60000)
    return () => window.clearInterval(zamanlayici)
  }, [yukle])

  useEffect(() => {
    if (!acik) return

    function disari(e: MouseEvent) {
      if (kokRef.current && !kokRef.current.contains(e.target as Node)) {
        setAcik(false)
      }
    }

    function klavye(e: KeyboardEvent) {
      if (e.key === 'Escape') setAcik(false)
    }

    document.addEventListener('mousedown', disari)
    document.addEventListener('keydown', klavye)
    return () => {
      document.removeEventListener('mousedown', disari)
      document.removeEventListener('keydown', klavye)
    }
  }, [acik])

  async function panelAc() {
    const sonraki = !acik
    setAcik(sonraki)
    if (sonraki) await yukle()
  }

  async function tekOkundu(id: string) {
    try {
      const guncel = await bildirimOkunduYap(id)
      setListe((onceki) => onceki.map((b) => (b.Id === id ? guncel : b)))
      setOkunmamis((n) => Math.max(0, n - (guncel.OkunduMu ? 1 : 0)))
      await yukle()
    } catch {
      /* sessiz */
    }
  }

  function uyarilariGorulduYap(hedef: Uyari[]) {
    const yeni = Array.from(new Set([...gorulenUyarilar, ...hedef.map(uyariAnahtari)]))
    setGorulenUyarilar(yeni)
    try {
      window.localStorage.setItem(GORULEN_UYARI_ANAHTARI, JSON.stringify(yeni))
    } catch {
      /* depolama kapalıysa yalnızca bu oturumda geçerli */
    }
  }

  const okunmamisUyarilar = uyarilar.filter((u) => !gorulenUyarilar.includes(uyariAnahtari(u)))
  const toplamOkunmamis = okunmamis + okunmamisUyarilar.length

  async function tumunuOkundu() {
    try {
      if (okunmamis > 0) await bildirimTumuOkundu()
      uyarilariGorulduYap(uyarilar)
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'İşlem başarısız.')
    }
  }

  return (
    <div className="ax-bildirim-panel" ref={kokRef}>
      <button
        type="button"
        className={sinifBirlestir('ax-topbar__icon-btn', acik && 'ax-topbar__icon-btn--aktif')}
        aria-label="Bildirimler"
        aria-expanded={acik}
        title="Bildirimler"
        onClick={() => void panelAc()}
      >
        <IkonBildirim size={18} />
        {toplamOkunmamis > 0 && (
          <span className="ax-bildirim-badge">{toplamOkunmamis > 99 ? '99+' : toplamOkunmamis}</span>
        )}
      </button>

      {acik && (
        <div className="ax-bildirim-menu" role="dialog" aria-label="Bildirim listesi">
          <div className="ax-bildirim-menu__baslik">
            <strong>Bildirimler</strong>
            <button
              type="button"
              className="ax-bildirim-menu__aksiyon"
              disabled={toplamOkunmamis === 0 || yukleniyor}
              onClick={() => void tumunuOkundu()}
            >
              Tümünü okundu yap
            </button>
          </div>

          <div className="ax-bildirim-menu__liste">
            {uyarilar.map((u) => (
              <button
                key={`${u.Tur}-${u.Baslik}`}
                type="button"
                className={sinifBirlestir(
                  'ax-bildirim-oge',
                  !gorulenUyarilar.includes(uyariAnahtari(u)) && 'ax-bildirim-oge--okunmamis',
                  u.Seviye === 'Kritik' ? 'ax-bildirim-oge--hata' : 'ax-bildirim-oge--uyari',
                )}
                onClick={() => {
                  uyarilariGorulduYap([u])
                  if (u.Yol) {
                    setAcik(false)
                    navigate(u.Yol)
                  }
                }}
              >
                <div className="ax-bildirim-oge__ust">
                  <span className="ax-bildirim-oge__baslik">{u.Baslik}</span>
                </div>
                <p className="ax-bildirim-oge__mesaj">{u.Mesaj}</p>
              </button>
            ))}
            {yukleniyor && liste.length === 0 && uyarilar.length === 0 ? (
              <p className="ax-bildirim-menu__bos">Yükleniyor…</p>
            ) : hata ? (
              <p className="ax-bildirim-menu__bos">{hata}</p>
            ) : liste.length === 0 && uyarilar.length === 0 ? (
              <p className="ax-bildirim-menu__bos">Bildirim yok.</p>
            ) : (
              liste.map((b) => (
                <button
                  key={b.Id}
                  type="button"
                  className={sinifBirlestir(
                    'ax-bildirim-oge',
                    turSinifi(b.BildirimTuru),
                    !b.OkunduMu && 'ax-bildirim-oge--okunmamis',
                  )}
                  onClick={() => {
                    if (!b.OkunduMu) void tekOkundu(b.Id)
                  }}
                >
                  <div className="ax-bildirim-oge__ust">
                    <span className="ax-bildirim-oge__baslik">{b.Baslik}</span>
                    <span className="ax-bildirim-oge__tarih">{tarihKisa(b.OlusturmaTarihi)}</span>
                  </div>
                  {b.Mesaj && <p className="ax-bildirim-oge__mesaj">{b.Mesaj}</p>}
                </button>
              ))
            )}
          </div>
        </div>
      )}
    </div>
  )
}

export default BildirimPaneli
