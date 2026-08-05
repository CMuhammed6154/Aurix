import {
  useEffect,
  useId,
  useRef,
  useState,
  type ReactNode,
} from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

export type DropdownItem = {
  id: string
  label: string
  onClick?: () => void
  dangerMi?: boolean
  ayiriciMi?: boolean
  disabledMi?: boolean
}

type Props = {
  /** Tetikleyici içeriği (varsayılan: ⋯) */
  tetikleyici?: ReactNode
  ogeler: DropdownItem[]
  hizalama?: 'left' | 'right'
  className?: string
  ariaLabel?: string
  /** Sessiz ikon tetikleyici — tablo satır işlemleri için */
  ikonMu?: boolean
}

function Dropdown({
  tetikleyici = '⋯',
  ogeler,
  hizalama = 'right',
  className,
  ariaLabel = 'Menü',
  ikonMu = false,
}: Props) {
  const [acik, setAcik] = useState(false)
  const kokRef = useRef<HTMLDivElement>(null)
  const menuId = useId()

  useEffect(() => {
    if (!acik) return

    function disariTikla(e: MouseEvent) {
      if (kokRef.current && !kokRef.current.contains(e.target as Node)) {
        setAcik(false)
      }
    }

    function klavye(e: KeyboardEvent) {
      if (e.key === 'Escape') setAcik(false)
    }

    document.addEventListener('mousedown', disariTikla)
    document.addEventListener('keydown', klavye)
    return () => {
      document.removeEventListener('mousedown', disariTikla)
      document.removeEventListener('keydown', klavye)
    }
  }, [acik])

  return (
    <div className={sinifBirlestir('ax-dropdown', className)} ref={kokRef}>
      <button
        type="button"
        className={sinifBirlestir(
          ikonMu ? 'ax-dropdown__tetik' : 'ax-btn ax-btn--secondary ax-btn--sm',
          acik && ikonMu && 'ax-dropdown__tetik--acik',
        )}
        aria-haspopup="menu"
        aria-expanded={acik}
        aria-controls={menuId}
        aria-label={ariaLabel}
        onClick={() => setAcik((v) => !v)}
      >
        {tetikleyici}
      </button>
      {acik && (
        <div
          id={menuId}
          className={sinifBirlestir(
            'ax-dropdown__menu',
            hizalama === 'left' && 'ax-dropdown__menu--left',
          )}
          role="menu"
        >
          {ogeler.map((oge) =>
            oge.ayiriciMi ? (
              <div key={oge.id} className="ax-dropdown__sep" role="separator" />
            ) : (
              <button
                key={oge.id}
                type="button"
                role="menuitem"
                className={sinifBirlestir(
                  'ax-dropdown__item',
                  oge.dangerMi && 'ax-dropdown__item--danger',
                )}
                disabled={oge.disabledMi}
                onClick={() => {
                  oge.onClick?.()
                  setAcik(false)
                }}
              >
                {oge.label}
              </button>
            ),
          )}
        </div>
      )}
    </div>
  )
}

export default Dropdown
