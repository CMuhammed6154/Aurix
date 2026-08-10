import { DatePicker, Input, Select } from '../ui'
import type { SelectOption } from '../ui'
import { TAMIR_DURUMLARI } from '../../models/Tamir'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'

type Props = {
  arama: string
  durumFiltresi: string
  subeFiltresi: number | ''
  kabulBaslangic: string
  kabulBitis: string
  subeler: FirmaSubeOzet[]
  onArama: (v: string) => void
  onDurum: (v: string) => void
  onSube: (v: number | '') => void
  onKabulBaslangic: (v: string) => void
  onKabulBitis: (v: string) => void
}

function TamirFiltre({
  arama,
  durumFiltresi,
  subeFiltresi,
  kabulBaslangic,
  kabulBitis,
  subeler,
  onArama,
  onDurum,
  onSube,
  onKabulBaslangic,
  onKabulBitis,
}: Props) {
  const durumSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm durumlar' },
    ...TAMIR_DURUMLARI.map((d) => ({ value: d.deger, label: d.etiket })),
  ]
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm şubeler' },
    ...subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]

  return (
    <div className="ax-filtre-satir ax-tamir-filtre">
      <Input
        className="ax-tamir-filtre__arama"
        placeholder="Tamir no, müşteri, ürün…"
        value={arama}
        onChange={(e) => onArama(e.target.value)}
        aria-label="Tamir ara"
      />
      <Select
        options={durumSecenekleri}
        value={durumFiltresi}
        onChange={(e) => onDurum(e.target.value)}
        aria-label="Durum"
      />
      <Select
        options={subeSecenekleri}
        value={subeFiltresi === '' ? '' : String(subeFiltresi)}
        onChange={(e) => onSube(e.target.value ? Number(e.target.value) : '')}
        aria-label="Şube"
      />
      <DatePicker
        value={kabulBaslangic}
        onChange={(e) => onKabulBaslangic(e.target.value)}
        aria-label="Kabul başlangıç"
      />
      <DatePicker
        value={kabulBitis}
        onChange={(e) => onKabulBitis(e.target.value)}
        aria-label="Kabul bitiş"
      />
    </div>
  )
}

export default TamirFiltre
