import { useEffect, useState } from 'react'
import { Button, FormField, Input, Table, type TableColumn } from '../ui'
import type { CariGrubu } from '../../models/Cari'
import type { Marka, UrunGrubu } from '../../models/Urun'
import {
  cariGrubuGuncelle,
  cariGrubuOlustur,
  cariGrubuPasifeAl,
  cariGruplariGetir,
} from '../../services/CariService'
import {
  markaGuncelle,
  markaOlustur,
  markalariGetir,
  urunGrubuGuncelle,
  urunGrubuOlustur,
  urunGruplariniGetir,
} from '../../services/UrunService'

export default function FirmaAyarTanimlamalarPaneli() {
  const [cariGruplar, setCariGruplar] = useState<CariGrubu[]>([])
  const [markalar, setMarkalar] = useState<Marka[]>([])
  const [urunGruplar, setUrunGruplar] = useState<UrunGrubu[]>([])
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

  async function yukle() {
    setYukleniyor(true)
    setHata('')
    try {
      const [cg, mAktif, mPasif, ugAktif, ugPasif] = await Promise.all([
        cariGruplariGetir(null),
        markalariGetir(true),
        markalariGetir(false),
        urunGruplariniGetir(true),
        urunGruplariniGetir(false),
      ])
      const markaMap = new Map<number, Marka>()
      ;[...mAktif, ...mPasif].forEach((x) => markaMap.set(x.Id, x))
      const grupMap = new Map<number, UrunGrubu>()
      ;[...ugAktif, ...ugPasif].forEach((x) => grupMap.set(x.Id, x))
      setCariGruplar(cg)
      setMarkalar([...markaMap.values()].sort((a, b) => a.Ad.localeCompare(b.Ad, 'tr')))
      setUrunGruplar([...grupMap.values()].sort((a, b) => a.Ad.localeCompare(b.Ad, 'tr')))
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
    </div>
  )
}
