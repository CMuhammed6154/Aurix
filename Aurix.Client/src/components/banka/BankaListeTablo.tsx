import { Badge, Dropdown, Table, type DropdownItem, type TableColumn } from '../ui'
import type { BankaHareketListe, BankaHesapListe } from '../../models/Banka'
import { bankaHareketTipiEtiket } from '../../models/Banka'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { BankaSekme } from '../../hooks/useBankaHesaplari'
import BankaFiltre from './BankaFiltre'

type Props = {
  sekme: BankaSekme
  yukleniyor: boolean
  liste: BankaHesapListe[]
  hareketler: BankaHareketListe[]
  filtreHesaplar: BankaHesapListe[]
  toplamKayit: number
  sayfa: number
  sayfaBoyutu: number
  arama: string
  subeFiltresi: number | ''
  hesapFiltresi: number | ''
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
  onHesap: (v: number | '') => void
  onParaBirimi: (v: string) => void
  onHareketTipi: (v: string) => void
  onAktifMi: (v: boolean | '') => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onSekme: (v: BankaSekme) => void
  onSayfa: (s: number) => void
  onDuzenle: (satir: BankaHesapListe) => void
  onIslem: (satir?: BankaHesapListe) => void
  onTransfer: (satir?: BankaHesapListe) => void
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

function BankaListeTablo(props: Props) {
  const filtre = (
    <BankaFiltre
      sekme={props.sekme}
      arama={props.arama}
      subeFiltresi={props.subeFiltresi}
      hesapFiltresi={props.hesapFiltresi}
      paraBirimiFiltresi={props.paraBirimiFiltresi}
      hareketTipiFiltresi={props.hareketTipiFiltresi}
      aktifMiFiltresi={props.aktifMiFiltresi}
      baslangicTarihi={props.baslangicTarihi}
      bitisTarihi={props.bitisTarihi}
      subeler={props.subeler}
      hesaplar={props.filtreHesaplar}
      onArama={props.onArama}
      onSube={props.onSube}
      onHesap={props.onHesap}
      onParaBirimi={props.onParaBirimi}
      onHareketTipi={props.onHareketTipi}
      onAktifMi={props.onAktifMi}
      onBaslangic={props.onBaslangic}
      onBitis={props.onBitis}
      onSekme={props.onSekme}
    />
  )

  const hesapKolonlar: TableColumn<BankaHesapListe>[] = [
    { id: 'banka', baslik: 'Banka', hucre: (s) => s.BankaAdi },
    { id: 'hesap', baslik: 'Hesap Adı', hucre: (s) => s.HesapAdi },
    {
      id: 'iban',
      baslik: 'IBAN',
      hucre: (s) => <span className="ax-text-mono">{s.Iban}</span>,
    },
    { id: 'sube', baslik: 'Şube', hucre: (s) => s.SubeAdi || '—', gizle: 'sm' },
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

  const hareketKolonlar: TableColumn<BankaHareketListe>[] = [
    { id: 'tarih', baslik: 'Tarih', hucre: (h) => tarih(h.HareketTarihi) },
    { id: 'hesap', baslik: 'Hesap', hucre: (h) => h.HesapAdi || '—' },
    {
      id: 'tip',
      baslik: 'Hareket',
      hucre: (h) => (
        <Badge
          variant={
            h.HareketTipi === 'GelenHavale' ||
            h.HareketTipi === 'Tahsilat' ||
            h.HareketTipi === 'TransferGirisi' ||
            h.HareketTipi === 'AcilisBakiyesi' ||
            h.HareketTipi === 'Duzeltme'
              ? 'success'
              : h.HareketTipi === 'GidenHavale' ||
                  h.HareketTipi === 'Odeme' ||
                  h.HareketTipi === 'TransferCikisi'
                ? 'warning'
                : 'neutral'
          }
        >
          {bankaHareketTipiEtiket(h.HareketTipi)}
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

  if (props.sekme === 'hesaplar') {
    return (
      <Table
        baslik="Banka Hesapları"
        kolonlar={hesapKolonlar}
        veriler={props.liste}
        anahtar={(s) => s.Id}
        filtreAlani={filtre}
        yukleniyorMu={props.yukleniyor}
        sayfa={props.sayfa}
        sayfaBoyutu={props.sayfaBoyutu}
        toplamKayit={props.toplamKayit}
        onSayfaDegisti={props.onSayfa}
        bosBaslik="Banka hesabı yok"
        bosAciklama="Yeni banka hesabı oluşturarak başlayın."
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
                    label: 'Banka işlemi',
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
      baslik="Banka hareketleri"
      kolonlar={hareketKolonlar}
      veriler={props.hareketler}
      anahtar={(h) => h.Id}
      filtreAlani={filtre}
      yukleniyorMu={props.yukleniyor}
      sayfa={props.sayfa}
      sayfaBoyutu={props.sayfaBoyutu}
      toplamKayit={props.toplamKayit}
      onSayfaDegisti={props.onSayfa}
      bosBaslik="Banka hareketi yok"
      bosAciklama="Seçilen filtrelere uygun hareket bulunamadı."
    />
  )
}

export default BankaListeTablo
