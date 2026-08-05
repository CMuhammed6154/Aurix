import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { sayfaGorebilirMi, firmaYoneticiMi, type SayfaKodu } from '../utils/yetkiYardimcisi'

type Props = {
  sayfaKodu: SayfaKodu | string
  /** Yönetim sayfaları için Admin/FirmaYonetici geçişi */
  yonetimMi?: boolean
}

function YetkiKorumaliRoute({ sayfaKodu, yonetimMi = false }: Props) {
  const { oturum } = useAuth()

  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  if (yonetimMi && yoneticiMi) {
    return <Outlet />
  }

  if (sayfaGorebilirMi(oturum?.Yetkiler, sayfaKodu) || yoneticiMi) {
    return <Outlet />
  }

  return <Navigate to="/firma/yetkisiz" replace />
}

export default YetkiKorumaliRoute
