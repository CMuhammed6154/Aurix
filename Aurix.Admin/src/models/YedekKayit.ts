export type YedekKayit = {
  Id: string
  FirmaId: number | null
  FirmaAdi: string | null
  DosyaAdi: string
  DosyaBoyutu: number
  YedekTuru: string
  Durum: string
  OlusturmaTarihi: string
  TamamlanmaTarihi: string | null
  HataMesaji: string | null
}

export type YedekFiltre = {
  FirmaId?: number | ''
  Durum?: string
}
