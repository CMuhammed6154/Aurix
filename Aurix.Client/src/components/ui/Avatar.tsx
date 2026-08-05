import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = {
  ad?: string
  src?: string
  size?: 'sm' | 'md' | 'lg'
  className?: string
}

function basHarfler(ad?: string): string {
  if (!ad?.trim()) return '?'
  const parcalar = ad.trim().split(/\s+/).slice(0, 2)
  return parcalar.map((p) => p[0]?.toLocaleUpperCase('tr-TR') ?? '').join('')
}

function Avatar({ ad, src, size = 'md', className }: Props) {
  return (
    <span
      className={sinifBirlestir(
        'ax-avatar',
        size === 'sm' && 'ax-avatar--sm',
        size === 'md' && 'ax-avatar--md',
        size === 'lg' && 'ax-avatar--lg',
        className,
      )}
      aria-label={ad}
      title={ad}
    >
      {src ? <img src={src} alt="" /> : basHarfler(ad)}
    </span>
  )
}

export default Avatar
