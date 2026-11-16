import Bildirim from '../components/Bildirim'
import LisansPaketiForm from '../components/lisansPaketi/LisansPaketiForm'
import LisansPaketiListe from '../components/lisansPaketi/LisansPaketiListe'
import { Dialog } from '../components/ui'
import { useLisansPaketleri } from '../hooks/useLisansPaketleri'

const FORM_ID = 'lisans-paketi-form'

function LisansPaketleri() {
  const l = useLisansPaketleri()

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={l.hata} />
      <Bildirim tip="basari" mesaj={l.basari} />

      <LisansPaketiListe
        paketler={l.paketler}
        yukleniyor={l.yukleniyor}
        onYeni={l.yeniAc}
        onDuzenle={l.duzenleAc}
        onPasif={(p) => void l.pasifYap(p)}
        onSil={(p) => void l.sil(p)}
      />

      <Dialog
        acik={l.formAcik}
        onKapat={l.formuSifirla}
        baslik={l.duzenlenen ? 'Paket Düzenle' : 'Yeni Paket'}
        boyut="lg"
        kaydediliyorMu={l.kaydediliyor}
        onKaydet={() => {
          const form = document.getElementById(FORM_ID) as HTMLFormElement | null
          form?.requestSubmit()
        }}
      >
        <LisansPaketiForm
          formId={FORM_ID}
          paketAdi={l.paketAdi}
          aciklama={l.aciklama}
          maksimumKullaniciSayisi={l.maksimumKullaniciSayisi}
          maksimumSubeSayisi={l.maksimumSubeSayisi}
          modulListesi={l.modulListesi}
          modulSecenekleri={l.modulSecenekleri}
          aktifMi={l.aktifMi}
          onPaketAdi={l.setPaketAdi}
          onAciklama={l.setAciklama}
          onMaksimumKullaniciSayisi={l.setMaksimumKullaniciSayisi}
          onMaksimumSubeSayisi={l.setMaksimumSubeSayisi}
          onModulToggle={l.modulToggle}
          onAktifMi={l.setAktifMi}
          onSubmit={(e) => void l.kaydet(e)}
        />
      </Dialog>
    </div>
  )
}

export default LisansPaketleri
