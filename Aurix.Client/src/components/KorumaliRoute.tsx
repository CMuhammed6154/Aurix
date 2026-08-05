import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { loginYoluOlustur } from '../utils/altAlanAdi'

function KorumaliRoute() {
  const { girisYapildi, oturum } = useAuth()

  if (!girisYapildi) {
    return <Navigate to={loginYoluOlustur(oturum?.AltAlanAdi)} replace />
  }

  return <Outlet />
}

export default KorumaliRoute
