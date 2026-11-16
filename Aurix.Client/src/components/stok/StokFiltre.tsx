import { AramaKutusu, DatePicker, Select } from '../ui'
import type { SelectOption } from '../ui'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { UrunListe } from '../../models/Urun'
import { STOK_HAREKET_TIPLERI } from '../../models/Stok'
import type { StokSekme } from '../../hooks/useStoklar'

type Props = {
  sekme: StokSekme
  arama: string
  subeFiltresi: number | ''
  urunFiltresi: number | ''
  hareketTipiFiltresi: string
  baslangicTarihi: string
  bitisTarihi: string
  subeler: FirmaSubeOzet[]
  urunler: UrunListe[]
  onArama: (v: string) => void
  onSube: (v: number | '') => void
  onUrun: (v: number | '') => void
  onHareketTipi: (v: string) => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onSekme: (v: StokSekme) => void
}

function StokFiltre({
  sekme,
  arama,
  subeFiltresi,
  urunFiltresi,
  hareketTipiFiltresi,
  baslangicTarihi,
  bitisTarihi,
  subeler,
  urunler,
  onArama,
  onSube,
  onUrun,
  onHareketTipi,
  onBaslangic,
  onBitis,
  onSekme,
}: Props) {
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm şubeler' },
    ...subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]
  const urunSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm ürünler' },
    ...urunler.map((u) => ({ value: String(u.Id), label: `${u.UrunNo} — ${u.UrunAdi}` })),
  ]
  const tipSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm hareketler' },
    ...STOK_HAREKET_TIPLERI.map((t) => ({ value: t.deger, label: t.etiket })),
  ]

  return (
    <div className="ax-filtre-satir ax-stok-filtre">
      <div className="ax-tabs ax-tabs--gömülü" role="tablist" aria-label="Stok görünümü">
        <button
          type="button"
          role="tab"
          aria-selected={sekme === 'bakiye'}
          className={sinifBirlestir('ax-tabs__btn', sekme === 'bakiye' && 'ax-tabs__btn--active')}
          onClick={() => onSekme('bakiye')}
        >
          Stok durumu
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={sekme === 'hareket'}
          className={sinifBirlestir('ax-tabs__btn', sekme === 'hareket' && 'ax-tabs__btn--active')}
          onClick={() => onSekme('hareket')}
        >
          Hareketler
        </button>
      </div>
      {sekme === 'bakiye' ? (
        <AramaKutusu
          className="ax-stok-filtre__arama"
          placeholder="Ürün no veya adı…"
          value={arama}
          onChange={onArama}
          aria-label="Stok ara"
        />
      ) : (
        <>
          <Select
            options={tipSecenekleri}
            value={hareketTipiFiltresi}
            onChange={(e) => onHareketTipi(e.target.value)}
            aria-label="Hareket tipi"
          />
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
        </>
      )}
      <Select
        options={urunSecenekleri}
        value={urunFiltresi === '' ? '' : String(urunFiltresi)}
        onChange={(e) => onUrun(e.target.value ? Number(e.target.value) : '')}
        aria-label="Ürün"
      />
      <Select
        options={subeSecenekleri}
        value={subeFiltresi === '' ? '' : String(subeFiltresi)}
        onChange={(e) => onSube(e.target.value ? Number(e.target.value) : '')}
        aria-label="Şube"
      />
    </div>
  )
}

export default StokFiltre
