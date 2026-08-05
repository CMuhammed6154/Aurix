import { Button, FormField, Select } from '../ui'
import type { Firma } from '../../models/Firma'
import type { YedekFiltre } from '../../models/YedekKayit'
import { YedekDurumlari } from './yedeklemeYardimci'

type Props = {
  filtre: YedekFiltre
  firmalar: Firma[]
  aktifKriterSayisi: number
  onFiltre: (guncelle: (f: YedekFiltre) => YedekFiltre) => void
  onTemizle: () => void
  onSorgula: () => void
}

function YedekFiltrePaneli({
  filtre,
  firmalar,
  aktifKriterSayisi,
  onFiltre,
  onTemizle,
  onSorgula,
}: Props) {
  return (
    <section className="ax-filtre-panel" aria-labelledby="yedek-filtre-baslik">
      <div className="ax-filtre-panel__header">
        <div>
          <h2 id="yedek-filtre-baslik" className="ax-filtre-panel__title">
            Arama kriterleri
          </h2>
        </div>
        {aktifKriterSayisi > 0 ? (
          <span className="ax-filtre-panel__badge">{aktifKriterSayisi} aktif filtre</span>
        ) : null}
      </div>

      <div className="ax-filtre-panel__grid">
        <FormField label="Firma" htmlFor="yedek-firma">
          <Select
            id="yedek-firma"
            value={String(filtre.FirmaId ?? '')}
            onChange={(e) =>
              onFiltre((f) => ({
                ...f,
                FirmaId: e.target.value ? Number(e.target.value) : '',
              }))
            }
            placeholder="Tümü"
            aranabilirMi
            options={[
              { value: '', label: 'Tümü' },
              ...firmalar.map((f) => ({
                value: String(f.Id),
                label: f.FirmaAdi,
              })),
            ]}
          />
        </FormField>
        <FormField label="Durum" htmlFor="yedek-durum">
          <Select
            id="yedek-durum"
            value={filtre.Durum ?? ''}
            onChange={(e) => onFiltre((f) => ({ ...f, Durum: e.target.value }))}
            options={YedekDurumlari}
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

export default YedekFiltrePaneli
