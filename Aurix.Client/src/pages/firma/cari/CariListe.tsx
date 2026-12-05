import { useNavigate } from 'react-router-dom'
import CariListeTablo from '../../../components/cari/CariListeTablo'
import { Button, ConfirmDialog } from '../../../components/ui'
import { useCariler } from '../../../hooks/useCariler'
import { csvIndir } from '../../../utils/csvDisaAktar'

function CariListe() {
  const navigate = useNavigate()
  const c = useCariler()

  return (
    <div className="ax-page ax-cari-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Cari</h1>
          <p>Müşteri ve tedarikçi kartlarını yönetin.</p>
        </div>
        <div className="ax-cari-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={c.liste.length === 0}
            onClick={() =>
              csvIndir('cari', [
                { baslik: 'Cari No', deger: (x) => x.CariNo },
                { baslik: 'Ad', deger: (x) => x.GorunenAd },
                { baslik: 'Rol', deger: (x) => x.TicariRolEtiket },
                { baslik: 'Grup', deger: (x) => x.CariGrubuAdi || x.CariGrubu },
                { baslik: 'Telefon', deger: (x) => x.Telefon },
                { baslik: 'E-posta', deger: (x) => x.Email },
                { baslik: 'Bakiye', deger: (x) => x.Bakiye },
                { baslik: 'Durum', deger: (x) => (x.AktifMi ? 'Aktif' : 'Pasif') },
              ], c.liste)
            }
          >
            Excel'e Aktar
          </Button>
          <Button variant="primary" onClick={() => navigate('/firma/cari/yeni')}>
            Yeni Cari
          </Button>
        </div>
      </div>

      {c.hata && <div className="hata">{c.hata}</div>}
      {c.basari && <div className="basari">{c.basari}</div>}

      <CariListeTablo
        yukleniyor={c.yukleniyor}
        liste={c.liste}
        toplamKayit={c.toplamKayit}
        sayfa={c.sayfa}
        toplamSayfa={c.toplamSayfa}
        arama={c.arama}
        tipFiltresi={c.tipFiltresi}
        durumFiltresi={c.durumFiltresi}
        onArama={c.setArama}
        onTip={c.tipDegistir}
        onDurum={c.durumDegistir}
        onSayfa={c.setSayfa}
        onDetay={(id) => navigate(`/firma/cari/${id}`)}
        onDuzenle={(id) => navigate(`/firma/cari/${id}/duzenle`)}
        onPasif={(id) => c.setPasifId(id)}
        onSil={(id) => c.setSilId(id)}
        onYeni={() => navigate('/firma/cari/yeni')}
      />

      <ConfirmDialog
        acik={c.pasifId != null}
        onKapat={() => c.setPasifId(null)}
        onOnayla={() => void c.pasifYapOnayla()}
        baslik="Cariyi pasife al"
        aciklama="Bu cari pasife alınacak. Hareketler korunur; yeni işlem yapılamaz."
        onayMetin="Pasife Al"
        tehlikeMi
        yukleniyorMu={c.islemde}
      />

      <ConfirmDialog
        acik={c.silId != null}
        onKapat={() => c.setSilId(null)}
        onOnayla={() => void c.silOnayla()}
        baslik="Cariyi sil"
        aciklama="Bu cari kalıcı olarak silinecek. Hareketi varsa silme engellenir."
        onayMetin="Sil"
        tehlikeMi
        yukleniyorMu={c.islemde}
      />
    </div>
  )
}

export default CariListe
