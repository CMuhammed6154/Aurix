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
import type { CariListe } from '../../models/Cari'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { SatisListe } from '../../models/Satis'
import { satisDurumEtiket, satisTamamlandiMi, satisTaslakMi } from '../../models/Satis'
import SatisFiltre from './SatisFiltre'

type Props = {
  yukleniyor: boolean
  liste: SatisListe[]
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
  arama: string
  cariFiltresi: number | ''
  subeFiltresi: number | ''
  durumFiltresi: string
  baslangicTarihi: string
  bitisTarihi: string
  subeler: FirmaSubeOzet[]
  cariler: CariListe[]
  duzenleGoster: boolean
  tamamlaGoster: boolean
  iptalGoster: boolean
  yeniGoster: boolean
  onArama: (v: string) => void
  onCari: (v: number | '') => void
  onSube: (v: number | '') => void
  onDurum: (v: string) => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onSayfa: (s: number) => void
  onDetay: (id: number) => void
  onDuzenle: (id: number) => void
  onTamamla: (id: number) => void
  onIptal: (id: number) => void
  onYeni: () => void
}

function para(n: number, pb: string) {
  return `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
}

function tarih(iso: string | null | undefined) {
  if (!iso) return '—'
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return iso.slice(0, 10)
  return d.toLocaleDateString('tr-TR')
}

function SatisListeTablo({
  yukleniyor,
  liste,
  toplamKayit,
  sayfa,
  toplamSayfa,
  arama,
  cariFiltresi,
  subeFiltresi,
  durumFiltresi,
  baslangicTarihi,
  bitisTarihi,
  subeler,
  cariler,
  duzenleGoster,
  tamamlaGoster,
  iptalGoster,
  yeniGoster,
  onArama,
  onCari,
  onSube,
  onDurum,
  onBaslangic,
  onBitis,
  onSayfa,
  onDetay,
  onDuzenle,
  onTamamla,
  onIptal,
  onYeni,
}: Props) {
  const kolonlar: TableColumn<SatisListe>[] = [
    {
      id: 'no',
      baslik: 'Satış No',
      hucre: (s) => <span className="ax-text-mono">{s.SatisNo}</span>,
    },
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (s) => tarih(s.SatisTarihi),
    },
    {
      id: 'cari',
      baslik: 'Cari',
      hucre: (s) => s.CariAdi || '—',
    },
    {
      id: 'sube',
      baslik: 'Şube',
      hucre: (s) => s.SubeAdi || '—',
    },
    {
      id: 'toplam',
      baslik: 'Genel Toplam',
      hucre: (s) => para(s.GenelToplam, s.ParaBirimi),
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (s) => (
        <Badge variant={durumRozetVaryanti(satisDurumEtiket(s.Durum))}>
          {satisDurumEtiket(s.Durum)}
        </Badge>
      ),
    },
    {
      id: 'islem',
      baslik: 'İşlemler',
      hucre: (s) => {
        const ogeler: DropdownItem[] = [
          { id: 'detay', label: 'Detay', onClick: () => onDetay(s.Id) },
        ]
        if (duzenleGoster && satisTaslakMi(s.Durum)) {
          ogeler.push({ id: 'duzenle', label: 'Düzenle', onClick: () => onDuzenle(s.Id) })
        }
        if (tamamlaGoster && satisTaslakMi(s.Durum)) {
          ogeler.push({ id: 'tamamla', label: 'Tamamla', onClick: () => onTamamla(s.Id) })
        }
        if (iptalGoster && satisTamamlandiMi(s.Durum)) {
          ogeler.push({ id: 'iptal', label: 'İptal', onClick: () => onIptal(s.Id) })
        }
        return <Dropdown ikonMu hizalama="right" ariaLabel="İşlemler" ogeler={ogeler} />
      },
    },
  ]

  if (yukleniyor && liste.length === 0) {
    return <Loading metin="Satış kayıtları yükleniyor…" />
  }

  return (
    <div className={yukleniyor ? 'ax-satis-liste ax-satis-liste--yukleniyor' : 'ax-satis-liste'}>
      <Table
        kolonlar={kolonlar}
        veriler={liste}
        anahtar={(s) => s.Id}
        filtreAlani={
          <SatisFiltre
            arama={arama}
            cariFiltresi={cariFiltresi}
            subeFiltresi={subeFiltresi}
            durumFiltresi={durumFiltresi}
            baslangicTarihi={baslangicTarihi}
            bitisTarihi={bitisTarihi}
            subeler={subeler}
            cariler={cariler}
            onArama={onArama}
            onCari={onCari}
            onSube={onSube}
            onDurum={onDurum}
            onBaslangic={onBaslangic}
            onBitis={onBitis}
          />
        }
      />

      {!yukleniyor && liste.length === 0 ? (
        <EmptyState
          baslik="Satış kaydı bulunamadı"
          aciklama="Filtreleri değiştirin veya yeni satış ekleyin."
          aksiyon={
            yeniGoster ? (
              <Button variant="primary" onClick={onYeni}>
                Yeni Satış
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

export default SatisListeTablo
