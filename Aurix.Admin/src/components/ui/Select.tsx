import {
  forwardRef,
  useEffect,
  useId,
  useLayoutEffect,
  useMemo,
  useRef,
  useState,
  type ChangeEvent,
  type CSSProperties,
  type SelectHTMLAttributes,
} from 'react'
import { createPortal } from 'react-dom'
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
  const [panelStil, setPanelStil] = useState<CSSProperties>({
    visibility: 'hidden',
    top: 0,
    left: 0,
    width: 200,
  })
  const kokRef = useRef<HTMLDivElement>(null)
  const panelRef = useRef<HTMLDivElement>(null)
  const listeId = useId()

  const secili = options.find((o) => o.value === deger)
  const filtrelenmis = useMemo(() => {
    const q = arama.trim().toLocaleLowerCase('tr-TR')
    if (!q) return options
    return options.filter((o) =>
      o.label.toLocaleLowerCase('tr-TR').includes(q),
    )
  }, [arama, options])

  function konumHesapla() {
    const tetik = kokRef.current
    if (!tetik) return
    const rect = tetik.getBoundingClientRect()
    const panelYukseklik = panelRef.current?.offsetHeight ?? 260
    const asagiBosluk = window.innerHeight - rect.bottom
    const yukariMi = asagiBosluk < panelYukseklik + 8 && rect.top > asagiBosluk
    const top = yukariMi
      ? Math.max(8, rect.top - panelYukseklik - 4)
      : Math.min(window.innerHeight - 8, rect.bottom + 4)
    const width = Math.max(rect.width, 180)
    let left = rect.left
    left = Math.min(Math.max(8, left), window.innerWidth - width - 8)
    setPanelStil({
      visibility: 'visible',
      top,
      left,
      width,
    })
  }

  useLayoutEffect(() => {
    if (!acik) {
      setPanelStil({ visibility: 'hidden', top: 0, left: 0, width: 200 })
      return
    }
    konumHesapla()
  }, [acik, filtrelenmis.length])

  useEffect(() => {
    if (!acik) return

    function disari(e: MouseEvent) {
      const hedef = e.target as Node
      if (kokRef.current?.contains(hedef) || panelRef.current?.contains(hedef)) {
        return
      }
      setAcik(false)
      setArama('')
    }

    function klavye(e: KeyboardEvent) {
      if (e.key === 'Escape') {
        setAcik(false)
        setArama('')
      }
    }

    function yenile() {
      konumHesapla()
    }

    document.addEventListener('mousedown', disari)
    document.addEventListener('keydown', klavye)
    window.addEventListener('resize', yenile)
    window.addEventListener('scroll', yenile, true)
    return () => {
      document.removeEventListener('mousedown', disari)
      document.removeEventListener('keydown', klavye)
      window.removeEventListener('resize', yenile)
      window.removeEventListener('scroll', yenile, true)
    }
  }, [acik])

  function sec(opt: SelectOption) {
    if (opt.disabled) return
    if (kontrolDeger === undefined) setIcDeger(opt.value)
    sentetikDegistir(onChange, opt.value, name)
    setAcik(false)
    setArama('')
  }

  const panel =
    acik &&
    createPortal(
      <div
        ref={panelRef}
        className="ax-select-arama__panel ax-select-arama__panel--portal"
        role="listbox"
        id={listeId}
        style={panelStil}
      >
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
                key={opt.value || '__bos'}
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
      </div>,
      document.body,
    )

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

      <input type="hidden" name={name} value={deger} required={required} />
      {panel}
    </div>
  )
}

export default Select
