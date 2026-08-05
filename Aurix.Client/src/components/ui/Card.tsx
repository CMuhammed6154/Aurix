import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type CardProps = {
  children: ReactNode
  className?: string
  /** Görsel ton */
  ton?: 'default' | 'muted' | 'outline'
}

function Card({ children, className, ton = 'default' }: CardProps) {
  return (
    <div
      className={sinifBirlestir(
        'ax-card',
        ton === 'muted' && 'ax-card--muted',
        ton === 'outline' && 'ax-card--outline',
        className,
      )}
    >
      {children}
    </div>
  )
}

function CardHeader({ children, className }: Omit<CardProps, 'ton'>) {
  return <div className={sinifBirlestir('ax-card__header', className)}>{children}</div>
}

function CardBody({ children, className }: Omit<CardProps, 'ton'>) {
  return <div className={sinifBirlestir('ax-card__body', className)}>{children}</div>
}

function CardFooter({ children, className }: Omit<CardProps, 'ton'>) {
  return <div className={sinifBirlestir('ax-card__footer', className)}>{children}</div>
}

type StatCardProps = {
  baslik: string
  deger: ReactNode
  aciklama?: string
  ikon?: ReactNode
  trend?: ReactNode
  className?: string
}

/** Dashboard / özet bilgi kartı */
function StatCard({ baslik, deger, aciklama, ikon, trend, className }: StatCardProps) {
  return (
    <article className={sinifBirlestir('ax-stat-card', className)}>
      <div className="ax-stat-card__top">
        <h2 className="ax-stat-card__title">{baslik}</h2>
        {ikon && <div className="ax-stat-card__icon">{ikon}</div>}
      </div>
      <p className="ax-stat-card__value">{deger}</p>
      {aciklama && <p className="ax-stat-card__desc">{aciklama}</p>}
      {trend && <div className="ax-stat-card__trend">{trend}</div>}
    </article>
  )
}

export { Card, CardHeader, CardBody, CardFooter, StatCard }
export default Card
