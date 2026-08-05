import { FormField, Input } from './ui'

type Props = {
  firmaAdi: string
  kisaAd: string
  logoUrl: string
  vergiDairesi: string
  vergiNo: string
  telefon: string
  email: string
  webSitesi: string
  onChange: (alan: string, deger: string) => void
  sadeceFirma?: boolean
  sadeceIletisim?: boolean
}

function FirmaBilgiForm(props: Props) {
  if (props.sadeceIletisim) {
    return (
      <div className="ax-form-grid">
        <FormField label="Telefon" htmlFor="telefon">
          <Input
            id="telefon"
            value={props.telefon}
            onChange={(e) => props.onChange('telefon', e.target.value)}
          />
        </FormField>
        <FormField label="E-posta" htmlFor="email">
          <Input
            id="email"
            type="email"
            value={props.email}
            onChange={(e) => props.onChange('email', e.target.value)}
          />
        </FormField>
        <FormField label="Web Sitesi" htmlFor="webSitesi" className="ax-field--full">
          <Input
            id="webSitesi"
            value={props.webSitesi}
            onChange={(e) => props.onChange('webSitesi', e.target.value)}
          />
        </FormField>
      </div>
    )
  }

  if (props.sadeceFirma) {
    return (
      <div className="ax-form-grid">
        <FormField label="Firma Adı" htmlFor="firmaAdi" zorunluMu>
          <Input
            id="firmaAdi"
            value={props.firmaAdi}
            onChange={(e) => props.onChange('firmaAdi', e.target.value)}
            required
          />
        </FormField>
        <FormField label="Kısa Ad" htmlFor="kisaAd">
          <Input
            id="kisaAd"
            value={props.kisaAd}
            onChange={(e) => props.onChange('kisaAd', e.target.value)}
          />
        </FormField>
        <FormField label="Vergi Dairesi" htmlFor="vergiDairesi">
          <Input
            id="vergiDairesi"
            value={props.vergiDairesi}
            onChange={(e) => props.onChange('vergiDairesi', e.target.value)}
          />
        </FormField>
        <FormField label="Vergi No" htmlFor="vergiNo">
          <Input
            id="vergiNo"
            value={props.vergiNo}
            onChange={(e) => props.onChange('vergiNo', e.target.value)}
          />
        </FormField>
      </div>
    )
  }

  return (
    <div className="ax-form-grid">
      <FormField label="Firma Adı" htmlFor="firmaAdi" zorunluMu>
        <Input
          id="firmaAdi"
          value={props.firmaAdi}
          onChange={(e) => props.onChange('firmaAdi', e.target.value)}
          required
        />
      </FormField>
      <FormField label="Kısa Ad" htmlFor="kisaAd">
        <Input
          id="kisaAd"
          value={props.kisaAd}
          onChange={(e) => props.onChange('kisaAd', e.target.value)}
        />
      </FormField>
      <FormField label="Logo (URL)" htmlFor="logoUrl" className="ax-field--full">
        <Input
          id="logoUrl"
          value={props.logoUrl}
          onChange={(e) => props.onChange('logoUrl', e.target.value)}
          placeholder="https://..."
        />
      </FormField>
      <FormField label="Vergi Dairesi" htmlFor="vergiDairesi">
        <Input
          id="vergiDairesi"
          value={props.vergiDairesi}
          onChange={(e) => props.onChange('vergiDairesi', e.target.value)}
        />
      </FormField>
      <FormField label="Vergi No" htmlFor="vergiNo">
        <Input
          id="vergiNo"
          value={props.vergiNo}
          onChange={(e) => props.onChange('vergiNo', e.target.value)}
        />
      </FormField>
      <FormField label="Telefon" htmlFor="telefon">
        <Input
          id="telefon"
          value={props.telefon}
          onChange={(e) => props.onChange('telefon', e.target.value)}
        />
      </FormField>
      <FormField label="E-posta" htmlFor="email">
        <Input
          id="email"
          type="email"
          value={props.email}
          onChange={(e) => props.onChange('email', e.target.value)}
        />
      </FormField>
      <FormField label="Web Sitesi" htmlFor="webSitesi" className="ax-field--full">
        <Input
          id="webSitesi"
          value={props.webSitesi}
          onChange={(e) => props.onChange('webSitesi', e.target.value)}
        />
      </FormField>
    </div>
  )
}

export default FirmaBilgiForm
