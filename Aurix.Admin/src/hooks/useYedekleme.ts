import { useCallback, useEffect, useState } from 'react'
import type { Firma } from '../models/Firma'
import type { YedekFiltre, YedekKayit } from '../models/YedekKayit'
import type { YedeklemeAyar, YedeklemeAyarKaydet } from '../models/YedeklemeAyar'
import { firmalariGetir } from '../services/FirmaServisi'
import {
  yedekAl,
  yedekAyarGuncelle,
  yedekAyarKaydet,
  yedekAyarSil,
  yedekAyarlariGetir,
  yedekIndir,
  yedekSil,
  yedekleriGetir,
} from '../services/yedeklemeApi'
import { bosAyarForm, bosYedekFiltre } from '../components/yedekleme/yedeklemeYardimci'

export function useYedekleme() {
  const [filtre, setFiltre] = useState<YedekFiltre>(bosYedekFiltre)
  const [kayitlar, setKayitlar] = useState<YedekKayit[]>([])
  const [ayarlar, setAyarlar] = useState<YedeklemeAyar[]>([])
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [ayarYukleniyor, setAyarYukleniyor] = useState(true)
  const [islemde, setIslemde] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [dialogAcik, setDialogAcik] = useState(false)
  const [secilenFirmaId, setSecilenFirmaId] = useState('')
  const [ayarDialogAcik, setAyarDialogAcik] = useState(false)
  const [duzenlenenAyarId, setDuzenlenenAyarId] = useState<string | null>(null)
  const [ayarForm, setAyarForm] = useState<YedeklemeAyarKaydet>(bosAyarForm)

  const yukle = useCallback(async (aktif: YedekFiltre) => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await yedekleriGetir(aktif))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Yedekler yüklenemedi.')
      setKayitlar([])
    } finally {
      setYukleniyor(false)
    }
  }, [])

  const ayarlariYukle = useCallback(async () => {
    try {
      setAyarYukleniyor(true)
      setAyarlar(await yedekAyarlariGetir())
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Yedekleme ayarları yüklenemedi.')
      setAyarlar([])
    } finally {
      setAyarYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    let iptal = false
    async function baslat() {
      try {
        const liste = await firmalariGetir()
        if (!iptal) setFirmalar(liste)
      } catch {
        /* filtre firmasız da çalışır */
      }
      if (!iptal) {
        await Promise.all([yukle(bosYedekFiltre), ayarlariYukle()])
      }
    }
    void baslat()
    return () => {
      iptal = true
    }
  }, [yukle, ayarlariYukle])

  async function yedekBaslat() {
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      const firmaId = secilenFirmaId ? Number(secilenFirmaId) : null
      const kayit = await yedekAl(firmaId)
      setDialogAcik(false)
      setSecilenFirmaId('')
      if (kayit.Durum === 'Tamamlandi') {
        setBasari(
          kayit.FirmaId
            ? 'Firma yedeği oluşturuldu.'
            : 'Merkez veritabanı yedeği oluşturuldu.',
        )
      } else {
        setHata(kayit.HataMesaji || 'Yedek tamamlanamadı.')
      }
      await yukle(filtre)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Yedek alınamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function indir(k: YedekKayit) {
    try {
      setHata('')
      await yedekIndir(k.Id, k.DosyaAdi)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'İndirme başarısız.')
    }
  }

  async function sil(k: YedekKayit) {
    if (!window.confirm(`"${k.DosyaAdi}" yedeğini silmek istiyor musunuz?`)) return
    try {
      setHata('')
      setBasari('')
      await yedekSil(k.Id)
      setBasari('Yedek silindi.')
      await yukle(filtre)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Silme başarısız.')
    }
  }

  function ayarDialogAc(ayar?: YedeklemeAyar) {
    if (ayar) {
      setDuzenlenenAyarId(ayar.Id)
      setAyarForm({
        FirmaId: ayar.FirmaId,
        AktifMi: ayar.AktifMi,
        YedeklemePeriyodu: ayar.YedeklemePeriyodu,
        CalismaSaati: ayar.CalismaSaati,
        SaklamaGunSayisi: ayar.SaklamaGunSayisi,
      })
    } else {
      setDuzenlenenAyarId(null)
      setAyarForm(bosAyarForm)
    }
    setAyarDialogAcik(true)
  }

  async function ayarKaydet() {
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      if (duzenlenenAyarId) {
        await yedekAyarGuncelle(duzenlenenAyarId, ayarForm)
        setBasari('Otomatik yedek ayarı güncellendi.')
      } else {
        await yedekAyarKaydet(ayarForm)
        setBasari('Otomatik yedek ayarı oluşturuldu.')
      }
      setAyarDialogAcik(false)
      await ayarlariYukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Ayar kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function ayarSil(a: YedeklemeAyar) {
    if (!window.confirm(`"${a.FirmaAdi}" otomatik yedek ayarını silmek istiyor musunuz?`)) {
      return
    }
    try {
      setHata('')
      setBasari('')
      await yedekAyarSil(a.Id)
      setBasari('Otomatik yedek ayarı silindi.')
      await ayarlariYukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Ayar silinemedi.')
    }
  }

  function yedekAlAc() {
    setSecilenFirmaId('')
    setDialogAcik(true)
    void firmalariGetir()
      .then(setFirmalar)
      .catch(() => undefined)
  }

  function filtreTemizle() {
    setFiltre(bosYedekFiltre)
    void yukle(bosYedekFiltre)
  }

  const aktifKriterSayisi = [filtre.FirmaId, filtre.Durum].filter(
    (v) => v != null && String(v).trim() !== '',
  ).length

  return {
    filtre,
    setFiltre,
    kayitlar,
    ayarlar,
    firmalar,
    yukleniyor,
    ayarYukleniyor,
    islemde,
    hata,
    basari,
    dialogAcik,
    setDialogAcik,
    secilenFirmaId,
    setSecilenFirmaId,
    ayarDialogAcik,
    setAyarDialogAcik,
    duzenlenenAyarId,
    ayarForm,
    setAyarForm,
    aktifKriterSayisi,
    yukle,
    yedekBaslat,
    indir,
    sil,
    ayarDialogAc,
    ayarKaydet,
    ayarSil,
    yedekAlAc,
    filtreTemizle,
  }
}
