import { useCallback, useEffect, useState } from 'react'
import {
  Badge,
  Button,
  Input,
  Loading,
  Table,
  useToast,
  type TableColumn,
} from '../../../components/ui'
import {
  stokSayimBaslat,
  stokSayimDurum,
  stokSayimGetir,
  stokSayimKalemKaydet,
  stokSayimListele,
} from '../../../services/TakipService'
import {
  SAYIM_DURUM_ETIKET,
  type StokSayimDetay,
  type StokSayimKalem,
  type StokSayimListe,
} from '../../../models/Takip'
import { csvIndir } from '../../../utils/csvDisaAktar'

const sayi = (n: number) => n.toLocaleString('tr-TR', { maximumFractionDigits: 4 })

/** Fiziksel stok sayımı: sayım başlat, sayılan miktarları gir, fark raporunu al. */
function StokSayimSayfa() {
  const toast = useToast()
  const [liste, setListe] = useState<StokSayimListe[]>([])
  const [detay, setDetay] = useState<StokSayimDetay | null>(null)
  const [girisler, setGirisler] = useState<Record<number, string>>({})
  const [yukleniyor, setYukleniyor] = useState(true)
  const [islemde, setIslemde] = useState(false)
  const [hata, setHata] = useState('')
  const [aciklama, setAciklama] = useState('')
  const [yalnizFark, setYalnizFark] = useState(false)

  const listeyiYukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe(await stokSayimListele())
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Sayımlar alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    void listeyiYukle()
  }, [listeyiYukle])

  function detayAyarla(d: StokSayimDetay) {
    setDetay(d)
    const g: Record<number, string> = {}
    for (const k of d.Kalemler) g[k.UrunId] = k.SayilanMiktar != null ? String(k.SayilanMiktar) : ''
    setGirisler(g)
  }

  async function ac(id: number) {
    setIslemde(true)
    try {
      detayAyarla(await stokSayimGetir(id))
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Sayım açılamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function baslat() {
    setIslemde(true)
    try {
      const d = await stokSayimBaslat(aciklama)
      setAciklama('')
      detayAyarla(d)
      await listeyiYukle()
      toast.basari('Sayım başlatıldı; sistem miktarları anlık görüntü olarak alındı.')
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Sayım başlatılamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function kaydet() {
    if (!detay) return
    const kalemler = detay.Kalemler.map((k) => {
      const ham = (girisler[k.UrunId] ?? '').trim()
      return { UrunId: k.UrunId, SayilanMiktar: ham === '' ? null : Number(ham.replace(',', '.')) }
    })
    if (kalemler.some((k) => k.SayilanMiktar !== null && !Number.isFinite(k.SayilanMiktar)))
      return toast.hata('Sayılan miktarlar geçerli bir sayı olmalıdır.')
    setIslemde(true)
    try {
      detayAyarla(await stokSayimKalemKaydet(detay.Sayim.Id, kalemler))
      toast.basari('Sayım kaydedildi.')
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function bitir(durum: 'Tamamlandi' | 'Iptal') {
    if (!detay) return
    setIslemde(true)
    try {
      if (durum === 'Tamamlandi') await kaydet()
      detayAyarla(await stokSayimDurum(detay.Sayim.Id, durum))
      await listeyiYukle()
      toast.basari(durum === 'Tamamlandi' ? 'Sayım tamamlandı.' : 'Sayım iptal edildi.')
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'İşlem başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  if (detay) {
    const acik = detay.Sayim.Durum === 'Acik'
    const kalemler = detay.Kalemler.filter((k) => !yalnizFark || (k.Fark != null && k.Fark !== 0))
    const kolonlar: TableColumn<StokSayimKalem>[] = [
      { id: 'no', baslik: 'Ürün No', hucre: (k) => k.UrunNo || '—' },
      { id: 'ad', baslik: 'Ürün', hucre: (k) => k.UrunAdi || '—' },
      { id: 'sistem', baslik: 'Sistem', hucre: (k) => sayi(k.SistemMiktari) },
      {
        id: 'sayilan',
        baslik: 'Sayılan',
        hucre: (k) =>
          acik ? (
            <Input
              aria-label={`${k.UrunAdi} sayılan miktar`}
              inputMode="decimal"
              style={{ maxWidth: 110 }}
              value={girisler[k.UrunId] ?? ''}
              onChange={(e) => setGirisler({ ...girisler, [k.UrunId]: e.target.value })}
            />
          ) : k.SayilanMiktar != null ? (
            sayi(k.SayilanMiktar)
          ) : (
            '—'
          ),
      },
      {
        id: 'fark',
        baslik: 'Fark',
        hucre: (k) => {
          const sayilan = acik
            ? (girisler[k.UrunId] ?? '').trim() === ''
              ? null
              : Number((girisler[k.UrunId] ?? '').replace(',', '.'))
            : k.SayilanMiktar
          if (sayilan == null || !Number.isFinite(sayilan)) return '—'
          const f = sayilan - k.SistemMiktari
          return (
            <Badge variant={f === 0 ? 'success' : f < 0 ? 'danger' : 'warning'}>
              {f > 0 ? '+' : ''}
              {sayi(f)}
            </Badge>
          )
        },
      },
    ]

    return (
      <div className="ax-page">
        <div className="ax-page__header">
          <div>
            <h1>Stok Sayımı #{detay.Sayim.Id}</h1>
            <p>
              <Badge variant={acik ? 'info' : 'neutral'}>
                {SAYIM_DURUM_ETIKET[detay.Sayim.Durum] ?? detay.Sayim.Durum}
              </Badge>
              {' · '}
              {detay.Sayim.SubeAdi} · {new Date(detay.Sayim.SayimTarihi).toLocaleDateString('tr-TR')}
              {detay.Sayim.Aciklama ? ` · ${detay.Sayim.Aciklama}` : ''}
            </p>
          </div>
          <div className="ax-islem-grup">
            <Button variant="outline" onClick={() => setDetay(null)}>
              Listeye dön
            </Button>
            <Button variant="outline" onClick={() => setYalnizFark((v) => !v)}>
              {yalnizFark ? 'Tüm kalemler' : 'Yalnız farklılar'}
            </Button>
            <Button
              variant="outline"
              onClick={() =>
                csvIndir('stok-sayim-fark', [
                  { baslik: 'Ürün No', deger: (k) => k.UrunNo },
                  { baslik: 'Ürün', deger: (k) => k.UrunAdi },
                  { baslik: 'Sistem', deger: (k) => k.SistemMiktari },
                  { baslik: 'Sayılan', deger: (k) => k.SayilanMiktar },
                  { baslik: 'Fark', deger: (k) => k.Fark },
                ], detay.Kalemler)
              }
            >
              Fark Raporu (Excel)
            </Button>
            {acik ? (
              <>
                <Button variant="outline" disabled={islemde} onClick={() => void kaydet()}>
                  Kaydet
                </Button>
                <Button variant="primary" disabled={islemde} onClick={() => void bitir('Tamamlandi')}>
                  Sayımı tamamla
                </Button>
                <Button variant="danger" disabled={islemde} onClick={() => void bitir('Iptal')}>
                  İptal
                </Button>
              </>
            ) : null}
          </div>
        </div>
        <Table kolonlar={kolonlar} veriler={kalemler} anahtar={(k) => k.Id} />
        {!acik ? (
          <p className="ax-text-muted">
            Not: Sayım tamamlandığında stok bakiyesi otomatik değiştirilmez; fark raporuna göre Stok
            ekranından düzeltme hareketi giriniz.
          </p>
        ) : null}
      </div>
    )
  }

  const kolonlar: TableColumn<StokSayimListe>[] = [
    { id: 'id', baslik: 'No', hucre: (s) => `#${s.Id}` },
    { id: 'tarih', baslik: 'Tarih', hucre: (s) => new Date(s.SayimTarihi).toLocaleDateString('tr-TR') },
    { id: 'sube', baslik: 'Şube', hucre: (s) => s.SubeAdi || '—' },
    { id: 'kalem', baslik: 'Kalem', hucre: (s) => s.KalemSayisi },
    { id: 'fark', baslik: 'Farklı kalem', hucre: (s) => s.FarkliKalemSayisi },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (s) => (
        <Badge variant={s.Durum === 'Acik' ? 'info' : s.Durum === 'Tamamlandi' ? 'success' : 'neutral'}>
          {SAYIM_DURUM_ETIKET[s.Durum] ?? s.Durum}
        </Badge>
      ),
    },
    {
      id: 'ac',
      baslik: '',
      hucre: (s) => (
        <Button size="sm" variant="outline" onClick={() => void ac(s.Id)}>
          Aç
        </Button>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Stok Sayımı</h1>
          <p>Aktif şubenin fiziksel sayımını yapın ve sistem stoğuyla farkı görün.</p>
        </div>
        <div className="ax-islem-grup">
          <Input
            aria-label="Sayım açıklaması"
            placeholder="Açıklama (opsiyonel)"
            value={aciklama}
            onChange={(e) => setAciklama(e.target.value)}
          />
          <Button variant="primary" disabled={islemde} onClick={() => void baslat()}>
            Yeni Sayım Başlat
          </Button>
        </div>
      </div>
      {hata && <div className="hata">{hata}</div>}
      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(s) => s.Id} />}
    </div>
  )
}

export default StokSayimSayfa
