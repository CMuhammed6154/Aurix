import { useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { loginYoluOlustur } from '../utils/altAlanAdi'

function FirmaHeader() {
  const navigate = useNavigate()
  const { oturum, aktifSube, aktifSubeSec, cikisYap } = useAuth()
  const cokluSube = (oturum?.Subeler.length ?? 0) > 1

  async function cikis() {
    const loginYolu = loginYoluOlustur(oturum?.AltAlanAdi)
    await cikisYap()
    navigate(loginYolu, { replace: true })
  }

  return (
    <header className="firma-header">
      <div className="firma-header-sol">
        <p className="firma-header-firma">{oturum?.FirmaAdi ?? 'Firma'}</p>
      </div>
      <div className="firma-header-sag">
        {aktifSube && (
          <div className="firma-sube-secici">
            <label htmlFor="aktifSube">Aktif Şube</label>
            {cokluSube ? (
              <select
                id="aktifSube"
                value={aktifSube.SubeId}
                onChange={(e) => aktifSubeSec(Number(e.target.value))}
              >
                {oturum?.Subeler.map((sube) => (
                  <option key={sube.SubeId} value={sube.SubeId}>
                    {sube.SubeAdi}
                  </option>
                ))}
              </select>
            ) : (
              <span className="firma-sube-tek">{aktifSube.SubeAdi}</span>
            )}
          </div>
        )}
        <div className="firma-profil">
          <span className="firma-profil-ad">{oturum?.KullaniciAdi ?? 'Kullanıcı'}</span>
          <button type="button" className="firma-cikis" onClick={() => void cikis()}>
            Çıkış
          </button>
        </div>
      </div>
    </header>
  )
}

export default FirmaHeader
