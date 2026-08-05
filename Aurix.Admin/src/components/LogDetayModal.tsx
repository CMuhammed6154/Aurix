import type { SistemLog } from '../models/SistemLog'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

type Props = {
  log: SistemLog | null
  onKapat: () => void
}

function LogDetayModal({ log, onKapat }: Props) {
  if (!log) {
    return null
  }

  return (
    <div className="modal-arka" role="dialog" aria-modal="true" onClick={onKapat}>
      <div className="modal-kutu" onClick={(e) => e.stopPropagation()}>
        <div className="ust-araclar">
          <h3>Log Detayı</h3>
          <button type="button" className="ikincil-dugme" onClick={onKapat}>
            Kapat
          </button>
        </div>

        <dl className="bilgi-listesi">
          <div>
            <dt>İşlem</dt>
            <dd>{log.Islem}</dd>
          </div>
          <div>
            <dt>Modül</dt>
            <dd>{log.Modul || '—'}</dd>
          </div>
          <div>
            <dt>Açıklama</dt>
            <dd>{log.Aciklama || '—'}</dd>
          </div>
          <div>
            <dt>Kullanıcı</dt>
            <dd>{log.KullaniciAdi || '—'}</dd>
          </div>
          <div>
            <dt>Firma</dt>
            <dd>{log.FirmaAdi || '—'}</dd>
          </div>
          <div>
            <dt>IP Adresi</dt>
            <dd>{log.IpAdresi || '—'}</dd>
          </div>
          <div>
            <dt>Tarayıcı</dt>
            <dd>{log.TarayiciBilgisi || '—'}</dd>
          </div>
          <div>
            <dt>Başarılı mı</dt>
            <dd>{log.BasariliMi ? 'Evet' : 'Hayır'}</dd>
          </div>
          <div>
            <dt>Tarih</dt>
            <dd>{tarihSaatGoster(log.OlusturmaTarihi)}</dd>
          </div>
        </dl>
      </div>
    </div>
  )
}

export default LogDetayModal
