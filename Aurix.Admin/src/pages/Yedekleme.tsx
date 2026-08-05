import Bildirim from '../components/Bildirim'
import YedekAlDialog from '../components/yedekleme/YedekAlDialog'
import YedekAyarFormDialog from '../components/yedekleme/YedekAyarFormDialog'
import YedekAyarListe from '../components/yedekleme/YedekAyarListe'
import YedekFiltrePaneli from '../components/yedekleme/YedekFiltrePaneli'
import YedekListe from '../components/yedekleme/YedekListe'
import { useYedekleme } from '../hooks/useYedekleme'

function Yedekleme() {
  const y = useYedekleme()

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={y.hata} />
      <Bildirim tip="basari" mesaj={y.basari} />

      <YedekFiltrePaneli
        filtre={y.filtre}
        firmalar={y.firmalar}
        aktifKriterSayisi={y.aktifKriterSayisi}
        onFiltre={y.setFiltre}
        onTemizle={y.filtreTemizle}
        onSorgula={() => void y.yukle(y.filtre)}
      />

      <YedekListe
        kayitlar={y.kayitlar}
        yukleniyor={y.yukleniyor}
        onYedekAl={y.yedekAlAc}
        onIndir={(k) => void y.indir(k)}
        onSil={(k) => void y.sil(k)}
      />

      <YedekAyarListe
        ayarlar={y.ayarlar}
        yukleniyor={y.ayarYukleniyor}
        onEkle={() => y.ayarDialogAc()}
        onDuzenle={y.ayarDialogAc}
        onSil={(a) => void y.ayarSil(a)}
      />

      <YedekAlDialog
        acik={y.dialogAcik}
        islemde={y.islemde}
        firmalar={y.firmalar}
        secilenFirmaId={y.secilenFirmaId}
        onSecilenFirmaId={y.setSecilenFirmaId}
        onKapat={() => !y.islemde && y.setDialogAcik(false)}
        onKaydet={() => void y.yedekBaslat()}
      />

      <YedekAyarFormDialog
        acik={y.ayarDialogAcik}
        islemde={y.islemde}
        duzenlenenAyarId={y.duzenlenenAyarId}
        firmalar={y.firmalar}
        ayarForm={y.ayarForm}
        onAyarForm={y.setAyarForm}
        onKapat={() => !y.islemde && y.setAyarDialogAcik(false)}
        onKaydet={() => void y.ayarKaydet()}
      />
    </div>
  )
}

export default Yedekleme
