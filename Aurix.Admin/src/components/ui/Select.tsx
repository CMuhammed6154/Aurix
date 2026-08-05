import { forwardRef, type SelectHTMLAttributes } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

export type SelectOption = {
  value: string
  label: string
  disabled?: boolean
}

type Props = SelectHTMLAttributes<HTMLSelectElement> & {
  options?: SelectOption[]
  placeholder?: string
  hataMi?: boolean
}

const Select = forwardRef<HTMLSelectElement, Props>(function Select(
  { options, placeholder, hataMi = false, className, children, ...rest },
  ref,
) {
  return (
    <select
      ref={ref}
      className={sinifBirlestir('ax-select', hataMi && 'ax-select--error', className)}
      {...rest}
    >
      {placeholder !== undefined && (
        <option value="" disabled={rest.required}>
          {placeholder}
        </option>
      )}
      {options?.map((opt) => (
        <option key={opt.value} value={opt.value} disabled={opt.disabled}>
          {opt.label}
        </option>
      ))}
      {children}
    </select>
  )
})

export default Select
