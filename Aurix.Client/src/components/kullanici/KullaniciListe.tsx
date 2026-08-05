import {
  Avatar,
  Badge,
  Button,
  EmptyState,
  Loading,
  Table,
  type TableColumn,
} from '../ui'
import type { FirmaKullanici } from '../../models/FirmaAyarlar'
import type { DurumFiltresi } from '../../hooks/useKullanicilar'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import KullaniciFiltre from './KullaniciFiltre'

type Props = {
  yukleniyor: boolean
  listeBosMu: boolean
  filtrelenmis: FirmaKullanici[]
  arama: string
  durumFiltresi: DurumFiltresi
  onArama: (v: string) => void
  onDurumFiltresi: (v: DurumFiltresi) => void
  onYeni: () => void
  onDuzenle: (k: FirmaKullanici) => void
  onSifre: (k: FirmaKullanici) => void
  onPasif: (id: number) => void
}

function KullaniciListe({
  yukleniyor,
  listeBosMu,
  filtrelenmis,
  arama,
  durumFiltresi,
  onArama,
  onDurumFiltresi,
  onYeni,
  onDuzenle,
  onSifre,
  onPasif,
}: Props) {
  const kolonlar: TableColumn<FirmaKullanici>[] = [
    {
      id: 'kullanici',
      baslik: 'Kullanıcı',
      hucre: (k) => (
        <div className="ax-kullanici-hucre">
          <Avatar ad={k.AdSoyad} size="sm" />
          <div className="ax-kullanici-hucre__metin">
            <div className="ax-kullanici-hucre__ad">{k.AdSoyad}</div>
            <div className="ax-kullanici-hucre__email">{k.Email}</div>
          </div>
        </div>
      ),
    },
    {
      id: 'rol',
      baslik: 'Rol',
      hucre: (k) =>
        k.Roller.length > 0 ? (
          <div className="ax-badge-grup">
            {k.Roller.map((rol) => (
              <Badge key={rol} variant="neutral">
                {rol}
              </Badge>
            ))}
          </div>
        ) : (
          <span className="ax-text-muted">Atanmadı</span>
        ),
    },
    {
      id: 'sube',
      baslik: 'Şube',
      gizle: 'sm',
      hucre: (k) =>
        k.Subeler.length > 0 ? (
          <span className="ax-kullanici-sube">
            {k.Subeler.map((s) => s.SubeAdi).join(', ')}
          </span>
        ) : (
          <span className="ax-text-muted">Atanmadı</span>
        ),
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (k) => (
        <span
          className={sinifBirlestir(
            'ax-durum-nokta',
            k.AktifMi ? 'ax-durum-nokta--aktif' : 'ax-durum-nokta--pasif',
          )}
        >
          {k.AktifMi ? 'Aktif' : 'Pasif'}
        </span>
      ),
    },
    {
      id: 'islem',
      baslik: 'İşlemler',
      hizala: 'right',
      hucre: (k) => (
        <div className="ax-table__actions ax-islem-yan">
          <button type="button" className="ax-islem-link" onClick={() => onDuzenle(k)}>
            Düzenle
          </button>
          <button type="button" className="ax-islem-link" onClick={() => onSifre(k)}>
            Şifre
          </button>
          <button
            type="button"
            className="ax-islem-link ax-islem-link--tehlike"
            disabled={!k.AktifMi}
            onClick={() => onPasif(k.Id)}
          >
            Pasif
          </button>
        </div>
      ),
    },
  ]

  if (yukleniyor) {
    return <Loading blokMu metin="Kullanıcılar yükleniyor…" />
  }

  if (listeBosMu) {
    return (
      <EmptyState
        baslik="Henüz kullanıcı yok"
        aciklama="İlk kullanıcıyı ekleyerek firma panel erişimini tanımlayın."
        aksiyon={
          <Button variant="primary" onClick={onYeni}>
            Yeni Kullanıcı
          </Button>
        }
      />
    )
  }

  return (
    <Table
      baslik="Kullanıcı Listesi"
      kolonlar={kolonlar}
      veriler={filtrelenmis}
      anahtar={(k) => k.Id}
      bosBaslik="Sonuç bulunamadı"
      bosAciklama="Arama veya durum filtresini değiştirin."
      filtreAlani={
        <KullaniciFiltre
          arama={arama}
          durumFiltresi={durumFiltresi}
          onArama={onArama}
          onDurumFiltresi={onDurumFiltresi}
        />
      }
    />
  )
}

export default KullaniciListe
