import { useAuth } from '../../auth/AuthContext'
import type { CariHareket } from '../../models/Cari'
import { CARI_HAREKET_TIPLERI } from '../../models/Cari'
import {
  Button,
  DatePicker,
  EmptyState,
  Loading,
  Select,
  Table,
  type SelectOption,
  type TableColumn,
} from '../ui'

type Props = {
  hareketler: CariHareket[]
  yukleniyor: boolean
  baslangicTarihi: string
  bitisTarihi: string
  hareketTipi: string
  sayfa: number
  toplam: number
  bakiye: { borc: number; alacak: number; net: number }
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onTip: (v: string) => void
  onSayfa: (s: number) => void
  onYenile: () => void
}

const tipSecenekleri: SelectOption[] = [
  { value: '', label: 'Tüm işlemler' },
  ...CARI_HAREKET_TIPLERI.map((t) => ({ value: t.deger, label: t.etiket })),
]

function para(n: number) {
  return n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function tarihGoster(iso: string) {
  try {
    return new Date(iso).toLocaleDateString('tr-TR')
  } catch {
    return iso
  }
}

function CariHareketPaneli({
  hareketler,
  yukleniyor,
  baslangicTarihi,
  bitisTarihi,
  hareketTipi,
  sayfa,
  toplam,
  bakiye,
  onBaslangic,
  onBitis,
  onTip,
  onSayfa,
  onYenile,
}: Props) {
  const { oturum, aktifSube, aktifSubeSec } = useAuth()
  const subeler = oturum?.Subeler ?? []
  const cokluSube = subeler.length > 1

  const subeAdi = (subeId: number) =>
    subeler.find((s) => s.SubeId === subeId)?.SubeAdi ?? String(subeId)

  const subeSecenekleri: SelectOption[] = subeler.map((s) => ({
    value: String(s.SubeId),
    label: s.SubeAdi,
  }))

  const kolonlar: TableColumn<CariHareket>[] = [
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (h) => tarihGoster(h.HareketTarihi),
    },
    {
      id: 'sube',
      baslik: 'Şube',
      gizle: 'sm',
      hucre: (h) => subeAdi(h.SubeId),
    },
    { id: 'tip', baslik: 'Tip', hucre: (h) => h.HareketTipi },
    {
      id: 'aciklama',
      baslik: 'Açıklama',
      hucre: (h) => h.Aciklama || '—',
    },
    {
      id: 'borc',
      baslik: 'Borç',
      hucre: (h) => (h.Borc > 0 ? para(h.Borc) : '—'),
    },
    {
      id: 'alacak',
      baslik: 'Alacak',
      hucre: (h) => (h.Alacak > 0 ? para(h.Alacak) : '—'),
    },
  ]

  return (
    <div>
      <div className="ax-filtre-satir" style={{ marginBottom: '1rem' }}>
        {cokluSube && aktifSube && (
          <Select
            options={subeSecenekleri}
            value={String(aktifSube.SubeId)}
            onChange={(e) => {
              aktifSubeSec(Number(e.target.value))
              onSayfa(1)
            }}
            aria-label="Şube"
          />
        )}
        {!cokluSube && aktifSube && (
          <span className="ax-text-muted">Şube: {aktifSube.SubeAdi}</span>
        )}
        <DatePicker
          value={baslangicTarihi}
          onChange={(e) => onBaslangic(e.target.value)}
          aria-label="Başlangıç"
        />
        <DatePicker
          value={bitisTarihi}
          onChange={(e) => onBitis(e.target.value)}
          aria-label="Bitiş"
        />
        <Select
          options={tipSecenekleri}
          value={hareketTipi}
          onChange={(e) => {
            onTip(e.target.value)
            onSayfa(1)
          }}
          aria-label="Hareket tipi"
        />
        <Button variant="outline" size="sm" onClick={onYenile}>
          Uygula
        </Button>
      </div>

      <div className="ax-stat-grid ax-stat-grid--3" style={{ marginBottom: '1rem' }}>
        <div className="ax-form-card" style={{ padding: '0.75rem 1rem' }}>
          <div className="ax-text-muted">Borç toplamı</div>
          <strong>{para(bakiye.borc)}</strong>
        </div>
        <div className="ax-form-card" style={{ padding: '0.75rem 1rem' }}>
          <div className="ax-text-muted">Alacak toplamı</div>
          <strong>{para(bakiye.alacak)}</strong>
        </div>
        <div className="ax-form-card" style={{ padding: '0.75rem 1rem' }}>
          <div className="ax-text-muted">Bakiye (Borç − Alacak)</div>
          <strong className="ax-text-value">{para(bakiye.net)}</strong>
        </div>
      </div>

      {yukleniyor ? (
        <Loading metin="Hareketler yükleniyor…" />
      ) : hareketler.length === 0 ? (
        <EmptyState
          baslik="Hareket yok"
          aciklama="Seçilen filtrelerde cari hareket bulunamadı."
        />
      ) : (
        <>
          <Table kolonlar={kolonlar} veriler={hareketler} anahtar={(h) => h.Id} />
          {toplam > 20 && (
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
                Sayfa {sayfa} · {toplam} kayıt
              </span>
              <Button
                variant="outline"
                size="sm"
                disabled={sayfa * 20 >= toplam}
                onClick={() => onSayfa(sayfa + 1)}
              >
                Sonraki
              </Button>
            </div>
          )}
        </>
      )}
    </div>
  )
}

export default CariHareketPaneli
