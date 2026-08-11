import { Input, Select } from '../ui'
import type { SelectOption } from '../ui'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { StokSekme } from '../../hooks/useStoklar'

type Props = {
  sekme: StokSekme
  arama: string
  subeFiltresi: number | ''
  hareketTipiFiltresi: string
  subeler: FirmaSubeOzet[]
  onArama: (v: string) => void
  onSube: (v: number | '') => void
  onHareketTipi: (v: string) => void
  onSekme: (v: StokSekme) => void
}

function StokFiltre({
  sekme,
  arama,
  subeFiltresi,
  hareketTipiFiltresi,
  subeler,
  onArama,
  onSube,
  onHareketTipi,
  onSekme,
}: Props) {
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm şubeler' },
    ...subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]
  const tipSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm hareketler' },
    { value: 'Giris', label: 'Giriş' },
    { value: 'Cikis', label: 'Çıkış' },
  ]

  return (
    <div className="ax-filtre-satir ax-stok-filtre">
      <div className="ax-stok-filtre__sekmeler" role="tablist" aria-label="Stok görünümü">
        <button
          type="button"
          className={sekme === 'bakiye' ? 'ax-btn ax-btn--primary' : 'ax-btn ax-btn--secondary'}
          onClick={() => onSekme('bakiye')}
        >
          Bakiyeler
        </button>
        <button
          type="button"
          className={sekme === 'hareket' ? 'ax-btn ax-btn--primary' : 'ax-btn ax-btn--secondary'}
          onClick={() => onSekme('hareket')}
        >
          Hareketler
        </button>
      </div>
      {sekme === 'bakiye' ? (
        <Input
          className="ax-stok-filtre__arama"
          placeholder="Ürün no veya adı…"
          value={arama}
          onChange={(e) => onArama(e.target.value)}
          aria-label="Stok ara"
        />
      ) : (
        <Select
          options={tipSecenekleri}
          value={hareketTipiFiltresi}
          onChange={(e) => onHareketTipi(e.target.value)}
          aria-label="Hareket tipi"
        />
      )}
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
