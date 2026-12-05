import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import SatisListeTablo from '../../../components/satis/SatisListeTablo'
import { Button, ConfirmDialog, useToast } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useSatislar } from '../../../hooks/useSatislar'
import { satisIptalEt, satisTamamla } from '../../../services/SatisService'
import { csvIndir } from '../../../utils/csvDisaAktar'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function SatisListe() {
  const navigate = useNavigate()
  const toast = useToast()
  const { oturum, yetkiKontrol } = useAuth()
  const s = useSatislar()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const yeniGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Satis.Olustur) ||
    yetkiKontrol(YetkiKodlari.Satis.Ekle)
  const duzenleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Satis.Guncelle)
  const tamamlaGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Satis.Olustur) ||
    yetkiKontrol(YetkiKodlari.Satis.Ekle) ||
    yetkiKontrol(YetkiKodlari.Satis.Guncelle)
  const iptalGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Satis.Iptal) ||
    yetkiKontrol(YetkiKodlari.Satis.Guncelle)

  const [islemde, setIslemde] = useState(false)
  const [tamamlaId, setTamamlaId] = useState<number | null>(null)
  const [iptalId, setIptalId] = useState<number | null>(null)

  async function tamamlaOnayla() {
    if (tamamlaId == null || islemde) return
    setIslemde(true)
    try {
      await satisTamamla(tamamlaId)
      toast.basari('Satış tamamlandı.')
      setTamamlaId(null)
      await s.yenile()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Tamamlama başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  async function iptalOnayla() {
    if (iptalId == null || islemde) return
    setIslemde(true)
    try {
      await satisIptalEt(iptalId)
      toast.basari('Satış iptal edildi.')
      setIptalId(null)
      await s.yenile()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İptal başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  return (
    <div className="ax-page ax-satis-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Satış</h1>
          <p>Satış belgelerini oluşturun, tamamlayın ve takip edin.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={s.liste.length === 0}
            onClick={() =>
              csvIndir('satis', [
                { baslik: 'Satış No', deger: (x) => x.SatisNo },
                { baslik: 'Tarih', deger: (x) => x.SatisTarihi?.slice(0, 10) },
                { baslik: 'Şube', deger: (x) => x.SubeAdi },
                { baslik: 'Cari', deger: (x) => x.CariAdi },
                { baslik: 'Genel Toplam', deger: (x) => x.GenelToplam },
                { baslik: 'Para Birimi', deger: (x) => x.ParaBirimi },
                { baslik: 'Durum', deger: (x) => x.Durum },
              ], s.liste)
            }
          >
            Excel'e Aktar
          </Button>
          {yeniGoster ? (
            <Button variant="primary" onClick={() => navigate('/firma/satis/yeni')}>
              Yeni Satış
            </Button>
          ) : null}
        </div>
      </div>

      {s.hata && <div className="hata">{s.hata}</div>}

      <SatisListeTablo
        yukleniyor={s.yukleniyor}
        liste={s.liste}
        toplamKayit={s.toplamKayit}
        sayfa={s.sayfa}
        toplamSayfa={s.toplamSayfa}
        arama={s.arama}
        cariFiltresi={s.cariFiltresi}
        subeFiltresi={s.subeFiltresi}
        durumFiltresi={s.durumFiltresi}
        baslangicTarihi={s.baslangicTarihi}
        bitisTarihi={s.bitisTarihi}
        subeler={oturum?.Subeler ?? []}
        cariler={s.cariler}
        duzenleGoster={duzenleGoster}
        tamamlaGoster={tamamlaGoster}
        iptalGoster={iptalGoster}
        yeniGoster={yeniGoster}
        onArama={s.setArama}
        onCari={s.setCariFiltresi}
        onSube={s.setSubeFiltresi}
        onDurum={s.setDurumFiltresi}
        onBaslangic={s.setBaslangicTarihi}
        onBitis={s.setBitisTarihi}
        onSayfa={s.setSayfa}
        onDetay={(id) => navigate(`/firma/satis/${id}`)}
        onDuzenle={(id) => navigate(`/firma/satis/${id}/duzenle`)}
        onTamamla={(id) => setTamamlaId(id)}
        onIptal={(id) => setIptalId(id)}
        onYeni={() => navigate('/firma/satis/yeni')}
      />

      <ConfirmDialog
        acik={tamamlaId != null}
        onKapat={() => setTamamlaId(null)}
        onOnayla={() => void tamamlaOnayla()}
        baslik="Satışı tamamla"
        aciklama="Taslak satış tamamlanacak; stok çıkışı ve kasa tahsilatı oluşur. Devam edilsin mi?"
        onayMetin="Tamamla"
        tehlikeMi={false}
        yukleniyorMu={islemde}
      />

      <ConfirmDialog
        acik={iptalId != null}
        onKapat={() => setIptalId(null)}
        onOnayla={() => void iptalOnayla()}
        baslik="Satışı iptal et"
        aciklama="Tamamlanmış satış iptal edilecek; stok ve kasa hareketleri tersine çevrilir. Devam edilsin mi?"
        onayMetin="İptal Et"
        tehlikeMi
        yukleniyorMu={islemde}
      />
    </div>
  )
}

export default SatisListe
