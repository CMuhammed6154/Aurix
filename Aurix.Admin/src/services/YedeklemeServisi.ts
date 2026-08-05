import type { YedekFiltre, YedekKayit } from '../models/YedekKayit'
import type { YedeklemeAyar, YedeklemeAyarKaydet } from '../models/YedeklemeAyar'
import { API_TABAN_ADRESI } from './apiAyarlari'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'
import { oturumGetir } from './oturumDeposu'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type YedekApi = {
  id?: string
  Id?: string
  firmaId?: number | null
  FirmaId?: number | null
  firmaAdi?: string | null
  FirmaAdi?: string | null
  dosyaAdi?: string
  DosyaAdi?: string
  dosyaBoyutu?: number
  DosyaBoyutu?: number
  yedekTuru?: string
  YedekTuru?: string
  durum?: string
  Durum?: string
  olusturmaTarihi?: string
  OlusturmaTarihi?: string
  tamamlanmaTarihi?: string | null
  TamamlanmaTarihi?: string | null
  hataMesaji?: string | null
  HataMesaji?: string | null
}

function cevir(k: YedekApi): YedekKayit {
  return {
    Id: String(k.id ?? k.Id ?? ''),
    FirmaId: k.firmaId ?? k.FirmaId ?? null,
    FirmaAdi: k.firmaAdi ?? k.FirmaAdi ?? null,
    DosyaAdi: k.dosyaAdi ?? k.DosyaAdi ?? '',
    DosyaBoyutu: k.dosyaBoyutu ?? k.DosyaBoyutu ?? 0,
    YedekTuru: k.yedekTuru ?? k.YedekTuru ?? 'Manuel',
    Durum: k.durum ?? k.Durum ?? '',
    OlusturmaTarihi: k.olusturmaTarihi ?? k.OlusturmaTarihi ?? '',
    TamamlanmaTarihi: k.tamamlanmaTarihi ?? k.TamamlanmaTarihi ?? null,
    HataMesaji: k.hataMesaji ?? k.HataMesaji ?? null,
  }
}

async function hataOku(yanit: Response, varsayilan: string): Promise<string> {
  try {
    const metin = await yanit.text()
    if (!metin.trim()) return varsayilan
    try {
      const json = JSON.parse(metin) as { mesaj?: string; Mesaj?: string }
      return json.mesaj || json.Mesaj || metin
    } catch {
      return metin
    }
  } catch {
    return varsayilan
  }
}

export async function yedekleriGetir(filtre: YedekFiltre = {}): Promise<YedekKayit[]> {
  const params = sayfalamaQuery({
    sayfa: 1,
    sayfaBoyutu: 100,
    firmaId: filtre.FirmaId !== undefined && filtre.FirmaId !== '' ? filtre.FirmaId : undefined,
    durum: filtre.Durum?.trim(),
  })

  const yanit = await apiIstek(`/api/yedekleme/liste?${params}`)
  if (!yanit.ok) throw new Error(await hataOku(yanit, 'Yedek listesi alınamadı.'))
  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<YedekApi>(ham as never).veriler.map(cevir)
}

export async function yedekAl(firmaId: number | null): Promise<YedekKayit> {
  const yanit = await apiIstek('/api/yedekleme/yedek-al', {
    method: 'POST',
    body: JSON.stringify({
      firmaId: firmaId && firmaId > 0 ? firmaId : null,
      yedekTuru: 'Manuel',
    }),
  })
  if (!yanit.ok) throw new Error(await hataOku(yanit, 'Yedek alınamadı.'))
  return cevir((await apiGovdeOku<YedekApi>(yanit)))
}

export async function yedekSil(id: string): Promise<void> {
  const yanit = await apiIstek(`/api/yedekleme/${id}`, { method: 'DELETE' })
  if (!yanit.ok) throw new Error(await hataOku(yanit, 'Yedek silinemedi.'))
}

export async function yedekIndir(id: string, dosyaAdi: string): Promise<void> {
  const oturum = oturumGetir()
  const yanit = await fetch(`${API_TABAN_ADRESI}/api/yedekleme/${id}/indir`, {
    headers: oturum?.Token ? { Authorization: `Bearer ${oturum.Token}` } : {},
  })
  if (!yanit.ok) throw new Error(await hataOku(yanit, 'Yedek indirilemedi.'))

  const blob = await yanit.blob()
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = dosyaAdi || 'yedek.dump'
  document.body.appendChild(a)
  a.click()
  a.remove()
  URL.revokeObjectURL(url)
}

type AyarApi = {
  id?: string
  Id?: string
  firmaId?: number | null
  FirmaId?: number | null
  firmaAdi?: string | null
  FirmaAdi?: string | null
  aktifMi?: boolean
  AktifMi?: boolean
  yedeklemePeriyodu?: string
  YedeklemePeriyodu?: string
  calismaSaati?: string
  CalismaSaati?: string
  sonCalismaTarihi?: string | null
  SonCalismaTarihi?: string | null
  sonrakiCalismaTarihi?: string | null
  SonrakiCalismaTarihi?: string | null
  saklamaGunSayisi?: number
  SaklamaGunSayisi?: number
}

function ayarCevir(k: AyarApi): YedeklemeAyar {
  return {
    Id: String(k.id ?? k.Id ?? ''),
    FirmaId: k.firmaId ?? k.FirmaId ?? null,
    FirmaAdi: k.firmaAdi ?? k.FirmaAdi ?? null,
    AktifMi: Boolean(k.aktifMi ?? k.AktifMi ?? false),
    YedeklemePeriyodu: k.yedeklemePeriyodu ?? k.YedeklemePeriyodu ?? 'Gunluk',
    CalismaSaati: k.calismaSaati ?? k.CalismaSaati ?? '03:00',
    SonCalismaTarihi: k.sonCalismaTarihi ?? k.SonCalismaTarihi ?? null,
    SonrakiCalismaTarihi: k.sonrakiCalismaTarihi ?? k.SonrakiCalismaTarihi ?? null,
    SaklamaGunSayisi: k.saklamaGunSayisi ?? k.SaklamaGunSayisi ?? 30,
  }
}

export async function yedekAyarlariGetir(): Promise<YedeklemeAyar[]> {
  const yanit = await apiIstek('/api/yedekleme/ayarlar')
  if (!yanit.ok) throw new Error(await hataOku(yanit, 'Yedekleme ayarları alınamadı.'))
  return ((await apiGovdeOku<AyarApi[]>(yanit))).map(ayarCevir)
}

export async function yedekAyarKaydet(istek: YedeklemeAyarKaydet): Promise<YedeklemeAyar> {
  const yanit = await apiIstek('/api/yedekleme/ayarlar', {
    method: 'POST',
    body: JSON.stringify({
      firmaId: istek.FirmaId,
      aktifMi: istek.AktifMi,
      yedeklemePeriyodu: istek.YedeklemePeriyodu,
      calismaSaati: istek.CalismaSaati,
      saklamaGunSayisi: istek.SaklamaGunSayisi,
    }),
  })
  if (!yanit.ok) throw new Error(await hataOku(yanit, 'Ayar kaydedilemedi.'))
  return ayarCevir((await apiGovdeOku<AyarApi>(yanit)))
}

export async function yedekAyarGuncelle(
  id: string,
  istek: YedeklemeAyarKaydet,
): Promise<YedeklemeAyar> {
  const yanit = await apiIstek(`/api/yedekleme/ayarlar/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      firmaId: istek.FirmaId,
      aktifMi: istek.AktifMi,
      yedeklemePeriyodu: istek.YedeklemePeriyodu,
      calismaSaati: istek.CalismaSaati,
      saklamaGunSayisi: istek.SaklamaGunSayisi,
    }),
  })
  if (!yanit.ok) throw new Error(await hataOku(yanit, 'Ayar güncellenemedi.'))
  return ayarCevir((await apiGovdeOku<AyarApi>(yanit)))
}

export async function yedekAyarSil(id: string): Promise<void> {
  const yanit = await apiIstek(`/api/yedekleme/ayarlar/${id}`, { method: 'DELETE' })
  if (!yanit.ok) throw new Error(await hataOku(yanit, 'Ayar silinemedi.'))
}
