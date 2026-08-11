export const SayfaKodlari = {
  DASHBOARD: 'DASHBOARD',
  CARI: 'CARI',
  URUN: 'URUN',
  TAMIR: 'TAMIR',
  STOK: 'STOK',
  ALIS: 'ALIS',
  SATIS: 'SATIS',
  KASA: 'KASA',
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
    } else if (
      [
        'Ekle',
        'Guncelle',
        'Sil',
        'Hareket',
        'Giris',
        'Cikis',
        'Olustur',
        'PasifYap',
        'HareketGoruntule',
        'HareketEkle',
        'HareketDuzenle',
        'DurumGuncelle',
        'TeslimEt',
      ].includes(aksiyon)
    ) {
      sonuc.add(`${sayfa}_DUZENLE`)
      sonuc.add(`${modul}.Ekle`)
      sonuc.add(`${modul}.Guncelle`)
      sonuc.add(`${modul}.Sil`)
      if (modul === 'Stok') {
        sonuc.add('Stok.Hareket')
        sonuc.add('Stok.Giris')
        sonuc.add('Stok.Cikis')
      }
      if (modul === 'Cari') {
        sonuc.add('Cari.PasifYap')
        sonuc.add('Cari.HareketGoruntule')
        sonuc.add('Cari.HareketEkle')
        sonuc.add('Cari.HareketDuzenle')
        if (aksiyon === 'HareketGoruntule') {
          sonuc.add('Cari.Goruntule')
          sonuc.add(`${sayfa}_GORUNTULE`)
        }
      }
      if (modul === 'Urun') {
        sonuc.add('Urun.PasifYap')
      }
      if (modul === 'Tamir') {
        sonuc.add('Tamir.DurumGuncelle')
        sonuc.add('Tamir.TeslimEt')
      }
      if (modul === 'Satis' || modul === 'Alis') {
        sonuc.add(`${modul}.Olustur`)
      }
    }
  } else if (temiz.endsWith('_GORUNTULE')) {
    const sayfa = temiz.slice(0, -'_GORUNTULE'.length)
    sonuc.add(`${sayfaModulAdi(sayfa)}.Goruntule`)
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
  },
  Alis: {
    Goruntule: 'Alis.Goruntule',
    Ekle: 'Alis.Ekle',
    Guncelle: 'Alis.Guncelle',
    Sil: 'Alis.Sil',
    Olustur: 'Alis.Olustur',
  },
  Satis: {
    Goruntule: 'Satis.Goruntule',
    Ekle: 'Satis.Ekle',
    Guncelle: 'Satis.Guncelle',
    Sil: 'Satis.Sil',
    Olustur: 'Satis.Olustur',
  },
  Kasa: {
    Goruntule: 'Kasa.Goruntule',
    Ekle: 'Kasa.Ekle',
    Guncelle: 'Kasa.Guncelle',
    Sil: 'Kasa.Sil',
  },
  Rapor: {
    Goruntule: 'Rapor.Goruntule',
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
