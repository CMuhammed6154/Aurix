import DuyuruKayit from '../../components/DuyuruKayit'

/** Firma içi duyuru paylaşım sayfası — yalnızca yönetici erişimi (rota korumalı). */
function Duyurular() {
  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Duyurular</h1>
          <p>
            Firma içi duyuru paylaşın. Yalnızca buradan veya admin panelinden
            kaydedilen duyurular kullanıcılara iletilir.
          </p>
        </div>
      </div>
      <DuyuruKayit />
    </div>
  )
}

export default Duyurular
