import type { FirmaSube } from '../models/FirmaSube'

type Props = {
  sube: FirmaSube
}

function SubeIletisimKart({ sube }: Props) {
  return (
    <section className="panel-bolum">
      <h2>İletişim Bilgileri</h2>
      <dl className="bilgi-listesi">
        <div>
          <dt>Telefon</dt>
          <dd>{sube.Telefon || '-'}</dd>
        </div>
        <div>
          <dt>E-posta</dt>
          <dd>{sube.Email || '-'}</dd>
        </div>
        <div>
          <dt>Adres</dt>
          <dd>{sube.Adres || '-'}</dd>
        </div>
        <div>
          <dt>İl</dt>
          <dd>{sube.Il || '-'}</dd>
        </div>
        <div>
          <dt>İlçe</dt>
          <dd>{sube.Ilce || '-'}</dd>
        </div>
        <div>
          <dt>Posta Kodu</dt>
          <dd>{sube.PostaKodu || '-'}</dd>
        </div>
      </dl>
    </section>
  )
}

export default SubeIletisimKart
