import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import {
  Badge,
  Dropdown,
  Table,
  type TableColumn,
} from '../components/ui'
import type { Lisans } from '../models/Lisans'
import { lisansPasifYap, lisanslariGetir } from '../services/LisansServisi'
import { tarihGoster } from '../utils/tarihYardimcisi'

function Lisanslar() {
  const navigate = useNavigate()
  const [lisanslar, setLisanslar] = useState<Lisans[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')

  const listeyiYukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      setLisanslar(await lisanslariGetir())
    } catch {
      setHata('Lisanslar yüklenemedi. API çalışıyor mu kontrol edin.')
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
      await lisansPasifYap(id)
      await listeyiYukle()
    } catch {
      setHata('Lisans pasif yapılamadı.')
    }
  }

  const kolonlar: TableColumn<Lisans>[] = [
    { id: 'firma', baslik: 'Firma', hucre: (l) => l.FirmaAdi },
    { id: 'paket', baslik: 'Paket Adı', hucre: (l) => l.PaketAdi },
    {
      id: 'baslangic',
      baslik: 'Başlangıç',
      hucre: (l) => tarihGoster(l.BaslangicTarihi),
    },
    {
      id: 'bitis',
      baslik: 'Bitiş',
      hucre: (l) => tarihGoster(l.BitisTarihi),
    },
    {
      id: 'maxKullanici',
      baslik: 'Max Kullanıcı',
      gizle: 'md',
      hucre: (l) => l.MaksimumKullaniciSayisi,
    },
    {
      id: 'maxSube',
      baslik: 'Max Şube',
      gizle: 'md',
      hucre: (l) => l.MaxSubeSayisi,
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (l) => (
        <Badge variant={l.AktifMi ? 'success' : 'neutral'}>
          {l.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />

      <Table
        baslik="Lisans Listesi"
        kolonlar={kolonlar}
        veriler={lisanslar}
        anahtar={(l) => l.Id}
        yukleniyorMu={yukleniyor}
        islemBaslik="İşlem"
        ustAksiyon={
          <Link to="/yonetim/lisanslar/yeni" className="ax-btn ax-btn--primary">
            Yeni Lisans
          </Link>
        }
        satirAksiyon={(l) => (
          <Dropdown
            ariaLabel={`${l.FirmaAdi} lisans işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'duzenle',
                label: 'Düzenle',
                onClick: () => navigate(`/yonetim/lisanslar/duzenle/${l.Id}`),
              },
              {
                id: 'pasif',
                label: 'Pasif Yap',
                dangerMi: true,
                disabledMi: !l.AktifMi,
                onClick: () => void pasifYap(l.Id),
              },
            ]}
          />
        )}
        bosBaslik="Lisans bulunamadı"
        bosAciklama="Henüz lisans kaydı yok."
      />
    </div>
  )
}

export default Lisanslar
