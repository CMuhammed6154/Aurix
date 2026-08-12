import { useEffect, useState } from 'react'
import StokListeTablo from '../../../components/stok/StokListeTablo'
import StokHareketDialog from '../../../components/stok/StokHareketDialog'
import { Button } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useStoklar } from '../../../hooks/useStoklar'
import { useStokHareketForm } from '../../../hooks/useStokHareketForm'
import type { StokHareketModu, StokListe } from '../../../models/Stok'
import type { UrunListe } from '../../../models/Urun'
import { urunleriGetir } from '../../../services/UrunService'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function StokSayfa() {
  const { oturum, yetkiKontrol } = useAuth()
  const s = useStoklar()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const girisGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Stok.Giris) ||
    yetkiKontrol(YetkiKodlari.Stok.Hareket) ||
    yetkiKontrol(YetkiKodlari.Stok.Ekle)
  const cikisGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Stok.Cikis) ||
    yetkiKontrol(YetkiKodlari.Stok.Hareket) ||
    yetkiKontrol(YetkiKodlari.Stok.Ekle)
  const transferGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Stok.Transfer) ||
    yetkiKontrol(YetkiKodlari.Stok.Hareket) ||
    yetkiKontrol(YetkiKodlari.Stok.Ekle)

  const [modu, setModu] = useState<StokHareketModu | null>(null)
  const [onYukleme, setOnYukleme] = useState<{ subeId?: number; urunId?: number } | undefined>()
  const [acilisAnahtari, setAcilisAnahtari] = useState(0)
  const [urunler, setUrunler] = useState<UrunListe[]>([])
  const form = useStokHareketForm(modu, oturum?.AktifSubeId, onYukleme, acilisAnahtari)

  useEffect(() => {
    void (async () => {
      try {
        const sonuc = await urunleriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 })
        setUrunler(sonuc.veriler)
      } catch {
        setUrunler([])
      }
    })()
  }, [])

  const ac = (yeni: StokHareketModu, satir?: StokListe) => {
    setOnYukleme(satir ? { subeId: satir.SubeId, urunId: satir.UrunId } : undefined)
    setAcilisAnahtari((n) => n + 1)
    setModu(yeni)
  }

  const kapat = () => {
    setModu(null)
    setOnYukleme(undefined)
  }

  const kaydet = async () => {
    const ok = await form.kaydet()
    if (ok) {
      kapat()
      await s.yenile()
    }
  }

  return (
    <div className="ax-page ax-stok-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Stok</h1>
          <p>Şube bakiyeleri, hareket geçmişi, manuel işlem ve şube transferi.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          {girisGoster ? (
            <Button variant="primary" onClick={() => ac('giris')}>
              Stok Girişi
            </Button>
          ) : null}
          {cikisGoster ? (
            <Button variant="secondary" onClick={() => ac('cikis')}>
              Stok Çıkışı
            </Button>
          ) : null}
          {transferGoster ? (
            <Button variant="secondary" onClick={() => ac('transfer')}>
              Şube Transferi
            </Button>
          ) : null}
        </div>
      </div>

      {s.hata && <div className="hata">{s.hata}</div>}

      <StokListeTablo
        sekme={s.sekme}
        yukleniyor={s.yukleniyor}
        liste={s.liste}
        hareketler={s.hareketler}
        toplamKayit={s.toplamKayit}
        sayfa={s.sayfa}
        sayfaBoyutu={20}
        arama={s.arama}
        subeFiltresi={s.subeFiltresi}
        urunFiltresi={s.urunFiltresi}
        hareketTipiFiltresi={s.hareketTipiFiltresi}
        baslangicTarihi={s.baslangicTarihi}
        bitisTarihi={s.bitisTarihi}
        subeler={oturum?.Subeler ?? []}
        urunler={urunler}
        girisGoster={girisGoster}
        cikisGoster={cikisGoster}
        transferGoster={transferGoster}
        onArama={s.setArama}
        onSube={s.setSubeFiltresi}
        onUrun={s.setUrunFiltresi}
        onHareketTipi={s.setHareketTipiFiltresi}
        onBaslangic={s.setBaslangicTarihi}
        onBitis={s.setBitisTarihi}
        onSekme={s.setSekme}
        onSayfa={s.setSayfa}
        onGiris={(satir) => ac('giris', satir)}
        onCikis={(satir) => ac('cikis', satir)}
        onTransfer={(satir) => ac('transfer', satir)}
      />

      {modu ? (
        <StokHareketDialog
          acik
          modu={modu}
          form={form.form}
          subeler={oturum?.Subeler ?? []}
          urunler={urunler}
          mevcutMiktar={form.mevcutMiktar}
          mevcutGram={form.mevcutGram}
          mevcutHasGram={form.mevcutHasGram}
          bakiyeYukleniyor={form.bakiyeYukleniyor}
          kaydediliyor={form.kaydediliyor}
          hata={form.hata}
          alanHatalari={form.alanHatalari}
          onAlan={form.alanAyarla}
          onKaydet={() => void kaydet()}
          onKapat={kapat}
        />
      ) : null}
    </div>
  )
}

export default StokSayfa
