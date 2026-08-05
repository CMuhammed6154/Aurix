import type { FirmaSube } from '../models/FirmaSube'

type Props = {
  sube: FirmaSube
}

function SubeVergiKart({ sube }: Props) {
  return (
    <section className="panel-bolum">
      <h2>Vergi Bilgileri</h2>
      <dl className="bilgi-listesi">
        <div>
          <dt>Vergi Dairesi</dt>
          <dd>{sube.VergiDairesi || '-'}</dd>
        </div>
        <div>
          <dt>Vergi No</dt>
          <dd>{sube.VergiNo || '-'}</dd>
        </div>
      </dl>
    </section>
  )
}

export default SubeVergiKart
