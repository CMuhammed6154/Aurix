import { useCallback, useEffect, useMemo, useState } from 'react'
import { bosFiltre, MODULLER } from '../components/sistemLog/sistemLogYardimci'
import type { Firma } from '../models/Firma'
import type { SistemLog, SistemLogFiltre } from '../models/SistemLog'
import { firmalariGetir } from '../services/FirmaServisi'
import { sistemLoglariGetir } from '../services/LogService'

export function useSistemLoglari() {
  const [filtre, setFiltre] = useState<SistemLogFiltre>(bosFiltre)
  const [kayitlar, setKayitlar] = useState<SistemLog[]>([])
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [secili, setSecili] = useState<SistemLog | null>(null)

  const moduller = useMemo(() => {
    const set = new Set(MODULLER)
    kayitlar.forEach((k) => {
      if (k.Modul) set.add(k.Modul)
    })
    return Array.from(set).sort((a, b) => a.localeCompare(b, 'tr'))
  }, [kayitlar])

  const yukle = useCallback(async (aktifFiltre: SistemLogFiltre) => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await sistemLoglariGetir(aktifFiltre, 300))
    } catch {
      setHata('Sistem logları yüklenemedi.')
      setKayitlar([])
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    let iptal = false
    async function baslat() {
      try {
        const firmaListe = await firmalariGetir()
        if (!iptal) setFirmalar(firmaListe)
      } catch {
        /* filtre firmasız da çalışır */
      }
      if (!iptal) await yukle(bosFiltre)
    }
    void baslat()
    return () => {
      iptal = true
    }
  }, [yukle])

  function filtreTemizle() {
    setFiltre(bosFiltre)
    void yukle(bosFiltre)
  }

  function detayKapat() {
    setSecili(null)
  }

  const aktifKriterSayisi = [
    filtre.BaslangicTarihi,
    filtre.BitisTarihi,
    filtre.FirmaId,
    filtre.Modul,
    filtre.KullaniciAdi,
    filtre.BasariliMi,
  ].filter((v) => v != null && String(v).trim() !== '').length

  return {
    filtre,
    setFiltre,
    kayitlar,
    firmalar,
    moduller,
    yukleniyor,
    hata,
    secili,
    setSecili,
    aktifKriterSayisi,
    yukle,
    filtreTemizle,
    detayKapat,
  }
}
