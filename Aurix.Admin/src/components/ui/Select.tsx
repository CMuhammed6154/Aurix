import {
  forwardRef,
  useEffect,
  useId,
  useMemo,
  useRef,
  useState,
  type ChangeEvent,
  type SelectHTMLAttributes,
} from 'react'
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
  /** Açılır listede arama kutusu (combobox) */
  aranabilirMi?: boolean
}

function sentetikDegistir(
  onChange: Props['onChange'],
  value: string,
  name?: string,
) {
  if (!onChange) return
  const event = {
    target: { value, name: name ?? '' },
    currentTarget: { value, name: name ?? '' },
  } as ChangeEvent<HTMLSelectElement>
  onChange(event)
}

const Select = forwardRef<HTMLSelectElement, Props>(function Select(
  {
    options,
    placeholder,
    hataMi = false,
    className,
    children,
    aranabilirMi = false,
    value,
    defaultValue,
    onChange,
    disabled,
    name,
    id,
    required,
    ...rest
  },
  ref,
) {
  if (!aranabilirMi) {
    return (
      <select
        ref={ref}
        id={id}
        name={name}
        value={value}
        defaultValue={defaultValue}
        onChange={onChange}
        disabled={disabled}
        required={required}
        className={sinifBirlestir('ax-select', hataMi && 'ax-select--error', className)}
        {...rest}
      >
        {placeholder !== undefined && (
          <option value="" disabled={required}>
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
  }

  return (
    <AranabilirSelect
      options={options ?? []}
      placeholder={placeholder}
      hataMi={hataMi}
      className={className}
      value={value !== undefined ? String(value) : undefined}
      defaultValue={defaultValue !== undefined ? String(defaultValue) : undefined}
      onChange={onChange}
      disabled={disabled}
      name={name}
      id={id}
      required={required}
    />
  )
})

type AramaProps = {
  options: SelectOption[]
  placeholder?: string
  hataMi?: boolean
  className?: string
  value?: string
  defaultValue?: string
  onChange?: Props['onChange']
  disabled?: boolean
  name?: string
  id?: string
  required?: boolean
}

function AranabilirSelect({
  options,
  placeholder = 'Seçin…',
  hataMi = false,
  className,
  value: kontrolDeger,
  defaultValue = '',
  onChange,
  disabled = false,
  name,
  id,
  required,
}: AramaProps) {
  const [icDeger, setIcDeger] = useState(defaultValue)
  const deger = kontrolDeger !== undefined ? kontrolDeger : icDeger
  const [acik, setAcik] = useState(false)
  const [arama, setArama] = useState('')
  const kokRef = useRef<HTMLDivElement>(null)
  const listeId = useId()

  const secili = options.find((o) => o.value === deger)
  const filtrelenmis = useMemo(() => {
    const q = arama.trim().toLocaleLowerCase('tr-TR')
    if (!q) return options
    return options.filter((o) =>
      o.label.toLocaleLowerCase('tr-TR').includes(q),
    )
  }, [arama, options])

  useEffect(() => {
    if (!acik) return

    function disari(e: MouseEvent) {
      if (kokRef.current && !kokRef.current.contains(e.target as Node)) {
        setAcik(false)
        setArama('')
      }
    }

    function klavye(e: KeyboardEvent) {
      if (e.key === 'Escape') {
        setAcik(false)
        setArama('')
      }
    }

    document.addEventListener('mousedown', disari)
    document.addEventListener('keydown', klavye)
    return () => {
      document.removeEventListener('mousedown', disari)
      document.removeEventListener('keydown', klavye)
    }
  }, [acik])

  function sec(opt: SelectOption) {
    if (opt.disabled) return
    if (kontrolDeger === undefined) setIcDeger(opt.value)
    sentetikDegistir(onChange, opt.value, name)
    setAcik(false)
    setArama('')
  }

  return (
    <div
      className={sinifBirlestir('ax-select-arama', className)}
      ref={kokRef}
    >
      <button
        type="button"
        id={id}
        disabled={disabled}
        aria-haspopup="listbox"
        aria-expanded={acik}
        aria-controls={listeId}
        aria-required={required || undefined}
        aria-invalid={hataMi || undefined}
        className={sinifBirlestir(
          'ax-select ax-select-arama__tetik',
          hataMi && 'ax-select--error',
          acik && 'ax-select-arama__tetik--acik',
        )}
        onClick={() => {
          if (disabled) return
          setAcik((v) => !v)
        }}
      >
        <span
          className={sinifBirlestir(
            'ax-select-arama__deger',
            !secili && 'ax-select-arama__deger--placeholder',
          )}
        >
          {secili?.label ?? placeholder}
        </span>
      </button>

      {/* Form gönderimi için gizli native alan */}
      <input type="hidden" name={name} value={deger} required={required} />

      {acik && (
        <div className="ax-select-arama__panel" role="listbox" id={listeId}>
          <input
            type="search"
            className="ax-input ax-select-arama__input"
            placeholder="Ara…"
            value={arama}
            autoFocus
            aria-label="Seçenek ara"
            onChange={(e) => setArama(e.target.value)}
            onClick={(e) => e.stopPropagation()}
          />
          <div className="ax-select-arama__liste">
            {filtrelenmis.length === 0 ? (
              <p className="ax-select-arama__bos">Sonuç bulunamadı</p>
            ) : (
              filtrelenmis.map((opt) => (
                <button
                  key={opt.value}
                  type="button"
                  role="option"
                  aria-selected={opt.value === deger}
                  disabled={opt.disabled}
                  className={sinifBirlestir(
                    'ax-select-arama__oge',
                    opt.value === deger && 'ax-select-arama__oge--secili',
                  )}
                  onClick={() => sec(opt)}
                >
                  {opt.label}
                </button>
              ))
            )}
          </div>
        </div>
      )}
    </div>
  )
}

export default Select
