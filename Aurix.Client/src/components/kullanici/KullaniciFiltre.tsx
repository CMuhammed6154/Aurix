import { Input, Select } from '../ui'
import type { DurumFiltresi } from '../../hooks/useKullanicilar'

type Props = {
  arama: string
  durumFiltresi: DurumFiltresi
  onArama: (v: string) => void
  onDurumFiltresi: (v: DurumFiltresi) => void
}

function KullaniciFiltre({ arama, durumFiltresi, onArama, onDurumFiltresi }: Props) {
  return (
    <div className="ax-filtre-satir">
      <Input
        type="search"
        placeholder="Ad, e-posta, rol veya şube ara…"
        value={arama}
        onChange={(e) => onArama(e.target.value)}
        aria-label="Kullanıcı ara"
      />
      <Select
        value={durumFiltresi}
        onChange={(e) => onDurumFiltresi(e.target.value as DurumFiltresi)}
        aria-label="Durum filtresi"
        options={[
          { value: 'tumu', label: 'Tüm durumlar' },
          { value: 'aktif', label: 'Aktif' },
          { value: 'pasif', label: 'Pasif' },
        ]}
      />
    </div>
  )
}

export default KullaniciFiltre
