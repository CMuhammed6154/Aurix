import type { ReactNode } from 'react'
import Dialog from './Dialog'

type Props = {
  acik: boolean
  onKapat: () => void
  onOnayla: () => void
  baslik: string
  aciklama?: ReactNode
  onayMetin?: string
  iptalMetin?: string
  /** Tehlikeli işlem (silme, pasife alma) — kırmızı onay */
  tehlikeMi?: boolean
  yukleniyorMu?: boolean
  boyut?: 'sm' | 'md' | 'lg'
}

/**
 * Silme ve kritik işlemler için onay diyaloğu.
 * Örnek: firma pasif, kullanıcı silme.
 */
function ConfirmDialog({
  acik,
  onKapat,
  onOnayla,
  baslik,
  aciklama,
  onayMetin = 'Onayla',
  iptalMetin = 'İptal',
  tehlikeMi = true,
  yukleniyorMu = false,
  boyut = 'sm',
}: Props) {
  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik={baslik}
      boyut={boyut}
      onKaydet={onOnayla}
      kaydetMetin={onayMetin}
      iptalMetin={iptalMetin}
      kaydediliyorMu={yukleniyorMu}
      tehlikeMi={tehlikeMi}
    >
      {aciklama && <div className="ax-confirm__aciklama">{aciklama}</div>}
    </Dialog>
  )
}

export default ConfirmDialog
