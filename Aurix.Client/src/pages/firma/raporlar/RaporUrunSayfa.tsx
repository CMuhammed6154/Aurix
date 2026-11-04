import { useEffect, useMemo, useState } from 'react'
import { useAuth } from '../../../auth/AuthContext'
import RaporCubukGrafik from '../../../components/rapor/RaporCubukGrafik'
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
  useRaporFiltre,
} from '../../../hooks/useRaporFiltre'
import { csvIndir, raporGetir, raporSayfaOku } from '../../../services/RaporService'

type Satir = Record<string, unknown>

function RaporUrunSayfa() {
  const { oturum } = useAuth()
  const f = useRaporFiltre('BuAy')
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
        const ham = await raporGetir<unknown>('urun', f.filtre)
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
  }, [f.filtre, f.tetik, f.donem, f.baslangicTarihi, f.bitisTarihi])

  const kolonlar: TableColumn<Satir>[] = useMemo(
    () => [
      { id: 'kod', baslik: 'Ürün kodu', hucre: (r) => String(alan(r, 'urunNo', 'UrunNo') ?? '—') },
      { id: 'ad', baslik: 'Ürün', hucre: (r) => String(alan(r, 'urunAdi', 'UrunAdi') ?? '—') },
      {
        id: 'miktar',
        baslik: 'Satış miktarı',
        hucre: (r) => paraFormat(Number(alan(r, 'satisMiktari', 'SatisMiktari') ?? 0)),
      },
      {
        id: 'toplam',
        baslik: 'Satış toplamı',
        hucre: (r) => paraFormat(Number(alan(r, 'satisToplami', 'SatisToplami') ?? 0)),
      },
      {
        id: 'adet',
        baslik: 'Satış sayısı',
        hucre: (r) => String(alan(r, 'satisSayisi', 'SatisSayisi') ?? 0),
      },
    ],
    [],
  )

  const grafik = liste.slice(0, 10).map((r) => ({
    etiket: String(alan(r, 'urunAdi', 'UrunAdi') ?? alan(r, 'urunNo', 'UrunNo') ?? '—'),
    deger: Number(alan(r, 'satisToplami', 'SatisToplami') ?? 0),
  }))

  function csvAktar() {
    csvIndir(
      'urun-satis-raporu',
      ['Ürün kodu', 'Ürün', 'Satış miktarı', 'Satış toplamı', 'Satış sayısı'],
      liste.map((r) => [
        String(alan(r, 'urunNo', 'UrunNo') ?? ''),
        String(alan(r, 'urunAdi', 'UrunAdi') ?? ''),
        Number(alan(r, 'satisMiktari', 'SatisMiktari') ?? 0),
        Number(alan(r, 'satisToplami', 'SatisToplami') ?? 0),
        Number(alan(r, 'satisSayisi', 'SatisSayisi') ?? 0),
      ]),
    )
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Ürün raporu</h1>
          <p>En çok satılan ürünler (tamamlanmış satışlar).</p>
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
        <RaporCubukGrafik baslik="En çok satılan ürünler (sayfa)" veri={grafik} />
      </div>

      <div style={{ marginTop: '1rem' }}>
        <Table
          kolonlar={kolonlar}
          veriler={liste}
          anahtar={(r) => Number(alan(r, 'urunId', 'UrunId') ?? 0)}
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

export default RaporUrunSayfa
