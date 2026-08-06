import { sinifBirlestir } from '../../utils/sinifBirlestir'
import {
  FIRMA_AYAR_SEKMELER,
  type FirmaAyarSekme,
} from '../../hooks/useFirmaAyarlari'

type Props = {
  sekme: FirmaAyarSekme
  onSekme: (sekme: FirmaAyarSekme) => void
}

export default function FirmaAyarSekmeler({ sekme, onSekme }: Props) {
  return (
    <div className="ax-tabs" role="tablist">
      {FIRMA_AYAR_SEKMELER.map((s) => (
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
