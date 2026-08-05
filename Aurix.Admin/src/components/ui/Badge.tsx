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
  /** Sol nokta göstergesi */
  noktaMi?: boolean
}

const variantSinif: Record<BadgeVariant, string> = {
  neutral: 'ax-badge--neutral',
  success: 'ax-badge--success',
  warning: 'ax-badge--warning',
  danger: 'ax-badge--danger',
  info: 'ax-badge--info',
  gold: 'ax-badge--gold',
}

/**
 * Durum metninden rozet varyantı.
 * Örnek: Aktif → success, Pasif → neutral, Bekliyor → warning, Hata → danger
 */
export function durumRozetVaryanti(durum: string): BadgeVariant {
  const d = durum.toLocaleLowerCase('tr-TR')
  if (
    d.includes('aktif') ||
    d.includes('başar') ||
    d.includes('basar') ||
    d.includes('tamam')
  ) {
    return 'success'
  }
  if (d.includes('bekle') || d.includes('askı') || d.includes('aski')) {
    return 'warning'
  }
  if (
    d.includes('hata') ||
    d.includes('iptal') ||
    d.includes('red') ||
    d.includes('süresi') ||
    d.includes('suresi')
  ) {
    return 'danger'
  }
  if (d.includes('pasif') || d.includes('kapalı') || d.includes('kapali')) {
    return 'neutral'
  }
  if (d.includes('bilgi') || d.includes('yeni')) {
    return 'info'
  }
  return 'neutral'
}

function Badge({
  children,
  variant = 'neutral',
  className,
  noktaMi = false,
}: Props) {
  return (
    <span
      className={sinifBirlestir(
        'ax-badge',
        variantSinif[variant],
        noktaMi && 'ax-badge--nokta',
        className,
      )}
    >
      {noktaMi && <span className="ax-badge__nokta" aria-hidden />}
      {children}
    </span>
  )
}

export default Badge
