import { forwardRef, type InputHTMLAttributes } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = Omit<InputHTMLAttributes<HTMLInputElement>, 'type'> & {
  hataMi?: boolean
}

const DatePicker = forwardRef<HTMLInputElement, Props>(function DatePicker(
  { hataMi = false, className, ...rest },
  ref,
) {
  return (
    <input
      ref={ref}
      type="date"
      className={sinifBirlestir(
        'ax-datepicker',
        hataMi && 'ax-datepicker--error',
        className,
      )}
      {...rest}
    />
  )
})

export default DatePicker
