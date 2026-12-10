import { Badge, Button, Dropdown, Table, type DropdownItem, type TableColumn } from '../ui'
import type { StokHareketListe, StokListe } from '../../models/Stok'
import { stokHareketTipiEtiket } from '../../models/Stok'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { UrunListe } from '../../models/Urun'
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
  urunFiltresi: number | ''
  hareketTipiFiltresi: string
  baslangicTarihi: string
  bitisTarihi: string
  subeler: FirmaSubeOzet[]
  urunler: UrunListe[]
  girisGoster: boolean
  cikisGoster: boolean
  transferGoster: boolean
  esikGoster: boolean
  onKritikEsik: (satir: StokListe) => void
  onArama: (v: string) => void
  onSube: (v: number | '') => void
  onUrun: (v: number | '') => void
  onHareketTipi: (v: string) => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onSekme: (v: StokSekme) => void
  onSayfa: (s: number) => void
  onGiris: (satir?: StokListe) => void
  onCikis: (satir?: StokListe) => void
  onTransfer: (satir?: StokListe) => void
}

function sayi(n: number | null | undefined) {
  if (n == null) return '—'
  return n.toLocaleString('tr-TR', { maximumFractionDigits: 4 })
}

function para(n: number | null | undefined) {
  if (n == null) return '—'
  return `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} TRY`
}

function tarih(iso: string | null | undefined) {
  if (!iso) return '—'
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return iso.slice(0, 10)
  return d.toLocaleDateString('tr-TR')
}

function StokListeTablo(props: Props) {
  const {
    sekme,
    yukleniyor,
    liste,
    hareketler,
    toplamKayit,
    sayfa,
    sayfaBoyutu,
    girisGoster,
    cikisGoster,
    transferGoster,
    esikGoster,
    onKritikEsik,
    onGiris,
    onCikis,
    onTransfer,
  } = props

  const filtre = (
    <StokFiltre
      sekme={sekme}
      arama={props.arama}
      subeFiltresi={props.subeFiltresi}
      urunFiltresi={props.urunFiltresi}
      hareketTipiFiltresi={props.hareketTipiFiltresi}
      baslangicTarihi={props.baslangicTarihi}
      bitisTarihi={props.bitisTarihi}
      subeler={props.subeler}
      urunler={props.urunler}
      onArama={props.onArama}
      onSube={props.onSube}
      onUrun={props.onUrun}
      onHareketTipi={props.onHareketTipi}
      onBaslangic={props.onBaslangic}
      onBitis={props.onBitis}
      onSekme={props.onSekme}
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
    {
      id: 'miktar',
      baslik: 'Miktar',
      hucre: (s) => {
        const esik = s.KritikStokMiktari
        if (esik == null) return sayi(s.Miktar)
        if (s.Miktar <= 0) return <Badge variant="danger">{sayi(s.Miktar)} · tükendi</Badge>
        if (s.Miktar <= esik) return <Badge variant="warning">{sayi(s.Miktar)} · kritik</Badge>
        return sayi(s.Miktar)
      },
    },
    { id: 'esik', baslik: 'Kritik Eşik', hucre: (s) => sayi(s.KritikStokMiktari), gizle: 'sm' },
    { id: 'gram', baslik: 'Gram', hucre: (s) => sayi(s.Gram), gizle: 'sm' },
    { id: 'has', baslik: 'Has Gram', hucre: (s) => sayi(s.HasGram), gizle: 'sm' },
    { id: 'birimMaliyet', baslik: 'Birim Maliyet', hucre: (s) => para(s.BirimMaliyet), gizle: 'md' },
    {
      id: 'stokDegeri',
      baslik: 'Stok Değeri',
      hucre: (s) => para(s.Miktar * s.BirimMaliyet),
      gizle: 'md',
    },
  ]

  const hareketKolonlar: TableColumn<StokHareketListe>[] = [
    { id: 'tarih', baslik: 'Tarih', hucre: (h) => tarih(h.HareketTarihi) },
    {
      id: 'tip',
      baslik: 'Hareket',
      hucre: (h) => (
        <Badge
          variant={
            h.HareketTipi.includes('Giris') || h.HareketTipi === 'Giris' || h.HareketTipi === 'Devir'
              ? 'success'
              : h.HareketTipi.includes('Cikis') || h.HareketTipi === 'Cikis'
                ? 'warning'
                : 'neutral'
          }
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
    { id: 'onceki', baslik: 'Önceki', hucre: (h) => sayi(h.OncekiStok), gizle: 'md' },
    { id: 'sonraki', baslik: 'Sonraki', hucre: (h) => sayi(h.SonrakiStok), gizle: 'md' },
    { id: 'kaynak', baslik: 'Kaynak', hucre: (h) => h.KaynakTipi || '—', gizle: 'sm' },
    { id: 'maliyet', baslik: 'Maliyet', hucre: (h) => para(h.ToplamMaliyet), gizle: 'md' },
    { id: 'aciklama', baslik: 'Açıklama', hucre: (h) => h.Aciklama || '—', gizle: 'sm' },
  ]

  if (sekme === 'bakiye') {
    return (
      <Table
        baslik="Stok durumu"
        kolonlar={bakiyeKolonlar}
        veriler={liste}
        anahtar={(s) => s.Id}
        filtreAlani={filtre}
        yukleniyorMu={yukleniyor}
        sayfa={sayfa}
        sayfaBoyutu={sayfaBoyutu}
        toplamKayit={toplamKayit}
        onSayfaDegisti={props.onSayfa}
        bosBaslik="Stok bakiyesi yok"
        bosAciklama="Manuel stok girişi veya transfer ile bakiye oluşturabilirsiniz."
        satirAksiyon={
          girisGoster || cikisGoster || transferGoster || esikGoster
            ? (s) => {
                const ogeler: DropdownItem[] = []
                if (girisGoster) {
                  ogeler.push({ id: 'giris', label: 'Stok girişi', onClick: () => onGiris(s) })
                }
                if (cikisGoster) {
                  ogeler.push({ id: 'cikis', label: 'Stok çıkışı', onClick: () => onCikis(s) })
                }
                if (transferGoster) {
                  ogeler.push({ id: 'transfer', label: 'Şube transferi', onClick: () => onTransfer(s) })
                }
                if (esikGoster) {
                  ogeler.push({ id: 'esik', label: 'Kritik stok eşiği', onClick: () => onKritikEsik(s) })
                }
                return <Dropdown ikonMu hizalama="right" ariaLabel="İşlemler" ogeler={ogeler} />
              }
            : undefined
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
      onSayfaDegisti={props.onSayfa}
      bosBaslik="Stok hareketi yok"
      bosAciklama="Seçilen filtrelere uygun hareket bulunamadı."
      ustAksiyon={
        transferGoster ? (
          <Button variant="secondary" size="sm" onClick={() => onTransfer()}>
            Transfer
          </Button>
        ) : undefined
      }
    />
  )
}

export default StokListeTablo
