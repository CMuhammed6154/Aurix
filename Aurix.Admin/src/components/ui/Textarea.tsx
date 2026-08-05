import { forwardRef, type TextareaHTMLAttributes } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = TextareaHTMLAttributes<HTMLTextAreaElement> & {
  hataMi?: boolean
}

const Textarea = forwardRef<HTMLTextAreaElement, Props>(function Textarea(
  { hataMi = false, className, rows = 4, ...rest },
  ref,
) {
  return (
    <textarea
      ref={ref}
      rows={rows}
      className={sinifBirlestir('ax-textarea', hataMi && 'ax-textarea--error', className)}
      {...rest}
    />
  )
})

export default Textarea
