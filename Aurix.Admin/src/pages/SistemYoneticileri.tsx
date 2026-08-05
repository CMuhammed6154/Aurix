import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import {
  Badge,
  Dropdown,
  Table,
  type TableColumn,
} from '../components/ui'
import type { SistemYoneticisi } from '../models/SistemYoneticisi'
import {
  sistemYoneticisiPasifYap,
  sistemYoneticileriniGetir,
} from '../services/SistemYoneticisiServisi'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

function SistemYoneticileri() {
  const navigate = useNavigate()
  const [yoneticiler, setYoneticiler] = useState<SistemYoneticisi[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')

  const listeyiYukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      setYoneticiler(await sistemYoneticileriniGetir())
    } catch {
      setHata('Sistem yöneticileri yüklenemedi. API çalışıyor mu kontrol edin.')
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    void listeyiYukle()
  }, [listeyiYukle])

  async function pasifYap(id: number) {
    try {
      setHata('')
      await sistemYoneticisiPasifYap(id)
      await listeyiYukle()
    } catch {
      setHata('Yönetici pasif yapılamadı.')
    }
  }

  const kolonlar: TableColumn<SistemYoneticisi>[] = [
    { id: 'ad', baslik: 'Ad Soyad', hucre: (y) => y.AdSoyad },
    { id: 'email', baslik: 'Email', hucre: (y) => y.Email },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (y) => (
        <Badge variant={y.AktifMi ? 'success' : 'neutral'}>
          {y.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
    {
      id: 'tarih',
      baslik: 'Oluşturma Tarihi',
      gizle: 'sm',
      hucre: (y) => tarihSaatGoster(y.OlusturmaTarihi),
    },
  ]

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />

      <Table
        baslik="Sistem Yöneticileri"
        kolonlar={kolonlar}
        veriler={yoneticiler}
        anahtar={(y) => y.Id}
        yukleniyorMu={yukleniyor}
        islemBaslik="İşlem"
        ustAksiyon={
          <Link
            to="/yonetim/sistem-yoneticileri/yeni"
            className="ax-btn ax-btn--primary"
          >
            Yeni Yönetici
          </Link>
        }
        satirAksiyon={(y) => (
          <Dropdown
            ariaLabel={`${y.AdSoyad} işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'duzenle',
                label: 'Düzenle',
                onClick: () =>
                  navigate(`/yonetim/sistem-yoneticileri/duzenle/${y.Id}`),
              },
              {
                id: 'pasif',
                label: 'Pasif Yap',
                dangerMi: true,
                disabledMi: !y.AktifMi,
                onClick: () => void pasifYap(y.Id),
              },
            ]}
          />
        )}
        bosBaslik="Yönetici bulunamadı"
        bosAciklama="Henüz sistem yöneticisi kaydı yok."
      />
    </div>
  )
}

export default SistemYoneticileri
