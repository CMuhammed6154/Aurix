import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku } from './sayfalama'

export type FirmaLogKaydi = {
  Id: string
  KullaniciAdi: string
  Islem: string
  Modul: string
  Aciklama: string
  IpAdresi: string
  BasariliMi: boolean
  OlusturmaTarihi: string
}

type LogApi = {
  id: string
  kullaniciAdi?: string
  islem?: string
  modul?: string
  aciklama?: string
  ipAdresi?: string
  basariliMi?: boolean
  olusturmaTarihi: string
}

export async function firmaLoglariGetir(sayfa: number, sayfaBoyutu = 25) {
  const yanit = await apiIstek(`/api/firma-log?sayfa=${sayfa}&sayfaBoyutu=${sayfaBoyutu}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'İşlem geçmişi alınamadı.'))
  }
  const s = sayfalamaOku<LogApi>((await apiGovdeOku(yanit)) as never)
  return {
    veriler: s.veriler.map<FirmaLogKaydi>((l) => ({
      Id: l.id,
      KullaniciAdi: l.kullaniciAdi ?? '',
      Islem: l.islem ?? '',
      Modul: l.modul ?? '',
      Aciklama: l.aciklama ?? '',
      IpAdresi: l.ipAdresi ?? '',
      BasariliMi: l.basariliMi ?? true,
      OlusturmaTarihi: l.olusturmaTarihi,
    })),
    toplamKayit: s.toplamKayit,
    toplamSayfa: s.toplamSayfa,
  }
}
