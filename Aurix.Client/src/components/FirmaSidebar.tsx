import FirmaMenu from './FirmaMenu'

function FirmaSidebar() {
  return (
    <aside className="firma-sidebar">
      <div className="firma-logo">
        <span className="firma-logo-isaret">A</span>
        <span className="firma-logo-yazi">Aurix</span>
      </div>
      <FirmaMenu />
    </aside>
  )
}

export default FirmaSidebar
