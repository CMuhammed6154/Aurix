export type FirmaSube = {
  Id: number
  Guid: string
  FirmaId: number
  SubeAdi: string
  SubeKodu: string
  YetkiliKisi: string
  Telefon: string
  Email: string
  Adres: string
  Il: string
  Ilce: string
  PostaKodu: string
  VergiDairesi: string
  VergiNo: string
  AktifMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi: string | null
}

export type FirmaSubeOlusturIstek = {
  FirmaId: number
  SubeAdi: string
  SubeKodu: string
  YetkiliKisi: string
  Telefon: string
  Email: string
  Adres: string
  Il: string
  Ilce: string
  PostaKodu: string
  VergiDairesi: string
  VergiNo: string
  AktifMi: boolean
}

export type FirmaSubeGuncelleIstek = {
  SubeAdi: string
  SubeKodu: string
  YetkiliKisi: string
  Telefon: string
  Email: string
  Adres: string
  Il: string
  Ilce: string
  PostaKodu: string
  VergiDairesi: string
  VergiNo: string
}

export function bosSubeFormu(firmaId = 0): FirmaSubeOlusturIstek {
  return {
    FirmaId: firmaId,
    SubeAdi: '',
    SubeKodu: '',
    YetkiliKisi: '',
    Telefon: '',
    Email: '',
    Adres: '',
    Il: '',
    Ilce: '',
    PostaKodu: '',
    VergiDairesi: '',
    VergiNo: '',
    AktifMi: true,
  }
}
