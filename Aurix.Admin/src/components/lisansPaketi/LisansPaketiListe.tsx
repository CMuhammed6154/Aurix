import { Badge, Dropdown, Table, type TableColumn } from '../ui'
import type { LisansPaketi } from '../../models/LisansPaketi'

type Props = {
  paketler: LisansPaketi[]
  yukleniyor: boolean
  onYeni: () => void
  onDuzenle: (p: LisansPaketi) => void
  onPasif: (p: LisansPaketi) => void
  onSil: (p: LisansPaketi) => void
}

function LisansPaketiListe({
  paketler,
  yukleniyor,
  onYeni,
  onDuzenle,
  onPasif,
  onSil,
}: Props) {
  const kolonlar: TableColumn<LisansPaketi>[] = [
    {
      id: 'ad',
      baslik: 'Paket Adı',
      hucre: (p) => (
        <div className="ax-lisans-ozet">
          <strong>{p.PaketAdi}</strong>
          {p.Aciklama ? (
            <span className="ax-text-muted">{p.Aciklama}</span>
          ) : null}
        </div>
      ),
    },
    {
      id: 'maxKullanici',
      baslik: 'Max Kullanıcı',
      hucre: (p) => p.MaksimumKullaniciSayisi,
    },
    {
      id: 'maxSube',
      baslik: 'Max Şube',
      hucre: (p) => p.MaksimumSubeSayisi,
    },
    {
      id: 'moduller',
      baslik: 'Modüller',
      gizle: 'md',
      hucre: (p) =>
        p.ModulListesi.length > 0 ? p.ModulListesi.join(', ') : '—',
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (p) => (
        <Badge variant={p.AktifMi ? 'success' : 'neutral'}>
          {p.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
  ]

  return (
    <Table
      baslik="Lisans Paketleri"
      kolonlar={kolonlar}
      veriler={paketler}
      anahtar={(p) => p.Id}
      yukleniyorMu={yukleniyor}
      islemBaslik="İşlem"
      ustAksiyon={
        <button type="button" className="ax-btn ax-btn--primary" onClick={onYeni}>
          Yeni Paket
        </button>
      }
      satirAksiyon={(p) => (
        <Dropdown
          ariaLabel={`${p.PaketAdi} işlemleri`}
          ikonMu
          ogeler={[
            {
              id: 'duzenle',
              label: 'Düzenle',
              onClick: () => onDuzenle(p),
            },
            {
              id: 'pasif',
              label: 'Pasif Yap',
              dangerMi: true,
              disabledMi: !p.AktifMi,
              onClick: () => onPasif(p),
            },
            { id: 'sep', label: '', ayiriciMi: true },
            {
              id: 'sil',
              label: 'Sil',
              dangerMi: true,
              onClick: () => onSil(p),
            },
          ]}
        />
      )}
      bosBaslik="Paket bulunamadı"
      bosAciklama="Henüz lisans paketi tanımlanmamış."
    />
  )
}

export default LisansPaketiListe
