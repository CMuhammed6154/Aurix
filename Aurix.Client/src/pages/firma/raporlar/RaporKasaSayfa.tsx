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
import { csvIndir, raporGetir, raporSayfaOku } from '../../../services/RaporService'

type Satir = Record<string, unknown>

const HAREKET_OPTS = [
  { value: '', label: 'Tümü' },
  { value: 'Tahsilat', label: 'Tahsilat' },
  { value: 'Odeme', label: 'Ödeme' },
  { value: 'KasaGirisi', label: 'Kasa girişi' },
  { value: 'KasaCikisi', label: 'Kasa çıkışı' },
  { value: 'TransferGirisi', label: 'Transfer girişi' },
  { value: 'TransferCikisi', label: 'Transfer çıkışı' },
  { value: 'AcilisBakiyesi', label: 'Açılış bakiyesi' },
  { value: 'Duzeltme', label: 'Düzeltme' },
]

function RaporKasaSayfa() {
  const { oturum } = useAuth()
  const f = useRaporFiltre('BuAy')
  const [hareketTipi, setHareketTipi] = useState('')
  const [paraBirimi, setParaBirimi] = useState('')
  const [ozet, setOzet] = useState<Record<string, unknown> | null>(null)
  const [liste, setListe] = useState<Satir[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [girisSeri, setGirisSeri] = useState<{ etiket: string; deger: number }[]>([])
  const [cikisSeri, setCikisSeri] = useState<{ etiket: string; deger: number }[]>([])
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  const aktifFiltre = f.aktifFiltre + (hareketTipi ? 1 : 0) + (paraBirimi ? 1 : 0)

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
        setGirisSeri([])
        setCikisSeri([])
        return
      }

      setYukleniyor(true)
      setHata(null)
      try {
        const ham = await raporGetir<Record<string, unknown>>('kasa', {
          ...f.filtre,
          hareketTipi: hareketTipi || undefined,
          paraBirimi: paraBirimi || undefined,
        })
        if (iptal) return
        setOzet((alan(ham, 'ozet', 'Ozet') ?? {}) as Record<string, unknown>)
        const sayfa = raporSayfaOku<Satir>(alan(ham, 'liste', 'Liste'))
        setListe(Array.isArray(sayfa.veriler) ? sayfa.veriler : [])
        setToplamKayit(sayfa.toplamKayit)
        setToplamSayfa(sayfa.toplamSayfa)
        const mapSeri = (arr: Record<string, unknown>[] | undefined) =>
          (arr ?? []).map((s) => ({
            etiket: tarihFormat(alan<string>(s, 'tarih', 'Tarih')),
            deger: Number(alan(s, 'tutar', 'Tutar') ?? 0),
          }))
        setGirisSeri(mapSeri(alan(ham, 'gunlukGiris', 'GunlukGiris')))
        setCikisSeri(mapSeri(alan(ham, 'gunlukCikis', 'GunlukCikis')))
      } catch (e) {
        if (!iptal) {
          setHata(e instanceof Error ? e.message : 'Rapor alınamadı.')
          setListe([])
          setToplamKayit(0)
          setToplamSayfa(0)
          setOzet(null)
          setGirisSeri([])
          setCikisSeri([])
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }
    void yukle()
    return () => {
      iptal = true
    }
  }, [f.filtre, f.tetik, f.donem, f.baslangicTarihi, f.bitisTarihi, hareketTipi, paraBirimi])

  const kolonlar: TableColumn<Satir>[] = useMemo(
    () => [
      {
        id: 'tarih',
        baslik: 'Tarih',
        hucre: (r) => tarihFormat(alan<string>(r, 'hareketTarihi', 'HareketTarihi')),
      },
      {
        id: 'kasa',
        baslik: 'Kasa',
        hucre: (r) => String(alan(r, 'kasaAdi', 'KasaAdi') ?? '—'),
      },
      {
        id: 'tip',
        baslik: 'Hareket',
        hucre: (r) => String(alan(r, 'hareketTipi', 'HareketTipi') ?? '—'),
      },
      {
        id: 'cari',
        baslik: 'Cari',
        hucre: (r) => String(alan(r, 'cariAdi', 'CariAdi') ?? '—'),
      },
      {
        id: 'tutar',
        baslik: 'Tutar',
        hucre: (r) => paraFormat(Number(alan(r, 'tutar', 'Tutar') ?? 0)),
      },
      {
        id: 'once',
        baslik: 'Önceki',
        hucre: (r) => paraFormat(Number(alan(r, 'oncekiBakiye', 'OncekiBakiye') ?? 0)),
      },
      {
        id: 'sonra',
        baslik: 'Sonraki',
        hucre: (r) => paraFormat(Number(alan(r, 'sonrakiBakiye', 'SonrakiBakiye') ?? 0)),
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
      {
        id: 'kul',
        baslik: 'Kullanıcı',
        hucre: (r) => String(alan(r, 'kullaniciAdi', 'KullaniciAdi') ?? '—'),
      },
    ],
    [],
  )

  function csvAktar() {
    csvIndir(
      'kasa-raporu',
      ['Tarih', 'Kasa', 'Hareket', 'Cari', 'Tutar', 'Önceki', 'Sonraki', 'Kaynak', 'Kullanıcı'],
      liste.map((r) => [
        tarihFormat(alan<string>(r, 'hareketTarihi', 'HareketTarihi')),
        String(alan(r, 'kasaAdi', 'KasaAdi') ?? ''),
        String(alan(r, 'hareketTipi', 'HareketTipi') ?? ''),
        String(alan(r, 'cariAdi', 'CariAdi') ?? ''),
        Number(alan(r, 'tutar', 'Tutar') ?? 0),
        Number(alan(r, 'oncekiBakiye', 'OncekiBakiye') ?? 0),
        Number(alan(r, 'sonrakiBakiye', 'SonrakiBakiye') ?? 0),
        String(alan(r, 'kaynakTipi', 'KaynakTipi') ?? ''),
        String(alan(r, 'kullaniciAdi', 'KullaniciAdi') ?? ''),
      ]),
    )
  }

  function temizle() {
    setHareketTipi('')
    setParaBirimi('')
    f.temizle()
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Kasa raporu</h1>
          <p>Kasa hareketleri ve dönem bakiyeleri.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button variant="secondary" onClick={csvAktar} disabled={liste.length === 0}>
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
            <FormField label="Hareket türü" htmlFor="raporHt">
              <Select
                id="raporHt"
                options={HAREKET_OPTS}
                value={hareketTipi}
                onChange={(e) => setHareketTipi(e.target.value)}
              />
            </FormField>
            <FormField label="Para birimi" htmlFor="raporPb">
              <Select
                id="raporPb"
                options={[
                  { value: '', label: 'Tümü' },
                  { value: 'TRY', label: 'TRY' },
                  { value: 'USD', label: 'USD' },
                  { value: 'EUR', label: 'EUR' },
                ]}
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
            baslik="Açılış"
            deger={paraFormat(Number(alan(ozet, 'acilisBakiyesi', 'AcilisBakiyesi') ?? 0))}
            aciklama="Dönem başı"
            ikon="◦"
          />
          <StatCard
            baslik="Giriş"
            deger={paraFormat(Number(alan(ozet, 'toplamGiris', 'ToplamGiris') ?? 0))}
            aciklama="Toplam giriş"
            ikon="+"
          />
          <StatCard
            baslik="Çıkış"
            deger={paraFormat(Number(alan(ozet, 'toplamCikis', 'ToplamCikis') ?? 0))}
            aciklama="Toplam çıkış"
            ikon="−"
          />
          <StatCard
            baslik="Net / Kapanış"
            deger={paraFormat(Number(alan(ozet, 'kapanisBakiyesi', 'KapanisBakiyesi') ?? 0))}
            aciklama={`Net ${paraFormat(Number(alan(ozet, 'netHareket', 'NetHareket') ?? 0))}`}
            ikon="▣"
          />
        </section>
      ) : null}

      <div
        style={{
          display: 'grid',
          gridTemplateColumns: '1fr 1fr',
          gap: '1rem',
          marginTop: '1rem',
        }}
      >
        <RaporCubukGrafik baslik="Günlük giriş" veri={girisSeri} />
        <RaporCubukGrafik baslik="Günlük çıkış" veri={cikisSeri} />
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

export default RaporKasaSayfa
