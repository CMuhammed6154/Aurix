import { useEffect, useMemo, useState } from 'react'
import { useAuth } from '../../../auth/AuthContext'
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

const DURUM_OPTS = [
  { value: '', label: 'Tümü' },
  { value: 'Beklemede', label: 'Beklemede' },
  { value: 'Islemde', label: 'İşlemde' },
  { value: 'Tamamlandi', label: 'Tamamlandı' },
  { value: 'TeslimeHazir', label: 'Teslime hazır' },
  { value: 'TeslimEdildi', label: 'Teslim edildi' },
  { value: 'Iptal', label: 'İptal' },
]

function RaporTamirSayfa() {
  const { oturum } = useAuth()
  const f = useRaporFiltre('BuAy')
  const [durum, setDurum] = useState('')
  const [ozet, setOzet] = useState<Record<string, unknown> | null>(null)
  const [liste, setListe] = useState<Satir[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  const aktifFiltre = f.aktifFiltre + (durum ? 1 : 0)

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
        return
      }

      setYukleniyor(true)
      setHata(null)
      try {
        const ham = await raporGetir<Record<string, unknown>>('tamir', {
          ...f.filtre,
          durum: durum || undefined,
        })
        if (iptal) return
        setOzet((alan(ham, 'ozet', 'Ozet') ?? {}) as Record<string, unknown>)
        const sayfa = raporSayfaOku<Satir>(alan(ham, 'liste', 'Liste'))
        setListe(Array.isArray(sayfa.veriler) ? sayfa.veriler : [])
        setToplamKayit(sayfa.toplamKayit)
        setToplamSayfa(sayfa.toplamSayfa)
      } catch (e) {
        if (!iptal) {
          setHata(e instanceof Error ? e.message : 'Rapor alınamadı.')
          setListe([])
          setToplamKayit(0)
          setToplamSayfa(0)
          setOzet(null)
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }
    void yukle()
    return () => {
      iptal = true
    }
  }, [f.filtre, f.tetik, f.donem, f.baslangicTarihi, f.bitisTarihi, durum])

  const kolonlar: TableColumn<Satir>[] = useMemo(
    () => [
      { id: 'no', baslik: 'Tamir No', hucre: (r) => String(alan(r, 'tamirNo', 'TamirNo') ?? '—') },
      {
        id: 'tarih',
        baslik: 'Kabul',
        hucre: (r) => tarihFormat(alan<string>(r, 'kabulTarihi', 'KabulTarihi')),
      },
      { id: 'sube', baslik: 'Şube', hucre: (r) => String(alan(r, 'subeAdi', 'SubeAdi') ?? '—') },
      { id: 'cari', baslik: 'Cari', hucre: (r) => String(alan(r, 'cariAdi', 'CariAdi') ?? '—') },
      { id: 'durum', baslik: 'Durum', hucre: (r) => String(alan(r, 'durum', 'Durum') ?? '—') },
      {
        id: 'fiyat',
        baslik: 'Müşteri fiyatı',
        hucre: (r) => paraFormat(Number(alan(r, 'musteriFiyati', 'MusteriFiyati') ?? 0)),
      },
    ],
    [],
  )

  function csvAktar() {
    csvIndir(
      'tamir-raporu',
      ['Tamir No', 'Kabul', 'Şube', 'Cari', 'Durum', 'Fiyat'],
      liste.map((r) => [
        String(alan(r, 'tamirNo', 'TamirNo') ?? ''),
        tarihFormat(alan<string>(r, 'kabulTarihi', 'KabulTarihi')),
        String(alan(r, 'subeAdi', 'SubeAdi') ?? ''),
        String(alan(r, 'cariAdi', 'CariAdi') ?? ''),
        String(alan(r, 'durum', 'Durum') ?? ''),
        Number(alan(r, 'musteriFiyati', 'MusteriFiyati') ?? 0),
      ]),
    )
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Tamir raporu</h1>
          <p>Tamir durumlarına göre özet ve liste.</p>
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
        onTemizle={() => {
          setDurum('')
          f.temizle()
        }}
        onSorgula={f.sorgula}
        ekstraAlanlar={
          <FormField label="Durum" htmlFor="tamirDurum">
            <Select
              id="tamirDurum"
              options={DURUM_OPTS}
              value={durum}
              onChange={(e) => setDurum(e.target.value)}
            />
          </FormField>
        }
      />

      {hata ? <div className="hata">{hata}</div> : null}

      {ozet ? (
        <section className="ax-stat-grid" style={{ marginTop: '1rem' }}>
          <StatCard
            baslik="Açık"
            deger={Number(alan(ozet, 'acikSayisi', 'AcikSayisi') ?? 0)}
            aciklama="Teslim/iptal hariç"
            ikon="○"
          />
          <StatCard
            baslik="Tamamlanan"
            deger={Number(alan(ozet, 'tamamlananSayisi', 'TamamlananSayisi') ?? 0)}
            aciklama="Tamamlandı / teslime hazır"
            ikon="◆"
          />
          <StatCard
            baslik="Teslim"
            deger={Number(alan(ozet, 'teslimEdilenSayisi', 'TeslimEdilenSayisi') ?? 0)}
            aciklama="Teslim edildi"
            ikon="✓"
          />
          <StatCard
            baslik="İptal / Toplam"
            deger={Number(alan(ozet, 'iptalSayisi', 'IptalSayisi') ?? 0)}
            aciklama={`Toplam ${Number(alan(ozet, 'toplamSayisi', 'ToplamSayisi') ?? 0)}`}
            ikon="×"
          />
        </section>
      ) : null}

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

export default RaporTamirSayfa
