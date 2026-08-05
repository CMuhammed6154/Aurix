import { useNavigate, useLocation, Outlet } from 'react-router-dom'
import {
  AppShell,
  IkonAyar,
  IkonArama,
  IkonBina,
  IkonCikis,
  IkonDashboard,
  IkonGuncelleme,
  IkonKullanici,
  IkonLog,
  IkonAnahtar,
  IkonPaket,
  IkonYedek,
  type SidebarMenuOgesi,
} from '../components/layout'
import { Avatar, Button } from '../components/ui'
import BildirimPaneli from '../components/BildirimPaneli'
import { cikisYap } from '../services/KimlikServisi'
import { oturumGetir } from '../services/oturumDeposu'

const menuOgeleri: SidebarMenuOgesi[] = [
  { yol: '/yonetim', etiket: 'Dashboard', tamEslesme: true, ikon: <IkonDashboard /> },
  { yol: '/yonetim/firmalar', etiket: 'Firmalar', ikon: <IkonBina /> },
  { yol: '/yonetim/lisanslar', etiket: 'Lisanslar', ikon: <IkonAnahtar /> },
  { yol: '/yonetim/lisans-paketleri', etiket: 'Lisans Paketleri', ikon: <IkonPaket /> },
  { yol: '/yonetim/sistem-yoneticileri', etiket: 'Sistem Yöneticileri', ikon: <IkonKullanici /> },
  { yol: '/yonetim/guncellemeler', etiket: 'Güncellemeler', ikon: <IkonGuncelleme /> },
  { yol: '/yonetim/sistem-loglari', etiket: 'Sistem Logları', ikon: <IkonLog /> },
  { yol: '/yonetim/hata-loglari', etiket: 'Hata Logları', ikon: <IkonLog /> },
  { yol: '/yonetim/yedekleme', etiket: 'Yedekleme', ikon: <IkonYedek /> },
  { yol: '/yonetim/ayarlar', etiket: 'Ayarlar', ikon: <IkonAyar /> },
]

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
  '/yonetim/hata-loglari': 'Hata Logları',
  '/yonetim/yedekleme': 'Yedekleme',
  '/yonetim/ayarlar': 'Ayarlar · Duyurular',
}

function sayfaBasligiAl(pathname: string): string {
  if (pathname.startsWith('/yonetim/firmalar/detay/')) {
    if (pathname.includes('/subeler/') && pathname.endsWith('/duzenle')) return 'Şube Düzenle'
    if (pathname.includes('/subeler/yeni')) return 'Yeni Şube'
    if (pathname.includes('/subeler/')) return 'Şube Detay'
    return 'Firma Detay'
  }
  if (pathname.startsWith('/yonetim/firmalar/duzenle/')) return 'Firma Düzenle'
  if (pathname.startsWith('/yonetim/lisanslar/duzenle/')) return 'Lisans Düzenle'
  if (pathname.startsWith('/yonetim/sistem-yoneticileri/duzenle/')) return 'Yönetici Düzenle'
  if (pathname.startsWith('/yonetim/guncellemeler/duzenle/')) return 'Güncelleme Düzenle'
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
    <AppShell
      menu={menuOgeleri}
      baslik={baslik}
      topbarAksiyonlari={
        <>
          <label className="ax-topbar__search">
            <span className="ax-topbar__search-icon">
              <IkonArama size={16} />
            </span>
            <input
              type="search"
              placeholder="Ara…"
              aria-label="Panel araması"
              onKeyDown={(e) => {
                if (e.key === 'Enter') {
                  const deger = (e.target as HTMLInputElement).value.trim()
                  if (deger) {
                    navigate(`/yonetim/firmalar?q=${encodeURIComponent(deger)}`)
                  }
                }
              }}
            />
          </label>

          <BildirimPaneli />

          <div className="ax-topbar__profil" title={oturum?.Email ?? ''}>
            <Avatar ad={oturum?.AdSoyad ?? 'Yönetici'} size="sm" />
            <span className="ax-topbar__aksiyon-metin">
              {oturum?.AdSoyad ?? 'Profil'}
            </span>
          </div>

          <Button
            variant="secondary"
            size="sm"
            ikonSol={<IkonCikis size={16} />}
            onClick={() => void cikis()}
            aria-label="Çıkış"
          >
            <span className="ax-topbar__aksiyon-metin">Çıkış</span>
          </Button>
        </>
      }
    >
      <Outlet />
    </AppShell>
  )
}

export default YonetimDuzeni
