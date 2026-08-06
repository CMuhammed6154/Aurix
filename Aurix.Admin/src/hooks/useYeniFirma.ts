import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import type { LisansPaketi } from '../models/LisansPaketi'
import { firmaGetir, firmaGuncelle, firmaOlustur } from '../services/FirmaServisi'
import { lisansPaketleriniGetir } from '../services/LisansPaketiService'

export function useYeniFirma() {
  const navigate = useNavigate()
  const { id } = useParams()
  const duzenlemeId = id ? Number(id) : null
  const duzenlemeModu = duzenlemeId !== null && !Number.isNaN(duzenlemeId)

  const [firmaAdi, setFirmaAdi] = useState('')
  const [altAlanAdi, setAltAlanAdi] = useState('')
  const [veritabaniAdi, setVeritabaniAdi] = useState('')
  const [paketler, setPaketler] = useState<LisansPaketi[]>([])
  const [lisansPaketiId, setLisansPaketiId] = useState('')
  const [ilkSubeAdi, setIlkSubeAdi] = useState('Merkez')
  const [yoneticiAdSoyad, setYoneticiAdSoyad] = useState('')
  const [yoneticiEmail, setYoneticiEmail] = useState('')
  const [yoneticiSifre, setYoneticiSifre] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [yukleniyor, setYukleniyor] = useState(duzenlemeModu)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})

  const secilenPaket = paketler.find((p) => p.Id === lisansPaketiId) ?? null

  useEffect(() => {
    if (duzenlemeModu) return

    let iptal = false
    async function paketleriYukle() {
      try {
        const veri = await lisansPaketleriniGetir(true)
        if (iptal) return
        setPaketler(veri)
        const standart = veri.find((p) => p.PaketAdi === 'Standart')
        setLisansPaketiId(standart?.Id ?? veri[0]?.Id ?? '')
      } catch {
        if (!iptal) setHata('Lisans paketleri yüklenemedi.')
      }
    }
    void paketleriYukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeModu])

  useEffect(() => {
    if (duzenlemeId === null || Number.isNaN(duzenlemeId)) return

    const hedefId = duzenlemeId
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const firma = await firmaGetir(hedefId)
        if (!iptal) {
          setFirmaAdi(firma.FirmaAdi)
          setAltAlanAdi(firma.AltAlanAdi)
          setVeritabaniAdi(firma.VeritabaniAdi)
          setAktifMi(firma.AktifMi)
        }
      } catch {
        if (!iptal) setHata('Firma bilgileri yüklenemedi.')
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeId])

  function dogrula(): string | null {
    const hatalar: Record<string, string> = {}
    if (!firmaAdi.trim()) hatalar.firmaAdi = 'Firma adı zorunludur.'
    if (!altAlanAdi.trim()) hatalar.altAlanAdi = 'Alt alan adı zorunludur.'
    else if (!/^[a-z][a-z0-9_]*$/.test(altAlanAdi)) {
      hatalar.altAlanAdi =
        'Küçük harfle başlamalı; yalnızca a-z, 0-9 ve _ kullanılabilir.'
    }
    if (!duzenlemeModu) {
      if (!lisansPaketiId) hatalar.lisansPaketiId = 'Lisans paketi seçimi zorunludur.'
      if (!ilkSubeAdi.trim()) hatalar.ilkSubeAdi = 'İlk şube adı zorunludur.'
      if (!yoneticiAdSoyad.trim()) hatalar.yoneticiAdSoyad = 'Yönetici ad soyad zorunludur.'
      if (!yoneticiEmail.trim()) {
        hatalar.yoneticiEmail = 'Yönetici e-posta zorunludur.'
      } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(yoneticiEmail.trim())) {
        hatalar.yoneticiEmail =
          'Geçersiz e-posta adresi. @ işareti içeren geçerli bir adres girin (örn. ornek@firma.com).'
      }
      if (yoneticiSifre.trim().length < 8) {
        hatalar.yoneticiSifre = 'Şifre en az 8 karakter olmalıdır.'
      } else if (!/[A-ZÇĞİÖŞÜ]/.test(yoneticiSifre) || !/[a-zçğıöşü]/.test(yoneticiSifre) || !/\d/.test(yoneticiSifre)) {
        hatalar.yoneticiSifre = 'Şifre en az bir büyük harf, bir küçük harf ve bir rakam içermelidir.'
      }
    }
    setAlanHatalari(hatalar)
    const ilk = Object.values(hatalar)[0]
    return ilk ?? null
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setBasari('')
    const dogrulamaHatasi = dogrula()
    if (dogrulamaHatasi) {
      setHata(dogrulamaHatasi)
      return
    }

    setKaydediliyor(true)
    setHata('')

    try {
      if (duzenlemeModu && duzenlemeId !== null) {
        await firmaGuncelle(duzenlemeId, {
          FirmaAdi: firmaAdi.trim(),
          AltAlanAdi: altAlanAdi.trim(),
          VeritabaniAdi: veritabaniAdi,
          AktifMi: aktifMi,
        })
        setBasari('Firma güncellendi.')
        navigate(`/yonetim/firmalar/detay/${duzenlemeId}`)
      } else {
        const olusan = await firmaOlustur({
          FirmaAdi: firmaAdi.trim(),
          AltAlanAdi: altAlanAdi.trim(),
          LisansPaketiId: lisansPaketiId,
          IlkSubeAdi: ilkSubeAdi.trim(),
          YoneticiAdSoyad: yoneticiAdSoyad.trim(),
          YoneticiEmail: yoneticiEmail.trim(),
          YoneticiSifre: yoneticiSifre,
        })
        setBasari('Firma oluşturuldu.')
        navigate(`/yonetim/firmalar/detay/${olusan.Id}`)
      }
    } catch (err) {
      const mesaj = err instanceof Error ? err.message.trim() : ''
      if (mesaj) {
        // API JSON zarfı gelirse mesaj/hatalar alanını çıkar
        if (mesaj.startsWith('{')) {
          try {
            const json = JSON.parse(mesaj) as {
              mesaj?: string
              Mesaj?: string
              hatalar?: string[]
              detail?: string
              title?: string
            }
            const cozulmus =
              (json.hatalar?.length ? json.hatalar.join(' ') : '') ||
              json.mesaj ||
              json.Mesaj ||
              json.detail ||
              json.title ||
              ''
            setHata(
              cozulmus ||
                (duzenlemeModu ? 'Firma güncellenemedi.' : 'Firma oluşturulamadı.'),
            )
            return
          } catch {
            /* düz metin gibi kullan */
          }
        }
        setHata(mesaj)
        return
      }
      setHata(duzenlemeModu ? 'Firma güncellenemedi.' : 'Firma oluşturulamadı.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return {
    duzenlemeModu,
    firmaAdi,
    setFirmaAdi,
    altAlanAdi,
    setAltAlanAdi,
    veritabaniAdi,
    paketler,
    lisansPaketiId,
    setLisansPaketiId,
    ilkSubeAdi,
    setIlkSubeAdi,
    yoneticiAdSoyad,
    setYoneticiAdSoyad,
    yoneticiEmail,
    setYoneticiEmail,
    yoneticiSifre,
    setYoneticiSifre,
    aktifMi,
    setAktifMi,
    kaydediliyor,
    yukleniyor,
    hata,
    basari,
    alanHatalari,
    secilenPaket,
    kaydet,
  }
}
