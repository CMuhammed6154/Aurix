import { sinifBirlestir } from '../../utils/sinifBirlestir'

export type LoadingVariant = 'inline' | 'page' | 'table' | 'button'

type Props = {
  metin?: string
  /** @deprecated `variant="page"` kullanın */
  blokMu?: boolean
  variant?: LoadingVariant
  className?: string
}

function Loading({
  metin = 'Yükleniyor…',
  blokMu = false,
  variant,
  className,
}: Props) {
  const tip: LoadingVariant =
    variant ?? (blokMu ? 'page' : 'inline')

  if (tip === 'button') {
    return (
      <span
        className={sinifBirlestir('ax-loading ax-loading--button', className)}
        role="status"
        aria-live="polite"
        aria-label={metin}
      >
        <span className="ax-loading__spinner" aria-hidden />
      </span>
    )
  }

  return (
    <div
      className={sinifBirlestir(
        'ax-loading',
        tip === 'page' && 'ax-loading--page',
        tip === 'table' && 'ax-loading--table',
        tip === 'inline' && blokMu && 'ax-loading--block',
        (tip === 'page' || tip === 'table') && 'ax-loading--block',
        className,
      )}
      role="status"
      aria-live="polite"
    >
      <span className="ax-loading__spinner" aria-hidden />
      {metin && <span>{metin}</span>}
    </div>
  )
}

export default Loading
