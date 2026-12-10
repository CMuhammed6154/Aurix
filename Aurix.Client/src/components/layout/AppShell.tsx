import { useEffect, useMemo, useState, type ReactNode } from 'react'
import { useLocation } from 'react-router-dom'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import Sidebar, { type SidebarMenuOgesi } from './Sidebar'
import Topbar, { type Kirinti } from './Topbar'
import ContentArea from './ContentArea'

const DARALT_ANAHTAR = 'aurix-firma-sidebar-daralt'
const MOBIL_BP = 800

type Props = {
  menu: SidebarMenuOgesi[]
  baslik: string
  children: ReactNode
  topbarAksiyonlari?: ReactNode
  sidebarUstBilgi?: ReactNode
  sidebarAltAlan?: ReactNode
  className?: string
}

/** Firma paneli ortak iskelet: Sidebar + Topbar + Content */
function AppShell({
  menu,
  baslik,
  children,
  topbarAksiyonlari,
  sidebarUstBilgi,
  sidebarAltAlan,
  className,
}: Props) {
  const [daraltildiMi, setDaraltildiMi] = useState(() => {
    try {
      return localStorage.getItem(DARALT_ANAHTAR) === '1'
    } catch {
      return false
    }
  })
  const [mobilAcikMi, setMobilAcikMi] = useState(false)
  const konum = useLocation()

  /** Menü yapısından "Ana sayfa > üst grup" yolu türetilir. */
  const kirintilar = useMemo<Kirinti[]>(() => {
    const yol = konum.pathname.replace(/\/+$/, '')
    const liste: Kirinti[] = []
    const grup = menu.find((m) => m.altMenuler?.some((a) => a.yol === yol))
    if (grup) {
      liste.push({ etiket: grup.etiket })
    } else if (!menu.some((m) => m.yol === yol)) {
      const ust = menu.find((m) => m.yol !== '/firma/dashboard' && yol.startsWith(`${m.yol}/`))
      if (ust) liste.push({ etiket: ust.etiket, yol: ust.yol })
    }
    return [{ etiket: 'Ana sayfa', yol: '/firma/dashboard' }, ...liste]
  }, [konum.pathname, menu])

  useEffect(() => {
    try {
      localStorage.setItem(DARALT_ANAHTAR, daraltildiMi ? '1' : '0')
    } catch {
      /* yok say */
    }
  }, [daraltildiMi])

  useEffect(() => {
    function klavye(e: KeyboardEvent) {
      if (e.key === 'Escape') setMobilAcikMi(false)
    }
    document.addEventListener('keydown', klavye)
    return () => document.removeEventListener('keydown', klavye)
  }, [])

  useEffect(() => {
    function boyut() {
      if (window.innerWidth > MOBIL_BP) {
        setMobilAcikMi(false)
      }
    }
    window.addEventListener('resize', boyut)
    return () => window.removeEventListener('resize', boyut)
  }, [])

  useEffect(() => {
    if (!mobilAcikMi) return
    const onceki = document.body.style.overflow
    document.body.style.overflow = 'hidden'
    return () => {
      document.body.style.overflow = onceki
    }
  }, [mobilAcikMi])

  return (
    <div
      className={sinifBirlestir(
        'ax-shell',
        daraltildiMi && 'ax-shell--daralt',
        className,
      )}
    >
      {mobilAcikMi && (
        <button
          type="button"
          className="ax-shell__overlay"
          aria-label="Menüyü kapat"
          onClick={() => setMobilAcikMi(false)}
        />
      )}

      <Sidebar
        menu={menu}
        ustBilgi={sidebarUstBilgi}
        altAlan={sidebarAltAlan}
        daraltildiMi={daraltildiMi}
        onDaraltToggle={() => setDaraltildiMi((v) => !v)}
        mobilAcikMi={mobilAcikMi}
        onMobilKapat={() => setMobilAcikMi(false)}
      />

      <div className="ax-main">
        <Topbar
          baslik={baslik}
          kirintilar={konum.pathname.startsWith('/firma/dashboard') ? undefined : kirintilar}
          aksiyonlar={topbarAksiyonlari}
          onMobilMenu={() => setMobilAcikMi(true)}
        />
        <ContentArea>{children}</ContentArea>
      </div>
    </div>
  )
}

export default AppShell

