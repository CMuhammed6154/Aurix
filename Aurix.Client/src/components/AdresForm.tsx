type Props = {
  adres: string
  il: string
  ilce: string
  postaKodu: string
  onChange: (alan: string, deger: string) => void
}

function AdresForm(props: Props) {
  return (
    <section className="firma-ayar-bolum">
      <h2>Adres Bilgileri</h2>

      <div className="form-alan">
        <label htmlFor="adres">Adres</label>
        <textarea
          id="adres"
          rows={3}
          value={props.adres}
          onChange={(e) => props.onChange('adres', e.target.value)}
        />
      </div>

      <div className="form-satir-3">
        <div className="form-alan">
          <label htmlFor="il">İl</label>
          <input
            id="il"
            value={props.il}
            onChange={(e) => props.onChange('il', e.target.value)}
          />
        </div>
        <div className="form-alan">
          <label htmlFor="ilce">İlçe</label>
          <input
            id="ilce"
            value={props.ilce}
            onChange={(e) => props.onChange('ilce', e.target.value)}
          />
        </div>
        <div className="form-alan">
          <label htmlFor="postaKodu">Posta Kodu</label>
          <input
            id="postaKodu"
            value={props.postaKodu}
            onChange={(e) => props.onChange('postaKodu', e.target.value)}
          />
        </div>
      </div>
    </section>
  )
}

export default AdresForm
