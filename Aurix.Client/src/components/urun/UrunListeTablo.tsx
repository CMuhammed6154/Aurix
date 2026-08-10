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
import type { Ayar, Maden, UrunGrubu, UrunListe } from '../../models/Urun'
import { urunTipEtiket } from '../../models/Urun'
import type { UrunDurumFiltresi } from '../../hooks/useUrunler'
import UrunFiltre from './UrunFiltre'

type Props = {
  yukleniyor: boolean
  liste: UrunListe[]
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
  arama: string
  tipFiltresi: string
  grupFiltresi: number | ''
  madenFiltresi: number | ''
  ayarFiltresi: number | ''
  durumFiltresi: UrunDurumFiltresi
  gruplar: UrunGrubu[]
  madenler: Maden[]
  ayarlar: Ayar[]
  duzenleGoster: boolean
  pasifGoster: boolean
  onArama: (v: string) => void
  onTip: (v: string) => void
  onGrup: (v: number | '') => void
  onMaden: (v: number | '') => void
  onAyar: (v: number | '') => void
  onDurum: (v: UrunDurumFiltresi) => void
  onSayfa: (s: number) => void
  onDetay: (id: number) => void
  onDuzenle: (id: number) => void
  onPasif: (id: number) => void
  onYeni: () => void
  yeniGoster: boolean
}

function UrunListeTablo({
  yukleniyor,
  liste,
  toplamKayit,
  sayfa,
  toplamSayfa,
  arama,
  tipFiltresi,
  grupFiltresi,
  madenFiltresi,
  ayarFiltresi,
  durumFiltresi,
  gruplar,
  madenler,
  ayarlar,
  duzenleGoster,
  pasifGoster,
  onArama,
  onTip,
  onGrup,
  onMaden,
  onAyar,
  onDurum,
  onSayfa,
  onDetay,
  onDuzenle,
  onPasif,
  onYeni,
  yeniGoster,
}: Props) {
  const kolonlar: TableColumn<UrunListe>[] = [
    {
      id: 'urunNo',
      baslik: 'Ürün No',
      hucre: (u) => <span className="ax-text-mono">{u.UrunNo}</span>,
    },
    {
      id: 'urunAdi',
      baslik: 'Ürün Adı',
      hucre: (u) => (
        <button type="button" className="ax-urun-ad-hucre__ad" onClick={() => onDetay(u.Id)}>
          {u.UrunAdi || '—'}
        </button>
      ),
    },
    {
      id: 'tip',
      baslik: 'Ürün Tipi',
      hucre: (u) => <Badge variant="neutral">{urunTipEtiket(u.UrunTipi)}</Badge>,
    },
    {
      id: 'grup',
      baslik: 'Grup',
      hucre: (u) => u.UrunGrubuAdi || '—',
    },
    {
      id: 'maden',
      baslik: 'Maden',
      hucre: (u) => u.MadenAdi || '—',
    },
    {
      id: 'ayar',
      baslik: 'Ayar',
      hucre: (u) => u.AyarAdi || '—',
    },
    {
      id: 'gram',
      baslik: 'Gram',
      hucre: (u) =>
        u.Gram != null
          ? u.Gram.toLocaleString('tr-TR', { maximumFractionDigits: 4 })
          : '—',
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (u) => (
        <Badge variant={durumRozetVaryanti(u.AktifMi ? 'aktif' : 'pasif')}>
          {u.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
    {
      id: 'islem',
      baslik: 'İşlemler',
      hucre: (u) => {
        const ogeler: DropdownItem[] = [
          { id: 'goruntule', label: 'Görüntüle', onClick: () => onDetay(u.Id) },
        ]
        if (duzenleGoster) {
          ogeler.push({ id: 'duzenle', label: 'Düzenle', onClick: () => onDuzenle(u.Id) })
        }
        if (pasifGoster && u.AktifMi) {
          ogeler.push({
            id: 'pasif',
            label: 'Pasifleştir',
            onClick: () => onPasif(u.Id),
            dangerMi: true,
          })
        }
        return <Dropdown ikonMu hizalama="right" ariaLabel="İşlemler" ogeler={ogeler} />
      },
    },
  ]

  if (yukleniyor && liste.length === 0) {
    return <Loading metin="Ürünler yükleniyor…" />
  }

  return (
    <div className={yukleniyor ? 'ax-urun-liste ax-urun-liste--yukleniyor' : 'ax-urun-liste'}>
      <Table
        kolonlar={kolonlar}
        veriler={liste}
        anahtar={(u) => u.Id}
        filtreAlani={
          <UrunFiltre
            arama={arama}
            tipFiltresi={tipFiltresi}
            grupFiltresi={grupFiltresi}
            madenFiltresi={madenFiltresi}
            ayarFiltresi={ayarFiltresi}
            durumFiltresi={durumFiltresi}
            gruplar={gruplar}
            madenler={madenler}
            ayarlar={ayarlar}
            onArama={onArama}
            onTip={onTip}
            onGrup={onGrup}
            onMaden={onMaden}
            onAyar={onAyar}
            onDurum={onDurum}
          />
        }
      />

      {!yukleniyor && liste.length === 0 ? (
        <EmptyState
          baslik="Ürün bulunamadı"
          aciklama="Filtreleri değiştirin veya yeni ürün ekleyin."
          aksiyon={
            yeniGoster ? (
              <Button variant="primary" onClick={onYeni}>
                Yeni Ürün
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
              disabled={yukleniyor || (toplamSayfa > 0 ? sayfa >= toplamSayfa : true)}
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

export default UrunListeTablo
