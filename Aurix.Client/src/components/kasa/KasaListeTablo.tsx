import { Badge, Dropdown, Table, type DropdownItem, type TableColumn } from '../ui'
import type { KasaHareketListe, KasaListe } from '../../models/Kasa'
import { kasaHareketTipiEtiket } from '../../models/Kasa'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { KasaSekme } from '../../hooks/useKasalar'
import KasaFiltre from './KasaFiltre'

type Props = {
  sekme: KasaSekme
  yukleniyor: boolean
  liste: KasaListe[]
  hareketler: KasaHareketListe[]
  filtreKasalar: KasaListe[]
  toplamKayit: number
  sayfa: number
  sayfaBoyutu: number
  arama: string
  subeFiltresi: number | ''
  kasaFiltresi: number | ''
  paraBirimiFiltresi: string
  hareketTipiFiltresi: string
  aktifMiFiltresi: boolean | ''
  baslangicTarihi: string
  bitisTarihi: string
  subeler: FirmaSubeOzet[]
  duzenleGoster: boolean
  islemGoster: boolean
  transferGoster: boolean
  onArama: (v: string) => void
  onSube: (v: number | '') => void
  onKasa: (v: number | '') => void
  onParaBirimi: (v: string) => void
  onHareketTipi: (v: string) => void
  onAktifMi: (v: boolean | '') => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onSekme: (v: KasaSekme) => void
  onSayfa: (s: number) => void
  onDuzenle: (satir: KasaListe) => void
  onIslem: (satir?: KasaListe) => void
  onTransfer: (satir?: KasaListe) => void
}

function para(n: number, pb: string) {
  return `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
}

function tarih(iso: string | null | undefined) {
  if (!iso) return '—'
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return iso.slice(0, 10)
  return d.toLocaleString('tr-TR')
}

function KasaListeTablo(props: Props) {
  const filtre = (
    <KasaFiltre
      sekme={props.sekme}
      arama={props.arama}
      subeFiltresi={props.subeFiltresi}
      kasaFiltresi={props.kasaFiltresi}
      paraBirimiFiltresi={props.paraBirimiFiltresi}
      hareketTipiFiltresi={props.hareketTipiFiltresi}
      aktifMiFiltresi={props.aktifMiFiltresi}
      baslangicTarihi={props.baslangicTarihi}
      bitisTarihi={props.bitisTarihi}
      subeler={props.subeler}
      kasalar={props.filtreKasalar}
      onArama={props.onArama}
      onSube={props.onSube}
      onKasa={props.onKasa}
      onParaBirimi={props.onParaBirimi}
      onHareketTipi={props.onHareketTipi}
      onAktifMi={props.onAktifMi}
      onBaslangic={props.onBaslangic}
      onBitis={props.onBitis}
      onSekme={props.onSekme}
    />
  )

  const kasaKolonlar: TableColumn<KasaListe>[] = [
    {
      id: 'kod',
      baslik: 'Kod',
      hucre: (s) => <span className="ax-text-mono">{s.KasaKodu}</span>,
    },
    { id: 'ad', baslik: 'Kasa', hucre: (s) => s.KasaAdi },
    { id: 'sube', baslik: 'Şube', hucre: (s) => s.SubeAdi || '—' },
    { id: 'pb', baslik: 'Para Birimi', hucre: (s) => s.ParaBirimi },
    { id: 'bakiye', baslik: 'Bakiye', hucre: (s) => para(s.Bakiye, s.ParaBirimi) },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (s) => (
        <Badge variant={s.AktifMi ? 'success' : 'neutral'}>{s.AktifMi ? 'Aktif' : 'Pasif'}</Badge>
      ),
    },
  ]

  const hareketKolonlar: TableColumn<KasaHareketListe>[] = [
    { id: 'tarih', baslik: 'Tarih', hucre: (h) => tarih(h.HareketTarihi) },
    { id: 'kasa', baslik: 'Kasa', hucre: (h) => h.KasaAdi || '—' },
    {
      id: 'tip',
      baslik: 'Hareket',
      hucre: (h) => (
        <Badge
          variant={
            h.HareketTipi.includes('Giris') ||
            h.HareketTipi === 'Tahsilat' ||
            h.HareketTipi === 'AcilisBakiyesi' ||
            h.HareketTipi === 'Duzeltme' ||
            h.HareketTipi === 'IadeOdeme'
              ? 'success'
              : h.HareketTipi.includes('Cikis') ||
                  h.HareketTipi === 'Odeme' ||
                  h.HareketTipi === 'IadeTahsilat'
                ? 'warning'
                : 'neutral'
          }
        >
          {kasaHareketTipiEtiket(h.HareketTipi)}
        </Badge>
      ),
    },
    { id: 'cari', baslik: 'Cari', hucre: (h) => h.CariAdi || '—', gizle: 'sm' },
    { id: 'tutar', baslik: 'Tutar', hucre: (h) => para(h.Tutar, h.ParaBirimi) },
    {
      id: 'onceki',
      baslik: 'Önceki',
      hucre: (h) => para(h.OncekiBakiye, h.ParaBirimi),
      gizle: 'md',
    },
    {
      id: 'sonraki',
      baslik: 'Sonraki',
      hucre: (h) => para(h.SonrakiBakiye, h.ParaBirimi),
      gizle: 'md',
    },
    { id: 'aciklama', baslik: 'Açıklama', hucre: (h) => h.Aciklama || '—', gizle: 'sm' },
    {
      id: 'kullanici',
      baslik: 'Kullanıcı',
      hucre: (h) => String(h.OlusturanKullaniciId),
      gizle: 'md',
    },
  ]

  if (props.sekme === 'kasalar') {
    return (
      <Table
        baslik="Kasalar"
        kolonlar={kasaKolonlar}
        veriler={props.liste}
        anahtar={(s) => s.Id}
        filtreAlani={filtre}
        yukleniyorMu={props.yukleniyor}
        sayfa={props.sayfa}
        sayfaBoyutu={props.sayfaBoyutu}
        toplamKayit={props.toplamKayit}
        onSayfaDegisti={props.onSayfa}
        bosBaslik="Kasa yok"
        bosAciklama="Yeni kasa oluşturarak başlayın."
        satirAksiyon={
          props.duzenleGoster || props.islemGoster || props.transferGoster
            ? (s) => {
                const ogeler: DropdownItem[] = []
                if (props.duzenleGoster) {
                  ogeler.push({
                    id: 'duzenle',
                    label: 'Düzenle',
                    onClick: () => props.onDuzenle(s),
                  })
                }
                if (props.islemGoster && s.AktifMi) {
                  ogeler.push({
                    id: 'islem',
                    label: 'Kasa işlemi',
                    onClick: () => props.onIslem(s),
                  })
                }
                if (props.transferGoster && s.AktifMi) {
                  ogeler.push({
                    id: 'transfer',
                    label: 'Transfer',
                    onClick: () => props.onTransfer(s),
                  })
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
      baslik="Kasa hareketleri"
      kolonlar={hareketKolonlar}
      veriler={props.hareketler}
      anahtar={(h) => h.Id}
      filtreAlani={filtre}
      yukleniyorMu={props.yukleniyor}
      sayfa={props.sayfa}
      sayfaBoyutu={props.sayfaBoyutu}
      toplamKayit={props.toplamKayit}
      onSayfaDegisti={props.onSayfa}
      bosBaslik="Kasa hareketi yok"
      bosAciklama="Seçilen filtrelere uygun hareket bulunamadı."
    />
  )
}

export default KasaListeTablo
