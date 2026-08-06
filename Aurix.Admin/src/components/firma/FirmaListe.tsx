import { Link } from 'react-router-dom'
import { Badge, Dropdown, Table, type TableColumn } from '../ui'
import type { Firma } from '../../models/Firma'
import { tarihGoster, tarihSaatGoster } from '../../utils/tarihYardimcisi'
import FirmaFiltrePaneli from './FirmaFiltrePaneli'
import type { DurumFiltresi } from './firmaYardimci'
import { SAYFA_BOYUTU } from './firmaYardimci'

type Props = {
  firmalar: Firma[]
  yukleniyor: boolean
  sayfa: number
  toplamKayit: number
  arama: string
  durumFiltresi: DurumFiltresi
  onSayfa: (sayfa: number) => void
  onArama: (deger: string) => void
  onDurum: (deger: DurumFiltresi) => void
  onFirmaGirisi: (altAlanAdi: string) => void
  onDetay: (id: number) => void
  onDuzenle: (id: number) => void
  onPasifYap: (id: number) => void
  onAktifYap: (id: number) => void
  onSil: (id: number) => void
}

function FirmaListe({
  firmalar,
  yukleniyor,
  sayfa,
  toplamKayit,
  arama,
  durumFiltresi,
  onSayfa,
  onArama,
  onDurum,
  onFirmaGirisi,
  onDetay,
  onDuzenle,
  onPasifYap,
  onAktifYap,
  onSil,
}: Props) {
  const kolonlar: TableColumn<Firma>[] = [
    {
      id: 'firma',
      baslik: 'Firma',
      hucre: (f) => <strong>{f.FirmaAdi}</strong>,
    },
    {
      id: 'altAlan',
      baslik: 'Alt Alan',
      hucre: (f) => f.AltAlanAdi,
    },
    {
      id: 'db',
      baslik: 'Veritabanı',
      gizle: 'md',
      hucre: (f) => f.VeritabaniAdi,
    },
    {
      id: 'durum',
      baslik: 'Durum',
      genislik: '100px',
      hucre: (f) => (
        <Badge variant={f.AktifMi ? 'success' : 'neutral'}>
          {f.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
    {
      id: 'lisans',
      baslik: 'Lisans',
      gizle: 'md',
      hucre: (f) => {
        if (!f.LisansPaketAdi) {
          return <span className="ax-text-muted">Yok</span>
        }

        return (
          <div className="ax-lisans-ozet">
            <strong>{f.LisansPaketAdi}</strong>
            <span className="ax-text-muted">
              {f.LisansBitisTarihi
                ? `Bitiş: ${tarihGoster(f.LisansBitisTarihi)}`
                : '—'}
              {f.LisansAktifMi === false ? ' · Süresi dolmuş' : ''}
            </span>
          </div>
        )
      },
    },
    {
      id: 'tarih',
      baslik: 'Oluşturma Tarihi',
      gizle: 'sm',
      hucre: (f) => tarihSaatGoster(f.OlusturmaTarihi),
    },
  ]

  return (
    <Table
      baslik="Firma Listesi"
      kolonlar={kolonlar}
      veriler={firmalar}
      anahtar={(f) => f.Id}
      yukleniyorMu={yukleniyor}
      sayfa={sayfa}
      sayfaBoyutu={SAYFA_BOYUTU}
      toplamKayit={toplamKayit}
      onSayfaDegisti={onSayfa}
      satirAksiyon={(f) => (
        <Dropdown
          ariaLabel={`${f.FirmaAdi} işlemleri`}
          ikonMu
          ogeler={[
            {
              id: 'giris',
              label: 'Firma Girişi',
              onClick: () => onFirmaGirisi(f.AltAlanAdi),
            },
            {
              id: 'detay',
              label: 'Detay',
              onClick: () => onDetay(f.Id),
            },
            {
              id: 'duzenle',
              label: 'Düzenle',
              onClick: () => onDuzenle(f.Id),
            },
            { id: 'sep', label: '', ayiriciMi: true },
            f.AktifMi
              ? {
                  id: 'pasif',
                  label: 'Pasif Yap',
                  dangerMi: true,
                  onClick: () => onPasifYap(f.Id),
                }
              : {
                  id: 'aktif',
                  label: 'Aktif Yap',
                  onClick: () => onAktifYap(f.Id),
                },
            {
              id: 'sil',
              label: 'Sil',
              dangerMi: true,
              onClick: () => onSil(f.Id),
            },
          ]}
        />
      )}
      filtreAlani={
        <FirmaFiltrePaneli
          arama={arama}
          durumFiltresi={durumFiltresi}
          onArama={onArama}
          onDurum={onDurum}
        />
      }
      ustAksiyon={
        <Link to="/yonetim/firmalar/yeni" className="ax-btn ax-btn--primary">
          Yeni Firma
        </Link>
      }
      bosBaslik="Firma bulunamadı"
      bosAciklama="Arama veya filtre kriterlerini değiştirin."
    />
  )
}

export default FirmaListe
