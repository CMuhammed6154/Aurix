import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = {
  label: string
  htmlFor?: string
  zorunluMu?: boolean
  hata?: string
  aciklama?: string
  children: ReactNode
  className?: string
}

/** Form alanı standardı: label + kontrol + açıklama + hata */
function FormField({
  label,
  htmlFor,
  zorunluMu = false,
  hata,
  aciklama,
  children,
  className,
}: Props) {
  const hataId = htmlFor ? `${htmlFor}-hata` : undefined
  const aciklamaId = htmlFor ? `${htmlFor}-aciklama` : undefined

  return (
    <div className={sinifBirlestir('ax-field', className)}>
      <label className="ax-field__label" htmlFor={htmlFor}>
        {label}
        {zorunluMu && (
          <span className="ax-field__required" aria-hidden>
            *
          </span>
        )}
      </label>
      {children}
      {aciklama && !hata && (
        <p className="ax-field__hint" id={aciklamaId}>
          {aciklama}
        </p>
      )}
      {hata && (
        <p className="ax-field__error" id={hataId} role="alert">
          {hata}
        </p>
      )}
    </div>
  )
}

export default FormField
