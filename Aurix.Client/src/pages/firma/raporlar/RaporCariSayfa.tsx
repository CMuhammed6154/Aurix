import { useEffect, useMemo, useState } from 'react'
import { useAuth } from '../../../auth/AuthContext'
import RaporFiltrePanel from '../../../components/rapor/RaporFiltrePanel'
import { Button, Table } from '../../../components/ui'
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
type Sekme = 'ozet' | 'hareket'

function RaporCariSayfa() {
  const { oturum } = useAuth()
  const f = useRaporFiltre('BuAy')
  const [sekme, setSekme] = useState<Sekme>('ozet')
  const [liste, setListe] = useState<Satir[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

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
        return
      }

      setYukleniyor(true)
      setHata(null)
      try {
        const yol = sekme === 'ozet' ? 'cari' : 'cari/hareket'
        const ham = await raporGetir<unknown>(yol, f.filtre)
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
  }, [sekme, f.filtre, f.tetik, f.donem, f.baslangicTarihi, f.bitisTarihi])

  const ozetKolonlar: TableColumn<Satir>[] = useMemo(
    () => [
      { id: 'no', baslik: 'Cari No', hucre: (r) => String(alan(r, 'cariNo', 'CariNo') ?? '—') },
      { id: 'ad', baslik: 'Cari', hucre: (r) => String(alan(r, 'cariAdi', 'CariAdi') ?? '—') },
      {
        id: 'borc',
        baslik: 'Borç',
        hucre: (r) => paraFormat(Number(alan(r, 'borc', 'Borc') ?? 0)),
      },
      {
        id: 'alacak',
        baslik: 'Alacak',
        hucre: (r) => paraFormat(Number(alan(r, 'alacak', 'Alacak') ?? 0)),
      },
      {
        id: 'bakiye',
        baslik: 'Bakiye',
        hucre: (r) => paraFormat(Number(alan(r, 'bakiye', 'Bakiye') ?? 0)),
      },
      {
        id: 'tahsilat',
        baslik: 'Tahsilat',
        hucre: (r) => paraFormat(Number(alan(r, 'tahsilat', 'Tahsilat') ?? 0)),
      },
      {
        id: 'odeme',
        baslik: 'Ödeme',
        hucre: (r) => paraFormat(Number(alan(r, 'odeme', 'Odeme') ?? 0)),
      },
    ],
    [],
  )

  const hareketKolonlar: TableColumn<Satir>[] = useMemo(
    () => [
      { id: 'cari', baslik: 'Cari', hucre: (r) => String(alan(r, 'cariAdi', 'CariAdi') ?? '—') },
      {
        id: 'tarih',
        baslik: 'Tarih',
        hucre: (r) => tarihFormat(alan<string>(r, 'hareketTarihi', 'HareketTarihi')),
      },
      {
        id: 'tip',
        baslik: 'İşlem',
        hucre: (r) => String(alan(r, 'hareketTipi', 'HareketTipi') ?? '—'),
      },
      {
        id: 'borc',
        baslik: 'Borç',
        hucre: (r) => paraFormat(Number(alan(r, 'borc', 'Borc') ?? 0)),
      },
      {
        id: 'alacak',
        baslik: 'Alacak',
        hucre: (r) => paraFormat(Number(alan(r, 'alacak', 'Alacak') ?? 0)),
      },
      {
        id: 'bakiye',
        baslik: 'Bakiye',
        hucre: (r) => paraFormat(Number(alan(r, 'bakiye', 'Bakiye') ?? 0)),
      },
      { id: 'sube', baslik: 'Şube', hucre: (r) => String(alan(r, 'subeAdi', 'SubeAdi') ?? '—') },
    ],
    [],
  )

  function csvAktar() {
    if (sekme === 'ozet') {
      csvIndir(
        'cari-raporu',
        ['Cari No', 'Cari', 'Borç', 'Alacak', 'Bakiye', 'Tahsilat', 'Ödeme'],
        liste.map((r) => [
          String(alan(r, 'cariNo', 'CariNo') ?? ''),
          String(alan(r, 'cariAdi', 'CariAdi') ?? ''),
          Number(alan(r, 'borc', 'Borc') ?? 0),
          Number(alan(r, 'alacak', 'Alacak') ?? 0),
          Number(alan(r, 'bakiye', 'Bakiye') ?? 0),
          Number(alan(r, 'tahsilat', 'Tahsilat') ?? 0),
          Number(alan(r, 'odeme', 'Odeme') ?? 0),
        ]),
      )
    } else {
      csvIndir(
        'cari-hareket',
        ['Cari', 'Tarih', 'İşlem', 'Borç', 'Alacak', 'Bakiye', 'Şube'],
        liste.map((r) => [
          String(alan(r, 'cariAdi', 'CariAdi') ?? ''),
          tarihFormat(alan<string>(r, 'hareketTarihi', 'HareketTarihi')),
          String(alan(r, 'hareketTipi', 'HareketTipi') ?? ''),
          Number(alan(r, 'borc', 'Borc') ?? 0),
          Number(alan(r, 'alacak', 'Alacak') ?? 0),
          Number(alan(r, 'bakiye', 'Bakiye') ?? 0),
          String(alan(r, 'subeAdi', 'SubeAdi') ?? ''),
        ]),
      )
    }
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Cari raporu</h1>
          <p>Cari bakiyeleri, tahsilat ve ödemeler.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant={sekme === 'ozet' ? 'primary' : 'secondary'}
            onClick={() => {
              setSekme('ozet')
              f.setSayfa(1)
            }}
          >
            Özet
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
        </div>
      </div>

      <RaporFiltrePanel
        donem={f.donem}
        baslangicTarihi={f.baslangicTarihi}
        bitisTarihi={f.bitisTarihi}
        subeId={f.subeId}
        subeler={oturum?.Subeler ?? []}
        aktifFiltre={f.aktifFiltre}
        onDonem={f.setDonem}
        onBaslangic={f.setBaslangicTarihi}
        onBitis={f.setBitisTarihi}
        onSube={f.setSubeId}
        onTemizle={f.temizle}
        onSorgula={f.sorgula}
      />

      {hata ? <div className="hata">{hata}</div> : null}

      <div style={{ marginTop: '1rem' }}>
        <Table
          kolonlar={sekme === 'ozet' ? ozetKolonlar : hareketKolonlar}
          veriler={liste}
          anahtar={(r) =>
            Number(alan(r, 'id', 'Id') ?? alan(r, 'cariId', 'CariId') ?? 0)
          }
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

export default RaporCariSayfa
