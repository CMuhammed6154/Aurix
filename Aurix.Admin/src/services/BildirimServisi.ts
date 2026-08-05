import type {
  Bildirim,
  BildirimListe,
  BildirimOlusturIstek,
  BildirimOlusturSonuc,
} from '../models/Bildirim'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'

type BildirimApi = {
  id?: string
  Id?: string
  firmaId?: number | null
  FirmaId?: number | null
  kullaniciId?: number | null
  KullaniciId?: number | null
  baslik?: string
  Baslik?: string
  mesaj?: string
  Mesaj?: string
  bildirimTuru?: string
  BildirimTuru?: string
  okunduMu?: boolean
  OkunduMu?: boolean
  olusturmaTarihi?: string
  OlusturmaTarihi?: string
  okunmaTarihi?: string | null
  OkunmaTarihi?: string | null
  aktifMi?: boolean
  AktifMi?: boolean
}

function cevir(k: BildirimApi): Bildirim {
  return {
    Id: String(k.id ?? k.Id ?? ''),
    FirmaId: k.firmaId ?? k.FirmaId ?? null,
    KullaniciId: k.kullaniciId ?? k.KullaniciId ?? null,
    Baslik: k.baslik ?? k.Baslik ?? '',
    Mesaj: k.mesaj ?? k.Mesaj ?? '',
    BildirimTuru: k.bildirimTuru ?? k.BildirimTuru ?? 'Bilgi',
    OkunduMu: k.okunduMu ?? k.OkunduMu ?? false,
    OlusturmaTarihi: k.olusturmaTarihi ?? k.OlusturmaTarihi ?? '',
    OkunmaTarihi: k.okunmaTarihi ?? k.OkunmaTarihi ?? null,
    AktifMi: k.aktifMi ?? k.AktifMi ?? true,
  }
}

function listeCevir(veri: Record<string, unknown>): BildirimListe {
  const ham = (veri.ogeler ?? veri.Ogeler ?? []) as BildirimApi[]
  return {
    Ogeler: ham.map(cevir).filter((b) => b.Id),
    OkunmamisSayisi: Number(veri.okunmamisSayisi ?? veri.OkunmamisSayisi ?? 0),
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

export async function bildirimleriGetir(): Promise<BildirimListe> {
  const yanit = await apiIstek('/api/bildirimler')
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Bildirimler alınamadı.'))
  }

  return listeCevir(await apiGovdeOku<Record<string, unknown>>(yanit))
}

export async function bildirimYonetimListele(): Promise<BildirimListe> {
  const yanit = await apiIstek('/api/bildirimler/yonetim')
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Duyurular alınamadı.'))
  }

  return listeCevir(await apiGovdeOku<Record<string, unknown>>(yanit))
}

export async function bildirimOlustur(istek: BildirimOlusturIstek): Promise<BildirimOlusturSonuc> {
  const yanit = await apiIstek('/api/bildirimler', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      firmaId: istek.FirmaId ?? null,
      kullaniciId: istek.KullaniciId ?? null,
      baslik: istek.Baslik,
      mesaj: istek.Mesaj,
      bildirimTuru: istek.BildirimTuru,
      tumFirmalaraMi: istek.TumFirmalaraMi ?? false,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Duyuru kaydedilemedi.'))
  }

  const veri = await apiGovdeOku<Record<string, unknown>>(yanit)
  const bildirimHam = (veri.bildirim ?? veri.Bildirim) as BildirimApi | undefined
  if (!bildirimHam) {
    throw new Error('Duyuru kaydedildi ancak yanıt okunamadı.')
  }

  return {
    Bildirim: cevir(bildirimHam),
    Adet: Number(veri.adet ?? veri.Adet ?? 1),
  }
}

export async function bildirimOkunduYap(id: string): Promise<Bildirim> {
  const yanit = await apiIstek(`/api/bildirimler/${id}/okundu`, { method: 'PUT' })
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Bildirim güncellenemedi.'))
  }

  return cevir((await apiGovdeOku<BildirimApi>(yanit)))
}

export async function bildirimTumuOkundu(): Promise<number> {
  const yanit = await apiIstek('/api/bildirimler/tumu-okundu', { method: 'PUT' })
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Bildirimler güncellenemedi.'))
  }

  const veri = await apiGovdeOku<Record<string, unknown>>(yanit)
  return Number(veri.adet ?? veri.Adet ?? 0)
}
