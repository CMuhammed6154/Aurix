import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

export type KurCanliKalem = {
  Kod: string
  Ad: string
  Grup: string
  Alis: number | null
  Satis: number | null
  ParaBirimi: string
  Kaynak: string
  DegisimYuzde?: number | null
  Aciklama?: string | null
}

export type KurCanliGecmisNokta = {
  Tarih: string
  Kod: string
  Alis: number
}

export type KurCanliSonuc = {
  CekilmeZamaniUtc: string
  BultenTarihi?: string | null
  BultenNo?: string | null
  DovizKaynak: string
  AltinKaynak: string
  Uyari?: string | null
  Dovizler: KurCanliKalem[]
  Altinlar: KurCanliKalem[]
  Gecmis: KurCanliGecmisNokta[]
}

type ApiKalem = {
  kod: string
  ad: string
  grup: string
  alis?: number | null
  satis?: number | null
  paraBirimi?: string
  kaynak?: string
  degisimYuzde?: number | null
  aciklama?: string | null
}

type ApiGecmis = { tarih: string; kod: string; alis: number }

type ApiSonuc = {
  cekilmeZamaniUtc: string
  bultenTarihi?: string | null
  bultenNo?: string | null
  dovizKaynak?: string
  altinKaynak?: string
  uyari?: string | null
  dovizler?: ApiKalem[]
  altinlar?: ApiKalem[]
  gecmis?: ApiGecmis[]
}

function kalemCevir(a: ApiKalem): KurCanliKalem {
  return {
    Kod: a.kod,
    Ad: a.ad,
    Grup: a.grup,
    Alis: a.alis ?? null,
    Satis: a.satis ?? null,
    ParaBirimi: a.paraBirimi ?? 'TRY',
    Kaynak: a.kaynak ?? '',
    DegisimYuzde: a.degisimYuzde,
    Aciklama: a.aciklama,
  }
}

export async function kurCanliGetir(): Promise<KurCanliSonuc> {
  const yanit = await apiIstek('/api/kur/canli')
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Canlı kurlar alınamadı.'))
  const a = await apiGovdeOku<ApiSonuc>(yanit)
  return {
    CekilmeZamaniUtc: a.cekilmeZamaniUtc,
    BultenTarihi: a.bultenTarihi,
    BultenNo: a.bultenNo,
    DovizKaynak: a.dovizKaynak ?? 'TCMB',
    AltinKaynak: a.altinKaynak ?? 'TCMB',
    Uyari: a.uyari,
    Dovizler: (a.dovizler ?? []).map(kalemCevir),
    Altinlar: (a.altinlar ?? []).map(kalemCevir),
    Gecmis: (a.gecmis ?? []).map((g) => ({
      Tarih: g.tarih,
      Kod: g.kod,
      Alis: g.alis,
    })),
  }
}
