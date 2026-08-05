import { useEffect, useState, type ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import Sidebar, { type SidebarMenuOgesi } from './Sidebar'
import Topbar from './Topbar'
import ContentArea from './ContentArea'

const DARALT_ANAHTAR = 'aurix-firma-sidebar-daralt'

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
          aksiyonlar={topbarAksiyonlari}
          onMobilMenu={() => setMobilAcikMi(true)}
        />
        <ContentArea>{children}</ContentArea>
      </div>
    </div>
  )
}

export default AppShell
