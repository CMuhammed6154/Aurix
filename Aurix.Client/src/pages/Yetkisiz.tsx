import { Link } from 'react-router-dom'

function Yetkisiz() {
  return (
    <div className="sayfa">
      <section className="panel-bolum">
        <h1>403 — Yetkisiz Erişim</h1>
        <p className="bolum-aciklama">
          Bu sayfayı görüntülemek için yetkiniz bulunmuyor. Gerekli yetki için
          yöneticinizle iletişime geçin.
        </p>
        <Link className="birincil-dugme" to="/firma/dashboard">
          Dashboard&apos;a Dön
        </Link>
      </section>
    </div>
  )
}

export default Yetkisiz
