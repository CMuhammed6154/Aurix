import type {
  MuhasebeEntegrasyonAyar,
  MuhasebeEntegrasyonAyarGuncelleIstek,
  MuhasebeGonderimKaydi,
} from '../models/MuhasebeEntegrasyonu'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type AyarApiYaniti = {
  id: number
  saglayici: string
  aktifMi: boolean
  otomatikGonderimMi: boolean
  apiUrl: string
  kullaniciAdi: string
  firmaKodu: string
  ekBilgi: string
  apiAnahtariTanimliMi: boolean
  sifreTanimliMi: boolean
  olusturmaTarihi: string
  guncellemeTarihi: string | null
}

type KayitApiYaniti = {
  id: number
  hareketTipi: string
  hareketId: number
  hareketNo: string | null
  durum: string
  denemeSayisi: number
  hataMesaji: string
  disKayitId: string | null
  olusturmaTarihi: string
  sonDenemeTarihi: string | null
}

function ayaraCevir(kayit: AyarApiYaniti): MuhasebeEntegrasyonAyar {
  return {
    Id: kayit.id,
    Saglayici: kayit.saglayici,
    AktifMi: kayit.aktifMi,
    OtomatikGonderimMi: kayit.otomatikGonderimMi,
    ApiUrl: kayit.apiUrl ?? '',
    KullaniciAdi: kayit.kullaniciAdi ?? '',
    FirmaKodu: kayit.firmaKodu ?? '',
    EkBilgi: kayit.ekBilgi ?? '',
    ApiAnahtariTanimliMi: kayit.apiAnahtariTanimliMi,
    SifreTanimliMi: kayit.sifreTanimliMi,
    OlusturmaTarihi: kayit.olusturmaTarihi,
    GuncellemeTarihi: kayit.guncellemeTarihi ?? null,
  }
}

function kayidaCevir(kayit: KayitApiYaniti): MuhasebeGonderimKaydi {
  return {
    Id: kayit.id,
    HareketTipi: kayit.hareketTipi,
    HareketId: kayit.hareketId,
    HareketNo: kayit.hareketNo ?? null,
    Durum: kayit.durum,
    DenemeSayisi: kayit.denemeSayisi,
    HataMesaji: kayit.hataMesaji ?? '',
    DisKayitId: kayit.disKayitId ?? null,
    OlusturmaTarihi: kayit.olusturmaTarihi,
    SonDenemeTarihi: kayit.sonDenemeTarihi ?? null,
  }
}

export async function muhasebeAyarGetir(): Promise<MuhasebeEntegrasyonAyar> {
  const yanit = await apiIstek('/api/muhasebe-entegrasyonu/ayar')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Muhasebe entegrasyon ayarı alınamadı.'))
  }

  return ayaraCevir(await apiGovdeOku<AyarApiYaniti>(yanit))
}

export async function muhasebeAyarGuncelle(
  istek: MuhasebeEntegrasyonAyarGuncelleIstek,
): Promise<MuhasebeEntegrasyonAyar> {
  const yanit = await apiIstek('/api/muhasebe-entegrasyonu/ayar', {
    method: 'PUT',
    body: JSON.stringify({
      saglayici: istek.Saglayici,
      aktifMi: istek.AktifMi,
      otomatikGonderimMi: istek.OtomatikGonderimMi,
      apiUrl: istek.ApiUrl,
      kullaniciAdi: istek.KullaniciAdi,
      firmaKodu: istek.FirmaKodu,
      ekBilgi: istek.EkBilgi,
      apiAnahtari: istek.ApiAnahtari,
      sifre: istek.Sifre,
    }),
  })

  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Muhasebe entegrasyon ayarı güncellenemedi.'))
  }

  return ayaraCevir(await apiGovdeOku<AyarApiYaniti>(yanit))
}

export async function muhasebeKuyrukListele(
  durum: string | null,
  sayfa: number,
  sayfaBoyutu: number,
): Promise<{ veriler: MuhasebeGonderimKaydi[]; toplamKayit: number; toplamSayfa: number }> {
  const yanit = await apiIstek(
    `/api/muhasebe-entegrasyonu/kuyruk?${sayfalamaQuery({ sayfa, sayfaBoyutu, durum })}`,
  )
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Gönderim kuyruğu alınamadı.'))
  }

  const ham = await apiGovdeOku(yanit)
  const sonuc = sayfalamaOku<KayitApiYaniti>(ham as never)
  return {
    veriler: sonuc.veriler.map(kayidaCevir),
    toplamKayit: sonuc.toplamKayit,
    toplamSayfa: sonuc.toplamSayfa,
  }
}

export async function muhasebeYenidenDene(id: number): Promise<MuhasebeGonderimKaydi> {
  const yanit = await apiIstek(`/api/muhasebe-entegrasyonu/kuyruk/${id}/yeniden-dene`, {
    method: 'POST',
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Yeniden gönderim başarısız.'))
  }

  return kayidaCevir(await apiGovdeOku<KayitApiYaniti>(yanit))
}
