import { Navigate, Route, Routes } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import KorumaliRoute from '../components/KorumaliRoute'
import YetkiKorumaliRoute from '../components/YetkiKorumaliRoute'
import FirmaLayout from '../layouts/FirmaLayout'
import Dashboard from '../pages/firma/Dashboard'
import Duyurular from '../pages/firma/Duyurular'
import PlaceholderSayfa from '../pages/firma/PlaceholderSayfa'
import StokSayfa from '../pages/firma/stok/StokSayfa'
import CariDetay from '../pages/firma/cari/CariDetay'
import CariForm from '../pages/firma/cari/CariForm'
import CariListe from '../pages/firma/cari/CariListe'
import UrunDetay from '../pages/firma/urunler/UrunDetay'
import UrunForm from '../pages/firma/urunler/UrunForm'
import UrunListe from '../pages/firma/urunler/UrunListe'
import TamirDetaySayfa from '../pages/firma/tamir/TamirDetaySayfa'
import TamirFormSayfa from '../pages/firma/tamir/TamirFormSayfa'
import Tamirler from '../pages/firma/tamir/Tamirler'
import FirmaAyarlari from '../pages/firma/ayarlar/FirmaAyarlari'
import Kullanicilar from '../pages/firma/ayarlar/Kullanicilar'
import Roller from '../pages/firma/ayarlar/Roller'
import RolYetkileri from '../pages/firma/ayarlar/RolYetkileri'
import Login from '../pages/Login'
import Yetkisiz from '../pages/Yetkisiz'
import { loginYoluOlustur } from '../utils/altAlanAdi'
import { SayfaKodlari } from '../utils/yetkiYardimcisi'

export function ClientRotalari() {
  const { girisYapildi, oturum } = useAuth()

  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route element={<KorumaliRoute />}>
        <Route path="/firma" element={<FirmaLayout />}>
          <Route path="dashboard" element={<Dashboard />} />
          <Route path="yetkisiz" element={<Yetkisiz />} />

          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.CARI} />}>
            <Route path="cari" element={<CariListe />} />
            <Route path="cari/yeni" element={<CariForm />} />
            <Route path="cari/:id" element={<CariDetay />} />
            <Route path="cari/:id/duzenle" element={<CariForm />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.URUN} />}>
            <Route path="urunler" element={<UrunListe />} />
            <Route path="urunler/yeni" element={<UrunForm />} />
            <Route path="urunler/:id" element={<UrunDetay />} />
            <Route path="urunler/:id/duzenle" element={<UrunForm />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.TAMIR} />}>
            <Route path="tamir" element={<Tamirler />} />
            <Route path="tamir/yeni" element={<TamirFormSayfa />} />
            <Route path="tamir/:id" element={<TamirDetaySayfa />} />
            <Route path="tamir/:id/duzenle" element={<TamirFormSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.STOK} />}>
            <Route path="stok" element={<StokSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.ALIS} />}>
            <Route path="alis" element={<PlaceholderSayfa baslik="Alış" />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.SATIS} />}>
            <Route path="satis" element={<PlaceholderSayfa baslik="Satış" />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} />}>
            <Route path="kasa" element={<PlaceholderSayfa baslik="Kasa" />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.RAPOR} />}>
            <Route path="raporlar" element={<PlaceholderSayfa baslik="Raporlar" />} />
          </Route>

          <Route
            element={
              <YetkiKorumaliRoute sayfaKodu={SayfaKodlari.AYARLAR} yonetimMi />
            }
          >
            <Route path="duyurular" element={<Duyurular />} />
            <Route path="ayarlar" element={<Navigate to="/firma/ayarlar/firma" replace />} />
            <Route path="ayarlar/firma" element={<FirmaAyarlari />} />
            <Route path="ayarlar/kullanicilar" element={<Kullanicilar />} />
            <Route path="ayarlar/roller" element={<Roller />} />
            <Route path="ayarlar/roller/:id/yetkiler" element={<RolYetkileri />} />
            <Route
              path="subeler"
              element={<Navigate to="/firma/ayarlar/firma?sekme=subeler" replace />}
            />
            <Route
              path="ayarlar/duyuru"
              element={<Navigate to="/firma/duyurular" replace />}
            />
          </Route>
        </Route>
      </Route>
      <Route path="/dashboard" element={<Navigate to="/firma/dashboard" replace />} />
      <Route
        path="*"
        element={
          <Navigate
            to={girisYapildi ? '/firma/dashboard' : loginYoluOlustur(oturum?.AltAlanAdi)}
            replace
          />
        }
      />
    </Routes>
  )
}
