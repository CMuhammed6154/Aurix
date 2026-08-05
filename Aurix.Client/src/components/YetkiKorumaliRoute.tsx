import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { sayfaGorebilirMi, type SayfaKodu } from '../utils/yetkiYardimcisi'

type Props = {
  sayfaKodu: SayfaKodu | string
  /** Yönetim sayfaları için Admin/Yönetici/Firma Sahibi geçişi */
  yonetimMi?: boolean
}

function YetkiKorumaliRoute({ sayfaKodu, yonetimMi = false }: Props) {
  const { oturum } = useAuth()

  const yoneticiMi =
    oturum?.Roller.some(
      (r) => r === 'Admin' || r === 'Yönetici' || r === 'Firma Sahibi',
    ) ?? false

  if (yonetimMi && yoneticiMi) {
    return <Outlet />
  }

  if (sayfaGorebilirMi(oturum?.Yetkiler, sayfaKodu) || yoneticiMi) {
    return <Outlet />
  }

  return <Navigate to="/firma/yetkisiz" replace />
}

export default YetkiKorumaliRoute
