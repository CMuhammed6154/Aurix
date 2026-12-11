import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import {
  sayfaGorebilirMi,
  altSayfaYetkiVarMi,
  firmaYoneticiMi,
  modulLisansliMi,
  type SayfaKodu,
} from '../utils/yetkiYardimcisi'

type Props = {
  sayfaKodu: SayfaKodu | string
  /** Yönetim sayfaları için Admin/FirmaYonetici geçişi */
  yonetimMi?: boolean
  /** Alt sayfa yetki ön eki (örn. Kasa.Masraf). Verilirse ana modül yetkisi yerine alt sayfa Goruntule yetkisi aranır. */
  altSayfaOnEki?: string
}

function YetkiKorumaliRoute({ sayfaKodu, yonetimMi = false, altSayfaOnEki }: Props) {
  const { oturum } = useAuth()

  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  // Lisans modül kısıtı rol/yönetici durumundan bağımsızdır — yönetici bile
  // firmanın lisansı kapsamadığı bir modüle giremez (C-14, madde 6).
  if (!modulLisansliMi(oturum?.LisansModulleri, sayfaKodu)) {
    return <Navigate to="/firma/yetkisiz" replace />
  }

  if (yonetimMi && yoneticiMi) {
    return <Outlet />
  }

  const gorebilir = altSayfaOnEki
    ? altSayfaYetkiVarMi(oturum?.Yetkiler, altSayfaOnEki, 'Goruntule')
    : sayfaGorebilirMi(oturum?.Yetkiler, sayfaKodu)

  if (gorebilir || yoneticiMi) {
    return <Outlet />
  }

  return <Navigate to="/firma/yetkisiz" replace />
}

export default YetkiKorumaliRoute
