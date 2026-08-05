import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import Sidebar, { type SidebarMenuOgesi } from './Sidebar'
import Topbar from './Topbar'
import ContentArea from './ContentArea'

type Props = {
  menu: SidebarMenuOgesi[]
  baslik: string
  children: ReactNode
  topbarAksiyonlari?: ReactNode
  sidebarAltAlan?: ReactNode
  className?: string
}

/** Admin / Firma paneli ortak iskelet: Sidebar + Topbar + Content */
function AppShell({
  menu,
  baslik,
  children,
  topbarAksiyonlari,
  sidebarAltAlan,
  className,
}: Props) {
  return (
    <div className={sinifBirlestir('ax-shell', className)}>
      <Sidebar menu={menu} altAlan={sidebarAltAlan} />
      <div className="ax-main">
        <Topbar baslik={baslik} aksiyonlar={topbarAksiyonlari} />
        <ContentArea>{children}</ContentArea>
      </div>
    </div>
  )
}

export default AppShell
