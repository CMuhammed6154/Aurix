import { forwardRef, type InputHTMLAttributes } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = InputHTMLAttributes<HTMLInputElement> & {
  hataMi?: boolean
}

const Input = forwardRef<HTMLInputElement, Props>(function Input(
  { hataMi = false, className, ...rest },
  ref,
) {
  return (
    <input
      ref={ref}
      className={sinifBirlestir('ax-input', hataMi && 'ax-input--error', className)}
      {...rest}
    />
  )
})

export default Input
