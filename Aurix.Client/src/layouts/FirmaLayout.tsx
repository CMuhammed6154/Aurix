import { useMemo } from 'react'
import { Outlet, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import {
  AppShell,
  IkonAyar,
  IkonBildirim,
  IkonCikis,
  IkonDashboard,
  type SidebarMenuOgesi,
} from '../components/layout'
import { Avatar, Button } from '../components/ui'
import { loginYoluOlustur } from '../utils/altAlanAdi'
import { SayfaKodlari, sayfaGorebilirMi } from '../utils/yetkiYardimcisi'

const sayfaBasliklari: Record<string, string> = {
  '/firma/dashboard': 'Dashboard',
  '/firma/ayarlar/firma': 'Firma Bilgisi',
  '/firma/ayarlar/kullanicilar': 'Kullanıcılar',
  '/firma/ayarlar/roller': 'Roller',
  '/firma/yetkisiz': 'Yetkisiz Erişim',
  '/firma/cari': 'Cari',
  '/firma/urunler': 'Ürünler',
  '/firma/stok': 'Stok',
  '/firma/satis': 'Satış',
  '/firma/raporlar': 'Raporlar',
}

function baslikAl(pathname: string): string {
  if (pathname.startsWith('/firma/ayarlar/roller/') && pathname.endsWith('/yetkiler')) {
    return 'Rol Yetkileri'
  }
  if (pathname === '/firma/ayarlar') {
    return 'Firma Bilgisi'
  }
  return sayfaBasliklari[pathname] ?? 'Firma Paneli'
}

function FirmaLayout() {
  const navigate = useNavigate()
  const konum = useLocation()
  const { oturum, aktifSube, aktifSubeSec, cikisYap } = useAuth()
  const cokluSube = (oturum?.Subeler.length ?? 0) > 1

  const yoneticiMi =
    oturum?.Roller.some(
      (r) => r === 'Admin' || r === 'Yönetici' || r === 'Firma Sahibi',
    ) ?? false
  const ayarlarGorebilir =
    yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.AYARLAR)

  const menu = useMemo(() => {
    const ogeler: SidebarMenuOgesi[] = [
      {
        yol: '/firma/dashboard',
        etiket: 'Dashboard',
        tamEslesme: true,
        ikon: <IkonDashboard />,
      },
    ]

    if (ayarlarGorebilir) {
      ogeler.push({
        yol: '/firma/ayarlar/firma',
        etiket: 'Ayarlar',
        ikon: <IkonAyar />,
        aktifOnEk: '/firma/ayarlar',
        altMenuler: [
          { yol: '/firma/ayarlar/firma', etiket: 'Firma Bilgisi' },
          { yol: '/firma/ayarlar/kullanicilar', etiket: 'Kullanıcılar' },
          { yol: '/firma/ayarlar/roller', etiket: 'Roller' },
        ],
      })
    }

    return ogeler
  }, [ayarlarGorebilir])

  async function cikis() {
    const loginYolu = loginYoluOlustur(oturum?.AltAlanAdi)
    await cikisYap()
    navigate(loginYolu, { replace: true })
  }

  return (
    <AppShell
      menu={menu}
      baslik={baslikAl(konum.pathname)}
      sidebarUstBilgi={
        <>
          <span className="ax-sidebar__firma-adi">{oturum?.FirmaAdi ?? 'Firma'}</span>
          <span className="ax-sidebar__firma-sube">
            {aktifSube?.SubeAdi ?? 'Şube seçilmedi'}
          </span>
        </>
      }
      topbarAksiyonlari={
        <>
          <button
            type="button"
            className="ax-topbar__icon-btn"
            aria-label="Bildirimler"
            title="Bildirimler"
          >
            <IkonBildirim size={18} />
          </button>

          {aktifSube && (
            <div className="ax-topbar__search" style={{ position: 'relative' }}>
              {cokluSube ? (
                <select
                  aria-label="Aktif şube"
                  value={aktifSube.SubeId}
                  onChange={(e) => aktifSubeSec(Number(e.target.value))}
                  className="ax-select"
                  style={{ minHeight: 32, minWidth: 140, paddingRight: 28 }}
                >
                  {oturum?.Subeler.map((sube) => (
                    <option key={sube.SubeId} value={sube.SubeId}>
                      {sube.SubeAdi}
                    </option>
                  ))}
                </select>
              ) : (
                <span className="ax-text-muted" style={{ fontSize: '0.875rem' }}>
                  {aktifSube.SubeAdi}
                </span>
              )}
            </div>
          )}

          <div
            className="ax-topbar__profil"
            title={oturum?.Email ?? oturum?.KullaniciAdi ?? ''}
          >
            <Avatar ad={oturum?.AdSoyad || oturum?.KullaniciAdi || 'Kullanıcı'} size="sm" />
            <span>{oturum?.AdSoyad || oturum?.KullaniciAdi || 'Profil'}</span>
          </div>

          <Button variant="secondary" size="sm" onClick={() => void cikis()}>
            <IkonCikis size={16} />
            Çıkış
          </Button>
        </>
      }
    >
      <Outlet />
    </AppShell>
  )
}

export default FirmaLayout
