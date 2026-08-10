import { useNavigate } from 'react-router-dom'
import TamirListeTablo from '../../../components/tamir/TamirListe'
import { Button } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useTamirler } from '../../../hooks/useTamirler'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function Tamirler() {
  const navigate = useNavigate()
  const { oturum, yetkiKontrol } = useAuth()
  const t = useTamirler()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const yeniGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Tamir.Ekle)
  const duzenleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Tamir.Guncelle)

  return (
    <div className="ax-page ax-tamir-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Tamir / Servis</h1>
          <p>Müşteri ürünlerinin tamir ve servis süreçlerini takip edin.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          {yeniGoster ? (
            <Button variant="primary" onClick={() => navigate('/firma/tamir/yeni')}>
              Yeni Tamir
            </Button>
          ) : null}
        </div>
      </div>

      {t.hata && <div className="hata">{t.hata}</div>}

      <TamirListeTablo
        yukleniyor={t.yukleniyor}
        liste={t.liste}
        toplamKayit={t.toplamKayit}
        sayfa={t.sayfa}
        toplamSayfa={t.toplamSayfa}
        arama={t.arama}
        durumFiltresi={t.durumFiltresi}
        subeFiltresi={t.subeFiltresi}
        kabulBaslangic={t.kabulBaslangic}
        kabulBitis={t.kabulBitis}
        subeler={oturum?.Subeler ?? []}
        duzenleGoster={duzenleGoster}
        yeniGoster={yeniGoster}
        onArama={t.setArama}
        onDurum={t.setDurumFiltresi}
        onSube={t.setSubeFiltresi}
        onKabulBaslangic={t.setKabulBaslangic}
        onKabulBitis={t.setKabulBitis}
        onSayfa={t.setSayfa}
        onDetay={(id) => navigate(`/firma/tamir/${id}`)}
        onDuzenle={(id) => navigate(`/firma/tamir/${id}/duzenle`)}
        onYeni={() => navigate('/firma/tamir/yeni')}
      />
    </div>
  )
}

export default Tamirler
