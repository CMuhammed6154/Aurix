import { useEffect, type ReactNode } from 'react'
import { createPortal } from 'react-dom'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = {
  acik: boolean
  onKapat: () => void
  children: ReactNode
  boyut?: 'sm' | 'md' | 'lg'
  className?: string
  kapatmaEngelliMi?: boolean
}

function Modal({
  acik,
  onKapat,
  children,
  boyut = 'md',
  className,
  kapatmaEngelliMi = false,
}: Props) {
  useEffect(() => {
    if (!acik) return

    function klavye(e: KeyboardEvent) {
      if (e.key === 'Escape' && !kapatmaEngelliMi) {
        onKapat()
      }
    }

    document.addEventListener('keydown', klavye)
    const onceki = document.body.style.overflow
    document.body.style.overflow = 'hidden'

    return () => {
      document.removeEventListener('keydown', klavye)
      document.body.style.overflow = onceki
    }
  }, [acik, kapatmaEngelliMi, onKapat])

  if (!acik || typeof document === 'undefined') {
    return null
  }

  return createPortal(
    <div
      className="ax-modal-overlay"
      role="presentation"
      onClick={() => {
        if (!kapatmaEngelliMi) onKapat()
      }}
    >
      <div
        className={sinifBirlestir(
          'ax-modal',
          boyut === 'sm' && 'ax-modal--sm',
          boyut === 'lg' && 'ax-modal--lg',
          className,
        )}
        role="dialog"
        aria-modal="true"
        onClick={(e) => e.stopPropagation()}
      >
        {children}
      </div>
    </div>,
    document.body,
  )
}

export default Modal
