import { useCallback, useEffect, useState } from 'react'
import { Badge, Button, FormField, Input, Table, useToast, type TableColumn } from '../ui'
import {
  masrafKategorileriGetir,
  masrafKategorisiGuncelle,
  masrafKategorisiOlustur,
  type MasrafKategorisi,
} from '../../services/MasrafService'

/** Ayarlar > Tanımlamalar içinde masraf kategorileri (kullanılmış kategori silinmez, pasife alınır). */
function MasrafKategorileriPaneli() {
  const toast = useToast()
  const [liste, setListe] = useState<MasrafKategorisi[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kod, setKod] = useState('')
  const [ad, setAd] = useState('')
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    try {
      setListe(await masrafKategorileriGetir())
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kategoriler alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [toast])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function ekle() {
    if (!kod.trim() || !ad.trim()) return toast.hata('Kod ve ad zorunludur.')
    setIslemde(true)
    try {
      await masrafKategorisiOlustur({ Kod: kod.trim(), Ad: ad.trim() })
      setKod('')
      setAd('')
      toast.basari('Masraf kategorisi eklendi.')
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Eklenemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function aktiflikDegistir(k: MasrafKategorisi) {
    try {
      await masrafKategorisiGuncelle(k.Id, { Kod: k.Kod, Ad: k.Ad, AktifMi: !k.AktifMi })
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Güncellenemedi.')
    }
  }

  const kolonlar: TableColumn<MasrafKategorisi>[] = [
    { id: 'kod', baslik: 'Kod', hucre: (k) => k.Kod },
    { id: 'ad', baslik: 'Ad', hucre: (k) => k.Ad },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (k) => <Badge variant={k.AktifMi ? 'success' : 'neutral'}>{k.AktifMi ? 'Aktif' : 'Pasif'}</Badge>,
    },
  ]

  return (
    <>
      <h3 className="ax-form-section__title" style={{ marginTop: 28 }}>
        Masraf Kategorileri
      </h3>
      <p className="ax-text-muted">Masraf/Gider ekranında seçilir. Aynı Kod bir kez kullanılabilir.</p>
      <div className="ax-form-grid" style={{ marginBottom: 16 }}>
        <FormField label="Kod" htmlFor="mkKod">
          <Input id="mkKod" value={kod} onChange={(e) => setKod(e.target.value)} maxLength={50} />
        </FormField>
        <FormField label="Ad" htmlFor="mkAd">
          <Input id="mkAd" value={ad} onChange={(e) => setAd(e.target.value)} maxLength={150} />
        </FormField>
        <div className="ax-field--full">
          <Button type="button" variant="primary" onClick={() => void ekle()} disabled={islemde}>
            Kategori ekle
          </Button>
        </div>
      </div>
      <Table
        baslik="Masraf Kategorileri"
        kolonlar={kolonlar}
        veriler={liste}
        anahtar={(k) => k.Id}
        yukleniyorMu={yukleniyor}
        satirAksiyon={(k) => (
          <Button type="button" size="sm" variant="secondary" onClick={() => void aktiflikDegistir(k)}>
            {k.AktifMi ? 'Pasife al' : 'Aktifleştir'}
          </Button>
        )}
      />
    </>
  )
}

export default MasrafKategorileriPaneli
