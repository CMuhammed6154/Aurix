import { useCallback, useEffect, useState } from 'react'
import { useToast } from '../components/ui'
import type { Tamir } from '../models/Tamir'
import { tamirKapaliMi, tamirSonrakiDurumlar } from '../models/Tamir'
import {
  tamirDurumGuncelle,
  tamirGetir,
  tamirIptalEt,
  tamirTeslimEt,
  tamirTarihGun,
} from '../services/TamirService'

export function useTamirDetay(tamirId: number) {
  const toast = useToast()
  const [kayit, setKayit] = useState<Tamir | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [islemde, setIslemde] = useState(false)
  const [hata, setHata] = useState('')
  const [teslimAcik, setTeslimAcik] = useState(false)
  const [teslimTarihi, setTeslimTarihi] = useState(() => new Date().toISOString().slice(0, 10))
  const [teslimAciklamasi, setTeslimAciklamasi] = useState('')
  const [iptalOnay, setIptalOnay] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const t = await tamirGetir(tamirId)
      setKayit(t)
    } catch (e) {
      setKayit(null)
      setHata(e instanceof Error ? e.message : 'Tamir yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [tamirId])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function durumDegistir(yeniDurum: string) {
    if (islemde || !kayit) return
    setIslemde(true)
    setHata('')
    try {
      const guncel = await tamirDurumGuncelle(tamirId, { Durum: yeniDurum })
      setKayit(guncel)
      toast.basari('Durum güncellendi.')
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Durum güncellenemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function teslimOnayla() {
    if (islemde || !kayit) return
    setIslemde(true)
    setHata('')
    try {
      const guncel = await tamirTeslimEt(tamirId, {
        TeslimTarihi: teslimTarihi,
        TeslimAciklamasi: teslimAciklamasi,
      })
      setKayit(guncel)
      setTeslimAcik(false)
      toast.basari('Ürün teslim edildi.')
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Teslim işlemi başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  async function iptalOnayla() {
    if (islemde || !kayit) return
    setIslemde(true)
    setHata('')
    try {
      const guncel = await tamirIptalEt(tamirId)
      setKayit(guncel)
      setIptalOnay(false)
      toast.basari('Tamir kaydı iptal edildi.')
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'İptal başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  const kapaliMi = kayit ? tamirKapaliMi(kayit.Durum) : true
  const sonrakiDurumlar = kayit ? tamirSonrakiDurumlar(kayit.Durum) : []

  return {
    kayit,
    yukleniyor,
    islemde,
    hata,
    kapaliMi,
    sonrakiDurumlar,
    teslimAcik,
    setTeslimAcik,
    teslimTarihi,
    setTeslimTarihi,
    teslimAciklamasi,
    setTeslimAciklamasi,
    teslimOnayla,
    iptalOnay,
    setIptalOnay,
    iptalOnayla,
    durumDegistir,
    yenile: yukle,
    tamirTarihGun,
  }
}
