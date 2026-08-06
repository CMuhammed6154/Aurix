import { Badge, Card, CardBody, CardHeader } from '../ui'
import type { FirmaDetay, FirmaLisansOzet } from '../../models/FirmaDetay'
import { tarihSaatGoster } from '../../utils/tarihYardimcisi'

type Props = {
  firma: FirmaDetay
  aktifLisans: FirmaLisansOzet | undefined
}

function FirmaDetayGenelSekme({ firma, aktifLisans }: Props) {
  return (
    <div className="ax-dash-grid">
      <Card>
        <CardHeader>
          <h2 className="ax-text-h3">Firma Bilgileri</h2>
        </CardHeader>
        <CardBody>
          <dl className="ax-info-grid">
            <div className="ax-info-item">
              <dt>Firma Adı</dt>
              <dd>{firma.FirmaAdi}</dd>
            </div>
            <div className="ax-info-item">
              <dt>Alt Alan Adı</dt>
              <dd>{firma.AltAlanAdi}</dd>
            </div>
            <div className="ax-info-item">
              <dt>Durum</dt>
              <dd>
                <Badge variant={firma.AktifMi ? 'success' : 'neutral'}>
                  {firma.AktifMi ? 'Aktif' : 'Pasif'}
                </Badge>
              </dd>
            </div>
            <div className="ax-info-item">
              <dt>Oluşturma Tarihi</dt>
              <dd>{tarihSaatGoster(firma.OlusturmaTarihi)}</dd>
            </div>
            <div className="ax-info-item" style={{ gridColumn: '1 / -1' }}>
              <dt>Guid</dt>
              <dd>{firma.Guid}</dd>
            </div>
          </dl>
        </CardBody>
      </Card>

      <Card>
        <CardHeader>
          <h2 className="ax-text-h3">Veritabanı Bilgisi</h2>
        </CardHeader>
        <CardBody>
          <dl className="ax-info-grid">
            <div className="ax-info-item">
              <dt>Veritabanı Adı</dt>
              <dd>{firma.VeritabaniAdi}</dd>
            </div>
            <div className="ax-info-item">
              <dt>Bağlantı Bilgisi</dt>
              <dd>
                <Badge variant={firma.BaglantiVarMi ? 'success' : 'warning'}>
                  {firma.BaglantiVarMi ? 'Kayıtlı' : 'Yok'}
                </Badge>
              </dd>
            </div>
            <div className="ax-info-item">
              <dt>Aktif Lisans</dt>
              <dd>{aktifLisans?.PaketAdi ?? '—'}</dd>
            </div>
            <div className="ax-info-item">
              <dt>Şube Sayısı</dt>
              <dd>{firma.Subeler?.length ?? '—'}</dd>
            </div>
          </dl>
        </CardBody>
      </Card>
    </div>
  )
}

export default FirmaDetayGenelSekme
