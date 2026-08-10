import {
  Badge,
  Button,
  Dropdown,
  EmptyState,
  Loading,
  Table,
  type DropdownItem,
  type TableColumn,
  durumRozetVaryanti,
} from '../ui'
import type { TamirListe } from '../../models/Tamir'
import { tamirDurumEtiket } from '../../models/Tamir'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import TamirFiltre from './TamirFiltre'

type Props = {
  yukleniyor: boolean
  liste: TamirListe[]
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
  arama: string
  durumFiltresi: string
  subeFiltresi: number | ''
  kabulBaslangic: string
  kabulBitis: string
  subeler: FirmaSubeOzet[]
  duzenleGoster: boolean
  yeniGoster: boolean
  onArama: (v: string) => void
  onDurum: (v: string) => void
  onSube: (v: number | '') => void
  onKabulBaslangic: (v: string) => void
  onKabulBitis: (v: string) => void
  onSayfa: (s: number) => void
  onDetay: (id: number) => void
  onDuzenle: (id: number) => void
  onYeni: () => void
}

function para(n: number | null | undefined) {
  if (n == null) return '—'
  return n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function tarih(iso: string | null | undefined) {
  if (!iso) return '—'
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return iso.slice(0, 10)
  return d.toLocaleDateString('tr-TR')
}

function TamirListeTablo({
  yukleniyor,
  liste,
  toplamKayit,
  sayfa,
  toplamSayfa,
  arama,
  durumFiltresi,
  subeFiltresi,
  kabulBaslangic,
  kabulBitis,
  subeler,
  duzenleGoster,
  yeniGoster,
  onArama,
  onDurum,
  onSube,
  onKabulBaslangic,
  onKabulBitis,
  onSayfa,
  onDetay,
  onDuzenle,
  onYeni,
}: Props) {
  const kolonlar: TableColumn<TamirListe>[] = [
    {
      id: 'no',
      baslik: 'Tamir No',
      hucre: (t) => <span className="ax-text-mono">{t.TamirNo}</span>,
    },
    {
      id: 'musteri',
      baslik: 'Müşteri',
      hucre: (t) => t.CariAdi || '—',
    },
    {
      id: 'urun',
      baslik: 'Ürün',
      hucre: (t) => (
        <span>
          <span className="ax-text-mono">{t.UrunNo || ''}</span>
          {t.UrunAdi ? ` · ${t.UrunAdi}` : ''}
        </span>
      ),
    },
    {
      id: 'sube',
      baslik: 'Şube',
      hucre: (t) => t.SubeAdi || '—',
    },
    {
      id: 'kabul',
      baslik: 'Kabul',
      hucre: (t) => tarih(t.KabulTarihi),
    },
    {
      id: 'tahmini',
      baslik: 'Tahmini Teslim',
      hucre: (t) => tarih(t.TahminiTeslimTarihi),
    },
    {
      id: 'maliyet',
      baslik: 'Maliyet',
      hucre: (t) => para(t.Maliyet),
    },
    {
      id: 'musteriFiyat',
      baslik: 'Müşteri Fiyatı',
      hucre: (t) => para(t.MusteriFiyati),
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (t) => (
        <Badge variant={durumRozetVaryanti(tamirDurumEtiket(t.Durum))}>
          {tamirDurumEtiket(t.Durum)}
        </Badge>
      ),
    },
    {
      id: 'islem',
      baslik: 'İşlemler',
      hucre: (t) => {
        const ogeler: DropdownItem[] = [
          { id: 'goruntule', label: 'Görüntüle', onClick: () => onDetay(t.Id) },
        ]
        if (duzenleGoster && t.Durum !== 'TeslimEdildi' && t.Durum !== 'Iptal') {
          ogeler.push({ id: 'duzenle', label: 'Düzenle', onClick: () => onDuzenle(t.Id) })
        }
        return <Dropdown ikonMu hizalama="right" ariaLabel="İşlemler" ogeler={ogeler} />
      },
    },
  ]

  if (yukleniyor && liste.length === 0) {
    return <Loading metin="Tamir kayıtları yükleniyor…" />
  }

  return (
    <div className={yukleniyor ? 'ax-tamir-liste ax-tamir-liste--yukleniyor' : 'ax-tamir-liste'}>
      <Table
        kolonlar={kolonlar}
        veriler={liste}
        anahtar={(t) => t.Id}
        filtreAlani={
          <TamirFiltre
            arama={arama}
            durumFiltresi={durumFiltresi}
            subeFiltresi={subeFiltresi}
            kabulBaslangic={kabulBaslangic}
            kabulBitis={kabulBitis}
            subeler={subeler}
            onArama={onArama}
            onDurum={onDurum}
            onSube={onSube}
            onKabulBaslangic={onKabulBaslangic}
            onKabulBitis={onKabulBitis}
          />
        }
      />

      {!yukleniyor && liste.length === 0 ? (
        <EmptyState
          baslik="Tamir kaydı bulunamadı"
          aciklama="Filtreleri değiştirin veya yeni tamir kaydı ekleyin."
          aksiyon={
            yeniGoster ? (
              <Button variant="primary" onClick={onYeni}>
                Yeni Tamir
              </Button>
            ) : undefined
          }
        />
      ) : null}

      {toplamKayit > 0 ? (
        <div className="ax-sayfalama">
          <div className="ax-sayfalama__ozet">
            Toplam {toplamKayit} kayıt · Sayfa {sayfa}
            {toplamSayfa > 0 ? ` / ${toplamSayfa}` : ''}
          </div>
          <div className="ax-sayfalama__aksiyonlar">
            <Button
              variant="outline"
              size="sm"
              disabled={sayfa <= 1 || yukleniyor}
              onClick={() => onSayfa(sayfa - 1)}
            >
              Önceki
            </Button>
            <Button
              variant="outline"
              size="sm"
              disabled={sayfa >= toplamSayfa || yukleniyor}
              onClick={() => onSayfa(sayfa + 1)}
            >
              Sonraki
            </Button>
          </div>
        </div>
      ) : null}
    </div>
  )
}

export default TamirListeTablo
