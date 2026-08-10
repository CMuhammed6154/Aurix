import { useCallback, useEffect, useState } from 'react'
import { useToast } from '../components/ui'
import type { UrunSertifika, UrunSertifikaOlustur } from '../models/Urun'
import {
  urunSertifikaEkle,
  urunSertifikaGuncelle,
  urunSertifikaPasifYap,
  urunSertifikalariniGetir,
} from '../services/UrunService'

export function useUrunSertifikalar(urunId: number, aktifMi?: boolean | null) {
  const toast = useToast()
  const [liste, setListe] = useState<UrunSertifika[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [islemde, setIslemde] = useState(false)

  const yenile = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe(await urunSertifikalariniGetir(urunId, aktifMi))
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Sertifikalar alınamadı.')
      setListe([])
    } finally {
      setYukleniyor(false)
    }
  }, [urunId, aktifMi])

  useEffect(() => {
    void yenile()
  }, [yenile])

  const formListe: UrunSertifikaOlustur[] = liste.map((s) => ({
    SertifikaNo: s.SertifikaNo,
    SertifikaTuru: s.SertifikaTuru,
    SertifikaKurumu: s.SertifikaKurumu,
    SertifikaTarihi: s.SertifikaTarihi,
    Aciklama: s.Aciklama,
    DosyaId: s.DosyaId,
    BelgeAdi: s.BelgeAdi,
    AktifMi: s.AktifMi,
  }))

  async function kaydetListe(sonraki: UrunSertifikaOlustur[]) {
    if (islemde) return
    setIslemde(true)
    setHata('')
    try {
      // Yeni eklenen (liste sonunda fazladan) veya güncellenen satırları tek tek işle
      if (sonraki.length > liste.length) {
        const yeni = sonraki[sonraki.length - 1]
        await urunSertifikaEkle(urunId, yeni)
        toast.basari('Sertifika eklendi.')
      } else if (sonraki.length === liste.length) {
        const degisen = sonraki.findIndex((s, i) => {
          const m = liste[i]
          return (
            s.SertifikaNo !== m.SertifikaNo ||
            (s.SertifikaTuru ?? '') !== m.SertifikaTuru ||
            (s.SertifikaKurumu ?? '') !== m.SertifikaKurumu ||
            String(s.SertifikaTarihi ?? '') !== String(m.SertifikaTarihi ?? '').slice(0, 10) ||
            (s.Aciklama ?? '') !== m.Aciklama ||
            (s.DosyaId ?? null) !== (m.DosyaId ?? null) ||
            (s.BelgeAdi ?? '') !== m.BelgeAdi
          )
        })
        if (degisen >= 0) {
          const s = sonraki[degisen]
          await urunSertifikaGuncelle(urunId, liste[degisen].Id, {
            SertifikaNo: s.SertifikaNo,
            SertifikaTuru: s.SertifikaTuru,
            SertifikaKurumu: s.SertifikaKurumu,
            SertifikaTarihi: s.SertifikaTarihi,
            Aciklama: s.Aciklama,
            DosyaId: s.DosyaId,
            BelgeAdi: s.BelgeAdi,
            DosyaGuncelle: true,
          })
          toast.basari('Sertifika güncellendi.')
        }
      } else {
        toast.uyari('Sertifikayı kaldırmak için Pasifleştir kullanın.')
      }
      await yenile()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Sertifika kaydı başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  async function pasifYap(index: number) {
    const kayit = liste[index]
    if (!kayit || islemde) return
    setIslemde(true)
    setHata('')
    try {
      await urunSertifikaPasifYap(urunId, kayit.Id)
      toast.basari('Sertifika pasife alındı.')
      await yenile()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Pasifleştirme başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  return {
    liste,
    formListe,
    yukleniyor,
    hata,
    islemde,
    yenile,
    kaydetListe,
    pasifYap,
    belgeUrlAl: (index: number) => liste[index]?.BelgeUrl,
  }
}
