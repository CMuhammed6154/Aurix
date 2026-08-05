import {
  Badge,
  Button,
  Dialog,
  EmptyState,
  Loading,
  durumRozetVaryanti,
} from '../ui'
import type { HataLog } from '../../models/HataLog'
import { tarihSaatGoster } from '../../utils/tarihYardimcisi'
import { hataLogDurumEtiket } from './hataLogYardimci'

type Props = {
  secili: HataLog | null
  detayYukleniyor: boolean
  onKapat: () => void
}

function HataLogDetayDialog({ secili, detayYukleniyor, onKapat }: Props) {
  return (
    <Dialog
      acik={secili !== null || detayYukleniyor}
      onKapat={onKapat}
      baslik="Hata detayı"
      boyut="lg"
      aksiyonlar={
        <Button variant="secondary" onClick={onKapat}>
          Kapat
        </Button>
      }
    >
      {detayYukleniyor && !secili ? (
        <Loading metin="Detay yükleniyor…" />
      ) : secili ? (
        <div className="ax-hata-detay">
          <div className="ax-status-list">
            <div className="ax-status-row">
              <span>Tarih</span>
              <strong>{tarihSaatGoster(secili.OlusturmaTarihi)}</strong>
            </div>
            <div className="ax-status-row">
              <span>Kod</span>
              <strong>{secili.HataKodu}</strong>
            </div>
            <div className="ax-status-row">
              <span>Durum</span>
              <Badge variant={durumRozetVaryanti(secili.Durum)}>
                {hataLogDurumEtiket(secili.Durum)}
              </Badge>
            </div>
            <div className="ax-status-row">
              <span>Firma</span>
              <strong>{secili.FirmaAdi || '—'}</strong>
            </div>
            <div className="ax-status-row">
              <span>Kullanıcı</span>
              <strong>{secili.KullaniciId ?? '—'}</strong>
            </div>
            <div className="ax-status-row">
              <span>İstek</span>
              <strong>
                {secili.HttpMethod} {secili.RequestUrl}
              </strong>
            </div>
            <div className="ax-status-row">
              <span>IP</span>
              <strong>{secili.IpAdresi || '—'}</strong>
            </div>
          </div>
          <p className="ax-hata-detay__mesaj">{secili.HataMesaji}</p>
          {secili.StackTrace ? (
            <pre className="ax-hata-detay__stack">{secili.StackTrace}</pre>
          ) : (
            <EmptyState
              baslik="StackTrace yok"
              aciklama="Bu kayıtta yığın izi tutulmamış."
            />
          )}
        </div>
      ) : null}
    </Dialog>
  )
}

export default HataLogDetayDialog
