import type { ReactNode } from 'react'
import Modal from './Modal'

type Props = {
  acik: boolean
  onKapat: () => void
  baslik: string
  children: ReactNode
  aksiyonlar?: ReactNode
  boyut?: 'sm' | 'md' | 'lg'
  kapatmaEngelliMi?: boolean
}

function Dialog({
  acik,
  onKapat,
  baslik,
  children,
  aksiyonlar,
  boyut = 'md',
  kapatmaEngelliMi = false,
}: Props) {
  return (
    <Modal
      acik={acik}
      onKapat={onKapat}
      boyut={boyut}
      kapatmaEngelliMi={kapatmaEngelliMi}
    >
      <div className="ax-dialog__header">
        <h2 className="ax-dialog__title">{baslik}</h2>
        {!kapatmaEngelliMi && (
          <button
            type="button"
            className="ax-dialog__close"
            aria-label="Kapat"
            onClick={onKapat}
          >
            ×
          </button>
        )}
      </div>
      <div className="ax-dialog__body">{children}</div>
      {aksiyonlar && <div className="ax-dialog__footer">{aksiyonlar}</div>}
    </Modal>
  )
}

export default Dialog
