import { useCallback, useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import Bildirim from '../components/Bildirim'
import LisansPaketiForm from '../components/LisansPaketiForm'
import {
  Badge,
  Dialog,
  Dropdown,
  Table,
  type TableColumn,
} from '../components/ui'
import type { LisansPaketi } from '../models/LisansPaketi'
import {
  lisansPaketiGuncelle,
  lisansPaketiOlustur,
  lisansPaketiPasifYap,
  lisansPaketiSil,
  lisansPaketleriniGetir,
} from '../services/LisansPaketiService'

const FORM_ID = 'lisans-paketi-form'

function LisansPaketleri() {
  const [paketler, setPaketler] = useState<LisansPaketi[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenen, setDuzenlenen] = useState<LisansPaketi | null>(null)
  const [kaydediliyor, setKaydediliyor] = useState(false)

  const [paketAdi, setPaketAdi] = useState('')
  const [aciklama, setAciklama] = useState('')
  const [maksimumKullaniciSayisi, setMaksimumKullaniciSayisi] = useState(1)
  const [maksimumSubeSayisi, setMaksimumSubeSayisi] = useState(1)
  const [modulListesi, setModulListesi] = useState<string[]>([])
  const [aktifMi, setAktifMi] = useState(true)

  const yukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      setPaketler(await lisansPaketleriniGetir(false))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Lisans paketleri yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    void yukle()
  }, [yukle])

  function formuSifirla() {
    setFormAcik(false)
    setDuzenlenen(null)
    setPaketAdi('')
    setAciklama('')
    setMaksimumKullaniciSayisi(1)
    setMaksimumSubeSayisi(1)
    setModulListesi([])
    setAktifMi(true)
  }

  function yeniAc() {
    formuSifirla()
    setFormAcik(true)
    setBasari('')
    setHata('')
  }

  function duzenleAc(paket: LisansPaketi) {
    setDuzenlenen(paket)
    setFormAcik(true)
    setPaketAdi(paket.PaketAdi)
    setAciklama(paket.Aciklama)
    setMaksimumKullaniciSayisi(paket.MaksimumKullaniciSayisi)
    setMaksimumSubeSayisi(paket.MaksimumSubeSayisi)
    setModulListesi([...paket.ModulListesi])
    setAktifMi(paket.AktifMi)
    setBasari('')
    setHata('')
  }

  function modulToggle(modul: string, secili: boolean) {
    setModulListesi((onceki) =>
      secili ? [...onceki, modul] : onceki.filter((m) => m !== modul),
    )
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (!paketAdi.trim()) {
      setHata('Paket adı zorunludur.')
      return
    }

    setKaydediliyor(true)
    setHata('')
    setBasari('')
    const istek = {
      PaketAdi: paketAdi.trim(),
      Aciklama: aciklama.trim(),
      MaksimumKullaniciSayisi: maksimumKullaniciSayisi,
      MaksimumSubeSayisi: maksimumSubeSayisi,
      ModulListesi: modulListesi,
      AktifMi: aktifMi,
    }

    try {
      if (duzenlenen) {
        await lisansPaketiGuncelle(duzenlenen.Id, istek)
        setBasari('Paket güncellendi.')
      } else {
        await lisansPaketiOlustur(istek)
        setBasari('Paket oluşturuldu.')
      }
      formuSifirla()
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function pasifYap(paket: LisansPaketi) {
    if (!window.confirm(`"${paket.PaketAdi}" paketini pasif yapmak istiyor musunuz?`)) {
      return
    }
    try {
      setHata('')
      setBasari('')
      await lisansPaketiPasifYap(paket.Id)
      setBasari('Paket pasif yapıldı.')
      if (duzenlenen?.Id === paket.Id) {
        formuSifirla()
      }
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Pasif yapılamadı.')
    }
  }

  async function sil(paket: LisansPaketi) {
    if (
      !window.confirm(
        `"${paket.PaketAdi}" paketini kalıcı olarak silmek istiyor musunuz? Bu işlem geri alınamaz.`,
      )
    ) {
      return
    }
    try {
      setHata('')
      setBasari('')
      await lisansPaketiSil(paket.Id)
      setBasari('Paket silindi.')
      if (duzenlenen?.Id === paket.Id) {
        formuSifirla()
      }
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Paket silinemedi.')
    }
  }

  const kolonlar: TableColumn<LisansPaketi>[] = [
    {
      id: 'ad',
      baslik: 'Paket Adı',
      hucre: (p) => (
        <div className="ax-lisans-ozet">
          <strong>{p.PaketAdi}</strong>
          {p.Aciklama ? (
            <span className="ax-text-muted">{p.Aciklama}</span>
          ) : null}
        </div>
      ),
    },
    {
      id: 'maxKullanici',
      baslik: 'Max Kullanıcı',
      hucre: (p) => p.MaksimumKullaniciSayisi,
    },
    {
      id: 'maxSube',
      baslik: 'Max Şube',
      hucre: (p) => p.MaksimumSubeSayisi,
    },
    {
      id: 'moduller',
      baslik: 'Modüller',
      gizle: 'md',
      hucre: (p) =>
        p.ModulListesi.length > 0 ? p.ModulListesi.join(', ') : '—',
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (p) => (
        <Badge variant={p.AktifMi ? 'success' : 'neutral'}>
          {p.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <Table
        baslik="Lisans Paketleri"
        kolonlar={kolonlar}
        veriler={paketler}
        anahtar={(p) => p.Id}
        yukleniyorMu={yukleniyor}
        islemBaslik="İşlem"
        ustAksiyon={
          <button type="button" className="ax-btn ax-btn--primary" onClick={yeniAc}>
            Yeni Paket
          </button>
        }
        satirAksiyon={(p) => (
          <Dropdown
            ariaLabel={`${p.PaketAdi} işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'duzenle',
                label: 'Düzenle',
                onClick: () => duzenleAc(p),
              },
              {
                id: 'pasif',
                label: 'Pasif Yap',
                dangerMi: true,
                disabledMi: !p.AktifMi,
                onClick: () => void pasifYap(p),
              },
              { id: 'sep', label: '', ayiriciMi: true },
              {
                id: 'sil',
                label: 'Sil',
                dangerMi: true,
                onClick: () => void sil(p),
              },
            ]}
          />
        )}
        bosBaslik="Paket bulunamadı"
        bosAciklama="Henüz lisans paketi tanımlanmamış."
      />

      <Dialog
        acik={formAcik}
        onKapat={formuSifirla}
        baslik={duzenlenen ? 'Paket Düzenle' : 'Yeni Paket'}
        boyut="lg"
        kaydediliyorMu={kaydediliyor}
        onKaydet={() => {
          const form = document.getElementById(FORM_ID) as HTMLFormElement | null
          form?.requestSubmit()
        }}
      >
        <LisansPaketiForm
          formId={FORM_ID}
          paketAdi={paketAdi}
          aciklama={aciklama}
          maksimumKullaniciSayisi={maksimumKullaniciSayisi}
          maksimumSubeSayisi={maksimumSubeSayisi}
          modulListesi={modulListesi}
          aktifMi={aktifMi}
          onPaketAdi={setPaketAdi}
          onAciklama={setAciklama}
          onMaksimumKullaniciSayisi={setMaksimumKullaniciSayisi}
          onMaksimumSubeSayisi={setMaksimumSubeSayisi}
          onModulToggle={modulToggle}
          onAktifMi={setAktifMi}
          onSubmit={(e) => void kaydet(e)}
        />
      </Dialog>
    </div>
  )
}

export default LisansPaketleri
