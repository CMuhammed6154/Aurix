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
}

function FirmaBilgiForm(props: Props) {
  return (
    <section className="firma-ayar-bolum">
      <h2>Firma Bilgileri</h2>

      <div className="form-satir-2">
        <div className="form-alan">
          <label htmlFor="firmaAdi">Firma Adı</label>
          <input
            id="firmaAdi"
            value={props.firmaAdi}
            onChange={(e) => props.onChange('firmaAdi', e.target.value)}
            required
          />
        </div>
        <div className="form-alan">
          <label htmlFor="kisaAd">Kısa Ad</label>
          <input
            id="kisaAd"
            value={props.kisaAd}
            onChange={(e) => props.onChange('kisaAd', e.target.value)}
          />
        </div>
      </div>

      <div className="form-alan">
        <label htmlFor="logoUrl">Logo (URL)</label>
        <input
          id="logoUrl"
          value={props.logoUrl}
          onChange={(e) => props.onChange('logoUrl', e.target.value)}
          placeholder="https://..."
        />
      </div>

      <div className="form-satir-2">
        <div className="form-alan">
          <label htmlFor="vergiDairesi">Vergi Dairesi</label>
          <input
            id="vergiDairesi"
            value={props.vergiDairesi}
            onChange={(e) => props.onChange('vergiDairesi', e.target.value)}
          />
        </div>
        <div className="form-alan">
          <label htmlFor="vergiNo">Vergi No</label>
          <input
            id="vergiNo"
            value={props.vergiNo}
            onChange={(e) => props.onChange('vergiNo', e.target.value)}
          />
        </div>
      </div>

      <div className="form-satir-2">
        <div className="form-alan">
          <label htmlFor="telefon">Telefon</label>
          <input
            id="telefon"
            value={props.telefon}
            onChange={(e) => props.onChange('telefon', e.target.value)}
          />
        </div>
        <div className="form-alan">
          <label htmlFor="email">E-posta</label>
          <input
            id="email"
            type="email"
            value={props.email}
            onChange={(e) => props.onChange('email', e.target.value)}
          />
        </div>
      </div>

      <div className="form-alan">
        <label htmlFor="webSitesi">Web Sitesi</label>
        <input
          id="webSitesi"
          value={props.webSitesi}
          onChange={(e) => props.onChange('webSitesi', e.target.value)}
        />
      </div>
    </section>
  )
}

export default FirmaBilgiForm
