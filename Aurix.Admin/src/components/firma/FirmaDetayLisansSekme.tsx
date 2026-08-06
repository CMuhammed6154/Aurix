import { Badge, Button, Card, CardBody, CardHeader, Dropdown, EmptyState } from '../ui'
import type { FirmaDetay } from '../../models/FirmaDetay'
import { tarihGoster } from '../../utils/tarihYardimcisi'

type Props = {
  firma: FirmaDetay
  islemde: boolean
  onLisansEkle: () => void
  onLisansDuzenle: (lisansId: number) => void
  onLisansPasif: (lisansId: number) => void
}

function FirmaDetayLisansSekme({
  firma,
  islemde,
  onLisansEkle,
  onLisansDuzenle,
  onLisansPasif,
}: Props) {
  return (
    <Card>
      <CardHeader>
        <h2 className="ax-text-h3">Lisans Kayıtları</h2>
        <Button variant="primary" size="sm" onClick={onLisansEkle}>
          Lisans Ekle
        </Button>
      </CardHeader>
      <CardBody>
        {firma.Lisanslar.length === 0 ? (
          <EmptyState
            baslik="Lisans kaydı yok"
            aciklama="Bu firmaya henüz lisans tanımlanmamış."
            aksiyon={
              <Button variant="primary" size="sm" onClick={onLisansEkle}>
                Lisans Ekle
              </Button>
            }
          />
        ) : (
          <div className="ax-table-wrap">
            <table className="ax-table">
              <thead>
                <tr>
                  <th>Paket</th>
                  <th>Başlangıç</th>
                  <th>Bitiş</th>
                  <th>Max Şube</th>
                  <th>Durum</th>
                  <th>İşlemler</th>
                </tr>
              </thead>
              <tbody>
                {firma.Lisanslar.map((lisans) => (
                  <tr key={lisans.Id}>
                    <td>{lisans.PaketAdi}</td>
                    <td>{tarihGoster(lisans.BaslangicTarihi)}</td>
                    <td>{tarihGoster(lisans.BitisTarihi)}</td>
                    <td>{lisans.MaxSubeSayisi}</td>
                    <td>
                      <Badge variant={lisans.AktifMi ? 'success' : 'neutral'}>
                        {lisans.AktifMi ? 'Aktif' : 'Pasif'}
                      </Badge>
                    </td>
                    <td>
                      <div className="ax-table__actions">
                        <Dropdown
                          ariaLabel={`${lisans.PaketAdi} lisans işlemleri`}
                          ikonMu
                          ogeler={[
                            {
                              id: 'duzenle',
                              label: 'Düzenle',
                              onClick: () => onLisansDuzenle(lisans.Id),
                            },
                            {
                              id: 'pasif',
                              label: 'Pasif Yap',
                              dangerMi: true,
                              disabledMi: !lisans.AktifMi || islemde,
                              onClick: () => void onLisansPasif(lisans.Id),
                            },
                          ]}
                        />
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </CardBody>
    </Card>
  )
}

export default FirmaDetayLisansSekme
