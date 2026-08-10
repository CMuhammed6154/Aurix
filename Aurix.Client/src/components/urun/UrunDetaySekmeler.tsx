import { sinifBirlestir } from '../../utils/sinifBirlestir'
import { URUN_DETAY_SEKMELER, type UrunDetaySekme } from '../../models/Urun'

type Props = {
  sekme: UrunDetaySekme
  onSekme: (sekme: UrunDetaySekme) => void
}

function UrunDetaySekmeler({ sekme, onSekme }: Props) {
  return (
    <div className="ax-tabs" role="tablist">
      {URUN_DETAY_SEKMELER.map((s) => (
        <button
          key={s.id}
          type="button"
          role="tab"
          aria-selected={sekme === s.id}
          className={sinifBirlestir('ax-tabs__btn', sekme === s.id && 'ax-tabs__btn--active')}
          onClick={() => onSekme(s.id)}
        >
          {s.etiket}
        </button>
      ))}
    </div>
  )
}

export default UrunDetaySekmeler
