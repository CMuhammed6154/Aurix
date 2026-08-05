import { useAuth } from '../../auth/AuthContext'

function Dashboard() {
  const { oturum, aktifSube } = useAuth()

  return (
    <div className="firma-dashboard">
      <h1>Dashboard</h1>
      <p className="firma-hosgeldin">
        Hoş geldiniz, <strong>{oturum?.KullaniciAdi}</strong>
      </p>

      <section className="firma-bilgi-kartlari">
        <article className="firma-bilgi-kart">
          <h2>Firma Adı</h2>
          <p>{oturum?.FirmaAdi ?? '—'}</p>
        </article>
        <article className="firma-bilgi-kart">
          <h2>Kullanıcı Adı</h2>
          <p>{oturum?.KullaniciAdi ?? '—'}</p>
        </article>
        <article className="firma-bilgi-kart">
          <h2>Aktif Şube</h2>
          <p>{aktifSube?.SubeAdi ?? '—'}</p>
        </article>
      </section>
    </div>
  )
}

export default Dashboard
