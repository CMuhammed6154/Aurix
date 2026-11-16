import { useEffect, useMemo, useState } from 'react'
import { useAuth } from '../../../auth/AuthContext'
import RaporFiltrePanel from '../../../components/rapor/RaporFiltrePanel'
import { Button, FormField, Sayfalama, Select, Table } from '../../../components/ui'
import type { TableColumn } from '../../../components/ui'
import {
  RAPOR_BOS_ACIKLAMA,
  RAPOR_BOS_BASLIK,
  RAPOR_HATA_TABLO_ACIKLAMA,
  RAPOR_HATA_TABLO_BASLIK,
  alan,
  paraFormat,
  raporOzelTarihDogrula,
  tarihFormat,
  useRaporFiltre,
} from '../../../hooks/useRaporFiltre'
import RaporDisaAktarMenusu from '../../../components/rapor/RaporDisaAktarMenusu'
import { csvIndir, raporGetir, raporSayfaOku } from '../../../services/RaporService'

type Satir = Record<string, unknown>
type Sekme = 'durum' | 'hareket'

function RaporStokSayfa() {
  const { oturum } = useAuth()
  const f = useRaporFiltre('BuAy')
  const [sekme, setSekme] = useState<Sekme>('durum')
  const [hareketTipi, setHareketTipi] = useState('')
  const [liste, setListe] = useState<Satir[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  const aktifFiltre = f.aktifFiltre + (hareketTipi && sekme === 'hareket' ? 1 : 0)

  useEffect(() => {
    let iptal = false
    async function yukle() {
      if (sekme === 'hareket') {
        const dogrulama = raporOzelTarihDogrula(f.donem, f.baslangicTarihi, f.bitisTarihi)
        if (dogrulama) {
          setHata(dogrulama)
          setYukleniyor(false)
          setListe([])
          setToplamKayit(0)
          setToplamSayfa(0)
          return
        }
      }

      setYukleniyor(true)
      setHata(null)
      try {
        const yol = sekme === 'durum' ? 'stok/durum' : 'stok/hareket'
        const ham = await raporGetir<unknown>(yol, {
          ...f.filtre,
          hareketTipi: sekme === 'hareket' && hareketTipi ? hareketTipi : undefined,
        })
        if (iptal) return
        const sayfa = raporSayfaOku<Satir>(ham)
        setListe(Array.isArray(sayfa.veriler) ? sayfa.veriler : [])
        setToplamKayit(sayfa.toplamKayit)
        setToplamSayfa(sayfa.toplamSayfa)
      } catch (e) {
        if (!iptal) {
          setHata(e instanceof Error ? e.message : 'Rapor alınamadı.')
          setListe([])
          setToplamKayit(0)
          setToplamSayfa(0)
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }
    void yukle()
    return () => {
      iptal = true
    }
  }, [sekme, f.filtre, f.tetik, f.donem, f.baslangicTarihi, f.bitisTarihi, hareketTipi])

  const durumKolonlar: TableColumn<Satir>[] = useMemo(
    () => [
      { id: 'kod', baslik: 'Ürün kodu', hucre: (r) => String(alan(r, 'urunNo', 'UrunNo') ?? '—') },
      { id: 'ad', baslik: 'Ürün', hucre: (r) => String(alan(r, 'urunAdi', 'UrunAdi') ?? '—') },
      { id: 'sube', baslik: 'Şube', hucre: (r) => String(alan(r, 'subeAdi', 'SubeAdi') ?? '—') },
      {
        id: 'miktar',
        baslik: 'Miktar',
        hucre: (r) => paraFormat(Number(alan(r, 'miktar', 'Miktar') ?? 0)),
      },
      {
        id: 'gram',
        baslik: 'Gram',
        hucre: (r) => paraFormat(Number(alan(r, 'gram', 'Gram') ?? 0)),
      },
      {
        id: 'has',
        baslik: 'Has',
        hucre: (r) => paraFormat(Number(alan(r, 'hasGram', 'HasGram') ?? 0)),
      },
      { id: 'ayar', baslik: 'Ayar', hucre: (r) => String(alan(r, 'ayarAd', 'AyarAd') ?? '—') },
      {
        id: 'birimMaliyet',
        baslik: 'Birim Maliyet',
        hucre: (r) => paraFormat(Number(alan(r, 'birimMaliyet', 'BirimMaliyet') ?? 0)),
      },
      {
        id: 'stokDegeri',
        baslik: 'Stok Değeri',
        hucre: (r) => paraFormat(Number(alan(r, 'stokDegeri', 'StokDegeri') ?? 0)),
      },
    ],
    [],
  )

  const hareketKolonlar: TableColumn<Satir>[] = useMemo(
    () => [
      {
        id: 'tarih',
        baslik: 'Tarih',
        hucre: (r) => tarihFormat(alan<string>(r, 'hareketTarihi', 'HareketTarihi')),
      },
      { id: 'urun', baslik: 'Ürün', hucre: (r) => String(alan(r, 'urunAdi', 'UrunAdi') ?? '—') },
      { id: 'sube', baslik: 'Şube', hucre: (r) => String(alan(r, 'subeAdi', 'SubeAdi') ?? '—') },
      {
        id: 'tip',
        baslik: 'Hareket',
        hucre: (r) => String(alan(r, 'hareketTipi', 'HareketTipi') ?? '—'),
      },
      {
        id: 'yon',
        baslik: 'Yön',
        hucre: (r) => (alan(r, 'girisMi', 'GirisMi') ? 'Giriş' : 'Çıkış'),
      },
      {
        id: 'miktar',
        baslik: 'Miktar',
        hucre: (r) => paraFormat(Number(alan(r, 'miktar', 'Miktar') ?? 0)),
      },
      {
        id: 'gram',
        baslik: 'Gram',
        hucre: (r) => paraFormat(Number(alan(r, 'gram', 'Gram') ?? 0)),
      },
      {
        id: 'kaynak',
        baslik: 'Kaynak',
        hucre: (r) => {
          const tip = alan(r, 'kaynakTipi', 'KaynakTipi')
          const id = alan(r, 'kaynakId', 'KaynakId')
          return tip ? `${tip}${id != null ? ` #${id}` : ''}` : '—'
        },
      },
    ],
    [],
  )

  function csvAktar() {
    if (sekme === 'durum') {
      csvIndir(
        'stok-durum',
        ['Ürün kodu', 'Ürün', 'Şube', 'Miktar', 'Gram', 'Has', 'Ayar', 'Birim Maliyet', 'Stok Değeri'],
        liste.map((r) => [
          String(alan(r, 'urunNo', 'UrunNo') ?? ''),
          String(alan(r, 'urunAdi', 'UrunAdi') ?? ''),
          String(alan(r, 'subeAdi', 'SubeAdi') ?? ''),
          Number(alan(r, 'miktar', 'Miktar') ?? 0),
          Number(alan(r, 'gram', 'Gram') ?? 0),
          Number(alan(r, 'hasGram', 'HasGram') ?? 0),
          String(alan(r, 'ayarAd', 'AyarAd') ?? ''),
          Number(alan(r, 'birimMaliyet', 'BirimMaliyet') ?? 0),
          Number(alan(r, 'stokDegeri', 'StokDegeri') ?? 0),
        ]),
      )
    } else {
      csvIndir(
        'stok-hareket',
        ['Tarih', 'Ürün', 'Şube', 'Hareket', 'Yön', 'Miktar', 'Gram', 'Kaynak'],
        liste.map((r) => [
          tarihFormat(alan<string>(r, 'hareketTarihi', 'HareketTarihi')),
          String(alan(r, 'urunAdi', 'UrunAdi') ?? ''),
          String(alan(r, 'subeAdi', 'SubeAdi') ?? ''),
          String(alan(r, 'hareketTipi', 'HareketTipi') ?? ''),
          alan(r, 'girisMi', 'GirisMi') ? 'Giriş' : 'Çıkış',
          Number(alan(r, 'miktar', 'Miktar') ?? 0),
          Number(alan(r, 'gram', 'Gram') ?? 0),
          String(alan(r, 'kaynakTipi', 'KaynakTipi') ?? ''),
        ]),
      )
    }
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Stok raporu</h1>
          <p>Stok durumu ve stok hareketleri.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant={sekme === 'durum' ? 'primary' : 'secondary'}
            onClick={() => {
              setSekme('durum')
              f.setSayfa(1)
            }}
          >
            Stok durumu
          </Button>
          <Button
            variant={sekme === 'hareket' ? 'primary' : 'secondary'}
            onClick={() => {
              setSekme('hareket')
              f.setSayfa(1)
            }}
          >
            Hareketler
          </Button>
          <Button variant="secondary" onClick={csvAktar} disabled={liste.length === 0}>
            CSV
          </Button>
          <RaporDisaAktarMenusu
            yol={sekme === 'durum' ? 'stok/durum/export' : 'stok/hareket/export'}
            filtre={{
              ...f.filtre,
              hareketTipi: sekme === 'hareket' && hareketTipi ? hareketTipi : undefined,
            }}
          />
        </div>
      </div>

      <RaporFiltrePanel
        donem={sekme === 'hareket' ? f.donem : 'BuAy'}
        baslangicTarihi={f.baslangicTarihi}
        bitisTarihi={f.bitisTarihi}
        subeId={f.subeId}
        subeler={oturum?.Subeler ?? []}
        aktifFiltre={aktifFiltre}
        onDonem={f.setDonem}
        onBaslangic={f.setBaslangicTarihi}
        onBitis={f.setBitisTarihi}
        onSube={f.setSubeId}
        onTemizle={() => {
          setHareketTipi('')
          f.temizle()
        }}
        onSorgula={f.sorgula}
        ekstraAlanlar={
          sekme === 'hareket' ? (
            <FormField label="Hareket türü" htmlFor="stokHt">
              <Select
                id="stokHt"
                options={[
                  { value: '', label: 'Tümü' },
                  { value: 'AlisGirisi', label: 'Alış girişi' },
                  { value: 'SatisCikisi', label: 'Satış çıkışı' },
                  { value: 'ManuelGiris', label: 'Manuel giriş' },
                  { value: 'ManuelCikis', label: 'Manuel çıkış' },
                  { value: 'TransferGirisi', label: 'Transfer girişi' },
                  { value: 'TransferCikisi', label: 'Transfer çıkışı' },
                ]}
                value={hareketTipi}
                onChange={(e) => setHareketTipi(e.target.value)}
              />
            </FormField>
          ) : (
            <p className="ax-text-muted" style={{ gridColumn: '1 / -1', margin: 0 }}>
              Stok durumu tarih döneminden bağımsızdır; şube filtresi uygulanır.
            </p>
          )
        }
      />

      {hata ? <div className="hata">{hata}</div> : null}

      <div style={{ marginTop: '1rem' }}>
        <Table
          kolonlar={sekme === 'durum' ? durumKolonlar : hareketKolonlar}
          veriler={liste}
          anahtar={(r) =>
            String(
              alan(r, 'id', 'Id') ??
                `${alan(r, 'urunId', 'UrunId')}-${alan(r, 'subeId', 'SubeId')}`,
            )
          }
          yukleniyorMu={yukleniyor}
          bosBaslik={
            hata
              ? RAPOR_HATA_TABLO_BASLIK
              : sekme === 'durum'
                ? 'Stok kaydı bulunamadı'
                : RAPOR_BOS_BASLIK
          }
          bosAciklama={hata ? RAPOR_HATA_TABLO_ACIKLAMA : RAPOR_BOS_ACIKLAMA}
        />
        <Sayfalama
          toplamKayit={toplamKayit}
          sayfa={f.sayfa}
          toplamSayfa={toplamSayfa}
          yukleniyor={yukleniyor}
          onSayfa={f.setSayfa}
        />
      </div>
    </div>
  )
}

export default RaporStokSayfa
