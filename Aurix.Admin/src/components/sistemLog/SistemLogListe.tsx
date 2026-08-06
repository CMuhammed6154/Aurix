import { Badge, Dropdown, Table, type TableColumn } from '../ui'
import type { SistemLog } from '../../models/SistemLog'
import { tarihSaatGoster } from '../../utils/tarihYardimcisi'

type Props = {
  kayitlar: SistemLog[]
  yukleniyor: boolean
  onDetay: (kayit: SistemLog) => void
}

function SistemLogListe({ kayitlar, yukleniyor, onDetay }: Props) {
  const kolonlar: TableColumn<SistemLog>[] = [
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (k) => tarihSaatGoster(k.OlusturmaTarihi),
    },
    {
      id: 'kullanici',
      baslik: 'Kullanıcı',
      hucre: (k) => k.KullaniciAdi || '—',
    },
    {
      id: 'firma',
      baslik: 'Firma',
      gizle: 'md',
      hucre: (k) => k.FirmaAdi || '—',
    },
    {
      id: 'modul',
      baslik: 'Modül',
      hucre: (k) => k.Modul || '—',
    },
    {
      id: 'islem',
      baslik: 'İşlem',
      hucre: (k) => k.Islem,
    },
    {
      id: 'basari',
      baslik: 'Sonuç',
      hucre: (k) => (
        <Badge variant={k.BasariliMi ? 'success' : 'danger'}>
          {k.BasariliMi ? 'Başarılı' : 'Başarısız'}
        </Badge>
      ),
    },
    {
      id: 'ip',
      baslik: 'IP',
      gizle: 'sm',
      hucre: (k) => k.IpAdresi || '—',
    },
  ]

  return (
    <Table
      baslik="Sistem Logları"
      kolonlar={kolonlar}
      veriler={kayitlar}
      anahtar={(k) => k.Id}
      yukleniyorMu={yukleniyor}
      islemBaslik="İşlem"
      satirAksiyon={(k) => (
        <Dropdown
          ariaLabel={`${k.Islem} log işlemleri`}
          ikonMu
          ogeler={[
            {
              id: 'detay',
              label: 'Detay',
              onClick: () => onDetay(k),
            },
          ]}
        />
      )}
      bosBaslik="Log kaydı yok"
      bosAciklama="Filtreleri değiştirin veya henüz kayıt bulunmuyor."
    />
  )
}

export default SistemLogListe
