import type { ReactNode } from 'react'
import type { SelectOption } from '../../components/ui'
import { Button, DatePicker, FormField, Select } from '../../components/ui'

export const RAPOR_DONEMLERI: SelectOption[] = [
  { value: 'Bugun', label: 'Bugün' },
  { value: 'Dun', label: 'Dün' },
  { value: 'BuHafta', label: 'Bu hafta' },
  { value: 'BuAy', label: 'Bu ay' },
  { value: 'GecenAy', label: 'Geçen ay' },
  { value: 'Ozel', label: 'Özel tarih aralığı' },
]

type SubeOpt = { SubeId: number; SubeAdi: string }

type Props = {
  donem: string
  baslangicTarihi: string
  bitisTarihi: string
  subeId: number | ''
  subeler: SubeOpt[]
  ekstraAlanlar?: ReactNode
  aktifFiltre: number
  onDonem: (v: string) => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onSube: (v: number | '') => void
  onTemizle: () => void
  onSorgula: () => void
}

function RaporFiltrePanel({
  donem,
  baslangicTarihi,
  bitisTarihi,
  subeId,
  subeler,
  ekstraAlanlar,
  aktifFiltre,
  onDonem,
  onBaslangic,
  onBitis,
  onSube,
  onTemizle,
  onSorgula,
}: Props) {
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm yetkili şubeler' },
    ...subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]

  return (
    <div className="ax-filtre-panel">
      <div className="ax-filtre-panel__baslik">
        <h2>Arama kriterleri</h2>
        {aktifFiltre > 0 ? (
          <span className="ax-filtre-panel__badge">{aktifFiltre} aktif filtre</span>
        ) : null}
      </div>
      <div className="ax-form-grid">
        <FormField label="Dönem" htmlFor="raporDonem">
          <Select
            id="raporDonem"
            options={RAPOR_DONEMLERI}
            value={donem}
            onChange={(e) => onDonem(e.target.value)}
          />
        </FormField>
        {donem === 'Ozel' ? (
          <>
            <FormField label="Başlangıç" htmlFor="raporBas">
              <DatePicker
                id="raporBas"
                value={baslangicTarihi}
                onChange={(e) => onBaslangic(e.target.value)}
              />
            </FormField>
            <FormField label="Bitiş" htmlFor="raporBit">
              <DatePicker id="raporBit" value={bitisTarihi} onChange={(e) => onBitis(e.target.value)} />
            </FormField>
          </>
        ) : null}
        <FormField label="Şube" htmlFor="raporSube">
          <Select
            id="raporSube"
            options={subeSecenekleri}
            value={subeId === '' ? '' : String(subeId)}
            onChange={(e) => onSube(e.target.value ? Number(e.target.value) : '')}
          />
        </FormField>
        {ekstraAlanlar}
      </div>
      <div className="ax-filtre-panel__aksiyonlar">
        <Button variant="secondary" onClick={onTemizle}>
          Temizle
        </Button>
        <Button variant="primary" onClick={onSorgula}>
          Sorgula
        </Button>
      </div>
    </div>
  )
}

export default RaporFiltrePanel
