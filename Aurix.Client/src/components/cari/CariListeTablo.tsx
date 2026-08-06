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
import { cariTipEtiket } from '../../models/Cari'
import type { CariDurumFiltresi, CariTipFiltresi } from '../../hooks/useCariler'
import CariFiltre from './CariFiltre'

function bakiyeGoster(tutar: number) {
  const metin = Math.abs(tutar).toLocaleString('tr-TR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })
  if (tutar > 0) {
    return <span className="ax-text-danger">{metin} ₺ borçlu</span>
  }
  if (tutar < 0) {
    return <span className="ax-text-success">{metin} ₺ alacaklı</span>
  }
  return <span className="ax-text-muted">0,00 ₺</span>
}

type Props = {
  yukleniyor: boolean
  liste: CariListe[]
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
  arama: string
  tipFiltresi: CariTipFiltresi
  durumFiltresi: CariDurumFiltresi
  onArama: (v: string) => void
  onTip: (v: CariTipFiltresi) => void
  onDurum: (v: CariDurumFiltresi) => void
  onSayfa: (s: number) => void
  onDetay: (id: number) => void
  onDuzenle: (id: number) => void
  onPasif: (id: number) => void
  onSil: (id: number) => void
  onYeni: () => void
}

function CariListeTablo({
  yukleniyor,
  liste,
  toplamKayit,
  sayfa,
  toplamSayfa,
  arama,
  tipFiltresi,
  durumFiltresi,
  onArama,
  onTip,
  onDurum,
  onSayfa,
  onDetay,
  onDuzenle,
  onPasif,
  onSil,
  onYeni,
}: Props) {
  const kolonlar: TableColumn<CariListe>[] = [
    {
      id: 'no',
      baslik: 'Cari No',
      hucre: (c) => <span className="ax-text-mono">{c.CariNo}</span>,
    },
    {
      id: 'ad',
      baslik: 'Ad / Firma',
      hucre: (c) => (
        <button type="button" className="ax-islem-link" onClick={() => onDetay(c.Id)}>
          {c.GorunenAd || '—'}
        </button>
      ),
    },
    {
      id: 'tip',
      baslik: 'Tip',
      hucre: (c) => <Badge variant="neutral">{cariTipEtiket(c.CariTipi)}</Badge>,
    },
    {
      id: 'telefon',
      baslik: 'Telefon',
      gizle: 'md',
      hucre: (c) => c.Telefon || <span className="ax-text-muted">—</span>,
    },
    {
      id: 'vergi',
      baslik: 'Vergi No',
      gizle: 'sm',
      hucre: (c) => c.VergiNumarasi || <span className="ax-text-muted">—</span>,
    },
    {
      id: 'bakiye',
      baslik: 'Bakiye',
      hucre: (c) => bakiyeGoster(c.Bakiye),
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (c) => (
        <Badge variant={durumRozetVaryanti(c.AktifMi ? 'Aktif' : 'Pasif')}>
          {c.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
    {
      id: 'islem',
      baslik: '',
      hucre: (c) => {
        const ogeler: DropdownItem[] = [
          { id: 'detay', label: 'Detay', onClick: () => onDetay(c.Id) },
          { id: 'duzenle', label: 'Düzenle', onClick: () => onDuzenle(c.Id) },
          { id: 'sep', label: '', ayiriciMi: true },
          ...(c.AktifMi
            ? [{ id: 'pasif', label: 'Pasif Yap', onClick: () => onPasif(c.Id) }]
            : []),
          { id: 'sil', label: 'Sil', onClick: () => onSil(c.Id), dangerMi: true },
        ]
        return (
          <Dropdown
            ikonMu
            hizalama="right"
            ariaLabel={`${c.GorunenAd || c.CariNo} işlemleri`}
            ogeler={ogeler}
          />
        )
      },
    },
  ]

  if (yukleniyor) {
    return <Loading metin="Cariler yükleniyor…" />
  }

  if (liste.length === 0 && toplamKayit === 0) {
    return (
      <EmptyState
        baslik="Henüz cari yok"
        aciklama="Müşteri veya tedarikçi kartı ekleyerek başlayın."
        aksiyon={
          <Button variant="primary" onClick={onYeni}>
            Yeni Cari
          </Button>
        }
      />
    )
  }

  return (
    <>
      <Table
        kolonlar={kolonlar}
        veriler={liste}
        anahtar={(c) => c.Id}
        filtreAlani={
          <CariFiltre
            arama={arama}
            tipFiltresi={tipFiltresi}
            durumFiltresi={durumFiltresi}
            onArama={onArama}
            onTip={onTip}
            onDurum={onDurum}
          />
        }
      />
      {toplamSayfa > 1 && (
        <div className="ax-sayfalama">
          <Button
            variant="outline"
            size="sm"
            disabled={sayfa <= 1}
            onClick={() => onSayfa(sayfa - 1)}
          >
            Önceki
          </Button>
          <span className="ax-text-muted">
            Sayfa {sayfa} / {toplamSayfa} ({toplamKayit} kayıt)
          </span>
          <Button
            variant="outline"
            size="sm"
            disabled={sayfa >= toplamSayfa}
            onClick={() => onSayfa(sayfa + 1)}
          >
            Sonraki
          </Button>
        </div>
      )}
    </>
  )
}

export default CariListeTablo
