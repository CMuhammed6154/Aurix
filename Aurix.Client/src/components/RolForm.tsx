import type { FormEvent } from 'react'

type Props = {
  baslik: string
  rolAdi: string
  aciklama: string
  aktifMi: boolean
  kaydediliyor: boolean
  onRolAdi: (v: string) => void
  onAciklama: (v: string) => void
  onAktifMi: (v: boolean) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
}

function RolForm(props: Props) {
  return (
    <form className="form-kutu firma-form" onSubmit={props.onSubmit} noValidate>
      <h3>{props.baslik}</h3>

      <label htmlFor="rolAdi">Rol Adı</label>
      <input
        id="rolAdi"
        value={props.rolAdi}
        onChange={(e) => props.onRolAdi(e.target.value)}
        placeholder="Örn. Admin, Kasiyer"
        required
        maxLength={100}
      />

      <label htmlFor="rolAciklama">Açıklama</label>
      <input
        id="rolAciklama"
        value={props.aciklama}
        onChange={(e) => props.onAciklama(e.target.value)}
      />

      <label htmlFor="rolAktif">Durum</label>
      <select
        id="rolAktif"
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

export default RolForm
