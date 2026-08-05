import type { FormEvent } from 'react'
import { LISANS_MODULLERI } from '../models/LisansPaketi'

type Props = {
  baslik: string
  paketAdi: string
  aciklama: string
  maksimumKullaniciSayisi: number
  maksimumSubeSayisi: number
  modulListesi: string[]
  aktifMi: boolean
  kaydediliyor: boolean
  onPaketAdi: (v: string) => void
  onAciklama: (v: string) => void
  onMaksimumKullaniciSayisi: (v: number) => void
  onMaksimumSubeSayisi: (v: number) => void
  onModulToggle: (modul: string, secili: boolean) => void
  onAktifMi: (v: boolean) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
}

function LisansPaketiForm(props: Props) {
  return (
    <form className="form-kutu genis" onSubmit={props.onSubmit} noValidate>
      <h3>{props.baslik}</h3>

      <label htmlFor="paketAdi">Paket Adı</label>
      <input
        id="paketAdi"
        value={props.paketAdi}
        onChange={(e) => props.onPaketAdi(e.target.value)}
        required
      />

      <label htmlFor="aciklama">Açıklama</label>
      <textarea
        id="aciklama"
        value={props.aciklama}
        onChange={(e) => props.onAciklama(e.target.value)}
        rows={3}
      />

      <label htmlFor="maxKullanici">Maksimum Kullanıcı Sayısı</label>
      <input
        id="maxKullanici"
        type="number"
        min={1}
        value={props.maksimumKullaniciSayisi}
        onChange={(e) => props.onMaksimumKullaniciSayisi(Number(e.target.value) || 1)}
        required
      />

      <label htmlFor="maxSube">Maksimum Şube Sayısı</label>
      <input
        id="maxSube"
        type="number"
        min={1}
        value={props.maksimumSubeSayisi}
        onChange={(e) => props.onMaksimumSubeSayisi(Number(e.target.value) || 1)}
        required
      />

      <fieldset className="form-fieldset">
        <legend>Aktif Modüller</legend>
        <div className="checkbox-grid">
          {LISANS_MODULLERI.map((modul) => (
            <label key={modul} className="checkbox-satir" htmlFor={`modul-${modul}`}>
              <input
                id={`modul-${modul}`}
                type="checkbox"
                checked={props.modulListesi.includes(modul)}
                onChange={(e) => props.onModulToggle(modul, e.target.checked)}
              />
              <span>{modul}</span>
            </label>
          ))}
        </div>
      </fieldset>

      <label htmlFor="paketAktif">Aktif Mi</label>
      <select
        id="paketAktif"
        value={props.aktifMi ? 'aktif' : 'pasif'}
        onChange={(e) => props.onAktifMi(e.target.value === 'aktif')}
      >
        <option value="aktif">Aktif</option>
        <option value="pasif">Pasif</option>
      </select>

      <div className="form-aksiyonlar">
        <button className="birincil-dugme" type="submit" disabled={props.kaydediliyor}>
          {props.kaydediliyor ? 'Kaydediliyor...' : 'Kaydet'}
        </button>
        <button type="button" className="ikincil-dugme" onClick={props.onIptal}>
          İptal
        </button>
      </div>
    </form>
  )
}

export default LisansPaketiForm
