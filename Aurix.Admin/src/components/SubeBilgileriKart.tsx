import type { FirmaSube } from '../models/FirmaSube'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

type Props = {
  sube: FirmaSube
}

function SubeBilgileriKart({ sube }: Props) {
  return (
    <section className="panel-bolum">
      <h2>Genel Bilgiler</h2>
      <dl className="bilgi-listesi">
        <div>
          <dt>Şube Adı</dt>
          <dd>{sube.SubeAdi}</dd>
        </div>
        <div>
          <dt>Şube Kodu</dt>
          <dd>{sube.SubeKodu || '-'}</dd>
        </div>
        <div>
          <dt>Yetkili Kişi</dt>
          <dd>{sube.YetkiliKisi || '-'}</dd>
        </div>
        <div>
          <dt>Durum</dt>
          <dd>{sube.AktifMi ? 'Aktif' : 'Pasif'}</dd>
        </div>
        <div>
          <dt>Oluşturma Tarihi</dt>
          <dd>{tarihSaatGoster(sube.OlusturmaTarihi)}</dd>
        </div>
        <div>
          <dt>Son Güncelleme Tarihi</dt>
          <dd>{sube.GuncellemeTarihi ? tarihSaatGoster(sube.GuncellemeTarihi) : '-'}</dd>
        </div>
      </dl>
    </section>
  )
}

export default SubeBilgileriKart
