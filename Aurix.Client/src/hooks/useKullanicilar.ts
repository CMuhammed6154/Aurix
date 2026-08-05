import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import type {
  FirmaKullanici,
  FirmaOturumSube,
  FirmaRol,
} from '../models/FirmaAyarlar'
import {
  firmaSubeleriniGetir,
  kullaniciGuncelle,
  kullaniciOlustur,
  kullaniciPasifYap,
  kullaniciSifreDegistir,
  kullanicilariGetir,
} from '../services/kullaniciApi'
import { rolleriGetir } from '../services/RolService'

export type DurumFiltresi = 'tumu' | 'aktif' | 'pasif'

export function useKullanicilar() {
  const [liste, setListe] = useState<FirmaKullanici[]>([])
  const [roller, setRoller] = useState<FirmaRol[]>([])
  const [subeler, setSubeler] = useState<FirmaOturumSube[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenen, setDuzenlenen] = useState<FirmaKullanici | null>(null)
  const [sifreKullanici, setSifreKullanici] = useState<FirmaKullanici | null>(null)
  const [yeniSifre, setYeniSifre] = useState('')
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [arama, setArama] = useState('')
  const [durumFiltresi, setDurumFiltresi] = useState<DurumFiltresi>('tumu')

  const [adSoyad, setAdSoyad] = useState('')
  const [email, setEmail] = useState('')
  const [sifre, setSifre] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [rolIdleri, setRolIdleri] = useState<number[]>([])
  const [subeIdleri, setSubeIdleri] = useState<number[]>([])

  async function yukle() {
    setYukleniyor(true)
    setHata('')
    try {
      const [kullanicilar, rolListesi, subeListesi] = await Promise.all([
        kullanicilariGetir(),
        rolleriGetir(),
        firmaSubeleriniGetir(),
      ])
      setListe(kullanicilar)
      setRoller(rolListesi)
      setSubeler(subeListesi)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Veriler yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  useEffect(() => {
    void yukle()
  }, [])

  function formuSifirla() {
    setFormAcik(false)
    setDuzenlenen(null)
    setAdSoyad('')
    setEmail('')
    setSifre('')
    setAktifMi(true)
    setRolIdleri([])
    setSubeIdleri([])
  }

  function yeniAc() {
    setSifreKullanici(null)
    formuSifirla()
    setFormAcik(true)
    setBasari('')
    setHata('')
  }

  function duzenleAc(k: FirmaKullanici) {
    setSifreKullanici(null)
    setDuzenlenen(k)
    setFormAcik(true)
    setAdSoyad(k.AdSoyad)
    setEmail(k.Email)
    setSifre('')
    setAktifMi(k.AktifMi)
    setRolIdleri([...k.RolIdleri])
    setSubeIdleri(k.Subeler.map((s) => s.SubeId))
    setBasari('')
    setHata('')
  }

  function sifreAc(k: FirmaKullanici) {
    setFormAcik(false)
    setSifreKullanici(k)
    setYeniSifre('')
    setHata('')
  }

  function sifreIptal() {
    setSifreKullanici(null)
    setYeniSifre('')
  }

  function toggleId(listeId: number[], id: number, setFn: (v: number[]) => void) {
    setFn(listeId.includes(id) ? listeId.filter((x) => x !== id) : [...listeId, id])
  }

  function rolToggle(id: number) {
    toggleId(rolIdleri, id, setRolIdleri)
  }

  function subeToggle(id: number) {
    toggleId(subeIdleri, id, setSubeIdleri)
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')
    setBasari('')
    try {
      if (duzenlenen) {
        await kullaniciGuncelle(duzenlenen.Id, {
          AdSoyad: adSoyad,
          Email: email,
          RolIdleri: rolIdleri,
          SubeIdleri: subeIdleri,
          AktifMi: aktifMi,
        })
        setBasari('Kullanıcı güncellendi.')
      } else {
        await kullaniciOlustur({
          AdSoyad: adSoyad,
          Email: email,
          Sifre: sifre,
          RolIdleri: rolIdleri,
          SubeIdleri: subeIdleri,
          AktifMi: aktifMi,
        })
        setBasari('Kullanıcı oluşturuldu.')
      }
      formuSifirla()
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function pasifYap(id: number) {
    try {
      setHata('')
      await kullaniciPasifYap(id)
      setBasari('Kullanıcı pasif yapıldı.')
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Pasif yapılamadı.')
    }
  }

  async function sifreKaydet(e: FormEvent) {
    e.preventDefault()
    if (!sifreKullanici) return
    try {
      setKaydediliyor(true)
      setHata('')
      await kullaniciSifreDegistir(sifreKullanici.Id, yeniSifre)
      setBasari('Şifre güncellendi.')
      setSifreKullanici(null)
      setYeniSifre('')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şifre değiştirilemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  const aktifSayisi = liste.filter((k) => k.AktifMi).length
  const pasifSayisi = liste.length - aktifSayisi

  const filtrelenmis = useMemo(() => {
    const metin = arama.trim().toLowerCase()
    return liste.filter((k) => {
      const aramaUyuyor =
        metin === '' ||
        k.AdSoyad.toLowerCase().includes(metin) ||
        k.Email.toLowerCase().includes(metin) ||
        k.Roller.some((r) => r.toLowerCase().includes(metin)) ||
        k.Subeler.some((s) => s.SubeAdi.toLowerCase().includes(metin))

      const durumUyuyor =
        durumFiltresi === 'tumu' ||
        (durumFiltresi === 'aktif' && k.AktifMi) ||
        (durumFiltresi === 'pasif' && !k.AktifMi)

      return aramaUyuyor && durumUyuyor
    })
  }, [liste, arama, durumFiltresi])

  return {
    liste,
    roller,
    subeler,
    yukleniyor,
    hata,
    basari,
    formAcik,
    duzenlenen,
    sifreKullanici,
    yeniSifre,
    setYeniSifre,
    kaydediliyor,
    arama,
    setArama,
    durumFiltresi,
    setDurumFiltresi,
    adSoyad,
    setAdSoyad,
    email,
    setEmail,
    sifre,
    setSifre,
    aktifMi,
    setAktifMi,
    rolIdleri,
    subeIdleri,
    aktifSayisi,
    pasifSayisi,
    filtrelenmis,
    yeniAc,
    duzenleAc,
    sifreAc,
    sifreIptal,
    formuSifirla,
    rolToggle,
    subeToggle,
    kaydet,
    pasifYap,
    sifreKaydet,
  }
}
