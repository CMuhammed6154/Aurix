import { useCallback, useEffect, useState } from 'react'
import {
  Badge,
  Button,
  Dialog,
  FormField,
  Input,
  Loading,
  Select,
  Table,
  Textarea,
  useToast,
  type TableColumn,
} from '../../../components/ui'
import { carileriGetir } from '../../../services/CariService'
import { urunleriGetir } from '../../../services/UrunService'
import {
  KONSINYE_DURUM_ETIKET,
  KONSINYE_YON_ETIKET,
  konsinyeGetir,
  konsinyeIade,
  konsinyeIptal,
  konsinyeListele,
  konsinyeOlustur,
  konsinyeSatis,
  type KonsinyeDetay,
  type KonsinyeKalem,
  type KonsinyeListe,
} from '../../../services/KonsinyeService'
import type { CariListe } from '../../../models/Cari'
import type { UrunListe } from '../../../models/Urun'
import { csvIndir } from '../../../utils/csvDisaAktar'

const sayiGoster = (n: number) => n.toLocaleString('tr-TR', { maximumFractionDigits: 4 })
const tarihGoster = (t: string | null) => (t ? new Date(t).toLocaleDateString('tr-TR') : '—')
const sayi = (s: string) => Number(s.replace(',', '.'))

type FormKalem = { UrunId: string; Miktar: string }

const BOS_FORM = {
  Yon: 'Verilen',
  CariId: '',
  Tarih: '',
  VadeTarihi: '',
  Aciklama: '',
}

function durumRozeti(durum: string) {
  const varyant = durum === 'Acik' ? 'info' : durum === 'KismiKapali' ? 'warning' : durum === 'Kapali' ? 'success' : 'neutral'
  return <Badge variant={varyant}>{KONSINYE_DURUM_ETIKET[durum] ?? durum}</Badge>
}

/** Konsinye (verilen / alınan) takibi: ürün çıkışı/girişi, satış bildirimi ve iade. */
function KonsinyeSayfa() {
  const toast = useToast()
  const [liste, setListe] = useState<KonsinyeListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [yon, setYon] = useState('')
  const [durum, setDurum] = useState('')
  const [arama, setArama] = useState('')
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [urunler, setUrunler] = useState<UrunListe[]>([])

  const [yeniAcik, setYeniAcik] = useState(false)
  const [form, setForm] = useState(BOS_FORM)
  const [kalemler, setKalemler] = useState<FormKalem[]>([{ UrunId: '', Miktar: '' }])
  const [detay, setDetay] = useState<KonsinyeDetay | null>(null)
  const [islem, setIslem] = useState<{ kalem: KonsinyeKalem; iade: boolean; miktar: string } | null>(null)
  const [iptalAcik, setIptalAcik] = useState(false)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe((await konsinyeListele({ yon, durum, arama })).Veriler)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [yon, durum, arama])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    void (async () => {
      try {
        const [c, u] = await Promise.all([
          carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
          urunleriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
        ])
        setCariler(c.veriler)
        setUrunler(u.veriler)
      } catch {
        /* seçim listeleri yüklenemezse form yine açılır */
      }
    })()
  }, [])

  async function detayAc(id: number) {
    try {
      setDetay(await konsinyeGetir(id))
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Detay alınamadı.')
    }
  }

  async function kaydet() {
    if (!form.CariId) return toast.hata('Cari seçin.')
    const dolu = kalemler.filter((k) => k.UrunId || k.Miktar)
    if (dolu.length === 0) return toast.hata('En az bir ürün ekleyin.')
    const gonderilecek: { UrunId: number; Miktar: number }[] = []
    for (const k of dolu) {
      const miktar = sayi(k.Miktar)
      if (!k.UrunId || !Number.isFinite(miktar) || miktar <= 0)
        return toast.hata('Her satırda ürün seçin ve sıfırdan büyük miktar girin.')
      gonderilecek.push({ UrunId: Number(k.UrunId), Miktar: miktar })
    }
    if (form.Tarih && form.VadeTarihi && form.VadeTarihi < form.Tarih)
      return toast.hata('Vade tarihi konsinye tarihinden önce olamaz.')
    setIslemde(true)
    try {
      await konsinyeOlustur({
        Yon: form.Yon,
        CariId: Number(form.CariId),
        Tarih: form.Tarih || null,
        VadeTarihi: form.VadeTarihi || null,
        Aciklama: form.Aciklama,
        Kalemler: gonderilecek,
      })
      toast.basari('Konsinye oluşturuldu; stok güncellendi.')
      setYeniAcik(false)
      setForm(BOS_FORM)
      setKalemler([{ UrunId: '', Miktar: '' }])
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function kalemIslemKaydet() {
    if (!islem || !detay) return
    const miktar = sayi(islem.miktar)
    if (!Number.isFinite(miktar) || miktar <= 0) return toast.hata('Geçerli bir miktar girin.')
    if (miktar > islem.kalem.KalanMiktar) return toast.hata('Miktar kalan miktarı aşıyor.')
    setIslemde(true)
    try {
      const id = detay.Konsinye.Id
      const yeni = islem.iade
        ? await konsinyeIade(id, islem.kalem.Id, miktar)
        : await konsinyeSatis(id, islem.kalem.Id, miktar)
      toast.basari(islem.iade ? 'İade alındı.' : 'Satış bildirildi.')
      setDetay(yeni)
      setIslem(null)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İşlem uygulanamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function iptalEt() {
    if (!detay) return
    setIslemde(true)
    try {
      setDetay(await konsinyeIptal(detay.Konsinye.Id))
      toast.basari('Konsinye iptal edildi; kalan ürünler stoğa yansıtıldı.')
      setIptalAcik(false)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İptal edilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<KonsinyeListe>[] = [
    { id: 'no', baslik: 'No', hucre: (k) => k.KonsinyeNo },
    { id: 'yon', baslik: 'Yön', hucre: (k) => KONSINYE_YON_ETIKET[k.Yon] ?? k.Yon },
    { id: 'cari', baslik: 'Cari', hucre: (k) => k.CariAdi || '—' },
    { id: 'tarih', baslik: 'Tarih', hucre: (k) => tarihGoster(k.Tarih) },
    { id: 'vade', baslik: 'Vade', hucre: (k) => tarihGoster(k.VadeTarihi) },
    { id: 'kalem', baslik: 'Kalem', hucre: (k) => k.KalemSayisi },
    { id: 'toplam', baslik: 'Toplam', hucre: (k) => sayiGoster(k.ToplamMiktar) },
    { id: 'satilan', baslik: 'Satılan', hucre: (k) => sayiGoster(k.SatilanMiktar) },
    { id: 'iade', baslik: 'İade', hucre: (k) => sayiGoster(k.IadeMiktar) },
    { id: 'kalan', baslik: 'Kalan', hucre: (k) => sayiGoster(k.KalanMiktar) },
    { id: 'durum', baslik: 'Durum', hucre: (k) => durumRozeti(k.Durum) },
    {
      id: 'islem',
      baslik: '',
      hucre: (k) => (
        <Button size="sm" variant="outline" onClick={() => void detayAc(k.Id)}>
          Detay
        </Button>
      ),
    },
  ]

  const acikMi = detay != null && (detay.Konsinye.Durum === 'Acik' || detay.Konsinye.Durum === 'KismiKapali')
  const verilenMi = detay?.Konsinye.Yon === 'Verilen'

  const kalemKolonlari: TableColumn<KonsinyeKalem>[] = [
    { id: 'urun', baslik: 'Ürün', hucre: (k) => `${k.UrunNo ?? ''} ${k.UrunAdi ?? ''}`.trim() },
    { id: 'miktar', baslik: 'Miktar', hucre: (k) => sayiGoster(k.Miktar) },
    { id: 'satilan', baslik: 'Satılan', hucre: (k) => sayiGoster(k.SatilanMiktar) },
    { id: 'iade', baslik: 'İade', hucre: (k) => sayiGoster(k.IadeMiktar) },
    { id: 'kalan', baslik: 'Kalan', hucre: (k) => sayiGoster(k.KalanMiktar) },
    {
      id: 'islem',
      baslik: '',
      hucre: (k) =>
        acikMi && k.KalanMiktar > 0 ? (
          <div className="ax-islem-grup">
            <Button size="sm" variant="primary" onClick={() => setIslem({ kalem: k, iade: false, miktar: '' })}>
              Satıldı
            </Button>
            <Button size="sm" variant="outline" onClick={() => setIslem({ kalem: k, iade: true, miktar: '' })}>
              İade al
            </Button>
          </div>
        ) : null,
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Konsinye</h1>
          <p>Satılmak üzere verilen veya alınan ürünlerin takibi; satış bildirimi ve iade.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={liste.length === 0}
            onClick={() =>
              csvIndir('konsinye', [
                { baslik: 'No', deger: (k) => k.KonsinyeNo },
                { baslik: 'Yön', deger: (k) => KONSINYE_YON_ETIKET[k.Yon] ?? k.Yon },
                { baslik: 'Cari', deger: (k) => k.CariAdi },
                { baslik: 'Tarih', deger: (k) => k.Tarih },
                { baslik: 'Vade', deger: (k) => k.VadeTarihi },
                { baslik: 'Toplam', deger: (k) => k.ToplamMiktar },
                { baslik: 'Satılan', deger: (k) => k.SatilanMiktar },
                { baslik: 'İade', deger: (k) => k.IadeMiktar },
                { baslik: 'Kalan', deger: (k) => k.KalanMiktar },
                { baslik: 'Durum', deger: (k) => KONSINYE_DURUM_ETIKET[k.Durum] ?? k.Durum },
              ], liste)
            }
          >
            Excel'e Aktar
          </Button>
          <Button variant="primary" onClick={() => setYeniAcik(true)}>
            Yeni Konsinye
          </Button>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Yön" htmlFor="knYon">
            <Select
              id="knYon"
              value={yon}
              onChange={(e) => setYon(e.target.value)}
              options={[
                { value: '', label: 'Tümü' },
                { value: 'Verilen', label: 'Verilen' },
                { value: 'Alinan', label: 'Alınan' },
              ]}
            />
          </FormField>
          <FormField label="Durum" htmlFor="knDurum">
            <Select
              id="knDurum"
              value={durum}
              onChange={(e) => setDurum(e.target.value)}
              options={[
                { value: '', label: 'Tümü' },
                { value: 'Acik', label: 'Açık' },
                { value: 'KismiKapali', label: 'Kısmi kapalı' },
                { value: 'Kapali', label: 'Kapalı' },
                { value: 'Iptal', label: 'İptal' },
              ]}
            />
          </FormField>
          <FormField label="Ara" htmlFor="knArama">
            <Input id="knArama" placeholder="No, cari veya açıklama" value={arama} onChange={(e) => setArama(e.target.value)} />
          </FormField>
        </div>
      </div>

      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(k) => k.Id} />}

      <Dialog
        acik={yeniAcik}
        onKapat={() => setYeniAcik(false)}
        baslik="Yeni konsinye"
        boyut="lg"
        onKaydet={() => void kaydet()}
        kaydetMetin="Kaydet"
        kaydediliyorMu={islemde}
      >
        <div className="ax-form-grid">
          <FormField label="Yön" htmlFor="knFYon">
            <Select
              id="knFYon"
              value={form.Yon}
              onChange={(e) => setForm({ ...form, Yon: e.target.value })}
              options={[
                { value: 'Verilen', label: 'Verilen (ürün çıkar)' },
                { value: 'Alinan', label: 'Alınan (ürün girer)' },
              ]}
            />
          </FormField>
          <FormField label="Cari" htmlFor="knFCari" zorunluMu>
            <Select
              id="knFCari"
              aranabilirMi
              placeholder="Cari seçin"
              value={form.CariId}
              onChange={(e) => setForm({ ...form, CariId: e.target.value })}
              options={cariler.map((c) => ({ value: String(c.Id), label: c.GorunenAd }))}
            />
          </FormField>
          <FormField label="Tarih" htmlFor="knFTarih">
            <Input id="knFTarih" type="date" value={form.Tarih} onChange={(e) => setForm({ ...form, Tarih: e.target.value })} />
          </FormField>
          <FormField label="Vade tarihi" htmlFor="knFVade">
            <Input id="knFVade" type="date" value={form.VadeTarihi} onChange={(e) => setForm({ ...form, VadeTarihi: e.target.value })} />
          </FormField>
        </div>

        <h3 style={{ margin: '16px 0 8px' }}>Ürünler</h3>
        {kalemler.map((k, i) => (
          <div key={i} className="ax-form-grid" style={{ marginBottom: 8 }}>
            <FormField label={i === 0 ? 'Ürün' : ''} htmlFor={`knFUrun${i}`}>
              <Select
                id={`knFUrun${i}`}
                aranabilirMi
                placeholder="Ürün seçin"
                value={k.UrunId}
                onChange={(e) => setKalemler(kalemler.map((x, j) => (j === i ? { ...x, UrunId: e.target.value } : x)))}
                options={urunler.map((u) => ({ value: String(u.Id), label: `${u.UrunNo} — ${u.UrunAdi}` }))}
              />
            </FormField>
            <FormField label={i === 0 ? 'Miktar' : ''} htmlFor={`knFMiktar${i}`}>
              <Input
                id={`knFMiktar${i}`}
                inputMode="decimal"
                value={k.Miktar}
                onChange={(e) => setKalemler(kalemler.map((x, j) => (j === i ? { ...x, Miktar: e.target.value } : x)))}
              />
            </FormField>
            {kalemler.length > 1 && (
              <Button size="sm" variant="outline" onClick={() => setKalemler(kalemler.filter((_, j) => j !== i))}>
                Satırı kaldır
              </Button>
            )}
          </div>
        ))}
        <Button size="sm" variant="outline" onClick={() => setKalemler([...kalemler, { UrunId: '', Miktar: '' }])}>
          Ürün ekle
        </Button>

        <div className="ax-form-grid" style={{ marginTop: 16 }}>
          <FormField label="Not" htmlFor="knFAciklama">
            <Textarea id="knFAciklama" value={form.Aciklama} onChange={(e) => setForm({ ...form, Aciklama: e.target.value })} />
          </FormField>
        </div>
      </Dialog>

      <Dialog
        acik={detay != null}
        onKapat={() => setDetay(null)}
        baslik={detay ? `Konsinye ${detay.Konsinye.KonsinyeNo}` : ''}
        boyut="lg"
      >
        {detay && (
          <>
            <p>
              {KONSINYE_YON_ETIKET[detay.Konsinye.Yon]} · {detay.Konsinye.CariAdi} · {tarihGoster(detay.Konsinye.Tarih)} ·{' '}
              {durumRozeti(detay.Konsinye.Durum)}
            </p>
            {detay.Konsinye.Aciklama && <p>{detay.Konsinye.Aciklama}</p>}
            <p style={{ opacity: 0.75 }}>
              {verilenMi
                ? '“Satıldı” stoğu değiştirmez (ürün çıkış yaptı); iade alınan ürün stoğa geri girer.'
                : '“Satıldı” yalnızca takip içindir; ürünün satışını Satış ekranından yapın. İade edilen ürün stoktan düşer.'}
            </p>
            <Table kolonlar={kalemKolonlari} veriler={detay.Kalemler} anahtar={(k) => k.Id} />
            {acikMi && (
              <div style={{ marginTop: 12 }}>
                <Button variant="outline" onClick={() => setIptalAcik(true)}>
                  Konsinyeyi iptal et
                </Button>
              </div>
            )}
          </>
        )}
      </Dialog>

      <Dialog
        acik={islem != null}
        onKapat={() => setIslem(null)}
        baslik={islem?.iade ? 'İade al' : 'Satış bildir'}
        onKaydet={() => void kalemIslemKaydet()}
        kaydetMetin="Onayla"
        kaydediliyorMu={islemde}
      >
        {islem && (
          <FormField label={`Miktar (kalan: ${sayiGoster(islem.kalem.KalanMiktar)})`} htmlFor="knIslemMiktar" zorunluMu>
            <Input
              id="knIslemMiktar"
              inputMode="decimal"
              value={islem.miktar}
              onChange={(e) => setIslem({ ...islem, miktar: e.target.value })}
            />
          </FormField>
        )}
      </Dialog>

      <Dialog
        acik={iptalAcik}
        onKapat={() => setIptalAcik(false)}
        baslik="Konsinyeyi iptal et"
        onKaydet={() => void iptalEt()}
        kaydetMetin="İptal et"
        kaydediliyorMu={islemde}
      >
        <p>
          Kalan ürünler stoğa ters yansıtılır ve konsinye iptal edilir. Satışı bildirilmiş kalemi olan konsinye iptal
          edilemez. Devam edilsin mi?
        </p>
      </Dialog>
    </div>
  )
}

export default KonsinyeSayfa
