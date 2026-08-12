import { DatePicker, Input, Select } from '../ui'
import type { SelectOption } from '../ui'
import type { CariListe } from '../../models/Cari'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import { SATIS_DURUMLARI } from '../../models/Satis'

type Props = {
  arama: string
  cariFiltresi: number | ''
  subeFiltresi: number | ''
  durumFiltresi: string
  baslangicTarihi: string
  bitisTarihi: string
  subeler: FirmaSubeOzet[]
  cariler: CariListe[]
  onArama: (v: string) => void
  onCari: (v: number | '') => void
  onSube: (v: number | '') => void
  onDurum: (v: string) => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
}

function SatisFiltre({
  arama,
  cariFiltresi,
  subeFiltresi,
  durumFiltresi,
  baslangicTarihi,
  bitisTarihi,
  subeler,
  cariler,
  onArama,
  onCari,
  onSube,
  onDurum,
  onBaslangic,
  onBitis,
}: Props) {
  const durumSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm durumlar' },
    ...SATIS_DURUMLARI.map((d) => ({ value: d.deger, label: d.etiket })),
  ]
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm şubeler' },
    ...subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]
  const cariSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm cariler' },
    ...cariler.map((c) => ({
      value: String(c.Id),
      label: `${c.CariNo} — ${c.GorunenAd}`,
    })),
  ]

  return (
    <div className="ax-filtre-satir ax-satis-filtre">
      <Input
        className="ax-satis-filtre__arama"
        placeholder="Satış no, cari…"
        value={arama}
        onChange={(e) => onArama(e.target.value)}
        aria-label="Satış ara"
      />
      <Select
        options={cariSecenekleri}
        value={cariFiltresi === '' ? '' : String(cariFiltresi)}
        onChange={(e) => onCari(e.target.value ? Number(e.target.value) : '')}
        aria-label="Cari"
      />
      <Select
        options={subeSecenekleri}
        value={subeFiltresi === '' ? '' : String(subeFiltresi)}
        onChange={(e) => onSube(e.target.value ? Number(e.target.value) : '')}
        aria-label="Şube"
      />
      <Select
        options={durumSecenekleri}
        value={durumFiltresi}
        onChange={(e) => onDurum(e.target.value)}
        aria-label="Durum"
      />
      <DatePicker
        value={baslangicTarihi}
        onChange={(e) => onBaslangic(e.target.value)}
        aria-label="Başlangıç"
      />
      <DatePicker
        value={bitisTarihi}
        onChange={(e) => onBitis(e.target.value)}
        aria-label="Bitiş"
      />
    </div>
  )
}

export default SatisFiltre
