import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import { IkonMenu } from './MenuIkonlari'

type Props = {
  baslik: string
  aksiyonlar?: ReactNode
  className?: string
  onMobilMenu?: () => void
}

function Topbar({ baslik, aksiyonlar, className, onMobilMenu }: Props) {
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
        <h1 className="ax-topbar__title">{baslik}</h1>
      </div>
      {aksiyonlar && <div className="ax-topbar__actions">{aksiyonlar}</div>}
    </header>
  )
}

export default Topbar
