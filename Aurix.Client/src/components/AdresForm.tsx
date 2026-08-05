import { FormField, Input, Textarea } from './ui'

type Props = {
  adres: string
  il: string
  ilce: string
  postaKodu: string
  onChange: (alan: string, deger: string) => void
}

function AdresForm(props: Props) {
  return (
    <div className="ax-form-section" style={{ borderTop: 0, paddingTop: 0 }}>
      <h3 className="ax-form-section__title">Adres</h3>
      <div className="ax-form-grid">
        <FormField label="Adres" htmlFor="adres" className="ax-field--full">
          <Textarea
            id="adres"
            rows={3}
            value={props.adres}
            onChange={(e) => props.onChange('adres', e.target.value)}
          />
        </FormField>
        <FormField label="İl" htmlFor="il">
          <Input
            id="il"
            value={props.il}
            onChange={(e) => props.onChange('il', e.target.value)}
          />
        </FormField>
        <FormField label="İlçe" htmlFor="ilce">
          <Input
            id="ilce"
            value={props.ilce}
            onChange={(e) => props.onChange('ilce', e.target.value)}
          />
        </FormField>
        <FormField label="Posta Kodu" htmlFor="postaKodu">
          <Input
            id="postaKodu"
            value={props.postaKodu}
            onChange={(e) => props.onChange('postaKodu', e.target.value)}
          />
        </FormField>
      </div>
    </div>
  )
}

export default AdresForm
