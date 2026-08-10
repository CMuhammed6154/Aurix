import { useCallback, useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { useToast } from '../components/ui'
import type { UrunDetay, UrunDetaySekme } from '../models/Urun'
import { URUN_DETAY_SEKMELER } from '../models/Urun'
import { urunGetir, urunPasifYap } from '../services/UrunService'

export { URUN_DETAY_SEKMELER }
export type { UrunDetaySekme }

function sekmeAyikla(q: string | null): UrunDetaySekme {
  const id = URUN_DETAY_SEKMELER.find((s) => s.id === q)?.id
  return id ?? 'genel'
}

export function useUrunDetay(urunId: number) {
  const toast = useToast()
  const [searchParams, setSearchParams] = useSearchParams()
  const sekme = sekmeAyikla(searchParams.get('sekme'))
  const [detay, setDetay] = useState<UrunDetay | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [pasifId, setPasifId] = useState<number | null>(null)
  const [islemde, setIslemde] = useState(false)

  const yenile = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setDetay(await urunGetir(urunId))
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Ürün yüklenemedi.')
      setDetay(null)
    } finally {
      setYukleniyor(false)
    }
  }, [urunId])

  useEffect(() => {
    void yenile()
  }, [yenile])

  function sekmeDegistir(s: UrunDetaySekme) {
    setSearchParams(s === 'genel' ? {} : { sekme: s }, { replace: true })
  }

  async function pasifYapOnayla() {
    if (pasifId == null || islemde) return
    setIslemde(true)
    setHata('')
    try {
      await urunPasifYap(pasifId)
      toast.basari('Ürün pasife alındı.')
      setPasifId(null)
      await yenile()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'İşlem başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  return {
    detay,
    yukleniyor,
    hata,
    sekme,
    sekmeDegistir,
    pasifId,
    setPasifId,
    islemde,
    pasifYapOnayla,
    yenile,
  }
}
