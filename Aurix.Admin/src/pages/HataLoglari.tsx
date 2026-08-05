import Bildirim from '../components/Bildirim'
import HataLogDetayDialog from '../components/hataLog/HataLogDetayDialog'
import HataLogFiltrePaneli from '../components/hataLog/HataLogFiltrePaneli'
import HataLogListe from '../components/hataLog/HataLogListe'
import { useHataLoglari } from '../hooks/useHataLoglari'

function HataLoglari() {
  const h = useHataLoglari()

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={h.hata} />
      <Bildirim tip="basari" mesaj={h.basari} />

      <HataLogFiltrePaneli
        filtre={h.filtre}
        firmalar={h.firmalar}
        aktifKriterSayisi={h.aktifKriterSayisi}
        onFiltre={h.setFiltre}
        onTemizle={h.filtreTemizle}
        onSorgula={() => void h.yukle(h.filtre)}
      />

      <HataLogListe
        kayitlar={h.kayitlar}
        yukleniyor={h.yukleniyor}
        onDetay={(id) => void h.detayAc(id)}
        onDurum={(id, durum) => void h.durumDegistir(id, durum)}
      />

      <HataLogDetayDialog
        secili={h.secili}
        detayYukleniyor={h.detayYukleniyor}
        onKapat={h.detayKapat}
      />
    </div>
  )
}

export default HataLoglari
