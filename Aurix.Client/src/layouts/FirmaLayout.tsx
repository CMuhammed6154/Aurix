import { useEffect, useMemo, type ReactNode } from 'react'
import { Outlet, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { useFirmaMarka } from '../hooks/useFirmaMarka'
import {
  AppShell,
  IkonAlis,
  IkonAyar,
  IkonBanka,
  IkonBildirim,
  IkonCari,
  IkonCikis,
  IkonDashboard,
  IkonKasa,
  IkonKur,
  IkonRapor,
  IkonSatis,
  IkonStok,
  IkonTamir,
  IkonUrun,
  type SidebarMenuOgesi,
} from '../components/layout'
import { Avatar, Button } from '../components/ui'
import BildirimPaneli from '../components/BildirimPaneli'
import GlobalArama from '../components/GlobalArama'
import { loginYoluOlustur } from '../utils/altAlanAdi'
import {
  SayfaKodlari,
  firmaYoneticiMi,
  sayfaGorebilirMi,
  altSayfaYetkiVarMi,
  modulVeyaAltSayfaGorebilirMi,
  AltSayfaYetkileri,
  modulLisansliMi,
} from '../utils/yetkiYardimcisi'
import { temaUygula, temaYerelKaydet, temaYerelOku } from '../utils/temaUygula'
import { kullaniciTercihiGetir } from '../services/KullaniciTercihiService'

const sayfaBasliklari: Record<string, string> = {
  '/firma/dashboard': 'Dashboard',
  '/firma/duyurular': 'Duyurular',
  '/firma/ayarlar/firma': 'Firma Tanımları',
  '/firma/ayarlar/kullanicilar': 'Kullanıcılar',
  '/firma/ayarlar/roller': 'Roller',
  '/firma/yetkisiz': 'Yetkisiz Erişim',
  '/firma/profil': 'Profilim',
  '/firma/satis/hizli': 'Hızlı Satış',
  '/firma/ayarlar/islem-gecmisi': 'İşlem Geçmişi',
  '/firma/cari': 'Cari',
  '/firma/cari/toptancilar': 'Toptancılar',
  '/firma/cari/kvkk': 'KVKK',
  '/firma/satis/hedef': 'Personel Hedef / Prim',
  '/firma/urunler': 'Ürünler',
  '/firma/urunler/etiket': 'Barkod / Etiket',
  '/firma/tamir': 'Tamir / Servis',
  '/firma/stok': 'Stok',
  '/firma/alis': 'Alış',
  '/firma/satis': 'Satış',
  '/firma/kasa': 'Kasa',
  '/firma/kasa/tahsilat': 'Tahsilat / Ödeme',
  '/firma/kasa/cek-senet': 'Çek / Senet',
  '/firma/kasa/siparis-emanet': 'Sipariş / Emanet',
  '/firma/kasa/gider-pusulasi': 'Gider Pusulası',
  '/firma/kasa/masraf': 'Masraf / Gider',
  '/firma/kasa/karma': 'Karma İşlem',
  '/firma/kasa/doviz': 'Döviz Alış-Satış',
  '/firma/kasa/gun-sonu': 'Gün Sonu',
  '/firma/banka/havale-istekleri': 'Havale İstekleri',
  '/firma/stok/sayim': 'Stok Sayımı',
  '/firma/stok/konsinye': 'Konsinye',
  '/firma/banka': 'Banka',
  '/firma/kur': 'Canlı Kurlar',
  '/firma/kur/yonetim': 'Firma Kur Yönetimi',
  '/firma/raporlar': 'Raporlar — Genel Bakış',
  '/firma/raporlar/genel': 'Raporlar — Genel Bakış',
  '/firma/raporlar/satis': 'Satış Raporu',
  '/firma/raporlar/alis': 'Alış Raporu',
  '/firma/raporlar/kasa': 'Kasa Raporu',
  '/firma/raporlar/stok': 'Stok Raporu',
  '/firma/raporlar/cari': 'Cari Raporu',
  '/firma/raporlar/urun': 'Ürün Raporu',
  '/firma/raporlar/tamir': 'Tamir Raporu',
  '/firma/raporlar/masak': 'MASAK Raporu',
}

/** Alt sayfa menü yolu → yetki ön eki (backend YetkiKodlari.AltSayfalar ile aynı). */
const ALT_YOL_YETKI: Record<string, string> = {
  '/firma/cari/kvkk': AltSayfaYetkileri.CariKvkk,
  '/firma/stok/sayim': AltSayfaYetkileri.StokSayim,
  '/firma/stok/konsinye': AltSayfaYetkileri.StokKonsinye,
  '/firma/satis/hedef': AltSayfaYetkileri.SatisHedef,
  '/firma/kasa/cek-senet': AltSayfaYetkileri.KasaCekSenet,
  '/firma/kasa/siparis-emanet': AltSayfaYetkileri.KasaSiparisEmanet,
  '/firma/kasa/gider-pusulasi': AltSayfaYetkileri.KasaGiderPusulasi,
  '/firma/kasa/masraf': AltSayfaYetkileri.KasaMasraf,
  '/firma/kasa/karma': AltSayfaYetkileri.KasaKarma,
  '/firma/kasa/doviz': AltSayfaYetkileri.KasaDoviz,
  '/firma/kasa/gun-sonu': AltSayfaYetkileri.KasaGunSonu,
  '/firma/banka/havale-istekleri': AltSayfaYetkileri.BankaHavale,
}

const ANA_YOL_KODU: Record<string, string> = {
  '/firma/cari': SayfaKodlari.CARI,
  '/firma/stok': SayfaKodlari.STOK,
  '/firma/satis': SayfaKodlari.SATIS,
  '/firma/kasa': SayfaKodlari.KASA,
  '/firma/banka': SayfaKodlari.BANKA,
}

function baslikAl(pathname: string): string {
  if (pathname.startsWith('/firma/ayarlar/roller/') && pathname.endsWith('/yetkiler')) {
    return 'Rol Yetkileri'
  }
  if (pathname === '/firma/ayarlar') {
    return 'Firma Tanımları'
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
  const marka = useFirmaMarka()
  const cokluSube = (oturum?.Subeler.length ?? 0) > 1

  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)
  // Lisans modül kısıtı, rol/yönetici durumundan bağımsız ayrı bir koşuldur (C-14, madde 6).
  const ayarlarGorebilir =
    modulLisansliMi(oturum?.LisansModulleri, SayfaKodlari.AYARLAR) &&
    (yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.AYARLAR))

  useEffect(() => {
    const kullaniciId = oturum?.KullaniciId
    if (!kullaniciId) {
      return
    }

    const yerel = temaYerelOku(kullaniciId)
    if (yerel) {
      temaUygula(yerel.tema, yerel.yogunluk)
    }

    let aktif = true
    kullaniciTercihiGetir()
      .then((t) => {
        if (!aktif) return
        temaUygula(t.Tema, t.Yogunluk)
        temaYerelKaydet(kullaniciId, t.Tema, t.Yogunluk)
      })
      .catch(() => {
        // Tercih alınamazsa varsayılan tema ile devam edilir
      })

    return () => {
      aktif = false
    }
  }, [oturum?.KullaniciId])

  const menu = useMemo(() => {
    const yetkiler = oturum?.Yetkiler
    const moduller = oturum?.LisansModulleri
    // Rol yetkisi VE lisans modülü bağımsız koşullardır; yönetici rol kontrolünü
    // atlatabilir ama lisans modül kontrolünü asla atlatmaz (C-14, madde 6).
    const gorebilir = (kod: string) =>
      modulLisansliMi(moduller, kod) &&
      (yoneticiMi || modulVeyaAltSayfaGorebilirMi(yetkiler, kod))
    const erpSayfalar: {
      yol: string
      etiket: string
      kod: string
      ikon: ReactNode
    }[] = [
      { yol: '/firma/stok', etiket: 'Stok', kod: SayfaKodlari.STOK, ikon: <IkonStok /> },
      { yol: '/firma/alis', etiket: 'Alış', kod: SayfaKodlari.ALIS, ikon: <IkonAlis /> },
      { yol: '/firma/satis', etiket: 'Satış', kod: SayfaKodlari.SATIS, ikon: <IkonSatis /> },
      { yol: '/firma/kasa', etiket: 'Kasa', kod: SayfaKodlari.KASA, ikon: <IkonKasa /> },
      { yol: '/firma/banka', etiket: 'Banka', kod: SayfaKodlari.BANKA, ikon: <IkonBanka /> },
    ]

    const ogeler: SidebarMenuOgesi[] = [
      {
        yol: '/firma/dashboard',
        etiket: 'Dashboard',
        tamEslesme: true,
        ikon: <IkonDashboard />,
      },
    ]

    if (gorebilir(SayfaKodlari.KUR)) {
      ogeler.push({
        yol: '/firma/kur',
        etiket: 'Kurlar',
        ikon: <IkonKur />,
        aktifOnEk: '/firma/kur',
      })
    }

    if (gorebilir(SayfaKodlari.CARI)) {
      ogeler.push({
        yol: '/firma/cari',
        etiket: 'Cari',
        ikon: <IkonCari />,
        aktifOnEk: '/firma/cari',
        altMenuler: [
          { yol: '/firma/cari', etiket: 'Cari Listesi', tamEslesme: true },
          { yol: '/firma/cari/yeni', etiket: 'Yeni Cari' },
          { yol: '/firma/cari/toptancilar', etiket: 'Toptancılar' },
          { yol: '/firma/cari/kvkk', etiket: 'KVKK' },
        ],
      })
    }

    if (gorebilir(SayfaKodlari.URUN)) {
      ogeler.push({
        yol: '/firma/urunler',
        etiket: 'Ürünler',
        ikon: <IkonUrun />,
        aktifOnEk: '/firma/urunler',
        altMenuler: [
          { yol: '/firma/urunler', etiket: 'Ürün Listesi', tamEslesme: true },
          { yol: '/firma/urunler/yeni', etiket: 'Yeni Ürün' },
          { yol: '/firma/urunler/etiket', etiket: 'Barkod / Etiket' },
        ],
      })
    }

    if (gorebilir(SayfaKodlari.TAMIR)) {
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
      if (gorebilir(s.kod)) {
        if (s.yol === '/firma/kasa') {
          ogeler.push({
            yol: s.yol,
            etiket: s.etiket,
            ikon: s.ikon,
            aktifOnEk: '/firma/kasa',
            altMenuler: [
              { yol: '/firma/kasa', etiket: 'Kasa Listesi', tamEslesme: true },
              { yol: '/firma/kasa/tahsilat', etiket: 'Tahsilat / Ödeme' },
              { yol: '/firma/kasa/cek-senet', etiket: 'Çek / Senet' },
              { yol: '/firma/kasa/siparis-emanet', etiket: 'Sipariş / Emanet' },
              { yol: '/firma/kasa/gider-pusulasi', etiket: 'Gider Pusulası' },
              { yol: '/firma/kasa/masraf', etiket: 'Masraf / Gider' },
              { yol: '/firma/kasa/karma', etiket: 'Karma İşlem' },
              { yol: '/firma/kasa/doviz', etiket: 'Döviz Alış-Satış' },
              { yol: '/firma/kasa/gun-sonu', etiket: 'Gün Sonu' },
            ],
          })
        } else if (s.yol === '/firma/banka') {
          ogeler.push({
            yol: s.yol,
            etiket: s.etiket,
            ikon: s.ikon,
            aktifOnEk: '/firma/banka',
            altMenuler: [
              { yol: '/firma/banka', etiket: 'Banka Hesapları', tamEslesme: true },
              { yol: '/firma/banka/havale-istekleri', etiket: 'Havale İstekleri' },
            ],
          })
        } else if (s.yol === '/firma/satis') {
          ogeler.push({
            yol: s.yol,
            etiket: s.etiket,
            ikon: s.ikon,
            aktifOnEk: '/firma/satis',
            altMenuler: [
              { yol: '/firma/satis', etiket: 'Satış Listesi', tamEslesme: true },
              { yol: '/firma/satis/hizli', etiket: 'Hızlı Satış' },
              { yol: '/firma/satis/hedef', etiket: 'Personel Hedef / Prim' },
            ],
          })
        } else if (s.yol === '/firma/stok') {
          ogeler.push({
            yol: s.yol,
            etiket: s.etiket,
            ikon: s.ikon,
            aktifOnEk: '/firma/stok',
            altMenuler: [
              { yol: '/firma/stok', etiket: 'Stok Listesi', tamEslesme: true },
              { yol: '/firma/stok/sayim', etiket: 'Stok Sayımı' },
              { yol: '/firma/stok/konsinye', etiket: 'Konsinye' },
            ],
          })
        } else {
          ogeler.push({ yol: s.yol, etiket: s.etiket, ikon: s.ikon })
        }
      }
    }

    if (gorebilir(SayfaKodlari.RAPOR)) {
      ogeler.push({
        yol: '/firma/raporlar',
        etiket: 'Raporlar',
        ikon: <IkonRapor />,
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
          { yol: '/firma/raporlar/masak', etiket: 'MASAK Raporu' },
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
          { yol: '/firma/ayarlar/firma', etiket: 'Firma Tanımları' },
          { yol: '/firma/subeler', etiket: 'Şubeler' },
          { yol: '/firma/ayarlar/muhasebe', etiket: 'Muhasebe Entegrasyonu' },
          { yol: '/firma/ayarlar/kullanicilar', etiket: 'Kullanıcılar' },
          { yol: '/firma/ayarlar/roller', etiket: 'Roller' },
          { yol: '/firma/ayarlar/islem-gecmisi', etiket: 'İşlem Geçmişi' },
        ],
      })
    }

    // Alt sayfalar kendi yetkisiyle görünür; ana modül yetkisi yoksa yalnızca yetkili alt sayfalar listelenir.
    for (const oge of ogeler) {
      const ana = ANA_YOL_KODU[oge.yol]
      if (!ana || !oge.altMenuler) continue
      const anaVar = yoneticiMi || sayfaGorebilirMi(yetkiler, ana)
      oge.altMenuler = oge.altMenuler.filter((a) => {
        const onEk = ALT_YOL_YETKI[a.yol]
        return onEk ? yoneticiMi || altSayfaYetkiVarMi(yetkiler, onEk) : anaVar
      })
      if (!anaVar && oge.altMenuler.length > 0) {
        oge.yol = oge.altMenuler[0].yol
      }
    }

    return ogeler
  }, [ayarlarGorebilir, yoneticiMi, oturum?.Yetkiler, oturum?.LisansModulleri])

  async function cikis() {
    const loginYolu = loginYoluOlustur(oturum?.AltAlanAdi)
    await cikisYap()
    navigate(loginYolu, { replace: true })
  }

  return (
    <AppShell
      menu={menu}
      baslik={baslikAl(konum.pathname)}
      firmaAdi={marka?.FirmaAdi || oturum?.FirmaAdi}
      logoUrl={marka?.LogoBlobUrl}
      topbarAksiyonlari={
        <>
          <GlobalArama />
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

          <button
            type="button"
            className="ax-topbar__profil"
            title="Profilim"
            onClick={() => navigate('/firma/profil')}
          >
            <Avatar ad={oturum?.AdSoyad || oturum?.KullaniciAdi || 'Kullanıcı'} size="sm" />
            <span className="ax-topbar__aksiyon-metin">
              {oturum?.AdSoyad || oturum?.KullaniciAdi || 'Profil'}
            </span>
          </button>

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
