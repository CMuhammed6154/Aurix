import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import {
  Badge,
  Card,
  CardBody,
  CardHeader,
  Dropdown,
  EmptyState,
  Table,
  type TableColumn,
} from '../components/ui'
import type { Guncelleme } from '../models/Guncelleme'
import { guncellemePasifYap, guncellemeleriGetir } from '../services/GuncellemeServisi'
import { tarihGoster } from '../utils/tarihYardimcisi'

function Guncellemeler() {
  const navigate = useNavigate()
  const [kayitlar, setKayitlar] = useState<Guncelleme[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')

  const yukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await guncellemeleriGetir())
    } catch {
      setHata('Güncellemeler yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function pasifYap(id: number) {
    try {
      setHata('')
      setBasari('')
      await guncellemePasifYap(id)
      setBasari('Güncelleme pasif yapıldı.')
      await yukle()
    } catch {
      setHata('Güncelleme pasif yapılamadı.')
    }
  }

  const sonAktif = kayitlar.find((k) => k.AktifMi)

  const kolonlar: TableColumn<Guncelleme>[] = [
    { id: 'versiyon', baslik: 'Versiyon', hucre: (k) => k.Versiyon },
    {
      id: 'yayin',
      baslik: 'Yayın Tarihi',
      hucre: (k) => tarihGoster(k.YayinTarihi),
    },
    {
      id: 'aciklama',
      baslik: 'Açıklama',
      gizle: 'sm',
      hucre: (k) => k.Aciklama || '—',
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (k) => (
        <Badge variant={k.AktifMi ? 'success' : 'neutral'}>
          {k.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <Card className="ax-mb-6">
        <CardHeader>
          <h2 className="ax-text-h3">Son Yayınlanan Sürüm</h2>
        </CardHeader>
        <CardBody>
          {sonAktif ? (
            <div className="ax-status-list">
              <div className="ax-status-row">
                <span>Sürüm</span>
                <strong>{sonAktif.Versiyon}</strong>
              </div>
              <div className="ax-status-row">
                <span>Yayın Tarihi</span>
                <strong>{tarihGoster(sonAktif.YayinTarihi)}</strong>
              </div>
              <div className="ax-status-row">
                <span>Notlar</span>
                <strong>{sonAktif.Aciklama || '—'}</strong>
              </div>
            </div>
          ) : (
            <EmptyState
              baslik="Aktif sürüm yok"
              aciklama="Henüz aktif sürüm kaydı bulunmuyor."
            />
          )}
        </CardBody>
      </Card>

      <Table
        baslik="Tüm Güncellemeler"
        kolonlar={kolonlar}
        veriler={kayitlar}
        anahtar={(k) => k.Id}
        yukleniyorMu={yukleniyor}
        islemBaslik="İşlem"
        ustAksiyon={
          <Link to="/yonetim/guncellemeler/yeni" className="ax-btn ax-btn--primary">
            Yeni Güncelleme
          </Link>
        }
        satirAksiyon={(k) => (
          <Dropdown
            ariaLabel={`${k.Versiyon} işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'duzenle',
                label: 'Düzenle',
                onClick: () => navigate(`/yonetim/guncellemeler/duzenle/${k.Id}`),
              },
              {
                id: 'pasif',
                label: 'Pasif Yap',
                dangerMi: true,
                disabledMi: !k.AktifMi,
                onClick: () => void pasifYap(k.Id),
              },
            ]}
          />
        )}
        bosBaslik="Güncelleme bulunamadı"
        bosAciklama="Henüz güncelleme kaydı yok."
      />
    </div>
  )
}

export default Guncellemeler
