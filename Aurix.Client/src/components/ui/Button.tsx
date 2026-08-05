import type { ButtonHTMLAttributes, ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

export type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'success'
export type ButtonSize = 'sm' | 'md' | 'lg'

type Props = ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: ButtonVariant
  size?: ButtonSize
  loading?: boolean
  children: ReactNode
}

const variantSinif: Record<ButtonVariant, string> = {
  primary: 'ax-btn--primary',
  secondary: 'ax-btn--secondary',
  danger: 'ax-btn--danger',
  success: 'ax-btn--success',
}

function Button({
  variant = 'primary',
  size = 'md',
  loading = false,
  disabled,
  className,
  children,
  type = 'button',
  ...rest
}: Props) {
  return (
    <button
      type={type}
      className={sinifBirlestir(
        'ax-btn',
        variantSinif[variant],
        size === 'sm' && 'ax-btn--sm',
        size === 'lg' && 'ax-btn--lg',
        className,
      )}
      disabled={disabled || loading}
      aria-busy={loading || undefined}
      {...rest}
    >
      {loading && <span className="ax-btn__spinner" aria-hidden />}
      {children}
    </button>
  )
}

export default Button
