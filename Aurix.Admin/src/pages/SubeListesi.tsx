import { useCallback, useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import {
  Badge,
  Button,
  Card,
  CardBody,
  CardHeader,
  Dropdown,
  EmptyState,
  Loading,
} from '../components/ui'
import type { FirmaSube } from '../models/FirmaSube'
import {
  firmaSubeAktifYap,
  firmaSubeleriniGetir,
  firmaSubeLisansLimitGetir,
  firmaSubePasifYap,
} from '../services/FirmaSubeServisi'
import { tarihGoster } from '../utils/tarihYardimcisi'

type Props = {
  firmaId: number
}

function SubeListesi({ firmaId }: Props) {
  const navigate = useNavigate()
  const [subeler, setSubeler] = useState<FirmaSube[]>([])
  const [limit, setLimit] = useState<{
    AktifSubeSayisi: number
    MaksimumSubeSayisi: number
    KalanSubeHakki: number
    YeniSubeAcilabilirMi: boolean
  } | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      const [liste, lisansLimit] = await Promise.all([
        firmaSubeleriniGetir(firmaId),
        firmaSubeLisansLimitGetir(firmaId),
      ])
      setSubeler(liste)
      setLimit(lisansLimit)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şubeler yüklenemedi.')
      setSubeler([])
      setLimit(null)
    } finally {
      setYukleniyor(false)
    }
  }, [firmaId])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function durumDegistir(sube: FirmaSube) {
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      if (sube.AktifMi) {
        await firmaSubePasifYap(sube.Id)
        setBasari('Şube pasif yapıldı.')
      } else {
        await firmaSubeAktifYap(sube.Id)
        setBasari('Şube aktif yapıldı.')
      }
      await yukle()
    } catch (err) {
      const mesaj = err instanceof Error ? err.message : ''
      setHata(mesaj && !mesaj.startsWith('{') ? mesaj : 'Şube durumu güncellenemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const taban = `/yonetim/firmalar/detay/${firmaId}/subeler`
  const yeniAcilabilir = limit?.YeniSubeAcilabilirMi !== false

  return (
    <Card>
      <CardHeader>
        <div>
          <h2 className="ax-text-h3">Şubeler</h2>
          <p className="ax-text-muted">
            Şube oluşturma ve aktif/pasif işlemleri yalnızca Aurix Admin panelinden yapılır.
            Lisans limiti aşılamaz.
          </p>
          {limit && (
            <p className="ax-text-muted" style={{ marginTop: 8 }}>
              Aktif şube: <strong>{limit.AktifSubeSayisi}</strong>
              {' / '}
              Lisans maksimum: <strong>{limit.MaksimumSubeSayisi}</strong>
              {' · '}
              Kalan hak: <strong>{limit.KalanSubeHakki}</strong>
            </p>
          )}
        </div>
        <Button
          variant="primary"
          size="sm"
          onClick={() => navigate(`${taban}/yeni`)}
          disabled={islemde || !yeniAcilabilir}
          title={!yeniAcilabilir ? 'Lisans şube limiti dolu' : undefined}
        >
          Yeni Şube
        </Button>
      </CardHeader>
      <CardBody>
        <Bildirim tip="hata" mesaj={hata} />
        <Bildirim tip="basari" mesaj={basari} />

        {yukleniyor ? (
          <Loading blokMu metin="Şubeler yükleniyor…" />
        ) : subeler.length === 0 ? (
          <EmptyState
            baslik="Şube kaydı yok"
            aciklama="Bu firmaya henüz şube eklenmemiş."
            aksiyon={
              yeniAcilabilir ? (
                <Button variant="primary" size="sm" onClick={() => navigate(`${taban}/yeni`)}>
                  Yeni Şube
                </Button>
              ) : undefined
            }
          />
        ) : (
          <div className="ax-table-wrap">
            <table className="ax-table">
              <thead>
                <tr>
                  <th>Şube Adı</th>
                  <th>Şube Kodu</th>
                  <th>Yetkili Kişi</th>
                  <th>Telefon</th>
                  <th>İl / İlçe</th>
                  <th>Durum</th>
                  <th>Oluşturma Tarihi</th>
                  <th>İşlemler</th>
                </tr>
              </thead>
              <tbody>
                {subeler.map((sube) => (
                  <tr key={sube.Id}>
                    <td>{sube.SubeAdi}</td>
                    <td>{sube.SubeKodu || '—'}</td>
                    <td>{sube.YetkiliKisi || '—'}</td>
                    <td>{sube.Telefon || '—'}</td>
                    <td>{[sube.Il, sube.Ilce].filter(Boolean).join(' / ') || '—'}</td>
                    <td>
                      <Badge variant={sube.AktifMi ? 'success' : 'neutral'}>
                        {sube.AktifMi ? 'Aktif' : 'Pasif'}
                      </Badge>
                    </td>
                    <td>{tarihGoster(sube.OlusturmaTarihi)}</td>
                    <td>
                      <div className="ax-table__actions">
                        <Dropdown
                          ariaLabel={`${sube.SubeAdi} işlemleri`}
                          ikonMu
                          ogeler={[
                            {
                              id: 'detay',
                              label: 'Detay',
                              onClick: () => navigate(`${taban}/${sube.Id}`),
                            },
                            {
                              id: 'duzenle',
                              label: 'Düzenle',
                              onClick: () => navigate(`${taban}/${sube.Id}/duzenle`),
                            },
                            {
                              id: 'durum',
                              label: sube.AktifMi ? 'Pasif Yap' : 'Aktif Yap',
                              dangerMi: sube.AktifMi,
                              disabledMi: islemde,
                              onClick: () => void durumDegistir(sube),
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

export default SubeListesi
