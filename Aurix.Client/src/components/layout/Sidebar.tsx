import { useEffect, useRef, useState, type ReactNode } from 'react'
import { NavLink, useLocation } from 'react-router-dom'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import { IkonDaralt, IkonGenislet } from './MenuIkonlari'

export type SidebarAltMenuOgesi = {
  yol: string
  etiket: string
  /** true ise yalnızca tam path eşleşmesinde aktif (ör. /firma/cari) */
  tamEslesme?: boolean
}

export type SidebarMenuOgesi = {
  yol: string
  etiket: string
  tamEslesme?: boolean
  ikon?: ReactNode
  /** Alt menü grubunun aktif sayılması için path öneki */
  aktifOnEk?: string
  altMenuler?: SidebarAltMenuOgesi[]
}

type Props = {
  menu: SidebarMenuOgesi[]
  markaAdi?: string
  markaHarf?: string
  ustBilgi?: ReactNode
  altAlan?: ReactNode
  className?: string
  daraltildiMi?: boolean
  onDaraltToggle?: () => void
  mobilAcikMi?: boolean
  onMobilKapat?: () => void
}

function Sidebar({
  menu,
  markaAdi = 'Aurix',
  markaHarf = 'A',
  ustBilgi,
  altAlan,
  className,
  daraltildiMi = false,
  onDaraltToggle,
  mobilAcikMi = false,
  onMobilKapat,
}: Props) {
  const konum = useLocation()
  const oncekiPathRef = useRef(konum.pathname)

  const [acikGruplar, setAcikGruplar] = useState<Record<string, boolean>>(() => {
    const baslangic: Record<string, boolean> = {}
    for (const oge of menu) {
      if (oge.altMenuler?.length) {
        const onEk = oge.aktifOnEk ?? oge.yol
        baslangic[oge.yol] =
          konum.pathname === onEk || konum.pathname.startsWith(`${onEk}/`)
      }
    }
    return baslangic
  })

  useEffect(() => {
    const oncekiYol = oncekiPathRef.current
    oncekiPathRef.current = konum.pathname

    setAcikGruplar((onceki) => {
      const sonraki = { ...onceki }
      for (const oge of menu) {
        if (!oge.altMenuler?.length) continue
        const onEk = oge.aktifOnEk ?? oge.yol
        const simdiIcinde =
          konum.pathname === onEk || konum.pathname.startsWith(`${onEk}/`)
        const oncekiIcinde =
          oncekiYol === onEk || oncekiYol.startsWith(`${onEk}/`)
        // Bölüme yeni girildiğinde alt menüyü aç; kullanıcı kapatmasını ezme
        if (simdiIcinde && !oncekiIcinde) {
          sonraki[oge.yol] = true
        }
      }
      return sonraki
    })
  }, [konum.pathname, menu])

  return (
    <aside
      className={sinifBirlestir(
        'ax-sidebar',
        daraltildiMi && 'ax-sidebar--collapsed',
        mobilAcikMi && 'ax-sidebar--mobil-acik',
        className,
      )}
    >
      <div className="ax-sidebar__brand-row">
        <div className="ax-sidebar__brand">
          <span className="ax-sidebar__mark" aria-hidden>
            {markaHarf}
          </span>
          {!daraltildiMi && <span className="ax-sidebar__name">{markaAdi}</span>}
        </div>
        {onDaraltToggle && (
          <button
            type="button"
            className="ax-sidebar__toggle"
            onClick={onDaraltToggle}
            aria-label={daraltildiMi ? 'Menüyü genişlet' : 'Menüyü daralt'}
            title={daraltildiMi ? 'Genişlet' : 'Daralt'}
          >
            {daraltildiMi ? <IkonGenislet /> : <IkonDaralt />}
          </button>
        )}
      </div>

      {ustBilgi && !daraltildiMi && (
        <div className="ax-sidebar__firma">{ustBilgi}</div>
      )}

      <nav className="ax-sidebar__nav" aria-label="Ana menü">
        {menu.map((oge) => {
          const altVar = Boolean(oge.altMenuler?.length)
          const grupAcik = Boolean(acikGruplar[oge.yol])
          const onEk = oge.aktifOnEk ?? oge.yol
          const grupAktif =
            altVar &&
            (konum.pathname === onEk ||
              konum.pathname.startsWith(`${onEk}/`) ||
              oge.altMenuler?.some(
                (alt) =>
                  konum.pathname === alt.yol ||
                  konum.pathname.startsWith(`${alt.yol}/`),
              ))

          if (altVar && !daraltildiMi) {
            return (
              <div key={oge.yol} className="ax-sidebar__grup">
                <button
                  type="button"
                  title={oge.etiket}
                  className={sinifBirlestir(
                    'ax-sidebar__link',
                    'ax-sidebar__link--toggle',
                    grupAktif && 'ax-sidebar__link--active',
                  )}
                  aria-expanded={grupAcik}
                  onClick={() => {
                    // Yalnızca alt menüyü aç/kapa — sayfaya gitme (firma bilgisi yüklenmesin)
                    setAcikGruplar((onceki) => ({
                      ...onceki,
                      [oge.yol]: !onceki[oge.yol],
                    }))
                  }}
                >
                  {oge.ikon && <span className="ax-sidebar__icon">{oge.ikon}</span>}
                  <span className="ax-sidebar__link-text">{oge.etiket}</span>
                  <span
                    className={sinifBirlestir(
                      'ax-sidebar__ok',
                      grupAcik && 'ax-sidebar__ok--acik',
                    )}
                    aria-hidden
                  />
                </button>

                {grupAcik && (
                  <div className="ax-sidebar__alt">
                    {oge.altMenuler?.map((alt) => (
                      <NavLink
                        key={alt.yol}
                        to={alt.yol}
                        end={alt.tamEslesme}
                        title={alt.etiket}
                        onClick={onMobilKapat}
                        className={({ isActive }) =>
                          sinifBirlestir(
                            'ax-sidebar__link',
                            'ax-sidebar__link--alt',
                            isActive && 'ax-sidebar__link--active',
                          )
                        }
                      >
                        <span>{alt.etiket}</span>
                      </NavLink>
                    ))}
                  </div>
                )}
              </div>
            )
          }

          return (
            <NavLink
              key={oge.yol}
              to={oge.yol}
              end={oge.tamEslesme}
              title={oge.etiket}
              onClick={onMobilKapat}
              className={({ isActive }) =>
                sinifBirlestir(
                  'ax-sidebar__link',
                  (isActive || Boolean(grupAktif && daraltildiMi)) &&
                    'ax-sidebar__link--active',
                )
              }
            >
              {oge.ikon && <span className="ax-sidebar__icon">{oge.ikon}</span>}
              {!daraltildiMi && <span>{oge.etiket}</span>}
            </NavLink>
          )
        })}
      </nav>

      {altAlan && !daraltildiMi && (
        <div className="ax-sidebar__footer">{altAlan}</div>
      )}
    </aside>
  )
}

export default Sidebar
