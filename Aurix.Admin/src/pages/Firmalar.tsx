import Bildirim from '../components/Bildirim'
import FirmaListe from '../components/firma/FirmaListe'
import { useFirmalar } from '../hooks/useFirmalar'

function Firmalar() {
  const f = useFirmalar()

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={f.hata} />
      <Bildirim tip="basari" mesaj={f.basari} />

      <FirmaListe
        firmalar={f.firmalar}
        yukleniyor={f.yukleniyor}
        sayfa={f.sayfa}
        toplamKayit={f.toplamKayit}
        arama={f.arama}
        durumFiltresi={f.durumFiltresi}
        onSayfa={f.setSayfa}
        onArama={f.setArama}
        onDurum={f.setDurumFiltresi}
        onFirmaGirisi={f.firmaGirisi}
        onDetay={f.detayaGit}
        onDuzenle={f.duzenlemeyeGit}
        onPasifYap={(id) => void f.pasifYap(id)}
        onAktifYap={(id) => void f.aktifYap(id)}
      />
    </div>
  )
}

export default Firmalar
