export const TEMA_SECENEKLERI = [
  { deger: 'KlasikAltin', etiket: 'Klasik Altın', aciklama: 'Altın vurgu + lacivert menü (varsayılan)' },
  { deger: 'SadeLacivert', etiket: 'Sade Lacivert', aciklama: 'Lacivert vurgu, daha az renk kullanımı' },
  { deger: 'YuksekKontrast', etiket: 'Yüksek Kontrast', aciklama: 'Güçlü kontrast, kolay okunurluk' },
] as const

export const YOGUNLUK_SECENEKLERI = [
  { deger: 'Normal', etiket: 'Normal', aciklama: 'Standart boşluk ve satır yüksekliği' },
  { deger: 'Kompakt', etiket: 'Kompakt', aciklama: 'Daha sık boşluklu, ekranda daha fazla veri' },
] as const

export type KullaniciTemasi = (typeof TEMA_SECENEKLERI)[number]['deger']
export type KullaniciYogunlugu = (typeof YOGUNLUK_SECENEKLERI)[number]['deger']

export type KullaniciTercihi = {
  KullaniciId: number
  Tema: KullaniciTemasi
  Yogunluk: KullaniciYogunlugu
}
