import { useEffect, useState } from 'react'
import StokListeTablo from '../../../components/stok/StokListeTablo'
import StokHareketDialog from '../../../components/stok/StokHareketDialog'
import { Button, Dialog, FormField, Input, useToast } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useStoklar } from '../../../hooks/useStoklar'
import { useStokHareketForm } from '../../../hooks/useStokHareketForm'
import type { StokHareketModu, StokListe } from '../../../models/Stok'
import type { UrunListe } from '../../../models/Urun'
import { kritikEsikAyarla } from '../../../services/StokService'
import { urunleriGetir } from '../../../services/UrunService'
import { csvIndir } from '../../../utils/csvDisaAktar'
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

  const esikGoster = girisGoster
  const toast = useToast()
  const [esikSatir, setEsikSatir] = useState<StokListe | null>(null)
  const [esikDeger, setEsikDeger] = useState('')
  const [esikKaydediliyor, setEsikKaydediliyor] = useState(false)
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

  const esikAc = (satir: StokListe) => {
    setEsikSatir(satir)
    setEsikDeger(satir.KritikStokMiktari != null ? String(satir.KritikStokMiktari) : '')
  }

  const esikKaydet = async () => {
    if (!esikSatir) return
    const metin = esikDeger.trim().replace(',', '.')
    const deger = metin === '' ? null : Number(metin)
    if (deger !== null && (!Number.isFinite(deger) || deger < 0)) {
      toast.hata('Eşik 0 veya daha büyük bir sayı olmalıdır (boş bırakırsanız kaldırılır).')
      return
    }
    setEsikKaydediliyor(true)
    try {
      await kritikEsikAyarla(esikSatir.UrunId, deger)
      toast.basari(deger === null ? 'Kritik stok eşiği kaldırıldı.' : 'Kritik stok eşiği kaydedildi.')
      setEsikSatir(null)
      await s.yenile()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setEsikKaydediliyor(false)
    }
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
          <Button
            variant="outline"
            disabled={s.sekme === 'bakiye' ? s.liste.length === 0 : s.hareketler.length === 0}
            onClick={() =>
              s.sekme === 'bakiye'
                ? csvIndir('stok-bakiye', [
                    { baslik: 'Ürün No', deger: (x) => x.UrunNo },
                    { baslik: 'Ürün', deger: (x) => x.UrunAdi },
                    { baslik: 'Şube', deger: (x) => x.SubeAdi },
                    { baslik: 'Miktar', deger: (x) => x.Miktar },
                    { baslik: 'Gram', deger: (x) => x.Gram },
                    { baslik: 'Has Gram', deger: (x) => x.HasGram },
                    { baslik: 'Birim Maliyet', deger: (x) => x.BirimMaliyet },
                  ], s.liste)
                : csvIndir('stok-hareketleri', [
                    { baslik: 'Tarih', deger: (x) => x.HareketTarihi?.slice(0, 10) },
                    { baslik: 'Ürün No', deger: (x) => x.UrunNo },
                    { baslik: 'Ürün', deger: (x) => x.UrunAdi },
                    { baslik: 'Şube', deger: (x) => x.SubeAdi },
                    { baslik: 'Tip', deger: (x) => x.HareketTipi },
                    { baslik: 'Miktar', deger: (x) => x.Miktar },
                    { baslik: 'Gram', deger: (x) => x.Gram },
                    { baslik: 'Has Gram', deger: (x) => x.HasGram },
                    { baslik: 'Önceki', deger: (x) => x.OncekiStok },
                    { baslik: 'Sonraki', deger: (x) => x.SonrakiStok },
                    { baslik: 'Açıklama', deger: (x) => x.Aciklama },
                  ], s.hareketler)
            }
          >
            Excel'e Aktar
          </Button>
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
        esikGoster={esikGoster}
        onKritikEsik={esikAc}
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

      <Dialog
        acik={esikSatir != null}
        onKapat={() => setEsikSatir(null)}
        baslik="Kritik stok eşiği"
        onKaydet={() => void esikKaydet()}
        kaydetMetin="Kaydet"
        kaydediliyorMu={esikKaydediliyor}
      >
        <p>
          <strong>{esikSatir?.UrunNo}</strong> {esikSatir?.UrunAdi}: stok bu miktara veya altına inince uyarı verilir.
          Boş bırakırsanız eşik kaldırılır. Eşik ürün geneli içindir; her şubede ayrı ayrı değerlendirilir.
        </p>
        <FormField label="Kritik miktar" htmlFor="kritikEsik">
          <Input
            id="kritikEsik"
            inputMode="decimal"
            value={esikDeger}
            onChange={(e) => setEsikDeger(e.target.value)}
          />
        </FormField>
      </Dialog>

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
