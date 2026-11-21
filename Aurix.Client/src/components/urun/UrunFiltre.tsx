import { AramaKutusu, Select } from '../ui'
import type { SelectOption } from '../ui'
import { URUN_TIPLERI, kategoriMi } from '../../models/Urun'
import type { Ayar, Maden, UrunGrubu } from '../../models/Urun'
import type { UrunDurumFiltresi } from '../../hooks/useUrunler'

type Props = {
  arama: string
  tipFiltresi: string
  grupFiltresi: number | ''
  kategoriFiltresi: number | ''
  madenFiltresi: number | ''
  ayarFiltresi: number | ''
  durumFiltresi: UrunDurumFiltresi
  gruplar: UrunGrubu[]
  madenler: Maden[]
  ayarlar: Ayar[]
  onArama: (v: string) => void
  onTip: (v: string) => void
  onGrup: (v: number | '') => void
  onKategori: (v: number | '') => void
  onMaden: (v: number | '') => void
  onAyar: (v: number | '') => void
  onDurum: (v: UrunDurumFiltresi) => void
}

const tipSecenekleri: SelectOption[] = [
  { value: '', label: 'Tüm tipler' },
  ...URUN_TIPLERI.map((t) => ({ value: t.deger, label: t.etiket })),
]

const durumSecenekleri: SelectOption[] = [
  { value: 'aktif', label: 'Aktif' },
  { value: 'pasif', label: 'Pasif' },
  { value: 'tumu', label: 'Tümü' },
]

function UrunFiltre({
  arama,
  tipFiltresi,
  grupFiltresi,
  kategoriFiltresi,
  madenFiltresi,
  ayarFiltresi,
  durumFiltresi,
  gruplar,
  madenler,
  ayarlar,
  onArama,
  onTip,
  onGrup,
  onKategori,
  onMaden,
  onAyar,
  onDurum,
}: Props) {
  const kategoriSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm kategoriler' },
    ...gruplar.filter(kategoriMi).map((g) => ({ value: String(g.Id), label: g.Ad })),
  ]
  const grupSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm gruplar' },
    ...gruplar.map((g) => ({ value: String(g.Id), label: g.Ad })),
  ]
  const madenSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm madenler' },
    ...madenler.map((m) => ({ value: String(m.Id), label: m.Ad })),
  ]
  const ayarSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm ayarlar' },
    ...ayarlar.map((a) => ({ value: String(a.Id), label: a.Ad })),
  ]

  return (
    <div className="ax-filtre-satir ax-urun-filtre">
      <AramaKutusu
        className="ax-urun-filtre__arama"
        placeholder="Ürün no, ad, barkod…"
        value={arama}
        onChange={onArama}
        aria-label="Ürün ara"
      />
      <Select
        options={tipSecenekleri}
        value={tipFiltresi}
        onChange={(e) => onTip(e.target.value)}
        aria-label="Ürün tipi"
      />
      <Select
        options={kategoriSecenekleri}
        value={kategoriFiltresi === '' ? '' : String(kategoriFiltresi)}
        onChange={(e) => onKategori(e.target.value ? Number(e.target.value) : '')}
        aria-label="Kategori"
      />
      <Select
        options={grupSecenekleri}
        value={grupFiltresi === '' ? '' : String(grupFiltresi)}
        onChange={(e) => onGrup(e.target.value ? Number(e.target.value) : '')}
        aria-label="Ürün grubu"
      />
      <Select
        options={madenSecenekleri}
        value={madenFiltresi === '' ? '' : String(madenFiltresi)}
        onChange={(e) => onMaden(e.target.value ? Number(e.target.value) : '')}
        aria-label="Maden"
      />
      <Select
        options={ayarSecenekleri}
        value={ayarFiltresi === '' ? '' : String(ayarFiltresi)}
        onChange={(e) => onAyar(e.target.value ? Number(e.target.value) : '')}
        aria-label="Ayar"
      />
      <Select
        options={durumSecenekleri}
        value={durumFiltresi}
        onChange={(e) => onDurum(e.target.value as UrunDurumFiltresi)}
        aria-label="Durum"
      />
    </div>
  )
}

export default UrunFiltre
