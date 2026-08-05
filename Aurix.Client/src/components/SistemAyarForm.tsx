import { PARA_BIRIMLERI, TARIH_FORMATLARI } from '../models/FirmaAyar'
import type { FirmaOturumSube } from '../models/FirmaAyarlar'
import { FormField, Select } from './ui'

type Props = {
  varsayilanSubeId: number | null
  paraBirimi: string
  tarihFormati: string
  subeler: FirmaOturumSube[]
  onVarsayilanSubeId: (v: number | null) => void
  onParaBirimi: (v: string) => void
  onTarihFormati: (v: string) => void
}

function SistemAyarForm(props: Props) {
  return (
    <div className="ax-form-grid">
      <FormField label="Varsayılan Şube" htmlFor="varsayilanSube">
        <Select
          id="varsayilanSube"
          value={props.varsayilanSubeId != null ? String(props.varsayilanSubeId) : ''}
          onChange={(e) =>
            props.onVarsayilanSubeId(e.target.value ? Number(e.target.value) : null)
          }
          placeholder="Seçiniz"
          options={props.subeler.map((s) => ({
            value: String(s.SubeId),
            label: s.SubeAdi,
          }))}
        />
      </FormField>

      <FormField label="Tarih Formatı" htmlFor="tarihFormati">
        <Select
          id="tarihFormati"
          value={props.tarihFormati}
          onChange={(e) => props.onTarihFormati(e.target.value)}
          options={TARIH_FORMATLARI.map((format) => ({
            value: format,
            label: format,
          }))}
        />
      </FormField>

      <FormField label="Para Birimi" htmlFor="paraBirimi">
        <Select
          id="paraBirimi"
          value={props.paraBirimi}
          onChange={(e) => props.onParaBirimi(e.target.value)}
          options={PARA_BIRIMLERI.map((birim) => ({
            value: birim,
            label: birim,
          }))}
        />
      </FormField>
    </div>
  )
}

export default SistemAyarForm
