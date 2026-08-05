import { Badge, Dropdown, Table, type TableColumn, durumRozetVaryanti } from '../ui'
import type { HataLog } from '../../models/HataLog'
import { tarihSaatGoster } from '../../utils/tarihYardimcisi'
import { hataLogDurumEtiket } from './hataLogYardimci'

type Props = {
  kayitlar: HataLog[]
  yukleniyor: boolean
  onDetay: (id: string) => void
  onDurum: (id: string, durum: string) => void
}

function HataLogListe({ kayitlar, yukleniyor, onDetay, onDurum }: Props) {
  const kolonlar: TableColumn<HataLog>[] = [
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (k) => tarihSaatGoster(k.OlusturmaTarihi),
    },
    {
      id: 'kod',
      baslik: 'Hata Kodu',
      hucre: (k) => <code className="ax-hata-kod">{k.HataKodu}</code>,
    },
    {
      id: 'firma',
      baslik: 'Firma',
      gizle: 'md',
      hucre: (k) => k.FirmaAdi || (k.FirmaId != null ? `#${k.FirmaId}` : '—'),
    },
    {
      id: 'kullanici',
      baslik: 'Kullanıcı',
      gizle: 'sm',
      hucre: (k) => (k.KullaniciId != null ? String(k.KullaniciId) : '—'),
    },
    {
      id: 'mesaj',
      baslik: 'Mesaj',
      hucre: (k) => (
        <span className="ax-hata-mesaj" title={k.HataMesaji}>
          {k.HataMesaji}
        </span>
      ),
    },
    {
      id: 'durum',
      baslik: 'Durum',
      genislik: '120px',
      hucre: (k) => (
        <Badge variant={durumRozetVaryanti(k.Durum)}>
          {hataLogDurumEtiket(k.Durum)}
        </Badge>
      ),
    },
  ]

  return (
    <Table
      baslik="Hata Logları"
      kolonlar={kolonlar}
      veriler={kayitlar}
      anahtar={(k) => k.Id}
      yukleniyorMu={yukleniyor}
      islemBaslik="İşlem"
      satirAksiyon={(k) => (
        <Dropdown
          ariaLabel={`${k.HataKodu} işlemleri`}
          ikonMu
          ogeler={[
            {
              id: 'detay',
              label: 'Detay',
              onClick: () => onDetay(k.Id),
            },
            { id: 'sep', label: '', ayiriciMi: true },
            {
              id: 'incelendi',
              label: 'İncelendi Yap',
              onClick: () => onDurum(k.Id, 'Incelendi'),
            },
            {
              id: 'cozuldu',
              label: 'Çözüldü Yap',
              onClick: () => onDurum(k.Id, 'Cozuldu'),
            },
            {
              id: 'gormez',
              label: 'Görmezden Gel',
              dangerMi: true,
              onClick: () => onDurum(k.Id, 'GormezdenGelindi'),
            },
          ]}
        />
      )}
      bosBaslik="Hata kaydı yok"
      bosAciklama="Filtreleri değiştirin veya henüz yakalanmış hata bulunmuyor."
    />
  )
}

export default HataLogListe
