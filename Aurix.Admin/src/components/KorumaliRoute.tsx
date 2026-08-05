import { Navigate, Outlet } from 'react-router-dom'
import { tokenVarMi } from '../services/oturumDeposu'

function KorumaliRoute() {
  if (!tokenVarMi()) {
    return <Navigate to="/yonetim/login" replace />
  }

  return <Outlet />
}

export default KorumaliRoute
