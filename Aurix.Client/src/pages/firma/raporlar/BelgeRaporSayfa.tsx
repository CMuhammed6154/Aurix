import { useEffect, useMemo, useState } from 'react'
import { useAuth } from '../../../auth/AuthContext'
import RaporCubukGrafik from '../../../components/rapor/RaporCubukGrafik'
import RaporFiltrePanel from '../../../components/rapor/RaporFiltrePanel'
import { Button, FormField, Select, StatCard, Table } from '../../../components/ui'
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
import {
  csvIndir,
  raporGetir,
  raporSayfaOku,
} from '../../../services/RaporService'

type Props = {
  baslik: string
  aciklama: string
  apiYol: 'satis' | 'alis'
  csvAd: string
}

const DURUM_OPTS = [
  { value: '', label: 'Tümü' },
  { value: 'Tamamlandi', label: 'Tamamlandı' },
  { value: 'Taslak', label: 'Taslak' },
  { value: 'Iptal', label: 'İptal' },
]

const PB_OPTS = [
  { value: '', label: 'Tümü' },
  { value: 'TRY', label: 'TRY' },
  { value: 'USD', label: 'USD' },
  { value: 'EUR', label: 'EUR' },
  { value: 'GBP', label: 'GBP' },
]

type Satir = Record<string, unknown>

function BelgeRaporSayfa({ baslik, aciklama, apiYol, csvAd }: Props) {
  const { oturum } = useAuth()
  const f = useRaporFiltre('BuAy')
  const [durum, setDurum] = useState('')
  const [paraBirimi, setParaBirimi] = useState('')
  const [ozet, setOzet] = useState<Record<string, unknown> | null>(null)
  const [liste, setListe] = useState<Satir[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [seri, setSeri] = useState<{ etiket: string; deger: number }[]>([])
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  const aktifFiltre =
    f.aktifFiltre + (durum ? 1 : 0) + (paraBirimi ? 1 : 0)

  useEffect(() => {
    let iptal = false
    async function yukle() {
      const dogrulama = raporOzelTarihDogrula(f.donem, f.baslangicTarihi, f.bitisTarihi)
      if (dogrulama) {
        setHata(dogrulama)
        setYukleniyor(false)
        setListe([])
        setToplamKayit(0)
        setToplamSayfa(0)
        setOzet(null)
        setSeri([])
        return
      }

      setYukleniyor(true)
      setHata(null)
      try {
        const ham = await raporGetir<Record<string, unknown>>(apiYol, {
          ...f.filtre,
          durum: durum || undefined,
          paraBirimi: paraBirimi || undefined,
        })
        if (iptal) return
        const o = (alan<Record<string, unknown>>(ham, 'ozet', 'Ozet') ?? {}) as Record<
          string,
          unknown
        >
        setOzet(o)
        const sayfa = raporSayfaOku<Satir>(alan(ham, 'liste', 'Liste'))
        setListe(Array.isArray(sayfa.veriler) ? sayfa.veriler : [])
        setToplamKayit(sayfa.toplamKayit)
        setToplamSayfa(sayfa.toplamSayfa)
        const gunluk = (
          alan<Record<string, unknown>[]>(ham, 'gunlukSeri', 'GunlukSeri') ?? []
        ).map((s) => ({
          etiket: tarihFormat(alan<string>(s, 'tarih', 'Tarih')),
          deger: Number(alan(s, 'tutar', 'Tutar') ?? 0),
        }))
        setSeri(gunluk)
      } catch (e) {
        if (!iptal) {
          setHata(e instanceof Error ? e.message : 'Rapor alınamadı.')
          setListe([])
          setToplamKayit(0)
          setToplamSayfa(0)
          setOzet(null)
          setSeri([])
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }
    void yukle()
    return () => {
      iptal = true
    }
  }, [apiYol, f.filtre, f.tetik, f.donem, f.baslangicTarihi, f.bitisTarihi, durum, paraBirimi])

  const kolonlar: TableColumn<Satir>[] = useMemo(
    () => [
      {
        id: 'no',
        baslik: apiYol === 'satis' ? 'Satış No' : 'Alış No',
        hucre: (r) => String(alan(r, 'belgeNo', 'BelgeNo') ?? '—'),
      },
      {
        id: 'tarih',
        baslik: 'Tarih',
        hucre: (r) => tarihFormat(alan<string>(r, 'tarih', 'Tarih')),
      },
      {
        id: 'sube',
        baslik: 'Şube',
        hucre: (r) => String(alan(r, 'subeAdi', 'SubeAdi') ?? '—'),
      },
      {
        id: 'cari',
        baslik: 'Cari',
        hucre: (r) => String(alan(r, 'cariAdi', 'CariAdi') ?? '—'),
      },
      {
        id: 'kul',
        baslik: 'Kullanıcı',
        hucre: (r) => String(alan(r, 'kullaniciAdi', 'KullaniciAdi') ?? '—'),
      },
      {
        id: 'toplam',
        baslik: 'Toplam',
        hucre: (r) => paraFormat(Number(alan(r, 'genelToplam', 'GenelToplam') ?? 0)),
      },
      {
        id: 'pb',
        baslik: 'PB',
        hucre: (r) => String(alan(r, 'paraBirimi', 'ParaBirimi') ?? '—'),
      },
      {
        id: 'durum',
        baslik: 'Durum',
        hucre: (r) => String(alan(r, 'durum', 'Durum') ?? '—'),
      },
    ],
    [apiYol],
  )

  function csvAktar() {
    csvIndir(
      csvAd,
      ['Belge No', 'Tarih', 'Şube', 'Cari', 'Kullanıcı', 'Toplam', 'PB', 'Durum'],
      liste.map((r) => [
        String(alan(r, 'belgeNo', 'BelgeNo') ?? ''),
        tarihFormat(alan<string>(r, 'tarih', 'Tarih')),
        String(alan(r, 'subeAdi', 'SubeAdi') ?? ''),
        String(alan(r, 'cariAdi', 'CariAdi') ?? ''),
        String(alan(r, 'kullaniciAdi', 'KullaniciAdi') ?? ''),
        Number(alan(r, 'genelToplam', 'GenelToplam') ?? 0),
        String(alan(r, 'paraBirimi', 'ParaBirimi') ?? ''),
        String(alan(r, 'durum', 'Durum') ?? ''),
      ]),
    )
  }

  function temizle() {
    setDurum('')
    setParaBirimi('')
    f.temizle()
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>{baslik}</h1>
          <p>{aciklama}</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button variant="secondary" onClick={csvAktar} disabled={liste.length === 0 || yukleniyor}>
            CSV
          </Button>
          <Button variant="secondary" onClick={() => window.print()}>
            Yazdır
          </Button>
        </div>
      </div>

      <RaporFiltrePanel
        donem={f.donem}
        baslangicTarihi={f.baslangicTarihi}
        bitisTarihi={f.bitisTarihi}
        subeId={f.subeId}
        subeler={oturum?.Subeler ?? []}
        aktifFiltre={aktifFiltre}
        onDonem={f.setDonem}
        onBaslangic={f.setBaslangicTarihi}
        onBitis={f.setBitisTarihi}
        onSube={f.setSubeId}
        onTemizle={temizle}
        onSorgula={f.sorgula}
        ekstraAlanlar={
          <>
            <FormField label="Durum" htmlFor="raporDurum">
              <Select
                id="raporDurum"
                options={DURUM_OPTS}
                value={durum}
                onChange={(e) => setDurum(e.target.value)}
              />
            </FormField>
            <FormField label="Para birimi" htmlFor="raporPb">
              <Select
                id="raporPb"
                options={PB_OPTS}
                value={paraBirimi}
                onChange={(e) => setParaBirimi(e.target.value)}
              />
            </FormField>
          </>
        }
      />

      {hata ? <div className="hata">{hata}</div> : null}

      {ozet ? (
        <section className="ax-stat-grid" style={{ marginTop: '1rem' }}>
          <StatCard
            baslik="Belge sayısı"
            deger={Number(alan(ozet, 'belgeSayisi', 'BelgeSayisi') ?? 0)}
            aciklama="Filtrelenmiş"
            ikon="#"
          />
          <StatCard
            baslik="Toplam"
            deger={paraFormat(Number(alan(ozet, 'toplamTutar', 'ToplamTutar') ?? 0))}
            aciklama="İndirim öncesi"
            ikon="◆"
          />
          <StatCard
            baslik="İndirim"
            deger={paraFormat(Number(alan(ozet, 'indirimToplami', 'IndirimToplami') ?? 0))}
            aciklama="Toplam indirim"
            ikon="−"
          />
          <StatCard
            baslik="Net / Ortalama"
            deger={paraFormat(Number(alan(ozet, 'netToplam', 'NetToplam') ?? 0))}
            aciklama={`Ort. ${paraFormat(Number(alan(ozet, 'ortalamaTutar', 'OrtalamaTutar') ?? 0))}`}
            ikon="▣"
          />
        </section>
      ) : null}

      <div style={{ marginTop: '1rem' }}>
        <RaporCubukGrafik baslik="Günlük dağılım" veri={seri} />
      </div>

      <div style={{ marginTop: '1rem' }}>
        <Table
          kolonlar={kolonlar}
          veriler={liste}
          anahtar={(r) => Number(alan(r, 'id', 'Id') ?? 0)}
          yukleniyorMu={yukleniyor}
          bosBaslik={hata ? RAPOR_HATA_TABLO_BASLIK : RAPOR_BOS_BASLIK}
          bosAciklama={hata ? RAPOR_HATA_TABLO_ACIKLAMA : RAPOR_BOS_ACIKLAMA}
        />
        {toplamKayit > 0 ? (
          <div className="ax-sayfalama">
            <div className="ax-sayfalama__ozet">
              Toplam {toplamKayit} kayıt · Sayfa {f.sayfa}
              {toplamSayfa > 0 ? ` / ${toplamSayfa}` : ''}
            </div>
            <div className="ax-sayfalama__aksiyonlar">
              <Button
                variant="outline"
                size="sm"
                disabled={f.sayfa <= 1 || yukleniyor}
                onClick={() => f.setSayfa(f.sayfa - 1)}
              >
                Önceki
              </Button>
              <Button
                variant="outline"
                size="sm"
                disabled={f.sayfa >= toplamSayfa || yukleniyor}
                onClick={() => f.setSayfa(f.sayfa + 1)}
              >
                Sonraki
              </Button>
            </div>
          </div>
        ) : null}
      </div>
    </div>
  )
}

export default BelgeRaporSayfa
