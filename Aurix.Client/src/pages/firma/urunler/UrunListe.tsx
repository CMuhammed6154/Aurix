import { useNavigate } from 'react-router-dom'
import UrunListeTablo from '../../../components/urun/UrunListeTablo'
import { Button, ConfirmDialog } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useUrunler } from '../../../hooks/useUrunler'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function UrunListe() {
  const navigate = useNavigate()
  const { oturum, yetkiKontrol } = useAuth()
  const u = useUrunler()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const yeniGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Urun.Ekle)
  const duzenleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Urun.Guncelle)
  const pasifGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Urun.PasifYap)

  return (
    <div className="ax-page ax-urun-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Ürünler</h1>
          <p>Firma ürün kartlarını arayın, filtreleyin ve yönetin.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          {yeniGoster ? (
            <Button variant="primary" onClick={() => navigate('/firma/urunler/yeni')}>
              Yeni Ürün
            </Button>
          ) : null}
        </div>
      </div>

      {u.hata && <div className="hata">{u.hata}</div>}

      <UrunListeTablo
        yukleniyor={u.yukleniyor}
        liste={u.liste}
        toplamKayit={u.toplamKayit}
        sayfa={u.sayfa}
        toplamSayfa={u.toplamSayfa}
        arama={u.arama}
        tipFiltresi={u.tipFiltresi}
        grupFiltresi={u.grupFiltresi}
        kategoriFiltresi={u.kategoriFiltresi}
        madenFiltresi={u.madenFiltresi}
        ayarFiltresi={u.ayarFiltresi}
        durumFiltresi={u.durumFiltresi}
        gruplar={u.gruplar}
        madenler={u.madenler}
        ayarlar={u.ayarlar}
        duzenleGoster={duzenleGoster}
        pasifGoster={pasifGoster}
        yeniGoster={yeniGoster}
        onArama={u.setArama}
        onTip={u.setTipFiltresi}
        onGrup={u.setGrupFiltresi}
        onKategori={u.setKategoriFiltresi}
        onMaden={u.setMadenFiltresi}
        onAyar={u.setAyarFiltresi}
        onDurum={u.setDurumFiltresi}
        onSayfa={u.setSayfa}
        onDetay={(id) => navigate(`/firma/urunler/${id}`)}
        onDuzenle={(id) => navigate(`/firma/urunler/${id}/duzenle`)}
        onPasif={(id) => u.setPasifId(id)}
        onYeni={() => navigate('/firma/urunler/yeni')}
      />

      <ConfirmDialog
        acik={u.pasifId != null}
        onKapat={() => u.setPasifId(null)}
        onOnayla={() => void u.pasifYapOnayla()}
        baslik="Ürünü pasifleştir"
        aciklama="Bu ürün pasife alınacak. Stok ve hareket kayıtları korunur."
        onayMetin="Pasifleştir"
        tehlikeMi
        yukleniyorMu={u.islemde}
      />
    </div>
  )
}

export default UrunListe
