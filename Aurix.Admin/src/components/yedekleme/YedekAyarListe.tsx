import { Badge, Dropdown, Table, type TableColumn } from '../ui'
import type { YedeklemeAyar } from '../../models/YedeklemeAyar'
import { tarihSaatGoster } from '../../utils/tarihYardimcisi'
import { yedekPeriyotEtiket } from './yedeklemeYardimci'

type Props = {
  ayarlar: YedeklemeAyar[]
  yukleniyor: boolean
  onEkle: () => void
  onDuzenle: (a: YedeklemeAyar) => void
  onSil: (a: YedeklemeAyar) => void
}

function YedekAyarListe({ ayarlar, yukleniyor, onEkle, onDuzenle, onSil }: Props) {
  const ayarKolonlar: TableColumn<YedeklemeAyar>[] = [
    { id: 'firma', baslik: 'Firma', hucre: (a) => a.FirmaAdi || '—' },
    {
      id: 'periyot',
      baslik: 'Periyot',
      hucre: (a) => yedekPeriyotEtiket(a.YedeklemePeriyodu),
    },
    { id: 'saat', baslik: 'Saat', hucre: (a) => a.CalismaSaati },
    {
      id: 'saklama',
      baslik: 'Saklama (gün)',
      gizle: 'md',
      hucre: (a) => a.SaklamaGunSayisi,
    },
    {
      id: 'sonraki',
      baslik: 'Sonraki çalışma',
      gizle: 'sm',
      hucre: (a) =>
        a.SonrakiCalismaTarihi ? tarihSaatGoster(a.SonrakiCalismaTarihi) : '—',
    },
    {
      id: 'aktif',
      baslik: 'Durum',
      hucre: (a) => (
        <Badge variant={a.AktifMi ? 'success' : 'neutral'}>
          {a.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
  ]

  return (
    <div style={{ marginTop: 'var(--ax-space-5)' }}>
      <Table
        baslik="Otomatik yedekleme"
        kolonlar={ayarKolonlar}
        veriler={ayarlar}
        anahtar={(a) => a.Id}
        yukleniyorMu={yukleniyor}
        islemBaslik="İşlem"
        ustAksiyon={
          <button type="button" className="ax-btn ax-btn--primary" onClick={onEkle}>
            Zamanlama Ekle
          </button>
        }
        satirAksiyon={(a) => (
          <Dropdown
            ariaLabel={`${a.FirmaAdi} ayar işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'duzenle',
                label: 'Düzenle',
                onClick: () => onDuzenle(a),
              },
              { id: 'sep', label: '', ayiriciMi: true },
              {
                id: 'sil',
                label: 'Sil',
                dangerMi: true,
                onClick: () => onSil(a),
              },
            ]}
          />
        )}
        bosBaslik="Zamanlama yok"
        bosAciklama="Zamanlama Ekle ile otomatik pg_dump planı tanımlayın."
      />
    </div>
  )
}

export default YedekAyarListe
