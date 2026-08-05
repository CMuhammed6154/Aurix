import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = {
  baslik: string
  aciklama?: string
  ikon?: ReactNode
  aksiyon?: ReactNode
  className?: string
}

function EmptyState({ baslik, aciklama, ikon, aksiyon, className }: Props) {
  return (
    <div className={sinifBirlestir('ax-empty', className)}>
      {ikon !== undefined && <div className="ax-empty__icon">{ikon}</div>}
      <h3 className="ax-empty__title">{baslik}</h3>
      {aciklama && <p className="ax-empty__desc">{aciklama}</p>}
      {aksiyon}
    </div>
  )
}

export default EmptyState
