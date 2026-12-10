import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import { IkonMenu } from './MenuIkonlari'

export type Kirinti = { etiket: string; yol?: string }

type Props = {
  baslik: string
  kirintilar?: Kirinti[]
  aksiyonlar?: ReactNode
  className?: string
  onMobilMenu?: () => void
}

function Topbar({ baslik, kirintilar, aksiyonlar, className, onMobilMenu }: Props) {
  return (
    <header className={sinifBirlestir('ax-topbar', className)}>
      <div className="ax-topbar__sol">
        {onMobilMenu && (
          <button
            type="button"
            className="ax-topbar__menu-btn"
            aria-label="Menüyü aç"
            onClick={onMobilMenu}
          >
            <IkonMenu />
          </button>
        )}
        <div className="ax-topbar__baslik-grup">
          {kirintilar && kirintilar.length > 0 && (
            <nav className="ax-breadcrumb" aria-label="Sayfa yolu">
              {kirintilar.map((k, i) => (
                <span key={`${k.etiket}-${i}`} className="ax-breadcrumb__oge">
                  {k.yol ? <Link to={k.yol}>{k.etiket}</Link> : <span>{k.etiket}</span>}
                </span>
              ))}
            </nav>
          )}
          <h1 className="ax-topbar__title">{baslik}</h1>
        </div>
      </div>
      {aksiyonlar && <div className="ax-topbar__actions">{aksiyonlar}</div>}
    </header>
  )
}

export default Topbar
