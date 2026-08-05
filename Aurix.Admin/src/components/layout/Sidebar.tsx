import type { ReactNode } from 'react'
import { NavLink } from 'react-router-dom'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import { IkonDaralt, IkonGenislet } from './MenuIkonlari'

export type SidebarMenuOgesi = {
  yol: string
  etiket: string
  tamEslesme?: boolean
  ikon?: ReactNode
}

type Props = {
  menu: SidebarMenuOgesi[]
  markaAdi?: string
  markaHarf?: string
  altAlan?: ReactNode
  className?: string
  daraltildiMi?: boolean
  onDaraltToggle?: () => void
  mobilAcikMi?: boolean
  onMobilKapat?: () => void
}

function Sidebar({
  menu,
  markaAdi = 'Aurix',
  markaHarf = 'A',
  altAlan,
  className,
  daraltildiMi = false,
  onDaraltToggle,
  mobilAcikMi = false,
  onMobilKapat,
}: Props) {
  return (
    <aside
      className={sinifBirlestir(
        'ax-sidebar',
        daraltildiMi && 'ax-sidebar--collapsed',
        mobilAcikMi && 'ax-sidebar--mobil-acik',
        className,
      )}
    >
      <div className="ax-sidebar__brand-row">
        <div className="ax-sidebar__brand">
          <span className="ax-sidebar__mark" aria-hidden>
            {markaHarf}
          </span>
          {!daraltildiMi && <span className="ax-sidebar__name">{markaAdi}</span>}
        </div>
        {onDaraltToggle && (
          <button
            type="button"
            className="ax-sidebar__toggle"
            onClick={onDaraltToggle}
            aria-label={daraltildiMi ? 'Menüyü genişlet' : 'Menüyü daralt'}
            title={daraltildiMi ? 'Genişlet' : 'Daralt'}
          >
            {daraltildiMi ? <IkonGenislet /> : <IkonDaralt />}
          </button>
        )}
      </div>

      <nav className="ax-sidebar__nav" aria-label="Ana menü">
        {menu.map((oge) => (
          <NavLink
            key={oge.yol}
            to={oge.yol}
            end={oge.tamEslesme}
            title={oge.etiket}
            onClick={onMobilKapat}
            className={({ isActive }) =>
              sinifBirlestir(
                'ax-sidebar__link',
                isActive && 'ax-sidebar__link--active',
              )
            }
          >
            {oge.ikon && <span className="ax-sidebar__icon">{oge.ikon}</span>}
            {!daraltildiMi && <span>{oge.etiket}</span>}
          </NavLink>
        ))}
      </nav>

      {altAlan && !daraltildiMi && (
        <div className="ax-sidebar__footer">{altAlan}</div>
      )}
    </aside>
  )
}

export default Sidebar
