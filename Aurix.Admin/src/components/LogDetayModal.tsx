import type { SistemLog } from '../models/SistemLog'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'
import { Badge, Button, Dialog } from './ui'

type Props = {
  log: SistemLog | null
  onKapat: () => void
}

function LogDetayModal({ log, onKapat }: Props) {
  return (
    <Dialog
      acik={!!log}
      onKapat={onKapat}
      baslik="Log Detayı"
      boyut="md"
      aksiyonlar={
        <Button variant="secondary" onClick={onKapat}>
          Kapat
        </Button>
      }
    >
      {log && (
        <dl className="ax-bilgi-listesi">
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
            <dd>
              <Badge variant={log.BasariliMi ? 'success' : 'danger'}>
                {log.BasariliMi ? 'Evet' : 'Hayır'}
              </Badge>
            </dd>
          </div>
          <div>
            <dt>Tarih</dt>
            <dd>{tarihSaatGoster(log.OlusturmaTarihi)}</dd>
          </div>
        </dl>
      )}
    </Dialog>
  )
}

export default LogDetayModal
