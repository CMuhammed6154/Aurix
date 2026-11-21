import type {
  FiyatBelirleIstek,
  FiyatListesi,
  FiyatListesiGuncelle,
  FiyatListesiOlustur,
  FiyatListesiOnizlemeSatir,
  FiyatListesiUrun,
  FiyatListesiUrunGuncelle,
  FiyatListesiUrunOlustur,
  FiyatSonuc,
} from '../models/FiyatListesi'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

type FiyatListesiApi = {
  id: number
  ad: string
  aciklama: string
  paraBirimi: string
  baslangicTarihi?: string | null
  bitisTarihi?: string | null
  aktifMi: boolean
  varsayilanMi: boolean
  fiyatlandirmaYontemi: string
  fiyatlandirmaDegeri?: number | null
  olusturmaTarihi: string
}

type FiyatListesiUrunApi = {
  id: number
  fiyatListesiId: number
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  sabitSatisFiyati?: number | null
  karOrani?: number | null
  karTutari?: number | null
  iscilikTutari?: number | null
  baslangicTarihi?: string | null
  bitisTarihi?: string | null
  aktifMi: boolean
}

type FiyatListesiOnizlemeSatirApi = {
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  fiyat: number
  urunOzelMi: boolean
}

type FiyatSonucApi = {
  urunId: number
  fiyat: number
  indirimOncesiFiyat: number
  kaynak: string
  kaynakEtiketi: string
  fiyatListesiId?: number | null
  fiyatListesiAdi?: string | null
  uygulananIndirimOrani?: number | null
}

function listeCevir(a: FiyatListesiApi): FiyatListesi {
  return {
    Id: a.id,
    Ad: a.ad,
    Aciklama: a.aciklama ?? '',
    ParaBirimi: a.paraBirimi,
    BaslangicTarihi: a.baslangicTarihi,
    BitisTarihi: a.bitisTarihi,
    AktifMi: a.aktifMi,
    VarsayilanMi: a.varsayilanMi,
    FiyatlandirmaYontemi: a.fiyatlandirmaYontemi,
    FiyatlandirmaDegeri: a.fiyatlandirmaDegeri,
    OlusturmaTarihi: a.olusturmaTarihi,
  }
}

function urunCevir(a: FiyatListesiUrunApi): FiyatListesiUrun {
  return {
    Id: a.id,
    FiyatListesiId: a.fiyatListesiId,
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    SabitSatisFiyati: a.sabitSatisFiyati,
    KarOrani: a.karOrani,
    KarTutari: a.karTutari,
    IscilikTutari: a.iscilikTutari,
    BaslangicTarihi: a.baslangicTarihi,
    BitisTarihi: a.bitisTarihi,
    AktifMi: a.aktifMi,
  }
}

function onizlemeCevir(a: FiyatListesiOnizlemeSatirApi): FiyatListesiOnizlemeSatir {
  return {
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    Fiyat: a.fiyat,
    UrunOzelMi: a.urunOzelMi,
  }
}

function sonucCevir(a: FiyatSonucApi): FiyatSonuc {
  return {
    UrunId: a.urunId,
    Fiyat: a.fiyat,
    IndirimOncesiFiyat: a.indirimOncesiFiyat,
    Kaynak: a.kaynak,
    KaynakEtiketi: a.kaynakEtiketi,
    FiyatListesiId: a.fiyatListesiId,
    FiyatListesiAdi: a.fiyatListesiAdi,
    UygulananIndirimOrani: a.uygulananIndirimOrani,
  }
}

export async function fiyatListeleriGetir(aktifMi?: boolean | null): Promise<FiyatListesi[]> {
  const q = aktifMi == null ? '' : `?aktifMi=${aktifMi}`
  const yanit = await apiIstek(`/api/fiyat/listeler${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Fiyat listeleri alınamadı.'))
  }
  const liste = await apiGovdeOku<FiyatListesiApi[]>(yanit)
  return liste.map(listeCevir)
}

export async function fiyatListesiGetir(id: number): Promise<FiyatListesi> {
  const yanit = await apiIstek(`/api/fiyat/listeler/${id}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Fiyat listesi bulunamadı.'))
  }
  return listeCevir(await apiGovdeOku<FiyatListesiApi>(yanit))
}

export async function fiyatListesiOlustur(istek: FiyatListesiOlustur): Promise<FiyatListesi> {
  const yanit = await apiIstek('/api/fiyat/listeler', {
    method: 'POST',
    body: JSON.stringify({
      ad: istek.Ad,
      aciklama: istek.Aciklama ?? '',
      paraBirimi: istek.ParaBirimi ?? 'TRY',
      baslangicTarihi: istek.BaslangicTarihi ?? null,
      bitisTarihi: istek.BitisTarihi ?? null,
      varsayilanMi: istek.VarsayilanMi,
      fiyatlandirmaYontemi: istek.FiyatlandirmaYontemi,
      fiyatlandirmaDegeri: istek.FiyatlandirmaDegeri ?? null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Fiyat listesi eklenemedi.'))
  }
  return listeCevir(await apiGovdeOku<FiyatListesiApi>(yanit))
}

export async function fiyatListesiGuncelle(id: number, istek: FiyatListesiGuncelle): Promise<FiyatListesi> {
  const yanit = await apiIstek(`/api/fiyat/listeler/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      ad: istek.Ad,
      aciklama: istek.Aciklama ?? '',
      paraBirimi: istek.ParaBirimi ?? 'TRY',
      baslangicTarihi: istek.BaslangicTarihi ?? null,
      bitisTarihi: istek.BitisTarihi ?? null,
      aktifMi: istek.AktifMi,
      varsayilanMi: istek.VarsayilanMi,
      fiyatlandirmaYontemi: istek.FiyatlandirmaYontemi,
      fiyatlandirmaDegeri: istek.FiyatlandirmaDegeri ?? null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Fiyat listesi güncellenemedi.'))
  }
  return listeCevir(await apiGovdeOku<FiyatListesiApi>(yanit))
}

export async function fiyatListesiUrunleriGetir(fiyatListesiId: number): Promise<FiyatListesiUrun[]> {
  const yanit = await apiIstek(`/api/fiyat/listeler/${fiyatListesiId}/urunler`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün özel fiyatları alınamadı.'))
  }
  const liste = await apiGovdeOku<FiyatListesiUrunApi[]>(yanit)
  return liste.map(urunCevir)
}

export async function fiyatListesiUrunEkle(
  fiyatListesiId: number,
  istek: FiyatListesiUrunOlustur,
): Promise<FiyatListesiUrun> {
  const yanit = await apiIstek(`/api/fiyat/listeler/${fiyatListesiId}/urunler`, {
    method: 'POST',
    body: JSON.stringify({
      urunId: istek.UrunId,
      sabitSatisFiyati: istek.SabitSatisFiyati ?? null,
      karOrani: istek.KarOrani ?? null,
      karTutari: istek.KarTutari ?? null,
      iscilikTutari: istek.IscilikTutari ?? null,
      baslangicTarihi: istek.BaslangicTarihi ?? null,
      bitisTarihi: istek.BitisTarihi ?? null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün özel fiyatı eklenemedi.'))
  }
  return urunCevir(await apiGovdeOku<FiyatListesiUrunApi>(yanit))
}

export async function fiyatListesiUrunGuncelle(
  fiyatListesiId: number,
  id: number,
  istek: FiyatListesiUrunGuncelle,
): Promise<FiyatListesiUrun> {
  const yanit = await apiIstek(`/api/fiyat/listeler/${fiyatListesiId}/urunler/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      sabitSatisFiyati: istek.SabitSatisFiyati ?? null,
      karOrani: istek.KarOrani ?? null,
      karTutari: istek.KarTutari ?? null,
      iscilikTutari: istek.IscilikTutari ?? null,
      baslangicTarihi: istek.BaslangicTarihi ?? null,
      bitisTarihi: istek.BitisTarihi ?? null,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün özel fiyatı güncellenemedi.'))
  }
  return urunCevir(await apiGovdeOku<FiyatListesiUrunApi>(yanit))
}

export async function fiyatListesiOnizle(fiyatListesiId: number): Promise<FiyatListesiOnizlemeSatir[]> {
  const yanit = await apiIstek(`/api/fiyat/listeler/${fiyatListesiId}/onizleme`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Önizleme alınamadı.'))
  }
  const liste = await apiGovdeOku<FiyatListesiOnizlemeSatirApi[]>(yanit)
  return liste.map(onizlemeCevir)
}

/** Manuel fiyat verilmeden (yalnızca önizleme) çağrılırsa yetki gerekmez. */
export async function fiyatiBelirle(istek: FiyatBelirleIstek): Promise<FiyatSonuc> {
  const yanit = await apiIstek('/api/fiyat/belirle', {
    method: 'POST',
    body: JSON.stringify({
      urunId: istek.UrunId,
      cariId: istek.CariId ?? null,
      subeId: istek.SubeId ?? null,
      manuelFiyat: istek.ManuelFiyat ?? null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Fiyat belirlenemedi.'))
  }
  return sonucCevir(await apiGovdeOku<FiyatSonucApi>(yanit))
}
