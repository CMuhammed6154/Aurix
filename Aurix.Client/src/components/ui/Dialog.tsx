import type { ReactNode } from 'react'
import Button from './Button'
import Modal from './Modal'

type Props = {
  acik: boolean
  onKapat: () => void
  baslik: string
  children: ReactNode
  /** Özel footer içeriği (öncelikli) */
  aksiyonlar?: ReactNode
  boyut?: 'sm' | 'md' | 'lg'
  kapatmaEngelliMi?: boolean
  /** Standart İptal + Kaydet footer */
  onKaydet?: () => void
  kaydetMetin?: string
  iptalMetin?: string
  kaydediliyorMu?: boolean
  kaydetDisabledMi?: boolean
  /** Kaydet butonu danger stili */
  tehlikeMi?: boolean
}

function Dialog({
  acik,
  onKapat,
  baslik,
  children,
  aksiyonlar,
  boyut = 'md',
  kapatmaEngelliMi = false,
  onKaydet,
  kaydetMetin = 'Kaydet',
  iptalMetin = 'İptal',
  kaydediliyorMu = false,
  kaydetDisabledMi = false,
  tehlikeMi = false,
}: Props) {
  const standartAksiyon =
    onKaydet !== undefined ? (
      <>
        <Button variant="secondary" onClick={onKapat} disabled={kaydediliyorMu}>
          {iptalMetin}
        </Button>
        <Button
          variant={tehlikeMi ? 'danger' : 'primary'}
          loading={kaydediliyorMu}
          disabled={kaydetDisabledMi}
          onClick={onKaydet}
        >
          {kaydetMetin}
        </Button>
      </>
    ) : null

  const footer = aksiyonlar ?? standartAksiyon

  return (
    <Modal
      acik={acik}
      onKapat={onKapat}
      boyut={boyut}
      kapatmaEngelliMi={kapatmaEngelliMi || kaydediliyorMu}
    >
      <div className="ax-dialog__header">
        <h2 className="ax-dialog__title">{baslik}</h2>
        {!kapatmaEngelliMi && !kaydediliyorMu && (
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
      {footer && <div className="ax-dialog__footer">{footer}</div>}
    </Modal>
  )
}

export default Dialog
