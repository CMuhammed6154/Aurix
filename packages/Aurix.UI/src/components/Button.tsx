import type { ButtonHTMLAttributes, ReactNode } from 'react'
import { sinifBirlestir } from '../utils/sinifBirlestir'

export type ButtonVariant =
  | 'primary'
  | 'secondary'
  | 'outline'
  | 'danger'
  | 'success'
  | 'ghost'

export type ButtonSize = 'sm' | 'md' | 'lg'

type Props = ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: ButtonVariant
  size?: ButtonSize
  loading?: boolean
  /** Sol ikon */
  ikonSol?: ReactNode
  /** Sağ ikon */
  ikonSag?: ReactNode
  /** Yalnızca ikon (kare buton) */
  sadeceIkonMu?: boolean
  children?: ReactNode
}

const variantSinif: Record<ButtonVariant, string> = {
  primary: 'ax-btn--primary',
  secondary: 'ax-btn--secondary',
  outline: 'ax-btn--outline',
  danger: 'ax-btn--danger',
  success: 'ax-btn--success',
  ghost: 'ax-btn--ghost',
}

function Button({
  variant = 'primary',
  size = 'md',
  loading = false,
  disabled,
  className,
  children,
  ikonSol,
  ikonSag,
  sadeceIkonMu = false,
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
        sadeceIkonMu && 'ax-btn--ikon',
        className,
      )}
      disabled={disabled || loading}
      aria-busy={loading || undefined}
      {...rest}
    >
      {loading ? (
        <span className="ax-btn__spinner" aria-hidden />
      ) : (
        ikonSol && (
          <span className="ax-btn__ikon" aria-hidden>
            {ikonSol}
          </span>
        )
      )}
      {sadeceIkonMu ? (
        <span className="ax-sr-only">{children}</span>
      ) : (
        children
      )}
      {!loading && ikonSag && (
        <span className="ax-btn__ikon" aria-hidden>
          {ikonSag}
        </span>
      )}
    </button>
  )
}

export default Button
