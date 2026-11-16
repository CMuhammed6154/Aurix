import {
  useEffect,
  useId,
  useLayoutEffect,
  useRef,
  useState,
  type CSSProperties,
  type ReactNode,
} from 'react'
import { createPortal } from 'react-dom'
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
  /** Tetikleyiciye varsayılan buton stilini ekleme — tetikleyici kendi görünümünü getirir */
  hamMi?: boolean
  /** Menü yönü tercihi: auto (varsayılan), up, down — yer yoksa tersine döner */
  yon?: 'auto' | 'up' | 'down'
}

function Dropdown({
  tetikleyici = '⋯',
  ogeler,
  hizalama = 'right',
  className,
  ariaLabel = 'Menü',
  ikonMu = false,
  hamMi = false,
  yon = 'auto',
}: Props) {
  const [acik, setAcik] = useState(false)
  const [menuStil, setMenuStil] = useState<CSSProperties>({
    visibility: 'hidden',
    top: 0,
    left: 0,
  })
  const kokRef = useRef<HTMLDivElement>(null)
  const menuRef = useRef<HTMLDivElement>(null)
  const menuId = useId()

  function konumHesapla() {
    const tetik = kokRef.current
    const menu = menuRef.current
    if (!tetik || !menu) return

    const rect = tetik.getBoundingClientRect()
    const menuYukseklik = menu.offsetHeight
    const menuGenislik = menu.offsetWidth
    const asagiBosluk = window.innerHeight - rect.bottom
    const yukariBosluk = rect.top
    const gap = 4

    let yukariMi = false
    if (yon === 'up') {
      yukariMi = yukariBosluk >= menuYukseklik + gap || yukariBosluk > asagiBosluk
    } else if (yon === 'down') {
      yukariMi = false
    } else {
      yukariMi = asagiBosluk < menuYukseklik + gap && yukariBosluk > asagiBosluk
    }

    let top = yukariMi ? rect.top - menuYukseklik - gap : rect.bottom + gap
    top = Math.min(
      Math.max(8, top),
      Math.max(8, window.innerHeight - menuYukseklik - 8),
    )

    let left = hizalama === 'left' ? rect.left : rect.right - menuGenislik
    left = Math.min(
      Math.max(8, left),
      Math.max(8, window.innerWidth - menuGenislik - 8),
    )

    setMenuStil({
      visibility: 'visible',
      top,
      left,
      minWidth: Math.max(rect.width, 160),
    })
  }

  useLayoutEffect(() => {
    if (!acik) {
      setMenuStil({ visibility: 'hidden', top: 0, left: 0 })
      return
    }
    konumHesapla()
  }, [acik, hizalama, yon, ogeler.length])

  useEffect(() => {
    if (!acik) return

    function disariTikla(e: MouseEvent) {
      const hedef = e.target as Node
      if (kokRef.current?.contains(hedef) || menuRef.current?.contains(hedef)) {
        return
      }
      setAcik(false)
    }

    function klavye(e: KeyboardEvent) {
      if (e.key === 'Escape') setAcik(false)
    }

    function yenile() {
      konumHesapla()
    }

    document.addEventListener('mousedown', disariTikla)
    document.addEventListener('keydown', klavye)
    window.addEventListener('resize', yenile)
    window.addEventListener('scroll', yenile, true)
    return () => {
      document.removeEventListener('mousedown', disariTikla)
      document.removeEventListener('keydown', klavye)
      window.removeEventListener('resize', yenile)
      window.removeEventListener('scroll', yenile, true)
    }
  }, [acik, hizalama, yon])

  return (
    <div className={sinifBirlestir('ax-dropdown', className)} ref={kokRef}>
      <button
        type="button"
        className={sinifBirlestir(
          hamMi ? 'ax-dropdown__tetik-ham' : ikonMu ? 'ax-dropdown__tetik' : 'ax-btn ax-btn--secondary ax-btn--sm',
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
      {acik &&
        createPortal(
          <div
            id={menuId}
            ref={menuRef}
            className="ax-dropdown__menu ax-dropdown__menu--portal"
            role="menu"
            style={menuStil}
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
          </div>,
          document.body,
        )}
    </div>
  )
}

export default Dropdown
