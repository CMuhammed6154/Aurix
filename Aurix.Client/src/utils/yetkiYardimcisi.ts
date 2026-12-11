export const SayfaKodlari = {
  DASHBOARD: 'DASHBOARD',
  CARI: 'CARI',
  URUN: 'URUN',
  TAMIR: 'TAMIR',
  STOK: 'STOK',
  ALIS: 'ALIS',
  SATIS: 'SATIS',
  KASA: 'KASA',
  BANKA: 'BANKA',
  KUR: 'KUR',
  RAPOR: 'RAPOR',
  AYARLAR: 'AYARLAR',
} as const

export type SayfaKodu = (typeof SayfaKodlari)[keyof typeof SayfaKodlari]

/** Backend ErpVarsayilanRoller ile uyumlu yönetici rolleri */
export const FirmaYoneticiRolleri = [
  'Admin',
  'FirmaYonetici',
  'Yönetici',
  'Firma Sahibi',
] as const

export function firmaYoneticiMi(roller: string[] | undefined | null): boolean {
  if (!roller || roller.length === 0) {
    return false
  }
  return roller.some((r) =>
    (FirmaYoneticiRolleri as readonly string[]).includes(r),
  )
}

/** V1 Modul.Islem + legacy eşdeğerleri */
export function yetkiEsdegerleri(kod: string): string[] {
  const temiz = kod.trim()
  if (!temiz) {
    return []
  }

  const sonuc = new Set<string>([temiz])
  const nokta = temiz.indexOf('.')

  if (nokta > 0) {
    const modul = temiz.slice(0, nokta)
    const aksiyon = temiz.slice(nokta + 1)
    const sayfa = modulSayfaKodu(modul)

    if (aksiyon.toLowerCase() === 'goruntule') {
      sonuc.add(`${sayfa}_GORUNTULE`)
      if (modul === 'Rapor') {
        sonuc.add('Rapor.Satis')
        sonuc.add('Rapor.Alis')
        sonuc.add('Rapor.Kasa')
        sonuc.add('Rapor.Stok')
        sonuc.add('Rapor.Cari')
        sonuc.add('Rapor.Urun')
        sonuc.add('Rapor.Tamir')
      }
    } else if (
      modul === 'Rapor' &&
      ['Satis', 'Alis', 'Kasa', 'Stok', 'Cari', 'Urun', 'Tamir'].includes(aksiyon)
    ) {
      sonuc.add('Rapor.Goruntule')
      sonuc.add('RAPOR_GORUNTULE')
    } else if (aksiyon.includes('.')) {
      // Alt sayfa kodu (örn. Kasa.Masraf.Ekle): yalnızca kendisi geçerlidir.
    } else if (['Ekle', 'Guncelle', 'Sil'].includes(aksiyon)) {
      // Ekle / Güncelle / Sil birbirinin yerine geçmez; yalnızca birleşik eski _DUZENLE kodu kabul edilir.
      sonuc.add(`${sayfa}_DUZENLE`)
    } else if (['Hareket', 'Giris', 'Cikis', 'Transfer', 'Olustur', 'HareketEkle'].includes(aksiyon)) {
      sonuc.add(`${sayfa}_DUZENLE`)
      sonuc.add(`${modul}.Ekle`)
    } else if (['PasifYap', 'DurumGuncelle', 'TeslimEt', 'Iptal', 'HareketDuzenle'].includes(aksiyon)) {
      sonuc.add(`${sayfa}_DUZENLE`)
      sonuc.add(`${modul}.Guncelle`)
    } else if (['HareketGoruntule', 'GecmisGoruntule'].includes(aksiyon)) {
      sonuc.add(`${sayfa}_DUZENLE`)
      sonuc.add(`${modul}.Goruntule`)
      sonuc.add(`${sayfa}_GORUNTULE`)
    }  } else if (temiz.endsWith('_GORUNTULE')) {
    const sayfa = temiz.slice(0, -'_GORUNTULE'.length)
    sonuc.add(`${sayfaModulAdi(sayfa)}.Goruntule`)
    if (sayfa === 'KUR') {
      sonuc.add('Kur.GecmisGoruntule')
    }
    if (sayfa === 'RAPOR') {
      sonuc.add('Rapor.Satis')
      sonuc.add('Rapor.Alis')
      sonuc.add('Rapor.Kasa')
      sonuc.add('Rapor.Stok')
      sonuc.add('Rapor.Cari')
      sonuc.add('Rapor.Urun')
      sonuc.add('Rapor.Tamir')
    }
  } else if (temiz.endsWith('_DUZENLE')) {
    const sayfa = temiz.slice(0, -'_DUZENLE'.length)
    const modul = sayfaModulAdi(sayfa)
    sonuc.add(`${modul}.Ekle`)
    sonuc.add(`${modul}.Guncelle`)
    sonuc.add(`${modul}.Sil`)
    if (sayfa === 'STOK') {
      sonuc.add('Stok.Hareket')
      sonuc.add('Stok.Giris')
      sonuc.add('Stok.Cikis')
      sonuc.add('Stok.Transfer')
    }
    if (sayfa === 'KASA') {
      sonuc.add('Kasa.Hareket')
      sonuc.add('Kasa.Transfer')
      sonuc.add('Kasa.HareketGoruntule')
    }
    if (sayfa === 'BANKA') {
      sonuc.add('Banka.Hareket')
      sonuc.add('Banka.Transfer')
      sonuc.add('Banka.HareketGoruntule')
    }
    if (sayfa === 'KUR') {
      sonuc.add('Kur.GecmisGoruntule')
    }
    if (sayfa === 'CARI') {
      sonuc.add('Cari.PasifYap')
    }
    if (sayfa === 'URUN') {
      sonuc.add('Urun.PasifYap')
    }
    if (sayfa === 'TAMIR') {
      sonuc.add('Tamir.DurumGuncelle')
      sonuc.add('Tamir.TeslimEt')
    }
    if (sayfa === 'SATIS' || sayfa === 'ALIS') {
      sonuc.add(`${modul}.Olustur`)
      if (sayfa === 'SATIS') {
        sonuc.add('Satis.Iptal')
      }
      if (sayfa === 'ALIS') {
        sonuc.add('Alis.Iptal')
      }
    }
  }

  return [...sonuc]
}

export function sayfaGorebilirMi(
  yetkiler: string[] | undefined | null,
  sayfaKodu: string,
): boolean {
  return (
    yetkiVarMi(yetkiler, `${sayfaModulAdi(sayfaKodu)}.Goruntule`) ||
    yetkiVarMi(yetkiler, `${sayfaKodu}_GORUNTULE`) ||
    sayfaDegistirebilirMi(yetkiler, sayfaKodu)
  )
}

export function sayfaDegistirebilirMi(
  yetkiler: string[] | undefined | null,
  sayfaKodu: string,
): boolean {
  const modul = sayfaModulAdi(sayfaKodu)
  return (
    yetkiVarMi(yetkiler, `${sayfaKodu}_DUZENLE`) ||
    yetkiVarMi(yetkiler, `${modul}.Ekle`) ||
    yetkiVarMi(yetkiler, `${modul}.Guncelle`) ||
    yetkiVarMi(yetkiler, `${modul}.Sil`)
  )
}

/**
 * Firmanın lisans paketi bu sayfanın modülünü kapsıyor mu? (C-14)
 * Boş/tanımsız modül listesi = kısıt yok (backend LisansModulYardimcisi.ModulAktifMi ile aynı kural).
 * Gerçek erişim denetimi backend'de yapılır; bu yalnızca menü/ekran görünürlüğü içindir.
 */
export function modulLisansliMi(
  moduller: string[] | undefined | null,
  sayfaKodu: string,
): boolean {
  if (!moduller || moduller.length === 0) {
    return true
  }
  const modul = sayfaModulAdi(sayfaKodu)
  return moduller.some((m) => m.trim().toLowerCase() === modul.toLowerCase())
}

/**
 * Rol yetkisi VE firma lisans modülü — ikisi de bağımsız sağlanmalı (C-14, madde 6).
 * yoneticiMi rol kontrolünü atlatabilir ama lisans modül kontrolünü ASLA atlatmaz.
 */
export function sayfaErisilebilirMi(
  yetkiler: string[] | undefined | null,
  moduller: string[] | undefined | null,
  sayfaKodu: string,
  yoneticiMi = false,
): boolean {
  if (!modulLisansliMi(moduller, sayfaKodu)) {
    return false
  }
  return yoneticiMi || sayfaGorebilirMi(yetkiler, sayfaKodu)
}

/** Rol yetki ekranında ana sayfanın altında ayrı yönetilen alt sayfalar (backend YetkiKodlari.AltSayfalar ile aynı). */
export const AltSayfaYetkileri = {
  CariKvkk: 'Cari.Kvkk',
  StokSayim: 'Stok.Sayim',
  StokKonsinye: 'Stok.Konsinye',
  SatisHedef: 'Satis.Hedef',
  KasaCekSenet: 'Kasa.CekSenet',
  KasaSiparisEmanet: 'Kasa.SiparisEmanet',
  KasaGiderPusulasi: 'Kasa.GiderPusulasi',
  KasaMasraf: 'Kasa.Masraf',
  KasaKarma: 'Kasa.Karma',
  KasaDoviz: 'Kasa.Doviz',
  KasaGunSonu: 'Kasa.GunSonu',
  BankaHavale: 'Banka.Havale',
} as const

export type AltSayfaYetkiOnEki = (typeof AltSayfaYetkileri)[keyof typeof AltSayfaYetkileri]

export type AltSayfaAksiyon = 'Goruntule' | 'Ekle' | 'Guncelle' | 'Sil'

/** Alt sayfa yetkisi (örn. Kasa.Masraf.Ekle). Yalnızca tam kod geçerlidir. */
export function altSayfaYetkiVarMi(
  yetkiler: string[] | undefined | null,
  onEk: string,
  aksiyon: AltSayfaAksiyon = 'Goruntule',
): boolean {
  return !!yetkiler?.includes(`${onEk}.${aksiyon}`)
}

/** Ana sayfa (modül) ya da alt sayfalarından en az biri görüntülenebiliyor mu? Menüde modülü göstermek için. */
export function modulVeyaAltSayfaGorebilirMi(
  yetkiler: string[] | undefined | null,
  sayfaKodu: string,
): boolean {
  if (sayfaGorebilirMi(yetkiler, sayfaKodu)) {
    return true
  }
  const modul = sayfaModulAdi(sayfaKodu)
  return (
    yetkiler?.some(
      (y) => y.startsWith(`${modul}.`) && y.endsWith('.Goruntule') && y.split('.').length === 3,
    ) ?? false
  )
}
export function yetkiVarMi(yetkiler: string[] | undefined | null, kod: string): boolean {
  if (!yetkiler || yetkiler.length === 0) {
    return false
  }
  const set = new Set(yetkiler)
  return yetkiEsdegerleri(kod).some((e) => set.has(e))
}

function sayfaModulAdi(sayfaKodu: string): string {
  const u = sayfaKodu.trim().toUpperCase()
  const map: Record<string, string> = {
    CARI: 'Cari',
    STOK: 'Stok',
    URUN: 'Urun',
    TAMIR: 'Tamir',
    SATIS: 'Satis',
    ALIS: 'Alis',
    KASA: 'Kasa',
    BANKA: 'Banka',
    KUR: 'Kur',
    RAPOR: 'Rapor',
    DASHBOARD: 'Dashboard',
    AYARLAR: 'Ayarlar',
  }
  return map[u] ?? sayfaKodu
}

function modulSayfaKodu(modul: string): string {
  return modul.trim().toUpperCase()
}

/** V1 Modul.Islem sabitleri (API FirmaYetkiGerekli ile aynı). */
export const YetkiKodlari = {
  Cari: {
    Goruntule: 'Cari.Goruntule',
    Ekle: 'Cari.Ekle',
    Guncelle: 'Cari.Guncelle',
    Sil: 'Cari.Sil',
  },
  Urun: {
    Goruntule: 'Urun.Goruntule',
    Ekle: 'Urun.Ekle',
    Guncelle: 'Urun.Guncelle',
    Sil: 'Urun.Sil',
    PasifYap: 'Urun.PasifYap',
  },
  Tamir: {
    Goruntule: 'Tamir.Goruntule',
    Ekle: 'Tamir.Ekle',
    Guncelle: 'Tamir.Guncelle',
    Sil: 'Tamir.Sil',
    DurumGuncelle: 'Tamir.DurumGuncelle',
    TeslimEt: 'Tamir.TeslimEt',
  },
  Stok: {
    Goruntule: 'Stok.Goruntule',
    Ekle: 'Stok.Ekle',
    Guncelle: 'Stok.Guncelle',
    Sil: 'Stok.Sil',
    Hareket: 'Stok.Hareket',
    Giris: 'Stok.Giris',
    Cikis: 'Stok.Cikis',
    Transfer: 'Stok.Transfer',
  },
  Alis: {
    Goruntule: 'Alis.Goruntule',
    Ekle: 'Alis.Ekle',
    Guncelle: 'Alis.Guncelle',
    Sil: 'Alis.Sil',
    Olustur: 'Alis.Olustur',
    Iptal: 'Alis.Iptal',
  },
  Satis: {
    Goruntule: 'Satis.Goruntule',
    Ekle: 'Satis.Ekle',
    Guncelle: 'Satis.Guncelle',
    Sil: 'Satis.Sil',
    Olustur: 'Satis.Olustur',
    Iptal: 'Satis.Iptal',
  },
  Kasa: {
    Goruntule: 'Kasa.Goruntule',
    Ekle: 'Kasa.Ekle',
    Guncelle: 'Kasa.Guncelle',
    Sil: 'Kasa.Sil',
    HareketGoruntule: 'Kasa.HareketGoruntule',
    Hareket: 'Kasa.Hareket',
    Transfer: 'Kasa.Transfer',
  },
  Banka: {
    Goruntule: 'Banka.Goruntule',
    Ekle: 'Banka.Ekle',
    Guncelle: 'Banka.Guncelle',
    Sil: 'Banka.Sil',
    HareketGoruntule: 'Banka.HareketGoruntule',
    Hareket: 'Banka.Hareket',
    Transfer: 'Banka.Transfer',
  },
  Kur: {
    Goruntule: 'Kur.Goruntule',
    Ekle: 'Kur.Ekle',
    Guncelle: 'Kur.Guncelle',
    Sil: 'Kur.Sil',
    GecmisGoruntule: 'Kur.GecmisGoruntule',
  },
  Rapor: {
    Goruntule: 'Rapor.Goruntule',
    Satis: 'Rapor.Satis',
    Alis: 'Rapor.Alis',
    Kasa: 'Rapor.Kasa',
    Stok: 'Rapor.Stok',
    Cari: 'Rapor.Cari',
    Urun: 'Rapor.Urun',
    Tamir: 'Rapor.Tamir',
  },
  // Legacy (geriye uyumluluk)
  CARI_GORUNTULE: 'CARI_GORUNTULE',
  CARI_DUZENLE: 'CARI_DUZENLE',
  URUN_GORUNTULE: 'URUN_GORUNTULE',
  URUN_DUZENLE: 'URUN_DUZENLE',
  TAMIR_GORUNTULE: 'TAMIR_GORUNTULE',
  TAMIR_DUZENLE: 'TAMIR_DUZENLE',
  STOK_GORUNTULE: 'STOK_GORUNTULE',
  STOK_DUZENLE: 'STOK_DUZENLE',
  SATIS_GORUNTULE: 'SATIS_GORUNTULE',
  SATIS_DUZENLE: 'SATIS_DUZENLE',
  SATIS_YAP: 'SATIS_DUZENLE',
  RAPOR_GORUNTULE: 'RAPOR_GORUNTULE',
  AYARLAR_GORUNTULE: 'AYARLAR_GORUNTULE',
  AYARLAR_DUZENLE: 'AYARLAR_DUZENLE',
} as const
