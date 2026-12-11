import { useCallback, useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Badge, Button, FormField, Input, Loading, Table, type TableColumn } from '../../../components/ui'
import { carileriGetir } from '../../../services/CariService'
import type { CariListe } from '../../../models/Cari'
import { csvIndir } from '../../../utils/csvDisaAktar'

const para = (n: number) =>
  n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })

/**
 * Toptancı hesapları: tedarikçi olarak işaretli carilerin güncel bakiyeleri.
 * Bakiye = Borç − Alacak; pozitif ise toptancı bize borçlu, negatif ise biz toptancıya borçluyuz.
 */
function ToptancilarSayfa() {
  const gezin = useNavigate()
  const [liste, setListe] = useState<CariListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [arama, setArama] = useState('')
  const [yalnizBakiyeli, setYalnizBakiyeli] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const s = await carileriGetir({ tedarikciMi: true, aktifMi: true, arama, sayfa: 1, sayfaBoyutu: 500 })
      setListe(s.veriler)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Toptancılar alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [arama])

  useEffect(() => {
    const t = setTimeout(() => void yukle(), 250)
    return () => clearTimeout(t)
  }, [yukle])

  const gorunen = useMemo(
    () => (yalnizBakiyeli ? liste.filter((c) => Math.abs(c.Bakiye) > 0.005) : liste),
    [liste, yalnizBakiyeli],
  )
  const bizeBorclu = gorunen.filter((c) => c.Bakiye > 0).reduce((t, c) => t + c.Bakiye, 0)
  const biziBorclu = gorunen.filter((c) => c.Bakiye < 0).reduce((t, c) => t + -c.Bakiye, 0)

  const kolonlar: TableColumn<CariListe>[] = [
    { id: 'no', baslik: 'Cari No', hucre: (c) => c.CariNo },
    { id: 'ad', baslik: 'Toptancı', hucre: (c) => c.GorunenAd },
    { id: 'tel', baslik: 'Telefon', hucre: (c) => c.Telefon || '—' },
    { id: 'grup', baslik: 'Grup', hucre: (c) => c.CariGrubuAdi || c.CariGrubu || '—' },
    {
      id: 'bakiye',
      baslik: 'Bakiye (TRY)',
      hucre: (c) => (
        <Badge variant={c.Bakiye < 0 ? 'warning' : c.Bakiye > 0 ? 'info' : 'neutral'}>
          {para(Math.abs(c.Bakiye))} {c.Bakiye < 0 ? 'Borcumuz' : c.Bakiye > 0 ? 'Alacağımız' : ''}
        </Badge>
      ),
    },
    {
      id: 'islem',
      baslik: '',
      hucre: (c) => (
        <Button size="sm" variant="outline" onClick={() => gezin(`/firma/cari/${c.Id}`)}>
          Hesap / Ekstre
        </Button>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Toptancılar</h1>
          <p>Tedarikçi olarak işaretli carilerin güncel bakiyeleri. Yeni toptancı için cari kartında “Tedarikçi” rolünü seçin.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={gorunen.length === 0}
            onClick={() =>
              csvIndir('toptancilar', [
                { baslik: 'Cari No', deger: (c) => c.CariNo },
                { baslik: 'Toptancı', deger: (c) => c.GorunenAd },
                { baslik: 'Telefon', deger: (c) => c.Telefon },
                { baslik: 'Bakiye', deger: (c) => c.Bakiye },
              ], gorunen)
            }
          >
            Excel'e Aktar
          </Button>
          <Button variant="primary" onClick={() => gezin('/firma/cari/yeni')}>
            Yeni Cari
          </Button>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Ara" htmlFor="topArama">
            <Input id="topArama" placeholder="Ad, cari no veya telefon" value={arama} onChange={(e) => setArama(e.target.value)} />
          </FormField>
          <FormField label="Yalnızca bakiyesi olanlar" htmlFor="topBakiyeli">
            <input
              id="topBakiyeli"
              type="checkbox"
              checked={yalnizBakiyeli}
              onChange={(e) => setYalnizBakiyeli(e.target.checked)}
            />
          </FormField>
        </div>
      </div>

      <p>
        Toplam borcumuz: <strong>{para(biziBorclu)} TRY</strong> · Toplam alacağımız: <strong>{para(bizeBorclu)} TRY</strong>
      </p>

      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={gorunen} anahtar={(c) => c.Id} />}
    </div>
  )
}

export default ToptancilarSayfa
