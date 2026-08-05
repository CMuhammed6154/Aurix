import { forwardRef, type InputHTMLAttributes, type ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

/** Desteklenen input türleri (native type ile geçer) */
export type InputType =
  | 'text'
  | 'number'
  | 'email'
  | 'password'
  | 'search'
  | 'tel'
  | 'url'
  | 'time'
  | 'date'

type Props = InputHTMLAttributes<HTMLInputElement> & {
  hataMi?: boolean
  ikonSol?: ReactNode
  ikonSag?: ReactNode
}

const Input = forwardRef<HTMLInputElement, Props>(function Input(
  { hataMi = false, className, ikonSol, ikonSag, type = 'text', ...rest },
  ref,
) {
  const input = (
    <input
      ref={ref}
      type={type}
      className={sinifBirlestir(
        'ax-input',
        hataMi && 'ax-input--error',
        Boolean(ikonSol) && 'ax-input--ikon-sol',
        Boolean(ikonSag) && 'ax-input--ikon-sag',
        className,
      )}
      {...rest}
    />
  )

  if (!ikonSol && !ikonSag) {
    return input
  }

  return (
    <div
      className={sinifBirlestir(
        'ax-input-wrap',
        hataMi && 'ax-input-wrap--error',
        rest.disabled && 'ax-input-wrap--disabled',
      )}
    >
      {ikonSol && (
        <span className="ax-input-wrap__ikon ax-input-wrap__ikon--sol" aria-hidden>
          {ikonSol}
        </span>
      )}
      {input}
      {ikonSag && (
        <span className="ax-input-wrap__ikon ax-input-wrap__ikon--sag" aria-hidden>
          {ikonSag}
        </span>
      )}
    </div>
  )
})

export default Input
