import { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Button, Card, CardBody, FormField, Input, Select, Textarea, useToast } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { alisOlustur } from '../../../services/AlisService'
import { kasalariGetir } from '../../../services/KasaService'
import { kurGuncelListele } from '../../../services/KurService'
import { ayarlariGetir, urunleriGetir } from '../../../services/UrunService'
import type { KasaListe } from '../../../models/Kasa'
import type { Ayar, UrunListe } from '../../../models/Urun'

type Satir = { UrunId: string; Gram: string; GramFiyati: string }

const BOS_SATIR: Satir = { UrunId: '', Gram: '', GramFiyati: '' }

function para(n: number) {
  return `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} TRY`
}
function sayi(v: string): number {
  const n = Number(v.replace(',', '.'))
  return Number.isFinite(n) ? n : 0
}
function yuvarla(n: number, basamak: number) {
  const k = 10 ** basamak
  return Math.round(n * k) / k
}

/** Müşteriden hurda altın alımı: kimlik kaydı, ayar/gram → has hesabı, nakit ödeme, stok girişi. */
function HurdaAlisSayfa() {
  const toast = useToast()
  const navigate = useNavigate()
  const { oturum } = useAuth()
  const [urunler, setUrunler] = useState<UrunListe[]>([])
  const [ayarlar, setAyarlar] = useState<Ayar[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [hasKuru, setHasKuru] = useState<number | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [islemde, setIslemde] = useState(false)
  const [hata, setHata] = useState('')

  const [ad, setAd] = useState('')
  const [kimlik, setKimlik] = useState('')
  const [telefon, setTelefon] = useState('')
  const [tarih, setTarih] = useState(new Date().toISOString().slice(0, 10))
  const [kasaId, setKasaId] = useState('')
  const [aciklama, setAciklama] = useState('')
  const [satirlar, setSatirlar] = useState<Satir[]>([{ ...BOS_SATIR }])

  useEffect(() => {
    void (async () => {
      try {
        const [u, a, k, kur] = await Promise.all([
          urunleriGetir({ urunTipi: 'Hurda', aktifMi: true, sayfa: 1, sayfaBoyutu: 200 }),
          ayarlariGetir(null, true),
          kasalariGetir({ subeId: oturum?.AktifSubeId ?? null, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 }),
          kurGuncelListele('Altin').catch(() => []),
        ])
        setUrunler(u.veriler)
        setAyarlar(a)
        setKasalar(k.veriler.filter((x) => x.ParaBirimi === 'TRY'))
        setHasKuru(kur.find((x) => x.Kod === 'HAS')?.Alis ?? null)
      } catch (e) {
        setHata(e instanceof Error ? e.message : 'Veriler alınamadı.')
      } finally {
        setYukleniyor(false)
      }
    })()
  }, [oturum?.AktifSubeId])

  const milyemOf = (urunId: string): number | null => {
    const u = urunler.find((x) => String(x.Id) === urunId)
    return ayarlar.find((a) => a.Id === u?.AyarId)?.Milyem ?? null
  }

  const hesap = useMemo(
    () =>
      satirlar.map((s) => {
        const gram = sayi(s.Gram)
        const milyem = milyemOf(s.UrunId)
        const has = milyem ? yuvarla(gram * milyem, 6) : 0
        const tutar = yuvarla(gram * sayi(s.GramFiyati), 2)
        return { gram, milyem, has, tutar }
      }),
    // eslint-disable-next-line react-hooks/exhaustive-deps
    [satirlar, urunler, ayarlar],
  )
  const toplamGram = hesap.reduce((a, h) => a + h.gram, 0)
  const toplamHas = hesap.reduce((a, h) => a + h.has, 0)
  const toplamTutar = hesap.reduce((a, h) => a + h.tutar, 0)

  const satirGuncelle = (i: number, alan: keyof Satir, deger: string) =>
    setSatirlar((o) => o.map((s, j) => (j === i ? { ...s, [alan]: deger } : s)))

  async function kaydet() {
    setHata('')
    if (!ad.trim()) return setHata('Müşteri adı soyadı zorunludur.')
    if (kimlik.trim().length < 5) return setHata('Kimlik no (T.C. / pasaport) zorunludur.')
    const dolu = satirlar.filter((s) => s.UrunId)
    if (dolu.length === 0) return setHata('En az bir hurda kalemi ekleyin.')
    for (const s of dolu) {
      if (!(sayi(s.Gram) > 0)) return setHata('Gram sıfırdan büyük olmalıdır.')
      if (!(sayi(s.GramFiyati) > 0)) return setHata('Gram fiyatı sıfırdan büyük olmalıdır.')
      if (!milyemOf(s.UrunId)) return setHata('Seçilen hurda ürününün ayarı (milyem) tanımlı değil.')
    }
    if (!kasaId) return setHata('Ödemenin çıkacağı kasayı seçin.')
    const subeId = oturum?.AktifSubeId
    if (!subeId) return setHata('Aktif şube seçili değil.')

    setIslemde(true)
    try {
      const kayit = await alisOlustur({
        SubeId: subeId,
        CariId: null,
        AlisTarihi: tarih,
        ParaBirimi: 'TRY',
        IndirimTutari: 0,
        Aciklama: aciklama,
        Tamamla: true,
        AlisTuru: 'Hurda',
        HurdaSahibiAdi: ad,
        HurdaSahibiKimlikNo: kimlik,
        HurdaSahibiTelefon: telefon,
        Kalemler: dolu.map((s) => {
          const gram = sayi(s.Gram)
          const milyem = milyemOf(s.UrunId) ?? 0
          return {
            UrunId: Number(s.UrunId),
            Miktar: 1,
            Gram: gram,
            HasGram: yuvarla(gram * milyem, 6),
            BirimFiyat: yuvarla(gram * sayi(s.GramFiyati), 2),
            IndirimTutari: 0,
            TasMaliyeti: 0,
            DigerMaliyet: 0,
          }
        }),
        Odemeler: [{ OdemeTipi: 'Nakit', KasaId: Number(kasaId), Tutar: toplamTutar, Aciklama: 'Hurda alımı' }],
      })
      toast.basari(`Hurda alışı tamamlandı (${kayit.AlisNo}).`)
      navigate(`/firma/alis/${kayit.Id}`)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Hurda Alış</h1>
          <p>Müşteriden hurda altın alımı: kimlik kaydı alınır, has karşılığı hesaplanır, nakit ödeme yapılır ve stoğa girer.</p>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}

      {!yukleniyor && urunler.length === 0 ? (
        <div className="ax-bilgi-kutusu">
          Hurda alışı için önce Ürünler bölümünde ürün tipi <strong>Hurda</strong> olan ve ayarı seçili ürünler tanımlayın
          (örn. “Hurda 14 Ayar”, “Hurda 22 Ayar”).
        </div>
      ) : null}

      <Card className="ax-tahsilat-kart ax-hurda-kart">
        <CardBody>
          <div className="ax-form-grid">
            <FormField label="Müşteri adı soyadı" htmlFor="hAd" zorunluMu>
              <Input id="hAd" value={ad} onChange={(e) => setAd(e.target.value)} maxLength={150} />
            </FormField>
            <FormField label="T.C. kimlik / pasaport no" htmlFor="hKimlik" zorunluMu>
              <Input id="hKimlik" value={kimlik} onChange={(e) => setKimlik(e.target.value)} maxLength={20} />
            </FormField>
            <FormField label="Telefon" htmlFor="hTel">
              <Input id="hTel" value={telefon} onChange={(e) => setTelefon(e.target.value)} maxLength={30} />
            </FormField>
            <FormField label="Tarih" htmlFor="hTarih">
              <Input id="hTarih" type="date" value={tarih} onChange={(e) => setTarih(e.target.value)} />
            </FormField>

            <div className="ax-field--full">
              <h3 style={{ margin: '0.5rem 0' }}>Hurda kalemleri</h3>
              {hasKuru != null && (
                <p className="ax-text-muted" style={{ margin: '0 0 0.5rem' }}>
                  Güncel has altın alış kuru: <strong>{para(hasKuru)}</strong>/gr — gram fiyatı = has kur × milyem.
                </p>
              )}
              {satirlar.map((s, i) => {
                const h = hesap[i]
                const onerilen = hasKuru != null && h.milyem ? yuvarla(hasKuru * h.milyem, 2) : null
                return (
                  <div key={i} className="ax-form-grid" style={{ alignItems: 'end', marginBottom: '0.5rem' }}>
                    <FormField label="Hurda ürünü (ayar)" htmlFor={`hUrun${i}`}>
                      <Select
                        id={`hUrun${i}`}
                        placeholder="Seçin"
                        value={s.UrunId}
                        onChange={(e) => satirGuncelle(i, 'UrunId', e.target.value)}
                        options={urunler.map((u) => ({
                          value: String(u.Id),
                          label: `${u.UrunAdi}${u.AyarAdi ? ` · ${u.AyarAdi}` : ''}`,
                        }))}
                      />
                    </FormField>
                    <FormField label="Gram" htmlFor={`hGram${i}`}>
                      <Input id={`hGram${i}`} inputMode="decimal" value={s.Gram} onChange={(e) => satirGuncelle(i, 'Gram', e.target.value)} />
                    </FormField>
                    <FormField
                      label={`Gram fiyatı (TRY)${onerilen != null ? ` · önerilen ${onerilen.toLocaleString('tr-TR')}` : ''}`}
                      htmlFor={`hFiyat${i}`}
                    >
                      <Input
                        id={`hFiyat${i}`}
                        inputMode="decimal"
                        value={s.GramFiyati}
                        placeholder={onerilen != null ? String(onerilen) : ''}
                        onChange={(e) => satirGuncelle(i, 'GramFiyati', e.target.value)}
                      />
                    </FormField>
                    <div>
                      <p className="ax-text-muted" style={{ margin: 0 }}>
                        Has: <strong>{h.has.toLocaleString('tr-TR', { maximumFractionDigits: 4 })} gr</strong> · Tutar:{' '}
                        <strong>{para(h.tutar)}</strong>
                      </p>
                      {satirlar.length > 1 && (
                        <Button size="sm" variant="outline" onClick={() => setSatirlar((o) => o.filter((_, j) => j !== i))}>
                          Satırı sil
                        </Button>
                      )}
                    </div>
                  </div>
                )
              })}
              <Button size="sm" variant="outline" onClick={() => setSatirlar((o) => [...o, { ...BOS_SATIR }])}>
                + Kalem ekle
              </Button>
            </div>

            <p className="ax-tahsilat-bakiye ax-field--full">
              <span>
                Toplam {toplamGram.toLocaleString('tr-TR', { maximumFractionDigits: 3 })} gr · Has{' '}
                {toplamHas.toLocaleString('tr-TR', { maximumFractionDigits: 4 })} gr
              </span>
              <strong>{para(toplamTutar)}</strong>
            </p>

            <FormField label="Ödemenin çıkacağı kasa (TRY)" htmlFor="hKasa" zorunluMu className="ax-field--full">
              <Select
                id="hKasa"
                placeholder="Kasa seçin"
                value={kasaId}
                onChange={(e) => setKasaId(e.target.value)}
                options={kasalar.map((k) => ({ value: String(k.Id), label: `${k.KasaAdi} · ${para(k.Bakiye)}` }))}
              />
            </FormField>
            <FormField label="Açıklama" htmlFor="hAciklama" className="ax-field--full">
              <Textarea id="hAciklama" rows={2} value={aciklama} onChange={(e) => setAciklama(e.target.value)} />
            </FormField>
            <div className="ax-field--full ax-tahsilat-aksiyon">
              <Button variant="primary" disabled={islemde || yukleniyor} onClick={() => void kaydet()}>
                {islemde ? 'Kaydediliyor…' : 'Hurdayı Satın Al'}
              </Button>
              <Button variant="outline" onClick={() => navigate('/firma/alis')}>
                Vazgeç
              </Button>
            </div>
          </div>
        </CardBody>
      </Card>
    </div>
  )
}

export default HurdaAlisSayfa
