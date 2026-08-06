import type { Cari } from '../../models/Cari'
import { cariTipEtiket } from '../../models/Cari'
import { Badge, durumRozetVaryanti } from '../ui'

type Props = {
  cari: Cari
}

function CariGenelBilgi({ cari }: Props) {
  return (
    <div className="ax-form-card">
      <div className="ax-form-grid">
        <div>
          <div className="ax-text-muted">Cari Kodu</div>
          <div>{cari.CariKodu}</div>
        </div>
        <div>
          <div className="ax-text-muted">Ünvan</div>
          <div>{cari.Unvan}</div>
        </div>
        <div>
          <div className="ax-text-muted">Tip</div>
          <Badge variant="neutral">{cariTipEtiket(cari.CariTipi)}</Badge>
        </div>
        <div>
          <div className="ax-text-muted">Durum</div>
          <Badge variant={durumRozetVaryanti(cari.AktifMi ? 'Aktif' : 'Pasif')}>
            {cari.AktifMi ? 'Aktif' : 'Pasif'}
          </Badge>
        </div>
        <div>
          <div className="ax-text-muted">Vergi Dairesi</div>
          <div>{cari.VergiDairesi || '—'}</div>
        </div>
        <div>
          <div className="ax-text-muted">Vergi No</div>
          <div>{cari.VergiNumarasi || '—'}</div>
        </div>
        <div>
          <div className="ax-text-muted">Telefon</div>
          <div>{cari.Telefon || '—'}</div>
        </div>
        <div>
          <div className="ax-text-muted">E-posta</div>
          <div>{cari.Email || '—'}</div>
        </div>
        <div className="ax-form-grid__tam">
          <div className="ax-text-muted">Açıklama</div>
          <div>{cari.Aciklama || '—'}</div>
        </div>
      </div>
    </div>
  )
}

export default CariGenelBilgi
