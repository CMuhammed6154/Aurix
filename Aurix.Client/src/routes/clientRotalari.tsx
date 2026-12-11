import { Navigate, Route, Routes } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import KorumaliRoute from '../components/KorumaliRoute'
import YetkiKorumaliRoute from '../components/YetkiKorumaliRoute'
import FirmaLayout from '../layouts/FirmaLayout'
import Dashboard from '../pages/firma/Dashboard'
import Duyurular from '../pages/firma/Duyurular'
import ProfilSayfa from '../pages/firma/ProfilSayfa'
import StokSayfa from '../pages/firma/stok/StokSayfa'
import KasaSayfa from '../pages/firma/kasa/KasaSayfa'
import TahsilatOdemeSayfa from '../pages/firma/kasa/TahsilatOdemeSayfa'
import CekSenetSayfa from '../pages/firma/kasa/CekSenetSayfa'
import SiparisEmanetSayfa from '../pages/firma/kasa/SiparisEmanetSayfa'
import GiderPusulasiSayfa from '../pages/firma/kasa/GiderPusulasiSayfa'
import StokSayimSayfa from '../pages/firma/stok/StokSayimSayfa'
import ToptancilarSayfa from '../pages/firma/cari/ToptancilarSayfa'
import BarkodEtiketSayfa from '../pages/firma/urunler/BarkodEtiketSayfa'
import PersonelHedefSayfa from '../pages/firma/satis/PersonelHedefSayfa'
import KvkkSayfa from '../pages/firma/cari/KvkkSayfa'
import MasrafSayfa from '../pages/firma/kasa/MasrafSayfa'
import KarmaIslemSayfa from '../pages/firma/kasa/KarmaIslemSayfa'
import DovizCevrimSayfa from '../pages/firma/kasa/DovizCevrimSayfa'
import GunSonuSayfa from '../pages/firma/kasa/GunSonuSayfa'
import HavaleIstekleriSayfa from '../pages/firma/banka/HavaleIstekleriSayfa'
import KonsinyeSayfa from '../pages/firma/stok/KonsinyeSayfa'
import BankaSayfa from '../pages/firma/banka/BankaSayfa'
import CariDetay from '../pages/firma/cari/CariDetay'
import CariForm from '../pages/firma/cari/CariForm'
import CariListe from '../pages/firma/cari/CariListe'
import UrunDetay from '../pages/firma/urunler/UrunDetay'
import UrunForm from '../pages/firma/urunler/UrunForm'
import UrunListe from '../pages/firma/urunler/UrunListe'
import TamirDetaySayfa from '../pages/firma/tamir/TamirDetaySayfa'
import TamirFormSayfa from '../pages/firma/tamir/TamirFormSayfa'
import Tamirler from '../pages/firma/tamir/Tamirler'
import AlisDetaySayfa from '../pages/firma/alis/AlisDetaySayfa'
import AlisFormSayfa from '../pages/firma/alis/AlisFormSayfa'
import AlisListe from '../pages/firma/alis/AlisListe'
import HurdaAlisSayfa from '../pages/firma/alis/HurdaAlisSayfa'
import SatisDetaySayfa from '../pages/firma/satis/SatisDetaySayfa'
import SatisFormSayfa from '../pages/firma/satis/SatisFormSayfa'
import HizliSatisSayfa from '../pages/firma/satis/HizliSatisSayfa'
import SatisListe from '../pages/firma/satis/SatisListe'
import KurSayfa from '../pages/firma/kur/KurSayfa'
import KurYonetimSayfa from '../pages/firma/kur/KurYonetimSayfa'
import KurTvSayfa from '../pages/firma/kur/KurTvSayfa'
import RaporAlisSayfa from '../pages/firma/raporlar/RaporAlisSayfa'
import RaporCariSayfa from '../pages/firma/raporlar/RaporCariSayfa'
import RaporGenelSayfa from '../pages/firma/raporlar/RaporGenelSayfa'
import RaporMasakSayfa from '../pages/firma/raporlar/RaporMasakSayfa'
import RaporKasaSayfa from '../pages/firma/raporlar/RaporKasaSayfa'
import RaporSatisSayfa from '../pages/firma/raporlar/RaporSatisSayfa'
import RaporStokSayfa from '../pages/firma/raporlar/RaporStokSayfa'
import RaporTamirSayfa from '../pages/firma/raporlar/RaporTamirSayfa'
import RaporUrunSayfa from '../pages/firma/raporlar/RaporUrunSayfa'
import FirmaAyarlari from '../pages/firma/ayarlar/FirmaAyarlari'
import FiyatListesiDetay from '../pages/firma/ayarlar/FiyatListesiDetay'
import MuhasebeEntegrasyonu from '../pages/firma/ayarlar/MuhasebeEntegrasyonu'
import IslemGecmisi from '../pages/firma/ayarlar/IslemGecmisi'
import Kullanicilar from '../pages/firma/ayarlar/Kullanicilar'
import Roller from '../pages/firma/ayarlar/Roller'
import RolYetkileri from '../pages/firma/ayarlar/RolYetkileri'
import Login from '../pages/Login'
import { SifremiUnuttum, SifreSifirla } from '../pages/SifreSifirlama'
import Yetkisiz from '../pages/Yetkisiz'
import { loginYoluOlustur } from '../utils/altAlanAdi'
import { SayfaKodlari } from '../utils/yetkiYardimcisi'

export function ClientRotalari() {
  const { girisYapildi, oturum } = useAuth()

  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route path="/sifremi-unuttum" element={<SifremiUnuttum />} />
      <Route path="/sifre-sifirla" element={<SifreSifirla />} />
      <Route element={<KorumaliRoute />}>
        <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KUR} />}>
          <Route path="/firma/kur/tv" element={<KurTvSayfa />} />
        </Route>
        <Route path="/firma" element={<FirmaLayout />}>
          <Route path="dashboard" element={<Dashboard />} />
          <Route path="yetkisiz" element={<Yetkisiz />} />
          <Route path="profil" element={<ProfilSayfa />} />

          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.CARI} />}>
            <Route path="cari" element={<CariListe />} />
            <Route path="cari/yeni" element={<CariForm />} />
            <Route path="cari/toptancilar" element={<ToptancilarSayfa />} />
            <Route path="cari/:id" element={<CariDetay />} />
            <Route path="cari/:id/duzenle" element={<CariForm />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.URUN} />}>
            <Route path="urunler" element={<UrunListe />} />
            <Route path="urunler/yeni" element={<UrunForm />} />
            <Route path="urunler/etiket" element={<BarkodEtiketSayfa />} />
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
            <Route path="alis" element={<AlisListe />} />
            <Route path="alis/yeni" element={<AlisFormSayfa />} />
            <Route path="alis/hurda" element={<HurdaAlisSayfa />} />
            <Route path="alis/:id" element={<AlisDetaySayfa />} />
            <Route path="alis/:id/duzenle" element={<AlisFormSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.SATIS} />}>
            <Route path="satis" element={<SatisListe />} />
            <Route path="satis/hizli" element={<HizliSatisSayfa />} />
            <Route path="satis/yeni" element={<SatisFormSayfa />} />
            <Route path="satis/:id" element={<SatisDetaySayfa />} />
            <Route path="satis/:id/duzenle" element={<SatisFormSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} />}>
            <Route path="kasa" element={<KasaSayfa />} />
            <Route path="kasa/tahsilat" element={<TahsilatOdemeSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.BANKA} />}>
            <Route path="banka" element={<BankaSayfa />} />
          </Route>
          {/* Alt sayfalar: ana modülden bağımsız, kendi Goruntule yetkisiyle korunur */}
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.CARI} altSayfaOnEki="Cari.Kvkk" />}>
            <Route path="cari/kvkk" element={<KvkkSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.STOK} altSayfaOnEki="Stok.Sayim" />}>
            <Route path="stok/sayim" element={<StokSayimSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.STOK} altSayfaOnEki="Stok.Konsinye" />}>
            <Route path="stok/konsinye" element={<KonsinyeSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.SATIS} altSayfaOnEki="Satis.Hedef" />}>
            <Route path="satis/hedef" element={<PersonelHedefSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} altSayfaOnEki="Kasa.CekSenet" />}>
            <Route path="kasa/cek-senet" element={<CekSenetSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} altSayfaOnEki="Kasa.SiparisEmanet" />}>
            <Route path="kasa/siparis-emanet" element={<SiparisEmanetSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} altSayfaOnEki="Kasa.Masraf" />}>
            <Route path="kasa/masraf" element={<MasrafSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} altSayfaOnEki="Kasa.Karma" />}>
            <Route path="kasa/karma" element={<KarmaIslemSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} altSayfaOnEki="Kasa.Doviz" />}>
            <Route path="kasa/doviz" element={<DovizCevrimSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} altSayfaOnEki="Kasa.GunSonu" />}>
            <Route path="kasa/gun-sonu" element={<GunSonuSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KASA} altSayfaOnEki="Kasa.GiderPusulasi" />}>
            <Route path="kasa/gider-pusulasi" element={<GiderPusulasiSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.BANKA} altSayfaOnEki="Banka.Havale" />}>
            <Route path="banka/havale-istekleri" element={<HavaleIstekleriSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.KUR} />}>
            <Route path="kur" element={<KurSayfa />} />
            <Route path="kur/yonetim" element={<KurYonetimSayfa />} />
          </Route>
          <Route element={<YetkiKorumaliRoute sayfaKodu={SayfaKodlari.RAPOR} />}>
            <Route path="raporlar" element={<RaporGenelSayfa />} />
            <Route path="raporlar/genel" element={<RaporGenelSayfa />} />
            <Route path="raporlar/satis" element={<RaporSatisSayfa />} />
            <Route path="raporlar/alis" element={<RaporAlisSayfa />} />
            <Route path="raporlar/kasa" element={<RaporKasaSayfa />} />
            <Route path="raporlar/stok" element={<RaporStokSayfa />} />
            <Route path="raporlar/cari" element={<RaporCariSayfa />} />
            <Route path="raporlar/urun" element={<RaporUrunSayfa />} />
            <Route path="raporlar/tamir" element={<RaporTamirSayfa />} />
            <Route path="raporlar/masak" element={<RaporMasakSayfa />} />
          </Route>

          <Route
            element={
              <YetkiKorumaliRoute sayfaKodu={SayfaKodlari.AYARLAR} yonetimMi />
            }
          >
            <Route path="duyurular" element={<Duyurular />} />
            <Route path="ayarlar" element={<Navigate to="/firma/ayarlar/firma" replace />} />
            <Route path="ayarlar/firma" element={<FirmaAyarlari />} />
            <Route path="ayarlar/fiyat-listeleri/:id" element={<FiyatListesiDetay />} />
            <Route path="ayarlar/muhasebe" element={<MuhasebeEntegrasyonu />} />
            <Route path="ayarlar/islem-gecmisi" element={<IslemGecmisi />} />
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
      {/* Firma girişi: https://aurixtr.com/{firmaKodu} */}
      <Route path="/:altAlan" element={<Login />} />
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
