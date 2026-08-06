import Bildirim from '../components/Bildirim'
import FirmaListe from '../components/firma/FirmaListe'
import { ConfirmDialog } from '../components/ui'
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
        onSil={(id) => f.setSilId(id)}
      />

      <ConfirmDialog
        acik={f.silId != null}
        onKapat={() => f.setSilId(null)}
        onOnayla={() => void f.silOnayla()}
        baslik="Firmayı sil"
        aciklama={
          f.silinecekFirma
            ? `"${f.silinecekFirma.FirmaAdi}" merkez kaydı silinecek. Veritabanı (${f.silinecekFirma.VeritabaniAdi}) otomatik silinmez; gerekirse manuel kaldırın.`
            : 'Firma merkez kaydı silinecek. Veritabanı otomatik silinmez.'
        }
        onayMetin="Sil"
        tehlikeMi
        yukleniyorMu={f.silIslemde}
      />
    </div>
  )
}

export default Firmalar
