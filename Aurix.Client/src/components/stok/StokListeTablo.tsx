import { Badge, Button, Dropdown, Table, type DropdownItem, type TableColumn } from '../ui'
import type { StokHareketListe, StokListe } from '../../models/Stok'
import { stokHareketTipiEtiket } from '../../models/Stok'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { StokSekme } from '../../hooks/useStoklar'
import StokFiltre from './StokFiltre'

type Props = {
  sekme: StokSekme
  yukleniyor: boolean
  liste: StokListe[]
  hareketler: StokHareketListe[]
  toplamKayit: number
  sayfa: number
  sayfaBoyutu: number
  arama: string
  subeFiltresi: number | ''
  hareketTipiFiltresi: string
  subeler: FirmaSubeOzet[]
  girisGoster: boolean
  cikisGoster: boolean
  onArama: (v: string) => void
  onSube: (v: number | '') => void
  onHareketTipi: (v: string) => void
  onSekme: (v: StokSekme) => void
  onSayfa: (s: number) => void
  onGiris: (satir?: StokListe) => void
  onCikis: (satir?: StokListe) => void
}

function sayi(n: number | null | undefined) {
  if (n == null) return '—'
  return n.toLocaleString('tr-TR', { maximumFractionDigits: 4 })
}

function tarih(iso: string | null | undefined) {
  if (!iso) return '—'
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return iso.slice(0, 10)
  return d.toLocaleDateString('tr-TR')
}

function StokListeTablo({
  sekme,
  yukleniyor,
  liste,
  hareketler,
  toplamKayit,
  sayfa,
  sayfaBoyutu,
  arama,
  subeFiltresi,
  hareketTipiFiltresi,
  subeler,
  girisGoster,
  cikisGoster,
  onArama,
  onSube,
  onHareketTipi,
  onSekme,
  onSayfa,
  onGiris,
  onCikis,
}: Props) {
  const filtre = (
    <StokFiltre
      sekme={sekme}
      arama={arama}
      subeFiltresi={subeFiltresi}
      hareketTipiFiltresi={hareketTipiFiltresi}
      subeler={subeler}
      onArama={onArama}
      onSube={onSube}
      onHareketTipi={onHareketTipi}
      onSekme={onSekme}
    />
  )

  const bakiyeKolonlar: TableColumn<StokListe>[] = [
    {
      id: 'urun',
      baslik: 'Ürün',
      hucre: (s) => (
        <span>
          <span className="ax-text-mono">{s.UrunNo || ''}</span>
          {s.UrunAdi ? ` · ${s.UrunAdi}` : ''}
        </span>
      ),
    },
    { id: 'sube', baslik: 'Şube', hucre: (s) => s.SubeAdi || '—' },
    { id: 'miktar', baslik: 'Miktar', hucre: (s) => sayi(s.Miktar) },
    { id: 'gram', baslik: 'Gram', hucre: (s) => sayi(s.Gram), gizle: 'sm' },
    { id: 'has', baslik: 'Has Gram', hucre: (s) => sayi(s.HasGram), gizle: 'sm' },
  ]

  const hareketKolonlar: TableColumn<StokHareketListe>[] = [
    {
      id: 'tarih',
      baslik: 'İşlem Tarihi',
      hucre: (h) => tarih(h.HareketTarihi),
    },
    {
      id: 'tip',
      baslik: 'Tip',
      hucre: (h) => (
        <Badge
          variant={h.HareketTipi === 'Giris' ? 'success' : h.HareketTipi === 'Cikis' ? 'warning' : 'neutral'}
        >
          {stokHareketTipiEtiket(h.HareketTipi)}
        </Badge>
      ),
    },
    {
      id: 'urun',
      baslik: 'Ürün',
      hucre: (h) => (
        <span>
          <span className="ax-text-mono">{h.UrunNo || ''}</span>
          {h.UrunAdi ? ` · ${h.UrunAdi}` : ''}
        </span>
      ),
    },
    { id: 'sube', baslik: 'Şube', hucre: (h) => h.SubeAdi || '—', gizle: 'md' },
    { id: 'miktar', baslik: 'Miktar', hucre: (h) => sayi(h.Miktar) },
    { id: 'gram', baslik: 'Gram', hucre: (h) => sayi(h.Gram), gizle: 'sm' },
    { id: 'has', baslik: 'Has Gram', hucre: (h) => sayi(h.HasGram), gizle: 'sm' },
    { id: 'kaynak', baslik: 'Kaynak', hucre: (h) => h.KaynakTipi || '—', gizle: 'md' },
    {
      id: 'aciklama',
      baslik: 'Açıklama',
      hucre: (h) => h.Aciklama || '—',
      gizle: 'sm',
    },
  ]

  if (sekme === 'bakiye') {
    return (
      <Table
        baslik="Stok bakiyeleri"
        kolonlar={bakiyeKolonlar}
        veriler={liste}
        anahtar={(s) => s.Id}
        filtreAlani={filtre}
        yukleniyorMu={yukleniyor}
        sayfa={sayfa}
        sayfaBoyutu={sayfaBoyutu}
        toplamKayit={toplamKayit}
        onSayfaDegisti={onSayfa}
        bosBaslik="Stok bakiyesi yok"
        bosAciklama="Manuel stok girişi ile şube bakiyesi oluşturabilirsiniz."
        satirAksiyon={
          girisGoster || cikisGoster
            ? (s) => {
                const ogeler: DropdownItem[] = []
                if (girisGoster) {
                  ogeler.push({ id: 'giris', label: 'Stok girişi', onClick: () => onGiris(s) })
                }
                if (cikisGoster) {
                  ogeler.push({ id: 'cikis', label: 'Stok çıkışı', onClick: () => onCikis(s) })
                }
                return <Dropdown ikonMu hizalama="right" ariaLabel="İşlemler" ogeler={ogeler} />
              }
            : undefined
        }
        ustAksiyon={
          girisGoster || cikisGoster ? (
            <div className="ax-stok-satir-aksiyon">
              {girisGoster ? (
                <Button variant="secondary" size="sm" onClick={() => onGiris()}>
                  Giriş
                </Button>
              ) : null}
              {cikisGoster ? (
                <Button variant="secondary" size="sm" onClick={() => onCikis()}>
                  Çıkış
                </Button>
              ) : null}
            </div>
          ) : undefined
        }
      />
    )
  }

  return (
    <Table
      baslik="Stok hareketleri"
      kolonlar={hareketKolonlar}
      veriler={hareketler}
      anahtar={(h) => h.Id}
      filtreAlani={filtre}
      yukleniyorMu={yukleniyor}
      sayfa={sayfa}
      sayfaBoyutu={sayfaBoyutu}
      toplamKayit={toplamKayit}
      onSayfaDegisti={onSayfa}
      bosBaslik="Stok hareketi yok"
      bosAciklama="Seçilen filtrelere uygun hareket bulunamadı."
    />
  )
}

export default StokListeTablo
