import { Input, Select } from '../ui'
import type { DurumFiltresi } from './firmaYardimci'

type Props = {
  arama: string
  durumFiltresi: DurumFiltresi
  onArama: (deger: string) => void
  onDurum: (deger: DurumFiltresi) => void
}

function FirmaFiltrePaneli({ arama, durumFiltresi, onArama, onDurum }: Props) {
  return (
    <div className="ax-filtre-satir">
      <Input
        type="search"
        placeholder="Firma, alt alan veya veritabanı ara…"
        value={arama}
        onChange={(e) => onArama(e.target.value)}
        aria-label="Firma Ara"
      />
      <Select
        value={durumFiltresi}
        onChange={(e) => onDurum(e.target.value as DurumFiltresi)}
        aria-label="Durum filtresi"
        options={[
          { value: 'tumu', label: 'Tümü' },
          { value: 'aktif', label: 'Aktif' },
          { value: 'pasif', label: 'Pasif' },
        ]}
      />
    </div>
  )
}

export default FirmaFiltrePaneli
