import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = {
  baslik: string
  aksiyonlar?: ReactNode
  className?: string
}

function Topbar({ baslik, aksiyonlar, className }: Props) {
  return (
    <header className={sinifBirlestir('ax-topbar', className)}>
      <h1 className="ax-topbar__title">{baslik}</h1>
      {aksiyonlar && <div className="ax-topbar__actions">{aksiyonlar}</div>}
    </header>
  )
}

export default Topbar
