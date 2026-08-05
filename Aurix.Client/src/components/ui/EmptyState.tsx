import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = {
  baslik: string
  aciklama?: string
  ikon?: ReactNode
  aksiyon?: ReactNode
  className?: string
}

/** Boş listeler için ortak görünüm */
function EmptyState({ baslik, aciklama, ikon, aksiyon, className }: Props) {
  return (
    <div className={sinifBirlestir('ax-empty', className)}>
      <div className="ax-empty__icon" aria-hidden>
        {ikon ?? (
          <svg width="22" height="22" viewBox="0 0 24 24" fill="none">
            <rect
              x="3"
              y="5"
              width="18"
              height="14"
              rx="2"
              stroke="currentColor"
              strokeWidth="1.75"
            />
            <path
              d="M3 9h18"
              stroke="currentColor"
              strokeWidth="1.75"
              strokeLinecap="round"
            />
          </svg>
        )}
      </div>
      <h3 className="ax-empty__title">{baslik}</h3>
      {aciklama && <p className="ax-empty__desc">{aciklama}</p>}
      {aksiyon && <div className="ax-empty__aksiyon">{aksiyon}</div>}
    </div>
  )
}

export default EmptyState
