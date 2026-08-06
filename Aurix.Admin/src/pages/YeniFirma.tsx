import FirmaKayitFormu from '../components/firma/FirmaKayitFormu'
import { Loading } from '../components/ui'
import { useYeniFirma } from '../hooks/useYeniFirma'

function YeniFirma() {
  const f = useYeniFirma()

  if (f.yukleniyor) {
    return (
      <div className="ax-page">
        <Loading blokMu metin="Firma bilgileri yükleniyor…" />
      </div>
    )
  }

  return (
    <div className="ax-page">
      <FirmaKayitFormu
        duzenlemeModu={f.duzenlemeModu}
        firmaAdi={f.firmaAdi}
        onFirmaAdi={f.setFirmaAdi}
        altAlanAdi={f.altAlanAdi}
        onAltAlanAdi={f.setAltAlanAdi}
        veritabaniAdi={f.veritabaniAdi}
        paketler={f.paketler}
        lisansPaketiId={f.lisansPaketiId}
        onLisansPaketiId={f.setLisansPaketiId}
        ilkSubeAdi={f.ilkSubeAdi}
        onIlkSubeAdi={f.setIlkSubeAdi}
        yoneticiAdSoyad={f.yoneticiAdSoyad}
        onYoneticiAdSoyad={f.setYoneticiAdSoyad}
        yoneticiEmail={f.yoneticiEmail}
        onYoneticiEmail={f.setYoneticiEmail}
        yoneticiSifre={f.yoneticiSifre}
        onYoneticiSifre={f.setYoneticiSifre}
        aktifMi={f.aktifMi}
        onAktifMi={f.setAktifMi}
        kaydediliyor={f.kaydediliyor}
        hata={f.hata}
        basari={f.basari}
        alanHatalari={f.alanHatalari}
        secilenPaket={f.secilenPaket}
        onKaydet={(e) => void f.kaydet(e)}
      />
    </div>
  )
}

export default YeniFirma
