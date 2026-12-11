import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Button, FormField, Input, Select, Table, Textarea, type SelectOption, type TableColumn } from '../ui'
import MasrafKategorileriPaneli from './MasrafKategorileriPaneli'
import type { CariGrubu } from '../../models/Cari'
import type { Ayar, Maden, Marka, UrunGrubu } from '../../models/Urun'
import {
  FIYATLANDIRMA_YONTEMLERI,
  fiyatlandirmaDegeriAciklama,
  fiyatlandirmaDegeriGerekliMi,
  fiyatlandirmaYontemiEtiket,
  type FiyatListesi,
} from '../../models/FiyatListesi'
import {
  cariGrubuGuncelle,
  cariGrubuOlustur,
  cariGrubuPasifeAl,
  cariGruplariGetir,
} from '../../services/CariService'
import {
  ayarGuncelle,
  ayarOlustur,
  ayarlariGetir,
  madenleriGetir,
  markaGuncelle,
  markaOlustur,
  markalariGetir,
  urunGrubuGuncelle,
  urunGrubuOlustur,
  urunGruplariniGetir,
} from '../../services/UrunService'
import {
  fiyatListesiGuncelle,
  fiyatListesiOlustur,
  fiyatListeleriGetir,
} from '../../services/FiyatListesiService'

export default function FirmaAyarTanimlamalarPaneli() {
  const navigate = useNavigate()
  const [cariGruplar, setCariGruplar] = useState<CariGrubu[]>([])
  const [markalar, setMarkalar] = useState<Marka[]>([])
  const [urunGruplar, setUrunGruplar] = useState<UrunGrubu[]>([])
  const [madenler, setMadenler] = useState<Maden[]>([])
  const [ayarlar, setAyarlar] = useState<Ayar[]>([])
  const [fiyatListeleri, setFiyatListeleri] = useState<FiyatListesi[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [kaydediliyor, setKaydediliyor] = useState(false)

  const [cgAd, setCgAd] = useState('')
  const [cgKod, setCgKod] = useState('')
  const [mAd, setMAd] = useState('')
  const [mKod, setMKod] = useState('')
  const [ugAd, setUgAd] = useState('')
  const [ugKod, setUgKod] = useState('')
  const [aMadenId, setAMadenId] = useState('')
  const [aKod, setAKod] = useState('')
  const [aAd, setAAd] = useState('')
  const [aMilyem, setAMilyem] = useState('')
  const [aAciklama, setAAciklama] = useState('')
  const [aVarsayilanMi, setAVarsayilanMi] = useState(false)
  const [flAd, setFlAd] = useState('')
  const [flYontem, setFlYontem] = useState<string>('MaliyetYuzdeKar')
  const [flDeger, setFlDeger] = useState('')
  const [flVarsayilanMi, setFlVarsayilanMi] = useState(false)

  async function yukle() {
    setYukleniyor(true)
    setHata('')
    try {
      const [cg, mAktif, mPasif, ugAktif, ugPasif, madenListesi, aAktif, aPasif, fl] = await Promise.all([
        cariGruplariGetir(null),
        markalariGetir(true),
        markalariGetir(false),
        urunGruplariniGetir(true),
        urunGruplariniGetir(false),
        madenleriGetir(true),
        ayarlariGetir(null, true),
        ayarlariGetir(null, false),
        fiyatListeleriGetir(null),
      ])
      const markaMap = new Map<number, Marka>()
      ;[...mAktif, ...mPasif].forEach((x) => markaMap.set(x.Id, x))
      const grupMap = new Map<number, UrunGrubu>()
      ;[...ugAktif, ...ugPasif].forEach((x) => grupMap.set(x.Id, x))
      const ayarMap = new Map<number, Ayar>()
      ;[...aAktif, ...aPasif].forEach((x) => ayarMap.set(x.Id, x))
      setCariGruplar(cg)
      setMarkalar([...markaMap.values()].sort((a, b) => a.Ad.localeCompare(b.Ad, 'tr')))
      setUrunGruplar([...grupMap.values()].sort((a, b) => a.Ad.localeCompare(b.Ad, 'tr')))
      setMadenler(madenListesi)
      setAyarlar([...ayarMap.values()].sort((a, b) => a.Ad.localeCompare(b.Ad, 'tr')))
      setFiyatListeleri([...fl].sort((a, b) => a.Ad.localeCompare(b.Ad, 'tr')))
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Tanımlar yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  useEffect(() => {
    void yukle()
  }, [])

  async function cariGrupEkle() {
    if (!cgAd.trim()) {
      setHata('Cari grup adı zorunludur.')
      return
    }
    try {
      setKaydediliyor(true)
      setHata('')
      await cariGrubuOlustur({ Ad: cgAd.trim(), Kod: cgKod.trim() })
      setCgAd('')
      setCgKod('')
      setBasari('Cari grubu eklendi.')
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Eklenemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function markaEkle() {
    if (!mAd.trim()) {
      setHata('Marka adı zorunludur.')
      return
    }
    try {
      setKaydediliyor(true)
      setHata('')
      await markaOlustur({ Ad: mAd.trim(), Kod: mKod.trim() })
      setMAd('')
      setMKod('')
      setBasari('Marka eklendi.')
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Marka eklenemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function urunGrupEkle() {
    if (!ugAd.trim()) {
      setHata('Ürün grubu adı zorunludur.')
      return
    }
    try {
      setKaydediliyor(true)
      setHata('')
      await urunGrubuOlustur({ Ad: ugAd.trim(), Kod: ugKod.trim() })
      setUgAd('')
      setUgKod('')
      setBasari('Ürün grubu eklendi.')
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Ürün grubu eklenemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function ayarEkle() {
    if (!aMadenId) {
      setHata('Maden seçimi zorunludur.')
      return
    }
    if (!aKod.trim() || !aAd.trim()) {
      setHata('Ayar kodu ve adı zorunludur.')
      return
    }
    const milyem = Number(aMilyem.replace(',', '.'))
    if (!aMilyem || Number.isNaN(milyem) || milyem <= 0 || milyem > 1) {
      setHata('Milyem 0 ile 1 arasında olmalıdır (örn. 0.750).')
      return
    }
    try {
      setKaydediliyor(true)
      setHata('')
      await ayarOlustur({
        MadenId: Number(aMadenId),
        Kod: aKod.trim(),
        Ad: aAd.trim(),
        Milyem: milyem,
        Aciklama: aAciklama.trim(),
        VarsayilanMi: aVarsayilanMi,
      })
      setAKod('')
      setAAd('')
      setAMilyem('')
      setAAciklama('')
      setAVarsayilanMi(false)
      setBasari('Ayar eklendi.')
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Ayar eklenemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function fiyatListesiEkle() {
    if (!flAd.trim()) {
      setHata('Fiyat listesi adı zorunludur.')
      return
    }
    const degerGerekli = fiyatlandirmaDegeriGerekliMi(flYontem)
    const deger = flDeger ? Number(flDeger.replace(',', '.')) : null
    if (degerGerekli && (deger == null || Number.isNaN(deger) || deger < 0)) {
      setHata('Seçilen yöntem için geçerli bir değer girin.')
      return
    }
    try {
      setKaydediliyor(true)
      setHata('')
      await fiyatListesiOlustur({
        Ad: flAd.trim(),
        VarsayilanMi: flVarsayilanMi,
        FiyatlandirmaYontemi: flYontem,
        FiyatlandirmaDegeri: degerGerekli ? deger : null,
      })
      setFlAd('')
      setFlDeger('')
      setFlVarsayilanMi(false)
      setBasari('Fiyat listesi eklendi.')
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Fiyat listesi eklenemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  const fiyatYontemSecenekleri: SelectOption[] = FIYATLANDIRMA_YONTEMLERI.map((y) => ({
    value: y.deger,
    label: y.etiket,
  }))

  const fiyatListesiKolonlar: TableColumn<FiyatListesi>[] = [
    { id: 'Ad', baslik: 'Ad', hucre: (s) => s.Ad },
    { id: 'Yontem', baslik: 'Yöntem', hucre: (s) => fiyatlandirmaYontemiEtiket(s.FiyatlandirmaYontemi) },
    {
      id: 'Deger',
      baslik: 'Değer',
      genislik: '100px',
      hucre: (s) => (s.FiyatlandirmaDegeri != null ? s.FiyatlandirmaDegeri : '—'),
    },
    { id: 'VarsayilanMi', baslik: 'Varsayılan', genislik: '100px', hucre: (s) => (s.VarsayilanMi ? 'Evet' : '—') },
    { id: 'AktifMi', baslik: 'Durum', genislik: '100px', hucre: (s) => (s.AktifMi ? 'Aktif' : 'Pasif') },
  ]

  const madenSecenekleri: SelectOption[] = madenler.map((m) => ({ value: String(m.Id), label: m.Ad }))
  const madenAdi = (madenId: number) => madenler.find((m) => m.Id === madenId)?.Ad ?? '—'

  const ayarKolonlar: TableColumn<Ayar>[] = [
    { id: 'Maden', baslik: 'Maden', genislik: '100px', hucre: (s) => madenAdi(s.MadenId) },
    { id: 'Kod', baslik: 'Kod', genislik: '100px', hucre: (s) => s.Kod || '—' },
    { id: 'Ad', baslik: 'Ad', hucre: (s) => s.Ad },
    { id: 'Milyem', baslik: 'Milyem', genislik: '100px', hucre: (s) => (s.Milyem != null ? s.Milyem.toFixed(3) : '—') },
    { id: 'VarsayilanMi', baslik: 'Varsayılan', genislik: '100px', hucre: (s) => (s.VarsayilanMi ? 'Evet' : '—') },
    {
      id: 'AktifMi',
      baslik: 'Durum',
      genislik: '100px',
      hucre: (s) => (s.AktifMi ? 'Aktif' : 'Pasif'),
    },
  ]

  const cariKolonlar: TableColumn<CariGrubu>[] = [
    { id: 'Kod', baslik: 'Kod', genislik: '120px', hucre: (s) => s.Kod || '—' },
    { id: 'Ad', baslik: 'Ad', hucre: (s) => s.Ad },
    {
      id: 'AktifMi',
      baslik: 'Durum',
      genislik: '100px',
      hucre: (s) => (s.AktifMi ? 'Aktif' : 'Pasif'),
    },
  ]

  const markaKolonlar: TableColumn<Marka>[] = [
    { id: 'Kod', baslik: 'Kod', genislik: '120px', hucre: (s) => s.Kod || '—' },
    { id: 'Ad', baslik: 'Ad', hucre: (s) => s.Ad },
    {
      id: 'AktifMi',
      baslik: 'Durum',
      genislik: '100px',
      hucre: (s) => (s.AktifMi ? 'Aktif' : 'Pasif'),
    },
  ]

  const ugKolonlar: TableColumn<UrunGrubu>[] = [
    { id: 'Kod', baslik: 'Kod', genislik: '120px', hucre: (s) => s.Kod || '—' },
    { id: 'Ad', baslik: 'Ad', hucre: (s) => s.Ad },
    {
      id: 'AktifMi',
      baslik: 'Durum',
      genislik: '100px',
      hucre: (s) => (s.AktifMi ? 'Aktif' : 'Pasif'),
    },
  ]

  return (
    <div className="ax-form-card">
      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      <h3 className="ax-form-section__title">Cari Grupları</h3>
      <div className="ax-form-grid" style={{ marginBottom: 16 }}>
        <FormField label="Kod" htmlFor="cgKod">
          <Input id="cgKod" value={cgKod} onChange={(e) => setCgKod(e.target.value)} maxLength={50} />
        </FormField>
        <FormField label="Ad" htmlFor="cgAd">
          <Input id="cgAd" value={cgAd} onChange={(e) => setCgAd(e.target.value)} maxLength={100} />
        </FormField>
        <div className="ax-field--full">
          <Button type="button" variant="primary" onClick={() => void cariGrupEkle()} disabled={kaydediliyor || yukleniyor}>
            Grup ekle
          </Button>
        </div>
      </div>
      <Table
        baslik="Cari grupları"
        kolonlar={cariKolonlar}
        veriler={cariGruplar}
        anahtar={(s) => s.Id}
        yukleniyorMu={yukleniyor}
        satirAksiyon={(s) =>
          s.AktifMi ? (
            <Button
              type="button"
              size="sm"
              variant="secondary"
              onClick={() =>
                void cariGrubuPasifeAl(s.Id)
                  .then(() => yukle())
                  .catch((e) => setHata(e instanceof Error ? e.message : 'Pasife alınamadı.'))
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
                void cariGrubuGuncelle(s.Id, { Ad: s.Ad, Kod: s.Kod, AktifMi: true })
                  .then(() => yukle())
                  .catch((e) => setHata(e instanceof Error ? e.message : 'Aktifleştirilemedi.'))
              }
            >
              Aktifleştir
            </Button>
          )
        }
      />

      <h3 className="ax-form-section__title" style={{ marginTop: 28 }}>
        Markalar
      </h3>
      <p className="ax-text-muted">Aynı firma içinde aynı Kod bir kez kullanılabilir (büyük/küçük harf duyarsız).</p>
      <div className="ax-form-grid" style={{ marginBottom: 16 }}>
        <FormField label="Kod" htmlFor="mKod">
          <Input id="mKod" value={mKod} onChange={(e) => setMKod(e.target.value)} maxLength={50} />
        </FormField>
        <FormField label="Ad" htmlFor="mAd">
          <Input id="mAd" value={mAd} onChange={(e) => setMAd(e.target.value)} maxLength={150} />
        </FormField>
        <div className="ax-field--full">
          <Button type="button" variant="primary" onClick={() => void markaEkle()} disabled={kaydediliyor || yukleniyor}>
            Marka ekle
          </Button>
        </div>
      </div>
      <Table
        baslik="Markalar"
        kolonlar={markaKolonlar}
        veriler={markalar}
        anahtar={(s) => s.Id}
        yukleniyorMu={yukleniyor}
        satirAksiyon={(s) =>
          s.AktifMi ? (
            <Button
              type="button"
              size="sm"
              variant="secondary"
              onClick={() =>
                void markaGuncelle(s.Id, { Ad: s.Ad, Kod: s.Kod, AktifMi: false })
                  .then(() => {
                    setBasari('Marka pasife alındı.')
                    return yukle()
                  })
                  .catch((e) => setHata(e instanceof Error ? e.message : 'Pasife alınamadı.'))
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
                void markaGuncelle(s.Id, { Ad: s.Ad, Kod: s.Kod, AktifMi: true })
                  .then(() => yukle())
                  .catch((e) => setHata(e instanceof Error ? e.message : 'Aktifleştirilemedi.'))
              }
            >
              Aktifleştir
            </Button>
          )
        }
      />

      <h3 className="ax-form-section__title" style={{ marginTop: 28 }}>
        Ayarlar (Milyem)
      </h3>
      <p className="ax-text-muted">
        Aynı maden içinde aynı Kod bir kez kullanılabilir. Milyem 0 ile 1 arasında olmalıdır (örn. 18 ayar → 0.750).
      </p>
      <div className="ax-form-grid" style={{ marginBottom: 16 }}>
        <FormField label="Maden" htmlFor="aMaden">
          <Select
            id="aMaden"
            options={madenSecenekleri}
            placeholder="Seçiniz"
            value={aMadenId}
            onChange={(e) => setAMadenId(e.target.value)}
          />
        </FormField>
        <FormField label="Kod" htmlFor="aKod">
          <Input id="aKod" value={aKod} onChange={(e) => setAKod(e.target.value)} maxLength={50} />
        </FormField>
        <FormField label="Ad" htmlFor="aAd">
          <Input id="aAd" value={aAd} onChange={(e) => setAAd(e.target.value)} maxLength={150} />
        </FormField>
        <FormField label="Milyem" htmlFor="aMilyem">
          <Input
            id="aMilyem"
            type="number"
            step="0.001"
            min="0.001"
            max="1"
            value={aMilyem}
            onChange={(e) => setAMilyem(e.target.value)}
            placeholder="0.750"
          />
        </FormField>
        <FormField label="Açıklama" htmlFor="aAciklama">
          <Textarea id="aAciklama" value={aAciklama} onChange={(e) => setAAciklama(e.target.value)} maxLength={500} />
        </FormField>
        <div className="ax-field--full">
          <label>
            <input
              type="checkbox"
              checked={aVarsayilanMi}
              onChange={(e) => setAVarsayilanMi(e.target.checked)}
            />{' '}
            Bu madende varsayılan ayar olsun
          </label>
        </div>
        <div className="ax-field--full">
          <Button type="button" variant="primary" onClick={() => void ayarEkle()} disabled={kaydediliyor || yukleniyor}>
            Ayar ekle
          </Button>
        </div>
      </div>
      <Table
        baslik="Ayarlar"
        kolonlar={ayarKolonlar}
        veriler={ayarlar}
        anahtar={(s) => s.Id}
        yukleniyorMu={yukleniyor}
        satirAksiyon={(s) =>
          s.AktifMi ? (
            <Button
              type="button"
              size="sm"
              variant="secondary"
              onClick={() =>
                void ayarGuncelle(s.Id, {
                  MadenId: s.MadenId,
                  Kod: s.Kod,
                  Ad: s.Ad,
                  Milyem: s.Milyem,
                  Aciklama: s.Aciklama,
                  VarsayilanMi: s.VarsayilanMi,
                  AktifMi: false,
                })
                  .then(() => {
                    setBasari('Ayar pasife alındı.')
                    return yukle()
                  })
                  .catch((e) => setHata(e instanceof Error ? e.message : 'Pasife alınamadı.'))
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
                void ayarGuncelle(s.Id, {
                  MadenId: s.MadenId,
                  Kod: s.Kod,
                  Ad: s.Ad,
                  Milyem: s.Milyem,
                  Aciklama: s.Aciklama,
                  VarsayilanMi: s.VarsayilanMi,
                  AktifMi: true,
                })
                  .then(() => yukle())
                  .catch((e) => setHata(e instanceof Error ? e.message : 'Aktifleştirilemedi.'))
              }
            >
              Aktifleştir
            </Button>
          )
        }
      />

      <h3 className="ax-form-section__title" style={{ marginTop: 28 }}>
        Ürün Grupları
      </h3>
      <p className="ax-text-muted">Aynı firma içinde aynı Kod bir kez kullanılabilir (büyük/küçük harf duyarsız).</p>
      <div className="ax-form-grid" style={{ marginBottom: 16 }}>
        <FormField label="Kod" htmlFor="ugKod">
          <Input id="ugKod" value={ugKod} onChange={(e) => setUgKod(e.target.value)} maxLength={50} />
        </FormField>
        <FormField label="Ad" htmlFor="ugAd">
          <Input id="ugAd" value={ugAd} onChange={(e) => setUgAd(e.target.value)} maxLength={150} />
        </FormField>
        <div className="ax-field--full">
          <Button type="button" variant="primary" onClick={() => void urunGrupEkle()} disabled={kaydediliyor || yukleniyor}>
            Grup ekle
          </Button>
        </div>
      </div>
      <Table
        baslik="Ürün grupları"
        kolonlar={ugKolonlar}
        veriler={urunGruplar}
        anahtar={(s) => s.Id}
        yukleniyorMu={yukleniyor}
        satirAksiyon={(s) =>
          s.AktifMi ? (
            <Button
              type="button"
              size="sm"
              variant="secondary"
              onClick={() =>
                void urunGrubuGuncelle(s.Id, {
                  Ad: s.Ad,
                  Kod: s.Kod,
                  UstGrupId: s.UstGrupId,
                  SiraNo: s.SiraNo,
                  AktifMi: false,
                })
                  .then(() => {
                    setBasari('Ürün grubu pasife alındı.')
                    return yukle()
                  })
                  .catch((e) => setHata(e instanceof Error ? e.message : 'Pasife alınamadı.'))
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
                void urunGrubuGuncelle(s.Id, {
                  Ad: s.Ad,
                  Kod: s.Kod,
                  UstGrupId: s.UstGrupId,
                  SiraNo: s.SiraNo,
                  AktifMi: true,
                })
                  .then(() => yukle())
                  .catch((e) => setHata(e instanceof Error ? e.message : 'Aktifleştirilemedi.'))
              }
            >
              Aktifleştir
            </Button>
          )
        }
      />

      <h3 className="ax-form-section__title" style={{ marginTop: 28 }}>
        Fiyat Listeleri
      </h3>
      <p className="ax-text-muted">
        Her listede tek bir varsayılan olabilir (yeni varsayılan seçilince eskisi otomatik temizlenir). Ürün bazlı
        özel fiyat ve önizleme için listeye tıklayın.
      </p>
      <div className="ax-form-grid" style={{ marginBottom: 16 }}>
        <FormField label="Ad" htmlFor="flAd">
          <Input id="flAd" value={flAd} onChange={(e) => setFlAd(e.target.value)} maxLength={150} />
        </FormField>
        <FormField label="Fiyatlandırma Yöntemi" htmlFor="flYontem">
          <Select
            id="flYontem"
            options={fiyatYontemSecenekleri}
            value={flYontem}
            onChange={(e) => setFlYontem(e.target.value)}
          />
        </FormField>
        {fiyatlandirmaDegeriGerekliMi(flYontem) ? (
          <FormField label="Değer" htmlFor="flDeger" aciklama={fiyatlandirmaDegeriAciklama(flYontem)}>
            <Input
              id="flDeger"
              inputMode="decimal"
              value={flDeger}
              onChange={(e) => setFlDeger(e.target.value)}
            />
          </FormField>
        ) : null}
        <div className="ax-field--full">
          <label>
            <input
              type="checkbox"
              checked={flVarsayilanMi}
              onChange={(e) => setFlVarsayilanMi(e.target.checked)}
            />{' '}
            Firma varsayılan fiyat listesi olsun
          </label>
        </div>
        <div className="ax-field--full">
          <Button
            type="button"
            variant="primary"
            onClick={() => void fiyatListesiEkle()}
            disabled={kaydediliyor || yukleniyor}
          >
            Fiyat listesi ekle
          </Button>
        </div>
      </div>
      <Table
        baslik="Fiyat listeleri"
        kolonlar={fiyatListesiKolonlar}
        veriler={fiyatListeleri}
        anahtar={(s) => s.Id}
        yukleniyorMu={yukleniyor}
        satirAksiyon={(s) => (
          <>
            <Button
              type="button"
              size="sm"
              variant="outline"
              onClick={() => navigate(`/firma/ayarlar/fiyat-listeleri/${s.Id}`)}
            >
              Detay
            </Button>
            {s.AktifMi ? (
              <Button
                type="button"
                size="sm"
                variant="secondary"
                onClick={() =>
                  void fiyatListesiGuncelle(s.Id, {
                    Ad: s.Ad,
                    VarsayilanMi: s.VarsayilanMi,
                    FiyatlandirmaYontemi: s.FiyatlandirmaYontemi,
                    FiyatlandirmaDegeri: s.FiyatlandirmaDegeri,
                    AktifMi: false,
                  })
                    .then(() => {
                      setBasari('Fiyat listesi pasife alındı.')
                      return yukle()
                    })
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
                  void fiyatListesiGuncelle(s.Id, {
                    Ad: s.Ad,
                    VarsayilanMi: s.VarsayilanMi,
                    FiyatlandirmaYontemi: s.FiyatlandirmaYontemi,
                    FiyatlandirmaDegeri: s.FiyatlandirmaDegeri,
                    AktifMi: true,
                  })
                    .then(() => yukle())
                    .catch((err) => setHata(err instanceof Error ? err.message : 'Aktifleştirilemedi.'))
                }
              >
                Aktifleştir
              </Button>
            )}
          </>
        )}
      />

      <MasrafKategorileriPaneli />
    </div>
  )
}
