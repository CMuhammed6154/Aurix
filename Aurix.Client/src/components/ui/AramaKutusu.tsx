import type { InputHTMLAttributes } from 'react'
import Input from './Input'
import { IkonArama, IkonTemizle } from './Ikonlar'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = Omit<InputHTMLAttributes<HTMLInputElement>, 'value' | 'onChange' | 'type'> & {
  value: string
  onChange: (deger: string) => void
}

function AramaKutusu({ value, onChange, className, placeholder = 'Ara…', ...rest }: Props) {
  return (
    <div className={sinifBirlestir('ax-arama-kutusu', className)}>
      <span className="ax-arama-kutusu__ikon">
        <IkonArama />
      </span>
      <Input
        className="ax-arama-kutusu__input"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder={placeholder}
        {...rest}
      />
      {value ? (
        <button
          type="button"
          className="ax-arama-kutusu__temizle"
          onClick={() => onChange('')}
          aria-label="Aramayı temizle"
        >
          <IkonTemizle size={13} />
        </button>
      ) : null}
    </div>
  )
}

export default AramaKutusu
