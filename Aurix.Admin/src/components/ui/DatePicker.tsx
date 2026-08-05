import { forwardRef, type InputHTMLAttributes } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = Omit<InputHTMLAttributes<HTMLInputElement>, 'type'> & {
  hataMi?: boolean
}

/**
 * Standart tarih alanı.
 * Değer: `yyyy-MM-dd` (HTML date). Görüntüleme tarayıcıda `tr-TR` diline göre.
 */
const DatePicker = forwardRef<HTMLInputElement, Props>(function DatePicker(
  { hataMi = false, className, lang = 'tr-TR', ...rest },
  ref,
) {
  return (
    <div
      className={sinifBirlestir(
        'ax-datepicker-wrap',
        hataMi && 'ax-datepicker-wrap--error',
        rest.disabled && 'ax-datepicker-wrap--disabled',
      )}
    >
      <input
        ref={ref}
        type="date"
        lang={lang}
        className={sinifBirlestir(
          'ax-datepicker',
          hataMi && 'ax-datepicker--error',
          className,
        )}
        {...rest}
      />
    </div>
  )
})

export default DatePicker
