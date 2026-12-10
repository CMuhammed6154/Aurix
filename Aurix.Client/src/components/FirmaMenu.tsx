import { useEffect, useState } from 'react'
import { NavLink, useLocation } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { SayfaKodlari, firmaYoneticiMi, sayfaGorebilirMi } from '../utils/yetkiYardimcisi'

type MenuOgesi = {
  yol: string
  etiket: string
  sayfaKodu?: string
  yonetimMi?: boolean
  altMenuler?: { yol: string; etiket: string; tamEslesme?: boolean }[]
}

const menuOgeleri: MenuOgesi[] = [
  { yol: '/firma/dashboard', etiket: 'Dashboard', sayfaKodu: SayfaKodlari.DASHBOARD },
  { yol: '/firma/kur', etiket: 'Kurlar', sayfaKodu: SayfaKodlari.KUR },
  {
    yol: '/firma/cari',
    etiket: 'Cari',
    sayfaKodu: SayfaKodlari.CARI,
    altMenuler: [
      { yol: '/firma/cari', etiket: 'Cari Listesi', tamEslesme: true },
      { yol: '/firma/cari/yeni', etiket: 'Yeni Cari' },
    ],
  },
  { yol: '/firma/urunler', etiket: 'Ürünler', sayfaKodu: SayfaKodlari.URUN, altMenuler: [
      { yol: '/firma/urunler', etiket: 'Ürün Listesi', tamEslesme: true },
      { yol: '/firma/urunler/yeni', etiket: 'Yeni Ürün' },
    ] },
  { yol: '/firma/tamir', etiket: 'Tamir / Servis', sayfaKodu: SayfaKodlari.TAMIR, altMenuler: [
    { yol: '/firma/tamir', etiket: 'Tamir Listesi', tamEslesme: true },
    { yol: '/firma/tamir/yeni', etiket: 'Yeni Tamir' },
  ] },
  { yol: '/firma/stok', etiket: 'Stok', sayfaKodu: SayfaKodlari.STOK },
  { yol: '/firma/alis', etiket: 'Alış', sayfaKodu: SayfaKodlari.ALIS },
  { yol: '/firma/satis', etiket: 'Satış', sayfaKodu: SayfaKodlari.SATIS },
  { yol: '/firma/kasa', etiket: 'Kasa', sayfaKodu: SayfaKodlari.KASA },
  {
    yol: '/firma/raporlar',
    etiket: 'Raporlar',
    sayfaKodu: SayfaKodlari.RAPOR,
    altMenuler: [
      { yol: '/firma/raporlar', etiket: 'Genel Bakış', tamEslesme: true },
      { yol: '/firma/raporlar/satis', etiket: 'Satış Raporu' },
      { yol: '/firma/raporlar/alis', etiket: 'Alış Raporu' },
      { yol: '/firma/raporlar/kasa', etiket: 'Kasa Raporu' },
      { yol: '/firma/raporlar/stok', etiket: 'Stok Raporu' },
      { yol: '/firma/raporlar/cari', etiket: 'Cari Raporu' },
      { yol: '/firma/raporlar/urun', etiket: 'Ürün Raporu' },
      { yol: '/firma/raporlar/tamir', etiket: 'Tamir Raporu' },
      { yol: '/firma/raporlar/masak', etiket: 'MASAK Raporu' },
    ],
  },
  {
    yol: '/firma/ayarlar',
    etiket: 'Ayarlar',
    sayfaKodu: SayfaKodlari.AYARLAR,
    yonetimMi: true,
    altMenuler: [
      { yol: '/firma/ayarlar/firma', etiket: 'Firma Tanımları' },
      { yol: '/firma/ayarlar/muhasebe', etiket: 'Muhasebe Entegrasyonu' },
      { yol: '/firma/ayarlar/kullanicilar', etiket: 'Kullanıcı Yönetimi' },
      { yol: '/firma/ayarlar/roller', etiket: 'Roller' },
    ],
  },
]

function grupIcindeMi(pathname: string, yol: string, altMenuler?: { yol: string }[]): boolean {
  if (pathname === yol || pathname.startsWith(`${yol}/`)) return true
  return Boolean(
    altMenuler?.some((alt) => pathname === alt.yol || pathname.startsWith(`${alt.yol}/`)),
  )
}

function FirmaMenu() {
  const location = useLocation()
  const { oturum } = useAuth()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const [acikGruplar, setAcikGruplar] = useState<Record<string, boolean>>(() => {
    const baslangic: Record<string, boolean> = {}
    for (const oge of menuOgeleri) {
      if (oge.altMenuler?.length) {
        baslangic[oge.yol] = grupIcindeMi(location.pathname, oge.yol, oge.altMenuler)
      }
    }
    return baslangic
  })

  useEffect(() => {
    setAcikGruplar((onceki) => {
      const sonraki = { ...onceki }
      for (const oge of menuOgeleri) {
        if (!oge.altMenuler?.length) continue
        if (grupIcindeMi(location.pathname, oge.yol, oge.altMenuler)) {
          sonraki[oge.yol] = true
        }
      }
      return sonraki
    })
  }, [location.pathname])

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
    return yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, oge.sayfaKodu)
  })

  return (
    <nav className="firma-menu">
      {gorunenMenuler.map((oge) => {
        const grupAcik = Boolean(acikGruplar[oge.yol])
        const grupAktif = Boolean(oge.altMenuler?.length) && grupIcindeMi(location.pathname, oge.yol, oge.altMenuler)

        return (
          <div key={oge.yol} className="firma-menu-grup">
            {oge.altMenuler ? (
              <>
                <button
                  type="button"
                  className={[
                    'firma-menu-link',
                    'firma-menu-toggle',
                    grupAcik ? 'acik' : '',
                    grupAktif ? 'aktif' : '',
                  ]
                    .filter(Boolean)
                    .join(' ')}
                  aria-expanded={grupAcik}
                  onClick={() =>
                    setAcikGruplar((onceki) => ({
                      ...onceki,
                      [oge.yol]: !onceki[oge.yol],
                    }))
                  }
                >
                  <span>{oge.etiket}</span>
                  <span className="firma-menu-ok" aria-hidden="true" />
                </button>
                <div
                  className={['firma-menu-alt-panel', grupAcik ? 'acik' : '']
                    .filter(Boolean)
                    .join(' ')}
                >
                  <div className="firma-menu-alt-icerik">
                    {oge.altMenuler.map((alt) => (
                      <NavLink
                        key={alt.yol}
                        to={alt.yol}
                        end={alt.tamEslesme}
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
        )
      })}
    </nav>
  )
}

export default FirmaMenu
