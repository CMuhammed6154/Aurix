import { Outlet } from 'react-router-dom'
import FirmaHeader from '../components/FirmaHeader'
import FirmaSidebar from '../components/FirmaSidebar'

function FirmaLayout() {
  return (
    <div className="firma-panel">
      <FirmaSidebar />
      <div className="firma-ana">
        <FirmaHeader />
        <main className="firma-icerik">
          <Outlet />
        </main>
      </div>
    </div>
  )
}

export default FirmaLayout
