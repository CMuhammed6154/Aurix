import { Input, Select } from '../ui'
import type { SelectOption } from '../ui'
import { CARI_TIPLERI } from '../../models/Cari'
import type { CariDurumFiltresi, CariTipFiltresi } from '../../hooks/useCariler'

type Props = {
  arama: string
  tipFiltresi: CariTipFiltresi
  durumFiltresi: CariDurumFiltresi
  onArama: (v: string) => void
  onTip: (v: CariTipFiltresi) => void
  onDurum: (v: CariDurumFiltresi) => void
}

const tipSecenekleri: SelectOption[] = [
  { value: '', label: 'Tüm tipler' },
  ...CARI_TIPLERI.map((t) => ({ value: t.deger, label: t.etiket })),
]

const durumSecenekleri: SelectOption[] = [
  { value: 'aktif', label: 'Aktif' },
  { value: 'pasif', label: 'Pasif' },
  { value: 'tumu', label: 'Tümü' },
]

function CariFiltre({
  arama,
  tipFiltresi,
  durumFiltresi,
  onArama,
  onTip,
  onDurum,
}: Props) {
  return (
    <div className="ax-filtre-satir ax-cari-filtre">
      <Input
        className="ax-cari-filtre__arama"
        placeholder="Cari no, ad, firma, vergi no, telefon…"
        value={arama}
        onChange={(e) => onArama(e.target.value)}
        aria-label="Cari ara"
      />
      <Select
        options={tipSecenekleri}
        value={tipFiltresi}
        onChange={(e) => onTip(e.target.value as CariTipFiltresi)}
        aria-label="Cari tipi"
      />
      <Select
        options={durumSecenekleri}
        value={durumFiltresi}
        onChange={(e) => onDurum(e.target.value as CariDurumFiltresi)}
        aria-label="Durum"
      />
    </div>
  )
}

export default CariFiltre
