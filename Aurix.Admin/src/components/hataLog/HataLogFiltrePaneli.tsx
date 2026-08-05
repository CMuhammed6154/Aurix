import {
  Button,
  DatePicker,
  FormField,
  Input,
  Select,
} from '../ui'
import type { Firma } from '../../models/Firma'
import type { HataLogFiltre } from '../../models/HataLog'
import { HataLogDurumlari } from './hataLogYardimci'

type Props = {
  filtre: HataLogFiltre
  firmalar: Firma[]
  aktifKriterSayisi: number
  onFiltre: (guncelle: (f: HataLogFiltre) => HataLogFiltre) => void
  onTemizle: () => void
  onSorgula: () => void
}

function HataLogFiltrePaneli({
  filtre,
  firmalar,
  aktifKriterSayisi,
  onFiltre,
  onTemizle,
  onSorgula,
}: Props) {
  return (
    <section className="ax-filtre-panel" aria-labelledby="hata-filtre-baslik">
      <div className="ax-filtre-panel__header">
        <div>
          <h2 id="hata-filtre-baslik" className="ax-filtre-panel__title">
            Arama kriterleri
          </h2>
        </div>
        {aktifKriterSayisi > 0 ? (
          <span className="ax-filtre-panel__badge">{aktifKriterSayisi} aktif filtre</span>
        ) : null}
      </div>

      <div className="ax-filtre-panel__grid">
        <FormField label="BaÅŸlangÄ±Ã§ tarihi" htmlFor="hata-baslangic">
          <DatePicker
            id="hata-baslangic"
            value={filtre.BaslangicTarihi ?? ''}
            onChange={(e) =>
              onFiltre((f) => ({ ...f, BaslangicTarihi: e.target.value }))
            }
          />
        </FormField>
        <FormField label="BitiÅŸ tarihi" htmlFor="hata-bitis">
          <DatePicker
            id="hata-bitis"
            value={filtre.BitisTarihi ?? ''}
            onChange={(e) =>
              onFiltre((f) => ({ ...f, BitisTarihi: e.target.value }))
            }
          />
        </FormField>
        <FormField label="Firma" htmlFor="hata-firma">
          <Select
            id="hata-firma"
            value={String(filtre.FirmaId ?? '')}
            onChange={(e) => onFiltre((f) => ({ ...f, FirmaId: e.target.value }))}
            placeholder="TÃ¼mÃ¼"
            aranabilirMi
            options={[
              { value: '', label: 'TÃ¼mÃ¼' },
              ...firmalar.map((f) => ({
                value: String(f.Id),
                label: f.FirmaAdi,
              })),
            ]}
          />
        </FormField>
        <FormField label="Durum" htmlFor="hata-durum">
          <Select
            id="hata-durum"
            value={filtre.Durum ?? ''}
            onChange={(e) => onFiltre((f) => ({ ...f, Durum: e.target.value }))}
            options={HataLogDurumlari}
          />
        </FormField>
        <FormField label="Hata kodu" htmlFor="hata-kodu">
          <Input
            id="hata-kodu"
            type="search"
            placeholder="Ã–rn. ERR_500"
            value={filtre.HataKodu ?? ''}
            onChange={(e) => onFiltre((f) => ({ ...f, HataKodu: e.target.value }))}
            onKeyDown={(e) => {
              if (e.key === 'Enter') onSorgula()
            }}
          />
        </FormField>
      </div>

      <div className="ax-filtre-panel__actions">
        <Button type="button" variant="secondary" onClick={onTemizle}>
          Temizle
        </Button>
        <Button type="button" onClick={onSorgula}>
          Sorgula
        </Button>
      </div>
    </section>
  )
}

export default HataLogFiltrePaneli
