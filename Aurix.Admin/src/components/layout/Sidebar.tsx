import type { ReactNode } from 'react'
import { NavLink } from 'react-router-dom'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

export type SidebarMenuOgesi = {
  yol: string
  etiket: string
  tamEslesme?: boolean
}

type Props = {
  menu: SidebarMenuOgesi[]
  markaAdi?: string
  markaHarf?: string
  altAlan?: ReactNode
  className?: string
}

function Sidebar({
  menu,
  markaAdi = 'Aurix',
  markaHarf = 'A',
  altAlan,
  className,
}: Props) {
  return (
    <aside className={sinifBirlestir('ax-sidebar', className)}>
      <div className="ax-sidebar__brand">
        <span className="ax-sidebar__mark" aria-hidden>
          {markaHarf}
        </span>
        <span className="ax-sidebar__name">{markaAdi}</span>
      </div>

      <nav className="ax-sidebar__nav" aria-label="Ana menü">
        {menu.map((oge) => (
          <NavLink
            key={oge.yol}
            to={oge.yol}
            end={oge.tamEslesme}
            className={({ isActive }) =>
              sinifBirlestir(
                'ax-sidebar__link',
                isActive && 'ax-sidebar__link--active',
              )
            }
          >
            {oge.etiket}
          </NavLink>
        ))}
      </nav>

      {altAlan && <div className="ax-sidebar__footer">{altAlan}</div>}
    </aside>
  )
}

export default Sidebar
