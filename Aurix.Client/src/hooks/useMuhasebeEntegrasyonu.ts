import { useCallback, useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import type { MuhasebeGonderimKaydi } from '../models/MuhasebeEntegrasyonu'
import {
  muhasebeAyarGetir,
  muhasebeAyarGuncelle,
  muhasebeKuyrukListele,
  muhasebeYenidenDene,
} from '../services/MuhasebeEntegrasyonuService'

export function useMuhasebeEntegrasyonu() {
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')

  const [id, setId] = useState(0)
  const [saglayici, setSaglayici] = useState('Yok')
  const [aktifMi, setAktifMi] = useState(false)
  const [otomatikGonderimMi, setOtomatikGonderimMi] = useState(true)
  const [apiUrl, setApiUrl] = useState('')
  const [kullaniciAdi, setKullaniciAdi] = useState('')
  const [firmaKodu, setFirmaKodu] = useState('')
  const [ekBilgi, setEkBilgi] = useState('')
  const [apiAnahtari, setApiAnahtari] = useState('')
  const [sifre, setSifre] = useState('')
  const [apiAnahtariTanimliMi, setApiAnahtariTanimliMi] = useState(false)
  const [sifreTanimliMi, setSifreTanimliMi] = useState(false)

  const [kuyruk, setKuyruk] = useState<MuhasebeGonderimKaydi[]>([])
  const [kuyrukYukleniyor, setKuyrukYukleniyor] = useState(false)
  const [kuyrukDurumFiltre, setKuyrukDurumFiltre] = useState('')
  const [yenidenDenenenId, setYenidenDenenenId] = useState<number | null>(null)

  const yukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      const ayar = await muhasebeAyarGetir()
      setId(ayar.Id)
      setSaglayici(ayar.Saglayici)
      setAktifMi(ayar.AktifMi)
      setOtomatikGonderimMi(ayar.OtomatikGonderimMi)
      setApiUrl(ayar.ApiUrl)
      setKullaniciAdi(ayar.KullaniciAdi)
      setFirmaKodu(ayar.FirmaKodu)
      setEkBilgi(ayar.EkBilgi)
      setApiAnahtariTanimliMi(ayar.ApiAnahtariTanimliMi)
      setSifreTanimliMi(ayar.SifreTanimliMi)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Ayar yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [])

  const kuyruguYukle = useCallback(async (durum: string) => {
    try {
      setKuyrukYukleniyor(true)
      const sonuc = await muhasebeKuyrukListele(durum || null, 1, 20)
      setKuyruk(sonuc.veriler)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Gönderim kuyruğu yüklenemedi.')
    } finally {
      setKuyrukYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    void kuyruguYukle(kuyrukDurumFiltre)
  }, [kuyruguYukle, kuyrukDurumFiltre])

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')
    setBasari('')
    try {
      const ayar = await muhasebeAyarGuncelle({
        Saglayici: saglayici,
        AktifMi: aktifMi,
        OtomatikGonderimMi: otomatikGonderimMi,
        ApiUrl: apiUrl,
        KullaniciAdi: kullaniciAdi,
        FirmaKodu: firmaKodu,
        EkBilgi: ekBilgi,
        ApiAnahtari: apiAnahtari === '' ? undefined : apiAnahtari,
        Sifre: sifre === '' ? undefined : sifre,
      })
      setId(ayar.Id)
      setApiAnahtariTanimliMi(ayar.ApiAnahtariTanimliMi)
      setSifreTanimliMi(ayar.SifreTanimliMi)
      setApiAnahtari('')
      setSifre('')
      setBasari('Muhasebe entegrasyon ayarı kaydedildi.')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function yenidenDene(kayitId: number) {
    setYenidenDenenenId(kayitId)
    setHata('')
    try {
      await muhasebeYenidenDene(kayitId)
      await kuyruguYukle(kuyrukDurumFiltre)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Yeniden gönderim başarısız.')
    } finally {
      setYenidenDenenenId(null)
    }
  }

  return {
    yukleniyor,
    kaydediliyor,
    hata,
    basari,
    id,
    saglayici,
    aktifMi,
    otomatikGonderimMi,
    apiUrl,
    kullaniciAdi,
    firmaKodu,
    ekBilgi,
    apiAnahtari,
    sifre,
    apiAnahtariTanimliMi,
    sifreTanimliMi,
    setSaglayici,
    setAktifMi,
    setOtomatikGonderimMi,
    setApiUrl,
    setKullaniciAdi,
    setFirmaKodu,
    setEkBilgi,
    setApiAnahtari,
    setSifre,
    kaydet,
    kuyruk,
    kuyrukYukleniyor,
    kuyrukDurumFiltre,
    setKuyrukDurumFiltre,
    yenidenDenenenId,
    yenidenDene,
  }
}
