import { useCallback, useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import {
  Button,
  Card,
  CardBody,
  CardHeader,
  FormField,
  Input,
  Loading,
  Select,
  Table,
  type SelectOption,
  type TableColumn,
} from '../../../components/ui'
import type { UrunListe } from '../../../models/Urun'
import { urunleriGetir } from '../../../services/UrunService'
import {
  fiyatListesiGetir,
  fiyatListesiOnizle,
  fiyatListesiUrunEkle,
  fiyatListesiUrunGuncelle,
  fiyatListesiUrunleriGetir,
} from '../../../services/FiyatListesiService'
import type {
  FiyatListesi,
  FiyatListesiOnizlemeSatir,
  FiyatListesiUrun,
} from '../../../models/FiyatListesi'
import { fiyatlandirmaYontemiEtiket } from '../../../models/FiyatListesi'

const URUN_OZEL_YONTEMLERI: SelectOption[] = [
  { value: 'Sabit', label: 'Sabit satış fiyatı' },
  { value: 'MaliyetYuzdeKar', label: 'Maliyet üzerine yüzde kâr' },
  { value: 'MaliyetSabitKar', label: 'Maliyet üzerine sabit tutar' },
]

function para(n: number | null | undefined, pb?: string) {
  if (n == null) return '—'
  const t = n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
  return pb ? `${t} ${pb}` : t
}

function FiyatListesiDetay() {
  const navigate = useNavigate()
  const { id } = useParams()
  const fiyatListesiId = Number(id)

  if (!id || Number.isNaN(fiyatListesiId) || fiyatListesiId <= 0) {
    return <div className="hata">Geçersiz fiyat listesi.</div>
  }

  const [liste, setListe] = useState<FiyatListesi | null>(null)
  const [ozelFiyatlar, setOzelFiyatlar] = useState<FiyatListesiUrun[]>([])
  const [urunler, setUrunler] = useState<UrunListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')

  const [onizleme, setOnizleme] = useState<FiyatListesiOnizlemeSatir[] | null>(null)
  const [onizlemeYukleniyor, setOnizlemeYukleniyor] = useState(false)

  const [ufUrunId, setUfUrunId] = useState('')
  const [ufYontem, setUfYontem] = useState('Sabit')
  const [ufDeger, setUfDeger] = useState('')
  const [ufIscilik, setUfIscilik] = useState('')

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const [l, of, u] = await Promise.all([
        fiyatListesiGetir(fiyatListesiId),
        fiyatListesiUrunleriGetir(fiyatListesiId),
        urunleriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
      ])
      setListe(l)
      setOzelFiyatlar(of)
      setUrunler(u.veriler)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Fiyat listesi yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [fiyatListesiId])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function ozelFiyatEkle() {
    if (!ufUrunId) {
      setHata('Ürün seçimi zorunludur.')
      return
    }
    const deger = Number(ufDeger.replace(',', '.'))
    if (!ufDeger || Number.isNaN(deger) || deger < 0) {
      setHata('Geçerli bir değer girin.')
      return
    }
    const iscilik = ufIscilik ? Number(ufIscilik.replace(',', '.')) : null
    if (ufIscilik && (iscilik == null || Number.isNaN(iscilik) || iscilik < 0)) {
      setHata('İşçilik tutarı geçersiz.')
      return
    }
    try {
      setKaydediliyor(true)
      setHata('')
      await fiyatListesiUrunEkle(fiyatListesiId, {
        UrunId: Number(ufUrunId),
        SabitSatisFiyati: ufYontem === 'Sabit' ? deger : null,
        KarOrani: ufYontem === 'MaliyetYuzdeKar' ? deger : null,
        KarTutari: ufYontem === 'MaliyetSabitKar' ? deger : null,
        IscilikTutari: iscilik,
      })
      setUfUrunId('')
      setUfDeger('')
      setUfIscilik('')
      setBasari('Ürün özel fiyatı eklendi.')
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Eklenemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function onizlemeGetir() {
    setOnizlemeYukleniyor(true)
    setHata('')
    try {
      setOnizleme(await fiyatListesiOnizle(fiyatListesiId))
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Önizleme alınamadı.')
    } finally {
      setOnizlemeYukleniyor(false)
    }
  }

  if (yukleniyor) {
    return <Loading metin="Fiyat listesi yükleniyor…" variant="page" />
  }

  if (!liste) {
    return (
      <div className="ax-page">
        {hata && <div className="hata">{hata}</div>}
        <Button variant="outline" onClick={() => navigate('/firma/ayarlar/firma')}>
          Geri
        </Button>
      </div>
    )
  }

  const urunSecenekleri: SelectOption[] = [
    { value: '', label: 'Ürün seçin' },
    ...urunler.map((u) => ({ value: String(u.Id), label: `${u.UrunNo} — ${u.UrunAdi}` })),
  ]

  const ozelFiyatKolonlar: TableColumn<FiyatListesiUrun>[] = [
    {
      id: 'urun',
      baslik: 'Ürün',
      hucre: (k) => (
        <span>
          <span className="ax-text-mono">{k.UrunNo || ''}</span>
          {k.UrunAdi ? ` · ${k.UrunAdi}` : ''}
        </span>
      ),
    },
    {
      id: 'yontem',
      baslik: 'Yöntem / Değer',
      hucre: (k) => {
        if (k.SabitSatisFiyati != null) return `Sabit: ${para(k.SabitSatisFiyati, liste.ParaBirimi)}`
        if (k.KarOrani != null) return `Kâr oranı: %${k.KarOrani}`
        if (k.KarTutari != null) return `Kâr tutarı: ${para(k.KarTutari, liste.ParaBirimi)}`
        return '—'
      },
    },
    { id: 'iscilik', baslik: 'İşçilik', genislik: '110px', hucre: (k) => (k.IscilikTutari != null ? para(k.IscilikTutari) : '—') },
    { id: 'durum', baslik: 'Durum', genislik: '100px', hucre: (k) => (k.AktifMi ? 'Aktif' : 'Pasif') },
  ]

  const onizlemeKolonlar: TableColumn<FiyatListesiOnizlemeSatir>[] = [
    {
      id: 'urun',
      baslik: 'Ürün',
      hucre: (s) => (
        <span>
          <span className="ax-text-mono">{s.UrunNo || ''}</span>
          {s.UrunAdi ? ` · ${s.UrunAdi}` : ''}
        </span>
      ),
    },
    { id: 'fiyat', baslik: 'Fiyat', hucre: (s) => para(s.Fiyat, liste.ParaBirimi) },
    { id: 'kaynak', baslik: 'Kaynak', genislik: '140px', hucre: (s) => (s.UrunOzelMi ? 'Ürüne özel' : 'Liste yöntemi') },
  ]

  return (
    <div className="ax-page">
      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      <div className="ax-page__header">
        <div>
          <h1>{liste.Ad}</h1>
          <p>
            {fiyatlandirmaYontemiEtiket(liste.FiyatlandirmaYontemi)}
            {liste.FiyatlandirmaDegeri != null ? ` · ${liste.FiyatlandirmaDegeri}` : ''}
            {' · '}
            {liste.VarsayilanMi ? 'Firma varsayılanı' : liste.AktifMi ? 'Aktif' : 'Pasif'}
          </p>
        </div>
        <Button variant="outline" onClick={() => navigate('/firma/ayarlar/firma')}>
          Geri
        </Button>
      </div>

      <Card>
        <CardHeader>
          <h2 className="ax-text-h3">Ürüne Özel Fiyat Ekle</h2>
        </CardHeader>
        <CardBody>
          <div className="ax-form-grid">
            <FormField label="Ürün" htmlFor="ufUrun">
              <Select
                id="ufUrun"
                options={urunSecenekleri}
                value={ufUrunId}
                onChange={(e) => setUfUrunId(e.target.value)}
                disabled={kaydediliyor}
              />
            </FormField>
            <FormField label="Yöntem" htmlFor="ufYontem">
              <Select
                id="ufYontem"
                options={URUN_OZEL_YONTEMLERI}
                value={ufYontem}
                onChange={(e) => setUfYontem(e.target.value)}
                disabled={kaydediliyor}
              />
            </FormField>
            <FormField label="Değer" htmlFor="ufDeger">
              <Input id="ufDeger" inputMode="decimal" value={ufDeger} onChange={(e) => setUfDeger(e.target.value)} disabled={kaydediliyor} />
            </FormField>
            <FormField label="İşçilik (opsiyonel)" htmlFor="ufIscilik" aciklama="Doluysa ürünün kendi işçiliği yerine kullanılır">
              <Input id="ufIscilik" inputMode="decimal" value={ufIscilik} onChange={(e) => setUfIscilik(e.target.value)} disabled={kaydediliyor} />
            </FormField>
            <div className="ax-field--full">
              <Button type="button" variant="primary" onClick={() => void ozelFiyatEkle()} disabled={kaydediliyor}>
                Ekle
              </Button>
            </div>
          </div>
        </CardBody>
      </Card>

      <Card>
        <CardHeader>
          <h2 className="ax-text-h3">Ürüne Özel Fiyatlar</h2>
        </CardHeader>
        <CardBody>
          {ozelFiyatlar.length === 0 ? (
            <p className="ax-text-muted">Henüz ürüne özel fiyat tanımlanmadı.</p>
          ) : (
            <Table
              kolonlar={ozelFiyatKolonlar}
              veriler={ozelFiyatlar}
              anahtar={(k) => k.Id}
              satirAksiyon={(k) =>
                k.AktifMi ? (
                  <Button
                    type="button"
                    size="sm"
                    variant="secondary"
                    onClick={() =>
                      void fiyatListesiUrunGuncelle(fiyatListesiId, k.Id, {
                        SabitSatisFiyati: k.SabitSatisFiyati,
                        KarOrani: k.KarOrani,
                        KarTutari: k.KarTutari,
                        IscilikTutari: k.IscilikTutari,
                        BaslangicTarihi: k.BaslangicTarihi,
                        BitisTarihi: k.BitisTarihi,
                        AktifMi: false,
                      })
                        .then(() => yukle())
                        .catch((err) => setHata(err instanceof Error ? err.message : 'Pasife alınamadı.'))
                    }
                  >
                    Pasife al
                  </Button>
                ) : (
                  <Button
                    type="button"
                    size="sm"
                    variant="secondary"
                    onClick={() =>
                      void fiyatListesiUrunGuncelle(fiyatListesiId, k.Id, {
                        SabitSatisFiyati: k.SabitSatisFiyati,
                        KarOrani: k.KarOrani,
                        KarTutari: k.KarTutari,
                        IscilikTutari: k.IscilikTutari,
                        BaslangicTarihi: k.BaslangicTarihi,
                        BitisTarihi: k.BitisTarihi,
                        AktifMi: true,
                      })
                        .then(() => yukle())
                        .catch((err) => setHata(err instanceof Error ? err.message : 'Aktifleştirilemedi.'))
                    }
                  >
                    Aktifleştir
                  </Button>
                )
              }
            />
          )}
        </CardBody>
      </Card>

      <Card>
        <CardHeader>
          <h2 className="ax-text-h3">Önizleme</h2>
          <Button type="button" variant="outline" size="sm" onClick={() => void onizlemeGetir()} disabled={onizlemeYukleniyor}>
            {onizlemeYukleniyor ? 'Hesaplanıyor…' : 'Önizlemeyi Hesapla'}
          </Button>
        </CardHeader>
        <CardBody>
          {onizleme === null ? (
            <p className="ax-text-muted">Bu listedeki aktif ürünler için hesaplanmış fiyatları görmek için "Önizlemeyi Hesapla" düğmesine basın.</p>
          ) : onizleme.length === 0 ? (
            <p className="ax-text-muted">Önizlenecek ürün bulunamadı.</p>
          ) : (
            <Table kolonlar={onizlemeKolonlar} veriler={onizleme} anahtar={(s) => s.UrunId} />
          )}
        </CardBody>
      </Card>
    </div>
  )
}

export default FiyatListesiDetay
