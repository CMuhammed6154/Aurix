import { useCallback, useEffect, useState } from 'react'
import { Badge, Button, Loading, Table, type TableColumn } from '../../../components/ui'
import { firmaLoglariGetir, type FirmaLogKaydi } from '../../../services/FirmaLogService'

/** Firma yöneticisi için işlem (denetim) geçmişi: kim, ne zaman, ne yaptı. */
function IslemGecmisi() {
  const [liste, setListe] = useState<FirmaLogKaydi[]>([])
  const [sayfa, setSayfa] = useState(1)
  const [toplamSayfa, setToplamSayfa] = useState(1)
  const [toplam, setToplam] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const s = await firmaLoglariGetir(sayfa)
      setListe(s.veriler)
      setToplamSayfa(Math.max(1, s.toplamSayfa))
      setToplam(s.toplamKayit)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'İşlem geçmişi alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [sayfa])

  useEffect(() => {
    void yukle()
  }, [yukle])

  const kolonlar: TableColumn<FirmaLogKaydi>[] = [
    { id: 'tarih', baslik: 'Tarih', hucre: (l) => new Date(l.OlusturmaTarihi).toLocaleString('tr-TR') },
    { id: 'kullanici', baslik: 'Kullanıcı', hucre: (l) => l.KullaniciAdi || '—' },
    { id: 'modul', baslik: 'Modül', hucre: (l) => (l.Modul ? <Badge variant="neutral">{l.Modul}</Badge> : '—') },
    { id: 'islem', baslik: 'Ne yaptı', hucre: (l) => l.Islem },
    { id: 'aciklama', baslik: 'Detay', hucre: (l) => l.Aciklama },
    {
      id: 'sonuc',
      baslik: 'Sonuç',
      hucre: (l) => <Badge variant={l.BasariliMi ? 'success' : 'danger'}>{l.BasariliMi ? 'Başarılı' : 'Hatalı'}</Badge>,
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>İşlem Geçmişi</h1>
          <p>Hangi kullanıcının, ne zaman, hangi modülde ne yaptığı ({toplam} kayıt).</p>
        </div>
      </div>
      {hata && <div className="hata">{hata}</div>}
      {yukleniyor ? <Loading /> : <Table kolonlar={kolonlar} veriler={liste} anahtar={(l) => l.Id} />}
      <div className="ax-islem-grup" style={{ marginTop: '1rem' }}>
        <Button variant="outline" disabled={sayfa <= 1} onClick={() => setSayfa((s) => s - 1)}>
          Önceki
        </Button>
        <span className="ax-text-muted">
          {sayfa} / {toplamSayfa}
        </span>
        <Button variant="outline" disabled={sayfa >= toplamSayfa} onClick={() => setSayfa((s) => s + 1)}>
          Sonraki
        </Button>
      </div>
    </div>
  )
}

export default IslemGecmisi
