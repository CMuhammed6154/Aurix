import { Dialog, FormField, Select } from '../ui'
import type { Firma } from '../../models/Firma'

type Props = {
  acik: boolean
  islemde: boolean
  firmalar: Firma[]
  secilenFirmaId: string
  onSecilenFirmaId: (v: string) => void
  onKapat: () => void
  onKaydet: () => void
}

function YedekAlDialog({
  acik,
  islemde,
  firmalar,
  secilenFirmaId,
  onSecilenFirmaId,
  onKapat,
  onKaydet,
}: Props) {
  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik="Yedek Al"
      kaydediliyorMu={islemde}
      kaydetMetin={islemde ? 'Alınıyor…' : 'Yedek Al'}
      onKaydet={onKaydet}
    >
      <FormField label="Hedef" htmlFor="yedek-hedef">
        <Select
          id="yedek-hedef"
          value={secilenFirmaId}
          onChange={(e) => onSecilenFirmaId(e.target.value)}
          placeholder="Merkez veritabanı"
          aranabilirMi
          options={[
            { value: '', label: 'Merkez (aurix_merkez)' },
            ...firmalar.map((f) => ({
              value: String(f.Id),
              label: f.FirmaAdi,
            })),
          ]}
        />
      </FormField>
    </Dialog>
  )
}

export default YedekAlDialog
