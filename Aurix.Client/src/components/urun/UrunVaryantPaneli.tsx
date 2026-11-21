import { Badge, Button, EmptyState, FormField, Input, Table, type TableColumn, durumRozetVaryanti } from '../ui'
import type { UrunListe } from '../../models/Urun'

type Props = {
  anaUrunId?: number | null
  anaUrunAdi?: string | null
  anaUrunNo?: string | null
  varyantEtiketi: string
  onVaryantEtiketi: (v: string) => void
  duzenlemeMi?: boolean
  varyantlar: UrunListe[]
  onYeniVaryant: () => void
  onVaryantGoster: (id: number) => void
}

function UrunVaryantPaneli({
  anaUrunId,
  anaUrunAdi,
  anaUrunNo,
  varyantEtiketi,
  onVaryantEtiketi,
  duzenlemeMi,
  varyantlar,
  onYeniVaryant,
  onVaryantGoster,
}: Props) {
  if (anaUrunId) {
    return (
      <div className="ax-urun-tas">
        <div className="ax-urun-bolum-baslik">
          <div>
            <h2 className="ax-urun-bolum-baslik__title">Varyant Bilgisi</h2>
            <p className="ax-text-muted ax-urun-bolum-baslik__aciklama">
              Bu ürün, aşağıdaki ana ürünün varyantıdır — bağımsız stok kodu ve barkoda sahiptir.
            </p>
          </div>
        </div>
        <div className="ax-form-grid">
          <FormField label="Ana Ürün">
            <Input
              value={anaUrunAdi ? `${anaUrunNo ? anaUrunNo + ' — ' : ''}${anaUrunAdi}` : `#${anaUrunId}`}
              readOnly
              disabled
            />
          </FormField>
          <FormField
            label="Varyant Etiketi"
            htmlFor="varyantEtiketi"
            aciklama='Örn. "22 Ayar / 5 gr", "Kırmızı Taş"'
          >
            <Input
              id="varyantEtiketi"
              value={varyantEtiketi}
              onChange={(e) => onVaryantEtiketi(e.target.value)}
              maxLength={100}
            />
          </FormField>
        </div>
      </div>
    )
  }

  if (!duzenlemeMi) {
    return (
      <EmptyState
        baslik="Varyantlar"
        aciklama="Bu ürün kaydedildikten sonra, aynı modelin farklı ayar/gram/taş/ölçü varyantlarını ekleyebilirsiniz."
      />
    )
  }

  const kolonlar: TableColumn<UrunListe>[] = [
    { id: 'urunNo', baslik: 'Ürün No', hucre: (v) => <span className="ax-text-mono">{v.UrunNo}</span> },
    {
      id: 'ad',
      baslik: 'Ürün Adı',
      hucre: (v) => (
        <button type="button" className="ax-urun-ad-hucre__ad" onClick={() => onVaryantGoster(v.Id)}>
          {v.UrunAdi}
        </button>
      ),
    },
    { id: 'etiket', baslik: 'Varyant Etiketi', hucre: (v) => v.VaryantEtiketi || '—' },
    {
      id: 'gram',
      baslik: 'Gram',
      hucre: (v) => (v.Gram != null ? v.Gram.toLocaleString('tr-TR', { maximumFractionDigits: 4 }) : '—'),
    },
    { id: 'ayar', baslik: 'Ayar', hucre: (v) => v.AyarAdi || '—' },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (v) => (
        <Badge variant={durumRozetVaryanti(v.AktifMi ? 'aktif' : 'pasif')}>
          {v.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
  ]

  return (
    <div className="ax-urun-tas">
      <div className="ax-urun-bolum-baslik">
        <div>
          <h2 className="ax-urun-bolum-baslik__title">Varyantlar</h2>
          <p className="ax-text-muted ax-urun-bolum-baslik__aciklama">
            Aynı modelin farklı ayar / gram / taş / ölçü / renk varyantları — her biri bağımsız
            stok kodu ve barkoda sahiptir.
          </p>
        </div>
        <Button variant="primary" size="sm" onClick={onYeniVaryant}>
          Yeni Varyant Ekle
        </Button>
      </div>

      {varyantlar.length === 0 ? (
        <EmptyState
          baslik="Varyant yok"
          aciklama="Yeni Varyant Ekle ile bu ürünün varyantlarını tanımlayın."
        />
      ) : (
        <div className="ax-urun-tas__tablo">
          <Table kolonlar={kolonlar} veriler={varyantlar} anahtar={(v) => v.Id} />
        </div>
      )}
    </div>
  )
}

export default UrunVaryantPaneli
