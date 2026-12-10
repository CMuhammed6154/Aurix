import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import AlisListeTablo from '../../../components/alis/AlisListeTablo'
import { Button, ConfirmDialog, useToast } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useAlislar } from '../../../hooks/useAlislar'
import { alisIptalEt, alisTamamla } from '../../../services/AlisService'
import { csvIndir } from '../../../utils/csvDisaAktar'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function AlisListe() {
  const navigate = useNavigate()
  const toast = useToast()
  const { oturum, yetkiKontrol } = useAuth()
  const s = useAlislar()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const yeniGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Alis.Olustur) ||
    yetkiKontrol(YetkiKodlari.Alis.Ekle)
  const duzenleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Alis.Guncelle)
  const tamamlaGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Alis.Olustur) ||
    yetkiKontrol(YetkiKodlari.Alis.Ekle) ||
    yetkiKontrol(YetkiKodlari.Alis.Guncelle)
  const iptalGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Alis.Iptal) ||
    yetkiKontrol(YetkiKodlari.Alis.Guncelle)

  const [islemde, setIslemde] = useState(false)
  const [tamamlaId, setTamamlaId] = useState<number | null>(null)
  const [iptalId, setIptalId] = useState<number | null>(null)

  async function tamamlaOnayla() {
    if (tamamlaId == null || islemde) return
    setIslemde(true)
    try {
      await alisTamamla(tamamlaId)
      toast.basari('Alış tamamlandı.')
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
      await alisIptalEt(iptalId)
      toast.basari('Alış iptal edildi.')
      setIptalId(null)
      await s.yenile()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İptal başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  return (
    <div className="ax-page ax-alis-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Alış</h1>
          <p>Alış belgelerini oluşturun, tamamlayın ve takip edin.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={s.liste.length === 0}
            onClick={() =>
              csvIndir('alis', [
                { baslik: 'Alış No', deger: (x) => x.AlisNo },
                { baslik: 'Tarih', deger: (x) => x.AlisTarihi?.slice(0, 10) },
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
            <Button variant="secondary" onClick={() => navigate('/firma/alis/hurda')}>
              Hurda Alış
            </Button>
          ) : null}
          {yeniGoster ? (
            <Button variant="primary" onClick={() => navigate('/firma/alis/yeni')}>
              Yeni Alış
            </Button>
          ) : null}
        </div>
      </div>

      {s.hata && <div className="hata">{s.hata}</div>}

      <AlisListeTablo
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
        onDetay={(id) => navigate(`/firma/alis/${id}`)}
        onDuzenle={(id) => navigate(`/firma/alis/${id}/duzenle`)}
        onTamamla={(id) => setTamamlaId(id)}
        onIptal={(id) => setIptalId(id)}
        onYeni={() => navigate('/firma/alis/yeni')}
      />

      <ConfirmDialog
        acik={tamamlaId != null}
        onKapat={() => setTamamlaId(null)}
        onOnayla={() => void tamamlaOnayla()}
        baslik="Alışı tamamla"
        aciklama="Taslak alış tamamlanacak; stok çıkışı ve kasa tahsilatı oluşur. Devam edilsin mi?"
        onayMetin="Tamamla"
        tehlikeMi={false}
        yukleniyorMu={islemde}
      />

      <ConfirmDialog
        acik={iptalId != null}
        onKapat={() => setIptalId(null)}
        onOnayla={() => void iptalOnayla()}
        baslik="Alışı iptal et"
        aciklama="Tamamlanmış alış iptal edilecek; stok ve kasa hareketleri tersine çevrilir. Devam edilsin mi?"
        onayMetin="İptal Et"
        tehlikeMi
        yukleniyorMu={islemde}
      />
    </div>
  )
}

export default AlisListe
