import { sinifBirlestir } from '../../utils/sinifBirlestir'
import {
  CARI_DETAY_SEKMELER,
  type CariDetaySekme,
} from '../../hooks/useCariDetay'

type Props = {
  sekme: CariDetaySekme
  onSekme: (sekme: CariDetaySekme) => void
}

function CariDetaySekmeler({ sekme, onSekme }: Props) {
  return (
    <div className="ax-tabs" role="tablist">
      {CARI_DETAY_SEKMELER.map((s) => (
        <button
          key={s.id}
          type="button"
          role="tab"
          aria-selected={sekme === s.id}
          className={sinifBirlestir(
            'ax-tabs__btn',
            sekme === s.id && 'ax-tabs__btn--active',
          )}
          onClick={() => onSekme(s.id)}
        >
          {s.etiket}
        </button>
      ))}
    </div>
  )
}

export default CariDetaySekmeler
