import Bildirim from '../components/Bildirim'
import LogDetayModal from '../components/LogDetayModal'
import SistemLogFiltrePaneli from '../components/sistemLog/SistemLogFiltrePaneli'
import SistemLogListe from '../components/sistemLog/SistemLogListe'
import { useSistemLoglari } from '../hooks/useSistemLoglari'

function SistemLoglari() {
  const s = useSistemLoglari()

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={s.hata} />

      <SistemLogFiltrePaneli
        filtre={s.filtre}
        firmalar={s.firmalar}
        moduller={s.moduller}
        aktifKriterSayisi={s.aktifKriterSayisi}
        onFiltre={s.setFiltre}
        onTemizle={s.filtreTemizle}
        onSorgula={() => void s.yukle(s.filtre)}
      />

      <SistemLogListe
        kayitlar={s.kayitlar}
        yukleniyor={s.yukleniyor}
        onDetay={s.setSecili}
      />

      <LogDetayModal log={s.secili} onKapat={s.detayKapat} />
    </div>
  )
}

export default SistemLoglari
