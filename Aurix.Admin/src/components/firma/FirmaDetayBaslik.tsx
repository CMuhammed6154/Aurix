import { Link } from 'react-router-dom'
import { Badge, Button } from '../ui'
import type { FirmaDetay } from '../../models/FirmaDetay'
import { CLIENT_TABAN_ADRESI } from '../../services/apiAyarlari'

type Props = {
  firma: FirmaDetay
  islemde: boolean
  onDuzenle: () => void
  onAktifPasif: () => void
  onSil: () => void
}

function FirmaDetayBaslik({ firma, islemde, onDuzenle, onAktifPasif, onSil }: Props) {
  return (
    <div className="ax-page__header">
      <div>
        <h1>{firma.FirmaAdi}</h1>
        <p>
          {firma.AltAlanAdi} ·{' '}
          <Badge variant={firma.AktifMi ? 'success' : 'neutral'}>
            {firma.AktifMi ? 'Aktif' : 'Pasif'}
          </Badge>
        </p>
      </div>
      <div className="ax-form-actions">
        <Link to="/yonetim/firmalar" className="ax-btn ax-btn--secondary">
          Geri
        </Link>
        <Button variant="secondary" onClick={onDuzenle}>
          Düzenle
        </Button>
        <a
          className="ax-btn ax-btn--secondary"
          href={`${CLIENT_TABAN_ADRESI}/login?altAlanAdi=${encodeURIComponent(firma.AltAlanAdi)}`}
          target="_blank"
          rel="noreferrer"
        >
          Firma Girişi
        </a>
        <Button
          variant={firma.AktifMi ? 'danger' : 'success'}
          loading={islemde}
          onClick={onAktifPasif}
        >
          {firma.AktifMi ? 'Pasif Yap' : 'Aktif Yap'}
        </Button>
        <Button variant="danger" loading={islemde} onClick={onSil}>
          Sil
        </Button>
      </div>
    </div>
  )
}

export default FirmaDetayBaslik
