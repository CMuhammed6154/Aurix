import { useMemo } from 'react'
import { Outlet, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import {
  AppShell,
  IkonAyar,
  IkonBildirim,
  IkonCari,
  IkonCikis,
  IkonDashboard,
  IkonTamir,
  IkonUrun,
  type SidebarMenuOgesi,
} from '../components/layout'
import { Avatar, Button } from '../components/ui'
import BildirimPaneli from '../components/BildirimPaneli'
import { loginYoluOlustur } from '../utils/altAlanAdi'
import { SayfaKodlari, firmaYoneticiMi, sayfaGorebilirMi } from '../utils/yetkiYardimcisi'

const sayfaBasliklari: Record<string, string> = {
  '/firma/dashboard': 'Dashboard',
  '/firma/duyurular': 'Duyurular',
  '/firma/ayarlar/firma': 'Firma Bilgisi',
  '/firma/ayarlar/kullanicilar': 'Kullanıcılar',
  '/firma/ayarlar/roller': 'Roller',
  '/firma/yetkisiz': 'Yetkisiz Erişim',
  '/firma/cari': 'Cari',
  '/firma/urunler': 'Ürünler',
  '/firma/tamir': 'Tamir / Servis',
  '/firma/stok': 'Stok',
  '/firma/alis': 'Alış',
  '/firma/satis': 'Satış',
  '/firma/kasa': 'Kasa',
  '/firma/kur': 'Kurlar',
  '/firma/raporlar': 'Raporlar — Genel Bakış',
  '/firma/raporlar/genel': 'Raporlar — Genel Bakış',
  '/firma/raporlar/satis': 'Satış Raporu',
  '/firma/raporlar/alis': 'Alış Raporu',
  '/firma/raporlar/kasa': 'Kasa Raporu',
  '/firma/raporlar/stok': 'Stok Raporu',
  '/firma/raporlar/cari': 'Cari Raporu',
  '/firma/raporlar/urun': 'Ürün Raporu',
  '/firma/raporlar/tamir': 'Tamir Raporu',
}

function baslikAl(pathname: string): string {
  if (pathname.startsWith('/firma/ayarlar/roller/') && pathname.endsWith('/yetkiler')) {
    return 'Rol Yetkileri'
  }
  if (pathname === '/firma/ayarlar') {
    return 'Firma Bilgisi'
  }
  if (pathname === '/firma/cari/yeni') {
    return 'Yeni Cari'
  }
  if (/^\/firma\/cari\/\d+\/duzenle$/.test(pathname)) {
    return 'Cari Düzenle'
  }
  if (/^\/firma\/cari\/\d+$/.test(pathname)) {
    return 'Cari Detay'
  }
  if (pathname === '/firma/urunler/yeni') {
    return 'Yeni Ürün'
  }
  if (/^\/firma\/urunler\/\d+\/duzenle$/.test(pathname)) {
    return 'Ürün Düzenle'
  }
  if (/^\/firma\/urunler\/\d+$/.test(pathname)) {
    return 'Ürün Detay'
  }
  if (pathname === '/firma/tamir/yeni') {
    return 'Yeni Tamir'
  }
  if (/^\/firma\/tamir\/\d+\/duzenle$/.test(pathname)) {
    return 'Tamir Düzenle'
  }
  if (/^\/firma\/tamir\/\d+$/.test(pathname)) {
    return 'Tamir Detay'
  }
  return sayfaBasliklari[pathname] ?? 'Firma Paneli'
}

function FirmaLayout() {
  const navigate = useNavigate()
  const konum = useLocation()
  const { oturum, aktifSube, aktifSubeSec, cikisYap } = useAuth()
  const cokluSube = (oturum?.Subeler.length ?? 0) > 1

  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)
  const ayarlarGorebilir =
    yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.AYARLAR)

  const menu = useMemo(() => {
    const yetkiler = oturum?.Yetkiler
    const erpSayfalar: { yol: string; etiket: string; kod: string }[] = [
      { yol: '/firma/stok', etiket: 'Stok', kod: SayfaKodlari.STOK },
      { yol: '/firma/alis', etiket: 'Alış', kod: SayfaKodlari.ALIS },
      { yol: '/firma/satis', etiket: 'Satış', kod: SayfaKodlari.SATIS },
      { yol: '/firma/kasa', etiket: 'Kasa', kod: SayfaKodlari.KASA },
      { yol: '/firma/kur', etiket: 'Kurlar', kod: SayfaKodlari.KUR },
    ]

    const ogeler: SidebarMenuOgesi[] = [
      {
        yol: '/firma/dashboard',
        etiket: 'Dashboard',
        tamEslesme: true,
        ikon: <IkonDashboard />,
      },
    ]

    if (yoneticiMi || sayfaGorebilirMi(yetkiler, SayfaKodlari.CARI)) {
      ogeler.push({
        yol: '/firma/cari',
        etiket: 'Cari',
        ikon: <IkonCari />,
        aktifOnEk: '/firma/cari',
        altMenuler: [
          { yol: '/firma/cari', etiket: 'Cari Listesi', tamEslesme: true },
          { yol: '/firma/cari/yeni', etiket: 'Yeni Cari' },
        ],
      })
    }

    if (yoneticiMi || sayfaGorebilirMi(yetkiler, SayfaKodlari.URUN)) {
      ogeler.push({
        yol: '/firma/urunler',
        etiket: 'Ürünler',
        ikon: <IkonUrun />,
        aktifOnEk: '/firma/urunler',
        altMenuler: [
          { yol: '/firma/urunler', etiket: 'Ürün Listesi', tamEslesme: true },
          { yol: '/firma/urunler/yeni', etiket: 'Yeni Ürün' },
        ],
      })
    }

    if (yoneticiMi || sayfaGorebilirMi(yetkiler, SayfaKodlari.TAMIR)) {
      ogeler.push({
        yol: '/firma/tamir',
        etiket: 'Tamir / Servis',
        ikon: <IkonTamir />,
        aktifOnEk: '/firma/tamir',
        altMenuler: [
          { yol: '/firma/tamir', etiket: 'Tamir Listesi', tamEslesme: true },
          { yol: '/firma/tamir/yeni', etiket: 'Yeni Tamir' },
        ],
      })
    }

    for (const s of erpSayfalar) {
      if (yoneticiMi || sayfaGorebilirMi(yetkiler, s.kod)) {
        ogeler.push({ yol: s.yol, etiket: s.etiket })
      }
    }

    if (yoneticiMi || sayfaGorebilirMi(yetkiler, SayfaKodlari.RAPOR)) {
      ogeler.push({
        yol: '/firma/raporlar',
        etiket: 'Raporlar',
        aktifOnEk: '/firma/raporlar',
        altMenuler: [
          { yol: '/firma/raporlar', etiket: 'Genel Bakış', tamEslesme: true },
          { yol: '/firma/raporlar/satis', etiket: 'Satış Raporu' },
          { yol: '/firma/raporlar/alis', etiket: 'Alış Raporu' },
          { yol: '/firma/raporlar/kasa', etiket: 'Kasa Raporu' },
          { yol: '/firma/raporlar/stok', etiket: 'Stok Raporu' },
          { yol: '/firma/raporlar/cari', etiket: 'Cari Raporu' },
          { yol: '/firma/raporlar/urun', etiket: 'Ürün Raporu' },
          { yol: '/firma/raporlar/tamir', etiket: 'Tamir Raporu' },
        ],
      })
    }

    if (ayarlarGorebilir) {
      ogeler.push({
        yol: '/firma/duyurular',
        etiket: 'Duyurular',
        ikon: <IkonBildirim />,
      })
      ogeler.push({
        yol: '/firma/ayarlar',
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
  }, [ayarlarGorebilir, yoneticiMi, oturum?.Yetkiler])

  async function cikis() {
    const loginYolu = loginYoluOlustur(oturum?.AltAlanAdi)
    await cikisYap()
    navigate(loginYolu, { replace: true })
  }

  return (
    <AppShell
      menu={menu}
      baslik={baslikAl(konum.pathname)}
      topbarAksiyonlari={
        <>
          <BildirimPaneli />

          {aktifSube && (
            <div className="ax-topbar__sube">
              {cokluSube ? (
                <select
                  aria-label="Aktif şube"
                  value={aktifSube.SubeId}
                  onChange={(e) => aktifSubeSec(Number(e.target.value))}
                  className="ax-select ax-topbar__sube-select"
                >
                  {oturum?.Subeler.map((sube) => (
                    <option key={sube.SubeId} value={sube.SubeId}>
                      {sube.SubeAdi}
                    </option>
                  ))}
                </select>
              ) : (
                <span className="ax-topbar__sube-adi">{aktifSube.SubeAdi}</span>
              )}
            </div>
          )}

          <div
            className="ax-topbar__profil"
            title={oturum?.Email ?? oturum?.KullaniciAdi ?? ''}
          >
            <Avatar ad={oturum?.AdSoyad || oturum?.KullaniciAdi || 'Kullanıcı'} size="sm" />
            <span className="ax-topbar__aksiyon-metin">
              {oturum?.AdSoyad || oturum?.KullaniciAdi || 'Profil'}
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

export default FirmaLayout
