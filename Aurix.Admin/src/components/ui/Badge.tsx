import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

export type BadgeVariant =
  | 'neutral'
  | 'success'
  | 'warning'
  | 'danger'
  | 'info'
  | 'gold'

type Props = {
  children: ReactNode
  variant?: BadgeVariant
  className?: string
}

const variantSinif: Record<BadgeVariant, string> = {
  neutral: 'ax-badge--neutral',
  success: 'ax-badge--success',
  warning: 'ax-badge--warning',
  danger: 'ax-badge--danger',
  info: 'ax-badge--info',
  gold: 'ax-badge--gold',
}

function Badge({ children, variant = 'neutral', className }: Props) {
  return (
    <span className={sinifBirlestir('ax-badge', variantSinif[variant], className)}>
      {children}
    </span>
  )
}

export default Badge
