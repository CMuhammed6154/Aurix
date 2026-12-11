import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import { IkonMenu } from './MenuIkonlari'

export type Kirinti = { etiket: string; yol?: string }

type Props = {
  baslik: string
  kirintilar?: Kirinti[]
  aksiyonlar?: ReactNode
  className?: string
  onMobilMenu?: () => void
  /** Üst çubukta her sayfada görünen firma adı. */
  firmaAdi?: string
  /** Ayarlarda tanımlı logo (blob adresi); yoksa baş harf işareti gösterilir. */
  logoUrl?: string | null
}

function Topbar({ baslik, kirintilar, aksiyonlar, className, onMobilMenu, firmaAdi, logoUrl }: Props) {
  return (
    <header className={sinifBirlestir('ax-topbar', className)}>
      <div className="ax-topbar__sol">
        {onMobilMenu && (
          <button
            type="button"
            className="ax-topbar__menu-btn"
            aria-label="Menüyü aç"
            onClick={onMobilMenu}
          >
            <IkonMenu />
          </button>
        )}
        {firmaAdi && (
          <div className={`ax-topbar__firma${logoUrl ? ' ax-topbar__firma--logolu' : ''}`} title={firmaAdi}>
            {logoUrl ? (
              <img className="ax-topbar__firma-logo" src={logoUrl} alt="" />
            ) : (
              <span className="ax-topbar__firma-isaret" aria-hidden>
                {firmaAdi.trim().charAt(0).toLocaleUpperCase('tr-TR')}
              </span>
            )}
            <span className="ax-topbar__firma-ad">{firmaAdi}</span>
          </div>
        )}
        <div className="ax-topbar__baslik-grup">
          {kirintilar && kirintilar.length > 0 && (
            <nav className="ax-breadcrumb" aria-label="Sayfa yolu">
              {kirintilar.map((k, i) => (
                <span key={`${k.etiket}-${i}`} className="ax-breadcrumb__oge">
                  {k.yol ? <Link to={k.yol}>{k.etiket}</Link> : <span>{k.etiket}</span>}
                </span>
              ))}
            </nav>
          )}
          {/* Sayfa içeriği kendi başlığını gösterir; üst çubukta tekrar edilmez (ekran okuyucu için kalır). */}
          <span className="ax-topbar__title ax-sr-only">{baslik}</span>
        </div>
      </div>
      {aksiyonlar && <div className="ax-topbar__actions">{aksiyonlar}</div>}
    </header>
  )
}

export default Topbar
