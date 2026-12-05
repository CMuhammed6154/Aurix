/**
 * Kanonik modül kodu → görünen ad. Backend'in GET /api/lisans-paketleri/moduller ile dönen
 * kanonik liste (Aurix.Infrastructure.Helpers.LisansModulYardimcisi.VarsayilanModuller) ile
 * birebir aynı kodları kullanır; yeni bir modül eklendiğinde backend listesi otomatik yansır,
 * yalnızca burada bir görünen-ad karşılığı eksikse ham kod gösterilir.
 */
export const MODUL_GORUNEN_ADLARI: Record<string, string> = {
  Cari: 'Cari',
  Stok: 'Stok',
  Alis: 'Alış',
  Satis: 'Satış',
  Kasa: 'Kasa',
  Banka: 'Banka',
  Kur: 'Kur (Altın / Döviz)',
  Rapor: 'Raporlar',
  Urun: 'Ürün',
  Tamir: 'Tamir / Servis',
  Ayarlar: 'Ayarlar',
  Dashboard: 'Dashboard',
}

export function modulGorunenAdi(kod: string): string {
  return MODUL_GORUNEN_ADLARI[kod] ?? kod
}

/**
 * Eski paketlerde saklanmış görünen ad → kanonik kod eşlemesi (backend
 * LisansModulYardimcisi.GorunenAdEslesmesi ile aynı). Yalnızca checkbox durumu/geri
 * uyumluluk içindir; yeni kayıtlar her zaman kanonik kodla saklanır.
 */
const GORUNEN_AD_ESLESMESI: Record<string, string> = {
  cari: 'Cari',
  ürün: 'Urun',
  urun: 'Urun',
  stok: 'Stok',
  tamir: 'Tamir',
  servis: 'Tamir',
  'tamir / servis': 'Tamir',
  satış: 'Satis',
  satis: 'Satis',
  alış: 'Alis',
  alis: 'Alis',
  kasa: 'Kasa',
  banka: 'Banka',
  'banka hesabı': 'Banka',
  kur: 'Kur',
  altın: 'Kur',
  döviz: 'Kur',
  raporlar: 'Rapor',
  rapor: 'Rapor',
  ayarlar: 'Ayarlar',
  'kullanıcı yönetimi': 'Ayarlar',
  dashboard: 'Dashboard',
}

export function kanonikModulAdi(gorunenVeyaKod: string): string {
  const t = gorunenVeyaKod.trim()
  return GORUNEN_AD_ESLESMESI[t.toLowerCase()] ?? t
}

export type LisansPaketi = {
  Id: string
  PaketAdi: string
  Aciklama: string
  MaksimumKullaniciSayisi: number
  MaksimumSubeSayisi: number
  ModulListesi: string[]
  AktifMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi: string | null
}

export type LisansPaketiOlusturIstek = {
  PaketAdi: string
  Aciklama: string
  MaksimumKullaniciSayisi: number
  MaksimumSubeSayisi: number
  ModulListesi: string[]
  AktifMi: boolean
}

export type LisansPaketiGuncelleIstek = LisansPaketiOlusturIstek
