import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = {
  metin?: string
  blokMu?: boolean
  className?: string
}

function Loading({ metin = 'Yükleniyor…', blokMu = false, className }: Props) {
  return (
    <div
      className={sinifBirlestir('ax-loading', blokMu && 'ax-loading--block', className)}
      role="status"
      aria-live="polite"
    >
      <span className="ax-loading__spinner" aria-hidden />
      {metin && <span>{metin}</span>}
    </div>
  )
}

export default Loading
