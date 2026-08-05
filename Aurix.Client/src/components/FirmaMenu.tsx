import { useEffect, useState } from 'react'
import { NavLink, useLocation } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { SayfaKodlari, firmaYoneticiMi, sayfaGorebilirMi } from '../utils/yetkiYardimcisi'

type MenuOgesi = {
  yol: string
  etiket: string
  sayfaKodu?: string
  yonetimMi?: boolean
  altMenuler?: { yol: string; etiket: string }[]
}

const menuOgeleri: MenuOgesi[] = [
  { yol: '/firma/dashboard', etiket: 'Dashboard', sayfaKodu: SayfaKodlari.DASHBOARD },
  { yol: '/firma/cari', etiket: 'Cari', sayfaKodu: SayfaKodlari.CARI },
  { yol: '/firma/urunler', etiket: 'Ürünler', sayfaKodu: SayfaKodlari.URUN },
  { yol: '/firma/stok', etiket: 'Stok', sayfaKodu: SayfaKodlari.STOK },
  { yol: '/firma/alis', etiket: 'Alış', sayfaKodu: SayfaKodlari.ALIS },
  { yol: '/firma/satis', etiket: 'Satış', sayfaKodu: SayfaKodlari.SATIS },
  { yol: '/firma/kasa', etiket: 'Kasa', sayfaKodu: SayfaKodlari.KASA },
  { yol: '/firma/raporlar', etiket: 'Raporlar', sayfaKodu: SayfaKodlari.RAPOR },
  {
    yol: '/firma/ayarlar',
    etiket: 'Ayarlar',
    sayfaKodu: SayfaKodlari.AYARLAR,
    yonetimMi: true,
    altMenuler: [
      { yol: '/firma/ayarlar/firma', etiket: 'Firma Ayarları' },
      { yol: '/firma/ayarlar/kullanicilar', etiket: 'Kullanıcı Yönetimi' },
      { yol: '/firma/ayarlar/roller', etiket: 'Roller' },
    ],
  },
]

function FirmaMenu() {
  const location = useLocation()
  const { oturum } = useAuth()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const ayarlarAktif = location.pathname.startsWith('/firma/ayarlar')
  const [ayarlarAcik, setAyarlarAcik] = useState(ayarlarAktif)

  useEffect(() => {
    if (ayarlarAktif) {
      setAyarlarAcik(true)
    }
  }, [ayarlarAktif])

  const gorunenMenuler = menuOgeleri.filter((oge) => {
    if (oge.yonetimMi) {
      return yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.AYARLAR)
    }
    if (!oge.sayfaKodu) {
      return true
    }
    if (oge.sayfaKodu === SayfaKodlari.DASHBOARD) {
      return true
    }
    return sayfaGorebilirMi(oturum?.Yetkiler, oge.sayfaKodu)
  })

  return (
    <nav className="firma-menu">
      {gorunenMenuler.map((oge) => (
        <div key={oge.yol} className="firma-menu-grup">
          {oge.altMenuler ? (
            <>
              <button
                type="button"
                className={[
                  'firma-menu-link',
                  'firma-menu-toggle',
                  ayarlarAcik ? 'acik' : '',
                  ayarlarAktif ? 'aktif' : '',
                ]
                  .filter(Boolean)
                  .join(' ')}
                aria-expanded={ayarlarAcik}
                onClick={() => setAyarlarAcik((onceki) => !onceki)}
              >
                <span>{oge.etiket}</span>
                <span className="firma-menu-ok" aria-hidden="true" />
              </button>
              <div
                className={['firma-menu-alt-panel', ayarlarAcik ? 'acik' : '']
                  .filter(Boolean)
                  .join(' ')}
              >
                <div className="firma-menu-alt-icerik">
                  {oge.altMenuler.map((alt) => (
                    <NavLink
                      key={alt.yol}
                      to={alt.yol}
                      className={({ isActive }) =>
                        ['firma-menu-link', 'firma-menu-alt', isActive ? 'aktif' : '']
                          .filter(Boolean)
                          .join(' ')
                      }
                    >
                      {alt.etiket}
                    </NavLink>
                  ))}
                </div>
              </div>
            </>
          ) : (
            <NavLink
              to={oge.yol}
              end={oge.yol === '/firma/dashboard'}
              className={({ isActive }) =>
                ['firma-menu-link', isActive ? 'aktif' : ''].filter(Boolean).join(' ')
              }
            >
              {oge.etiket}
            </NavLink>
          )}
        </div>
      ))}
    </nav>
  )
}

export default FirmaMenu
