import { AramaKutusu, Select } from '../ui'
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
      <AramaKutusu
        placeholder="Ad, e-posta, rol veya şube ara…"
        value={arama}
        onChange={onArama}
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
