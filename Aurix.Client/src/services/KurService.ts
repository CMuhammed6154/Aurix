import type { KurDetay, KurListe, KurOlusturIstek, KurRevizyonIstek } from '../models/Kur'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type KurApi = {
  id: number
  firmaId?: number
  kurTuru: string
  kod: string
  ad: string
  alis: number
  satis: number
  paraBirimi: string
  tarih: string
  kaynak: string
  ayarId?: number | null
  ayarAd?: string | null
  aktifMi: boolean
  olusturanKullaniciId?: number | null
  olusturanKullaniciAd?: string | null
  olusturmaTarihi: string
}

function listeCevir(a: KurApi): KurListe {
  return {
    Id: a.id,
    KurTuru: a.kurTuru,
    Kod: a.kod,
    Ad: a.ad,
    Alis: a.alis,
    Satis: a.satis,
    ParaBirimi: a.paraBirimi,
    Tarih: a.tarih,
    Kaynak: a.kaynak,
    AktifMi: a.aktifMi,
    OlusturmaTarihi: a.olusturmaTarihi,
    OlusturanKullaniciAd: a.olusturanKullaniciAd,
  }
}

function detayCevir(a: KurApi): KurDetay {
  return {
    ...listeCevir(a),
    FirmaId: a.firmaId ?? 0,
    AyarId: a.ayarId,
    AyarAd: a.ayarAd,
    OlusturanKullaniciId: a.olusturanKullaniciId,
  }
}

export async function kurGuncelListele(kurTuru?: string, tarih?: string): Promise<KurListe[]> {
  const q = new URLSearchParams()
  if (kurTuru) q.set('kurTuru', kurTuru)
  if (tarih) q.set('tarih', tarih)
  const qs = q.toString()
  const yanit = await apiIstek(`/api/kur/guncel${qs ? `?${qs}` : ''}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Güncel kurlar alınamadı.'))
  const veri = await apiGovdeOku<KurApi[]>(yanit)
  return (veri ?? []).map(listeCevir)
}

export async function kurGecmisListele(filtre: {
  kurTuru?: string
  kod?: string
  baslangicTarihi?: string
  bitisTarihi?: string
  kaynak?: string
  sayfa?: number
  sayfaBoyutu?: number
}): Promise<{
  veriler: KurListe[]
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
}> {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    kurTuru: filtre.kurTuru,
    kod: filtre.kod,
    baslangicTarihi: filtre.baslangicTarihi,
    bitisTarihi: filtre.bitisTarihi,
    kaynak: filtre.kaynak,
  })
  const yanit = await apiIstek(`/api/kur/gecmis?${q}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Kur geçmişi alınamadı.'))
  const sayfa = sayfalamaOku<KurApi>(await apiGovdeOku(yanit))
  return {
    veriler: (sayfa.veriler ?? []).map(listeCevir),
    toplamKayit: sayfa.toplamKayit,
    sayfa: sayfa.sayfa,
    toplamSayfa: sayfa.toplamSayfa,
  }
}

export async function kurGetir(id: number): Promise<KurDetay> {
  const yanit = await apiIstek(`/api/kur/${id}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Kur alınamadı.'))
  return detayCevir(await apiGovdeOku<KurApi>(yanit))
}

export async function kurOlustur(dto: KurOlusturIstek): Promise<KurDetay> {
  const yanit = await apiIstek('/api/kur', {
    method: 'POST',
    body: JSON.stringify({
      kurTuru: dto.KurTuru,
      kod: dto.Kod,
      ad: dto.Ad,
      alis: dto.Alis,
      satis: dto.Satis,
      paraBirimi: dto.ParaBirimi,
      tarih: dto.Tarih,
      kaynak: dto.Kaynak ?? 'Manuel',
      ayarId: dto.AyarId ?? null,
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Kur oluşturulamadı.'))
  return detayCevir(await apiGovdeOku<KurApi>(yanit))
}

export async function kurRevizyon(id: number, dto: KurRevizyonIstek): Promise<KurDetay> {
  const yanit = await apiIstek(`/api/kur/${id}/revizyon`, {
    method: 'POST',
    body: JSON.stringify({
      alis: dto.Alis,
      satis: dto.Satis,
      tarih: dto.Tarih,
      ad: dto.Ad,
      paraBirimi: dto.ParaBirimi,
      kaynak: dto.Kaynak ?? 'Manuel',
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Kur revizyonu oluşturulamadı.'))
  return detayCevir(await apiGovdeOku<KurApi>(yanit))
}

/** Kuru pasife alır (silme = geçmiş korunur, güncel listeden kalkar). */
export async function kurPasifeAl(id: number): Promise<void> {
  const yanit = await apiIstek(`/api/kur/${id}/pasif`, { method: 'POST' })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Kur silinemedi.'))
}