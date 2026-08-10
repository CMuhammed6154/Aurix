import UrunSertifikaPaneli from '../urun/UrunSertifikaPaneli'
import { Loading } from '../ui'
import { useUrunSertifikalar } from '../../hooks/useUrunSertifikalar'
import { YetkiKodlari, firmaYoneticiMi } from '../../utils/yetkiYardimcisi'
import { useAuth } from '../../auth/AuthContext'

type Props = {
  urunId: number
}

/** Ürün detay — sertifika sekmesi (API üzerinden ekle/düzenle/pasif). */
function UrunDetaySertifikaSekmesi({ urunId }: Props) {
  const { oturum, yetkiKontrol } = useAuth()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)
  const duzenleyebilir =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Urun.Guncelle) ||
    yetkiKontrol(YetkiKodlari.Urun.Ekle)
  const pasifYapabilir =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Urun.PasifYap) ||
    yetkiKontrol(YetkiKodlari.Urun.Guncelle)

  const s = useUrunSertifikalar(urunId)

  if (s.yukleniyor) {
    return <Loading metin="Sertifikalar yükleniyor…" />
  }

  return (
    <div>
      {s.hata ? <div className="hata">{s.hata}</div> : null}
      <UrunSertifikaPaneli
        sertifikalar={s.formListe}
        onDegistir={(liste) => void s.kaydetListe(liste)}
        saltOkunurMu={!duzenleyebilir}
        onPasif={pasifYapabilir ? (i) => void s.pasifYap(i) : undefined}
        belgeUrlAl={s.belgeUrlAl}
      />
    </div>
  )
}

export default UrunDetaySertifikaSekmesi
