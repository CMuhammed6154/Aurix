import { useCallback, useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { kanonikModulAdi, type LisansPaketi } from '../models/LisansPaketi'
import {
  lisansPaketiGuncelle,
  lisansPaketiModulleriniGetir,
  lisansPaketiOlustur,
  lisansPaketiPasifYap,
  lisansPaketiSil,
  lisansPaketleriniGetir,
} from '../services/LisansPaketiService'

export function useLisansPaketleri() {
  const [paketler, setPaketler] = useState<LisansPaketi[]>([])
  const [modulSecenekleri, setModulSecenekleri] = useState<string[]>([])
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

  useEffect(() => {
    void (async () => {
      try {
        setModulSecenekleri(await lisansPaketiModulleriniGetir())
      } catch {
        // Modül listesi alınamazsa form boş seçenekle açılır; paket işlemleri etkilenmez.
        setModulSecenekleri([])
      }
    })()
  }, [])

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
    // Kapatılırken, eski paketlerde kalmış olabilecek görünen-ad biçimli kopyalar da
    // (örn. "Ürün") aynı kanonik koda eşleniyorsa birlikte temizlenir.
    setModulListesi((onceki) =>
      secili
        ? [...onceki.filter((m) => kanonikModulAdi(m) !== modul), modul]
        : onceki.filter((m) => kanonikModulAdi(m) !== modul),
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

  return {
    paketler,
    modulSecenekleri,
    yukleniyor,
    hata,
    basari,
    formAcik,
    duzenlenen,
    kaydediliyor,
    paketAdi,
    aciklama,
    maksimumKullaniciSayisi,
    maksimumSubeSayisi,
    modulListesi,
    aktifMi,
    setPaketAdi,
    setAciklama,
    setMaksimumKullaniciSayisi,
    setMaksimumSubeSayisi,
    setAktifMi,
    formuSifirla,
    yeniAc,
    duzenleAc,
    modulToggle,
    kaydet,
    pasifYap,
    sil,
  }
}
