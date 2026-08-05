import { NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom'
import { cikisYap } from '../services/KimlikServisi'
import { oturumGetir } from '../services/oturumDeposu'

const menuOgeleri = [
  { yol: '/yonetim', etiket: 'Dashboard', tamEslesme: true },
  { yol: '/yonetim/firmalar', etiket: 'Firmalar', tamEslesme: false },
  { yol: '/yonetim/lisans-paketleri', etiket: 'Lisans Paketleri', tamEslesme: false },
  { yol: '/yonetim/lisanslar', etiket: 'Lisanslar', tamEslesme: false },
  { yol: '/yonetim/sistem-yoneticileri', etiket: 'Sistem Yöneticileri', tamEslesme: false },
  { yol: '/yonetim/guncellemeler', etiket: 'Güncellemeler', tamEslesme: false },
  { yol: '/yonetim/sistem-loglari', etiket: 'Sistem Logları', tamEslesme: false },
] as const

const sayfaBasliklari: Record<string, string> = {
  '/yonetim': 'Dashboard',
  '/yonetim/firmalar': 'Firmalar',
  '/yonetim/firmalar/yeni': 'Yeni Firma',
  '/yonetim/lisans-paketleri': 'Lisans Paketleri',
  '/yonetim/lisanslar': 'Lisanslar',
  '/yonetim/lisanslar/yeni': 'Yeni Lisans',
  '/yonetim/sistem-yoneticileri': 'Sistem Yöneticileri',
  '/yonetim/sistem-yoneticileri/yeni': 'Yeni Yönetici',
  '/yonetim/guncellemeler': 'Güncellemeler',
  '/yonetim/guncellemeler/yeni': 'Yeni Güncelleme',
  '/yonetim/loglar': 'Sistem Logları',
  '/yonetim/sistem-loglari': 'Sistem Logları',
  '/yonetim/ayarlar': 'Ayarlar',
}

function sayfaBasligiAl(pathname: string): string {
  if (pathname.startsWith('/yonetim/firmalar/detay/')) {
    return 'Firma Detay'
  }

  if (pathname.startsWith('/yonetim/firmalar/duzenle/')) {
    return 'Firma Düzenle'
  }

  if (pathname.startsWith('/yonetim/lisanslar/duzenle/')) {
    return 'Lisans Düzenle'
  }

  if (pathname.startsWith('/yonetim/sistem-yoneticileri/duzenle/')) {
    return 'Yönetici Düzenle'
  }

  if (pathname.startsWith('/yonetim/guncellemeler/duzenle/')) {
    return 'Güncelleme Düzenle'
  }

  return sayfaBasliklari[pathname] ?? 'Yönetim Paneli'
}

function YonetimDuzeni() {
  const konum = useLocation()
  const navigate = useNavigate()
  const baslik = sayfaBasligiAl(konum.pathname)
  const oturum = oturumGetir()

  async function cikis() {
    await cikisYap()
    navigate('/yonetim/login', { replace: true })
  }

  return (
    <div className="panel-sayfa">
      <aside className="sol-menu">
        <div className="menu-logo">
          <span className="logo-isaret">A</span>
          <span className="logo-yazi">Aurix</span>
        </div>

        <nav className="menu-nav">
          {menuOgeleri.map((oge) => (
            <NavLink
              key={oge.yol}
              to={oge.yol}
              end={oge.tamEslesme}
              className={({ isActive }) => (isActive ? 'menu-link aktif' : 'menu-link')}
            >
              {oge.etiket}
            </NavLink>
          ))}
        </nav>
      </aside>

      <div className="panel-ana">
        <header className="ust-bar">
          <h1 className="sayfa-baslik">{baslik}</h1>

          <div className="ust-bar-sag">
            <button
              className="ust-profil"
              type="button"
              aria-label="Profil menüsü"
              onClick={() => void cikis()}
            >
              {oturum?.AdSoyad ?? 'Profil'} / Çıkış
            </button>
          </div>
        </header>

        <main className="panel-icerik">
          <Outlet />
        </main>
      </div>
    </div>
  )
}

export default YonetimDuzeni
