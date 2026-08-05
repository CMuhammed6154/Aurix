import { Badge, Dropdown, Table, type TableColumn } from '../ui'
import type { YedekKayit } from '../../models/YedekKayit'
import { tarihSaatGoster } from '../../utils/tarihYardimcisi'
import {
  yedekBoyutGoster,
  yedekDurumEtiket,
  yedekDurumRozet,
} from './yedeklemeYardimci'

type Props = {
  kayitlar: YedekKayit[]
  yukleniyor: boolean
  onYedekAl: () => void
  onIndir: (k: YedekKayit) => void
  onSil: (k: YedekKayit) => void
}

function YedekListe({ kayitlar, yukleniyor, onYedekAl, onIndir, onSil }: Props) {
  const kolonlar: TableColumn<YedekKayit>[] = [
    { id: 'firma', baslik: 'Firma', hucre: (k) => k.FirmaAdi || '—' },
    {
      id: 'tarih',
      baslik: 'Yedek Tarihi',
      hucre: (k) => tarihSaatGoster(k.OlusturmaTarihi),
    },
    { id: 'boyut', baslik: 'Boyut', hucre: (k) => yedekBoyutGoster(k.DosyaBoyutu) },
    {
      id: 'tur',
      baslik: 'Tür',
      gizle: 'md',
      hucre: (k) => k.YedekTuru,
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (k) => (
        <Badge variant={yedekDurumRozet(k.Durum)}>{yedekDurumEtiket(k.Durum)}</Badge>
      ),
    },
  ]

  return (
    <Table
      baslik="Yedek geçmişi"
      kolonlar={kolonlar}
      veriler={kayitlar}
      anahtar={(k) => k.Id}
      yukleniyorMu={yukleniyor}
      islemBaslik="İşlem"
      ustAksiyon={
        <button type="button" className="ax-btn ax-btn--primary" onClick={onYedekAl}>
          Yedek Al
        </button>
      }
      satirAksiyon={(k) => (
        <Dropdown
          ariaLabel={`${k.DosyaAdi} işlemleri`}
          ikonMu
          ogeler={[
            {
              id: 'indir',
              label: 'İndir',
              disabledMi: k.Durum !== 'Tamamlandi',
              onClick: () => onIndir(k),
            },
            { id: 'sep', label: '', ayiriciMi: true },
            {
              id: 'sil',
              label: 'Sil',
              dangerMi: true,
              onClick: () => onSil(k),
            },
          ]}
        />
      )}
      bosBaslik="Yedek kaydı yok"
      bosAciklama="Yedek Al ile merkez veya firma veritabanı yedeği oluşturun."
    />
  )
}

export default YedekListe
