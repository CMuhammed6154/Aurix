import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useSearchParams } from 'react-router-dom'
import type { FirmaOturumSube } from '../models/FirmaAyarlar'
import { dosyaOnizlemeBlobUrlAl } from '../services/DosyaService'
import { firmaMarkaYenile } from './useFirmaMarka'
import { firmaAyarGetir, firmaAyarGuncelle } from '../services/FirmaAyarService'
import {
  firmaSubeIletisimGuncelle,
  firmaTumSubeleriGetir,
} from '../services/KullaniciService'

export type FirmaAyarSekme =
  | 'firma'
  | 'iletisim'
  | 'logo'
  | 'sistem'
  | 'subeler'
  | 'tanimlamalar'
  | 'tema'

export const FIRMA_AYAR_SEKMELER: { id: FirmaAyarSekme; etiket: string }[] = [
  { id: 'firma', etiket: 'Firma Tanımları' },
  { id: 'iletisim', etiket: 'İletişim' },
  { id: 'logo', etiket: 'Logo' },
  { id: 'sistem', etiket: 'Sistem Ayarları' },
  { id: 'subeler', etiket: 'Şubeler' },
  { id: 'tanimlamalar', etiket: 'Tanımlamalar' },
  { id: 'tema', etiket: 'Görünüm' },
]

export type SubeIletisimForm = {
  YetkiliKisi: string
  Telefon: string
  Email: string
  Adres: string
  Il: string
  Ilce: string
  PostaKodu: string
  VergiDairesi: string
  VergiNo: string
}

const bosSubeForm: SubeIletisimForm = {
  YetkiliKisi: '',
  Telefon: '',
  Email: '',
  Adres: '',
  Il: '',
  Ilce: '',
  PostaKodu: '',
  VergiDairesi: '',
  VergiNo: '',
}

function sekmeAyikla(q: string | null): FirmaAyarSekme {
  return q === 'subeler' ||
    q === 'iletisim' ||
    q === 'logo' ||
    q === 'sistem' ||
    q === 'firma' ||
    q === 'tanimlamalar' ||
    q === 'tema'
    ? q
    : 'firma'
}

export function useFirmaAyarlari() {
  const [searchParams, setSearchParams] = useSearchParams()
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [sekme, setSekme] = useState<FirmaAyarSekme>(() =>
    sekmeAyikla(searchParams.get('sekme')),
  )
  const [subeler, setSubeler] = useState<FirmaOturumSube[]>([])
  const [duzenlenenSubeId, setDuzenlenenSubeId] = useState<number | null>(null)
  const [subeForm, setSubeForm] = useState<SubeIletisimForm>(bosSubeForm)

  const [firmaAdi, setFirmaAdi] = useState('')
  const [kisaAd, setKisaAd] = useState('')
  const [logoUrl, setLogoUrl] = useState('')
  const [logoOnizlemeUrl, setLogoOnizlemeUrl] = useState('')
  const [vergiDairesi, setVergiDairesi] = useState('')
  const [vergiNo, setVergiNo] = useState('')
  const [telefon, setTelefon] = useState('')
  const [email, setEmail] = useState('')
  const [webSitesi, setWebSitesi] = useState('')
  const [adres, setAdres] = useState('')
  const [il, setIl] = useState('')
  const [ilce, setIlce] = useState('')
  const [postaKodu, setPostaKodu] = useState('')
  const [varsayilanSubeId, setVarsayilanSubeId] = useState<number | null>(null)
  const [paraBirimi, setParaBirimi] = useState('TRY')
  const [tarihFormati, setTarihFormati] = useState('dd.MM.yyyy')

  useEffect(() => {
    let iptal = false
    let olusturulanBlob: string | null = null

    async function onizlemeYukle() {
      if (!logoUrl.trim()) {
        setLogoOnizlemeUrl('')
        return
      }

      const blobUrl = await dosyaOnizlemeBlobUrlAl(logoUrl.trim())
      if (iptal) {
        if (blobUrl?.startsWith('blob:')) URL.revokeObjectURL(blobUrl)
        return
      }

      if (blobUrl?.startsWith('blob:')) {
        olusturulanBlob = blobUrl
      }

      setLogoOnizlemeUrl(blobUrl ?? '')
    }

    void onizlemeYukle()
    return () => {
      iptal = true
      if (olusturulanBlob) URL.revokeObjectURL(olusturulanBlob)
    }
  }, [logoUrl])

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const [ayar, subeListesi] = await Promise.all([
          firmaAyarGetir(),
          firmaTumSubeleriGetir(),
        ])
        if (iptal) return

        setFirmaAdi(ayar.FirmaAdi)
        setKisaAd(ayar.KisaAd)
        setLogoUrl(ayar.LogoUrl)
        setVergiDairesi(ayar.VergiDairesi)
        setVergiNo(ayar.VergiNo)
        setTelefon(ayar.Telefon)
        setEmail(ayar.Email)
        setWebSitesi(ayar.WebSitesi)
        setAdres(ayar.Adres)
        setIl(ayar.Il)
        setIlce(ayar.Ilce)
        setPostaKodu(ayar.PostaKodu)
        setVarsayilanSubeId(ayar.VarsayilanSubeId)
        setParaBirimi(ayar.ParaBirimi || 'TRY')
        setTarihFormati(ayar.TarihFormati || 'dd.MM.yyyy')
        setSubeler(subeListesi)
      } catch (err) {
        if (!iptal) {
          setHata(err instanceof Error ? err.message : 'Firma ayarları yüklenemedi.')
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [])

  function sekmeDegistir(yeni: FirmaAyarSekme) {
    setSekme(yeni)
    if (yeni === 'firma') {
      setSearchParams({})
    } else {
      setSearchParams({ sekme: yeni })
    }
  }

  function firmaBilgiDegistir(alan: string, deger: string) {
    switch (alan) {
      case 'firmaAdi':
        setFirmaAdi(deger)
        break
      case 'kisaAd':
        setKisaAd(deger)
        break
      case 'logoUrl':
        setLogoUrl(deger)
        break
      case 'vergiDairesi':
        setVergiDairesi(deger)
        break
      case 'vergiNo':
        setVergiNo(deger)
        break
      case 'telefon':
        setTelefon(deger)
        break
      case 'email':
        setEmail(deger)
        break
      case 'webSitesi':
        setWebSitesi(deger)
        break
      default:
        break
    }
  }

  function adresDegistir(alan: string, deger: string) {
    switch (alan) {
      case 'adres':
        setAdres(deger)
        break
      case 'il':
        setIl(deger)
        break
      case 'ilce':
        setIlce(deger)
        break
      case 'postaKodu':
        setPostaKodu(deger)
        break
      default:
        break
    }
  }

  function logoYuklendi(erisimUrl: string) {
    setLogoUrl(erisimUrl)
    setBasari('Logo yüklendi. Kaydet ile ayarlara uygulayın.')
    setHata('')
  }

  function subeDuzenleAc(sube: FirmaOturumSube) {
    setDuzenlenenSubeId(sube.SubeId)
    setSubeForm({
      YetkiliKisi: sube.YetkiliKisi ?? '',
      Telefon: sube.Telefon ?? '',
      Email: sube.Email ?? '',
      Adres: sube.Adres ?? '',
      Il: sube.Il ?? '',
      Ilce: sube.Ilce ?? '',
      PostaKodu: sube.PostaKodu ?? '',
      VergiDairesi: sube.VergiDairesi ?? '',
      VergiNo: sube.VergiNo ?? '',
    })
    setBasari('')
    setHata('')
  }

  async function subeKaydet(subeId: number) {
    try {
      setKaydediliyor(true)
      setHata('')
      await firmaSubeIletisimGuncelle(subeId, subeForm)
      setBasari('Şube bilgileri güncellendi.')
      setDuzenlenenSubeId(null)
      setSubeler(await firmaTumSubeleriGetir())
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şube güncellenemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (sekme === 'subeler' || sekme === 'tanimlamalar' || sekme === 'tema') return

    if (!firmaAdi.trim()) {
      setHata('Firma adı zorunludur.')
      setSekme('firma')
      return
    }

    try {
      setKaydediliyor(true)
      setHata('')
      setBasari('')
      const guncel = await firmaAyarGuncelle({
        FirmaAdi: firmaAdi.trim(),
        KisaAd: kisaAd.trim(),
        LogoUrl: logoUrl.trim(),
        VergiDairesi: vergiDairesi.trim(),
        VergiNo: vergiNo.trim(),
        Telefon: telefon.trim(),
        Email: email.trim(),
        WebSitesi: webSitesi.trim(),
        Adres: adres.trim(),
        Il: il.trim(),
        Ilce: ilce.trim(),
        PostaKodu: postaKodu.trim(),
        VarsayilanSubeId: varsayilanSubeId,
        ParaBirimi: paraBirimi,
        TarihFormati: tarihFormati,
      })
      setFirmaAdi(guncel.FirmaAdi)
      void firmaMarkaYenile()
      setBasari('Firma bilgileri güncellendi.')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return {
    yukleniyor,
    kaydediliyor,
    hata,
    basari,
    sekme,
    sekmeDegistir,
    subeler,
    duzenlenenSubeId,
    setDuzenlenenSubeId,
    subeForm,
    setSubeForm,
    firmaAdi,
    kisaAd,
    logoUrl,
    logoOnizlemeUrl,
    vergiDairesi,
    vergiNo,
    telefon,
    email,
    webSitesi,
    adres,
    il,
    ilce,
    postaKodu,
    varsayilanSubeId,
    setVarsayilanSubeId,
    paraBirimi,
    setParaBirimi,
    tarihFormati,
    setTarihFormati,
    firmaBilgiDegistir,
    adresDegistir,
    logoYuklendi,
    subeDuzenleAc,
    subeKaydet,
    kaydet,
  }
}
