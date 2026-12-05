import { useEffect, type FormEvent } from 'react'
import { Button, EmptyState, FormField, Input, Select, Textarea, Loading } from '../ui'
import type { SelectOption } from '../ui'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import type {
  Ayar,
  Birim,
  Maden,
  Marka,
  TasTanim,
  UrunBarkodOlustur,
  UrunBilesenOlustur,
  UrunFormSekme,
  UrunGrubu,
  UrunListe,
  UrunMaliyetFiyat,
  UrunOlustur,
  UrunTasOlustur,
  UrunSertifikaOlustur,
} from '../../models/Urun'
import {
  URUN_FIRE_ASAMALARI,
  URUN_FIRE_TIPLERI,
  URUN_FORM_SEKMELER,
  URUN_SATIS_FIYATI_TIPLERI,
  URUN_TIPLERI,
  hasGramOnizle,
  kategoriMi,
  netAltinGramOnizle,
  tasGramToplamOnizle,
  urunIscilikUygunMu,
  urunMetalBilgisiUygunMu,
  urunTasBilgisiUygunMu,
} from '../../models/Urun'
import type { UrunFormAlanHatalari } from '../../hooks/useUrunForm'
import UrunBarkodPaneli from './UrunBarkodPaneli'
import UrunTasPaneli from './UrunTasPaneli'
import UrunBilesenPaneli from './UrunBilesenPaneli'
import UrunVaryantPaneli from './UrunVaryantPaneli'
import UrunGorselPaneli from './UrunGorselPaneli'
import UrunSertifikaPaneli from './UrunSertifikaPaneli'

type Props = {
  baslik: string
  form: UrunOlustur
  urunNo?: string
  duzenlemeMi?: boolean
  sekme: UrunFormSekme
  onSekme: (s: UrunFormSekme) => void
  yukleniyor?: boolean
  kaydediliyor: boolean
  hata: string
  alanHatalari: UrunFormAlanHatalari
  gruplar: UrunGrubu[]
  madenler: Maden[]
  ayarlar: Ayar[]
  birimler: Birim[]
  markalar: Marka[]
  tasTurleri: TasTanim[]
  anaUrunAdi?: string | null
  anaUrunNo?: string | null
  varyantlar: UrunListe[]
  onAlan: <K extends keyof UrunOlustur>(alan: K, deger: UrunOlustur[K]) => void
  onBarkodlar: (barkodlar: UrunBarkodOlustur[]) => void
  onTaslar: (taslar: UrunTasOlustur[]) => void
  onBilesenler: (bilesenler: UrunBilesenOlustur[]) => void
  onSertifikalar: (sertifikalar: UrunSertifikaOlustur[]) => void
  onYeniVaryant: () => void
  onVaryantGoster: (id: number) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
  fiyatOnizleme?: UrunMaliyetFiyat | null
  fiyatHesaplaniyor?: boolean
  fiyatHata?: string
  onFiyatiOnizle?: () => void
}

function bolumEtiketi(id: string): string {
  return URUN_FORM_SEKMELER.find((s) => s.id === id)?.etiket ?? id
}

function sayiInput(deger: number | null | undefined): string {
  return deger == null ? '' : String(deger)
}

function sayiOku(raw: string): number | null {
  const t = raw.trim()
  if (!t) return null
  const n = Number(t.replace(',', '.'))
  return Number.isFinite(n) ? n : null
}

function UrunFormKart({
  baslik,
  form,
  urunNo,
  duzenlemeMi,
  sekme,
  onSekme,
  yukleniyor,
  kaydediliyor,
  hata,
  alanHatalari,
  gruplar,
  madenler,
  ayarlar,
  birimler,
  markalar,
  tasTurleri,
  anaUrunAdi,
  anaUrunNo,
  varyantlar,
  onAlan,
  onBarkodlar,
  onTaslar,
  onBilesenler,
  onSertifikalar,
  onYeniVaryant,
  onVaryantGoster,
  onSubmit,
  onIptal,
  fiyatOnizleme,
  fiyatHesaplaniyor,
  fiyatHata,
  onFiyatiOnizle,
}: Props) {
  // Kaydırırken sol gezintide görünen bölümü vurgula (scroll-spy).
  useEffect(() => {
    if (yukleniyor) return
    const bolumler = Array.from(document.querySelectorAll<HTMLElement>('[data-bolum]'))
    if (bolumler.length === 0 || typeof IntersectionObserver === 'undefined') return
    const gozlemci = new IntersectionObserver(
      (kayitlar) => {
        const gorunen = kayitlar.find((k) => k.isIntersecting)
        const id = gorunen?.target.getAttribute('data-bolum')
        if (id) onSekme(id as UrunFormSekme)
      },
      { rootMargin: '-96px 0px -60% 0px' },
    )
    bolumler.forEach((b) => gozlemci.observe(b))
    return () => gozlemci.disconnect()
  }, [yukleniyor, onSekme])

  if (yukleniyor) {
    return <Loading metin="Form yükleniyor…" />
  }

  const tip = form.UrunTipi
  const metalMi = urunMetalBilgisiUygunMu(tip)
  const iscilikMi = urunIscilikUygunMu(tip)
  const tasMi = urunTasBilgisiUygunMu(tip)
  const tasGramToplami = tasGramToplamOnizle(form.Taslar ?? [])
  const efektifNetGram =
    form.BrutGram != null
      ? netAltinGramOnizle(form.BrutGram, tasGramToplami, form.DigerBilesenGram)
      : form.Gram

  const tipSecenekleri: SelectOption[] = URUN_TIPLERI.map((t) => ({
    value: t.deger,
    label: t.etiket,
  }))
  const kategoriSecenekleri: SelectOption[] = [
    { value: '', label: 'Seçiniz' },
    ...gruplar
      .filter((g) => kategoriMi(g) && (g.AktifMi || g.Id === form.KategoriId))
      .map((g) => ({ value: String(g.Id), label: g.Ad })),
  ]
  const grupSecenekleri: SelectOption[] = [
    { value: '', label: 'Seçiniz' },
    ...gruplar
      .filter((g) => g.AktifMi || g.Id === form.UrunGrubuId)
      .map((g) => ({ value: String(g.Id), label: g.Ad })),
  ]
  const madenSecenekleri: SelectOption[] = [
    { value: '', label: 'Seçiniz' },
    ...madenler.map((m) => ({ value: String(m.Id), label: m.Ad })),
  ]
  const ayarSecenekleri: SelectOption[] = [
    { value: '', label: 'Seçiniz' },
    ...ayarlar.map((a) => ({ value: String(a.Id), label: a.Ad })),
  ]
  const birimSecenekleri: SelectOption[] = [
    { value: '', label: 'Seçiniz' },
    ...birimler.map((b) => ({ value: String(b.Id), label: b.Ad })),
  ]
  const markaSecenekleri: SelectOption[] = [
    { value: '', label: 'Seçiniz' },
    ...markalar
      .filter((m) => m.AktifMi || m.Id === form.MarkaId)
      .map((m) => ({ value: String(m.Id), label: m.Ad })),
  ]
  return (
    <form className="ax-urun-form-sayfa" onSubmit={onSubmit} noValidate>
      <div className="ax-urun-form__baslik">
        <h2 className="ax-form-card__title">{baslik}</h2>
        {duzenlemeMi && urunNo ? (
          <span className="ax-text-mono ax-urun-form__no">{urunNo}</span>
        ) : null}
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-bolumlu-form">
      <nav className="ax-bolumlu-form__nav" aria-label="Form bölümleri">
        {URUN_FORM_SEKMELER.map((s) => (
          <button
            key={s.id}
            type="button"
            aria-current={sekme === s.id ? 'true' : undefined}
            className={sinifBirlestir(
              'ax-bolumlu-form__nav-btn',
              sekme === s.id && 'ax-bolumlu-form__nav-btn--aktif',
            )}
            onClick={() => {
              onSekme(s.id)
              document
                .getElementById(`urun-bolum-${s.id}`)
                ?.scrollIntoView({ behavior: 'smooth', block: 'start' })
            }}
          >
            {s.etiket}
          </button>
        ))}
      </nav>
      <div className="ax-bolumlu-form__icerik">

      <section id="urun-bolum-genel" className="ax-bolum" data-bolum="genel">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('genel')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <section className="ax-form-section ax-form-section--ilk">
            <h3 className="ax-form-section__title">Genel Bilgiler</h3>
            <div className="ax-form-grid">
              <FormField
                label="Ürün No"
                htmlFor="urunNo"
                aciklama="Sistem tarafından otomatik üretilir"
              >
                <Input
                  id="urunNo"
                  value={duzenlemeMi ? urunNo ?? '' : 'Kaydedince atanacak'}
                  readOnly
                  disabled
                />
              </FormField>

              <FormField
                label="Ürün Adı"
                htmlFor="urunAdi"
                zorunluMu
                hata={alanHatalari.UrunAdi}
                className="ax-field--full"
              >
                <Input
                  id="urunAdi"
                  value={form.UrunAdi}
                  onChange={(e) => onAlan('UrunAdi', e.target.value)}
                  required
                  maxLength={200}
                  aria-invalid={Boolean(alanHatalari.UrunAdi)}
                  autoComplete="off"
                />
              </FormField>

              <FormField
                label="Ürün Tipi"
                htmlFor="urunTipi"
                zorunluMu
                hata={alanHatalari.UrunTipi}
              >
                <Select
                  id="urunTipi"
                  options={tipSecenekleri}
                  value={form.UrunTipi}
                  onChange={(e) => onAlan('UrunTipi', e.target.value)}
                />
              </FormField>

              <FormField label="Kategori" htmlFor="urunKategori">
                <Select
                  id="urunKategori"
                  options={kategoriSecenekleri}
                  value={form.KategoriId == null ? '' : String(form.KategoriId)}
                  onChange={(e) =>
                    onAlan('KategoriId', e.target.value ? Number(e.target.value) : null)
                  }
                />
              </FormField>

              <FormField label="Ürün Grubu" htmlFor="urunGrubu">
                <Select
                  id="urunGrubu"
                  options={grupSecenekleri}
                  value={form.UrunGrubuId == null ? '' : String(form.UrunGrubuId)}
                  onChange={(e) =>
                    onAlan('UrunGrubuId', e.target.value ? Number(e.target.value) : null)
                  }
                />
              </FormField>

              <FormField label="Marka" htmlFor="urunMarka">
                <Select
                  id="urunMarka"
                  options={markaSecenekleri}
                  value={form.MarkaId == null ? '' : String(form.MarkaId)}
                  onChange={(e) =>
                    onAlan('MarkaId', e.target.value ? Number(e.target.value) : null)
                  }
                />
              </FormField>

              <FormField label="Model" htmlFor="urunModel">
                <Input
                  id="urunModel"
                  value={form.Model ?? ''}
                  onChange={(e) => onAlan('Model', e.target.value)}
                  maxLength={150}
                />
              </FormField>

              <FormField label="Koleksiyon" htmlFor="urunKoleksiyon">
                <Input
                  id="urunKoleksiyon"
                  value={form.Koleksiyon ?? ''}
                  onChange={(e) => onAlan('Koleksiyon', e.target.value)}
                  maxLength={150}
                />
              </FormField>

              <FormField label="Üretici" htmlFor="urunUretici">
                <Input
                  id="urunUretici"
                  value={form.Uretici ?? ''}
                  onChange={(e) => onAlan('Uretici', e.target.value)}
                  maxLength={150}
                />
              </FormField>
            </div>
          </section>
        </div>
      </section>

      <section id="urun-bolum-maden" className="ax-bolum" data-bolum="maden">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('maden')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <section className="ax-form-section ax-form-section--ilk">
            <h3 className="ax-form-section__title">Maden / Ağırlık</h3>
            {!metalMi ? (
              <p className="ax-text-muted ax-urun-form__ipucu">
                Seçili ürün tipi için maden ve ayar bilgisi zorunlu değildir.
              </p>
            ) : null}
            <div className="ax-form-grid">
              <FormField label="Maden" htmlFor="urunMaden">
                <Select
                  id="urunMaden"
                  options={madenSecenekleri}
                  value={form.MadenId == null ? '' : String(form.MadenId)}
                  onChange={(e) =>
                    onAlan('MadenId', e.target.value ? Number(e.target.value) : null)
                  }
                />
              </FormField>
              <FormField
                label="Ayar"
                htmlFor="urunAyar"
                aciklama={!form.MadenId ? 'Önce maden seçin' : undefined}
              >
                <Select
                  id="urunAyar"
                  options={ayarSecenekleri}
                  value={form.AyarId == null ? '' : String(form.AyarId)}
                  onChange={(e) =>
                    onAlan('AyarId', e.target.value ? Number(e.target.value) : null)
                  }
                  disabled={!form.MadenId}
                />
              </FormField>
              <FormField label="Birim" htmlFor="urunBirim">
                <Select
                  id="urunBirim"
                  options={birimSecenekleri}
                  value={form.BirimId == null ? '' : String(form.BirimId)}
                  onChange={(e) =>
                    onAlan('BirimId', e.target.value ? Number(e.target.value) : null)
                  }
                />
              </FormField>
              <FormField
                label="Brüt Gram"
                htmlFor="urunBrutGram"
                aciklama="Taş + diğer bileşenler dahil toplam ağırlık (opsiyonel)"
              >
                <Input
                  id="urunBrutGram"
                  type="number"
                  step="any"
                  value={sayiInput(form.BrutGram)}
                  onChange={(e) => onAlan('BrutGram', sayiOku(e.target.value))}
                />
              </FormField>
              {form.BrutGram != null && (
                <>
                  <FormField
                    label="Taş Gramı"
                    htmlFor="urunTasGram"
                    aciklama="Taşlar sekmesindeki satırlardan otomatik toplanır"
                  >
                    <Input id="urunTasGram" value={sayiInput(tasGramToplami)} readOnly disabled />
                  </FormField>
                  <FormField label="Diğer Bileşen Gramı" htmlFor="urunDigerBilesenGram">
                    <Input
                      id="urunDigerBilesenGram"
                      type="number"
                      step="any"
                      value={sayiInput(form.DigerBilesenGram ?? 0)}
                      onChange={(e) => onAlan('DigerBilesenGram', sayiOku(e.target.value) ?? 0)}
                    />
                  </FormField>
                </>
              )}
              <FormField
                label={form.BrutGram != null ? 'Net Altın Gram' : 'Gram'}
                htmlFor="urunGram"
                aciklama={
                  form.BrutGram != null
                    ? 'Brüt − Taş − Diğer bileşen (otomatik)'
                    : undefined
                }
              >
                <Input
                  id="urunGram"
                  type="number"
                  step="any"
                  value={sayiInput(efektifNetGram)}
                  onChange={(e) => onAlan('Gram', sayiOku(e.target.value))}
                  readOnly={form.BrutGram != null}
                  disabled={form.BrutGram != null}
                />
              </FormField>
              <FormField
                label="Has Gram"
                htmlFor="urunHasGram"
                aciklama="Net Altın Gram × Ayar milyeminden otomatik hesaplanır"
              >
                <Input
                  id="urunHasGram"
                  value={sayiInput(
                    hasGramOnizle(efektifNetGram, ayarlar.find((a) => a.Id === form.AyarId)?.Milyem),
                  )}
                  readOnly
                  disabled
                />
              </FormField>
            </div>
          </section>

          <section className="ax-form-section">
            <h3 className="ax-form-section__title">İşçilik</h3>
            {!iscilikMi ? (
              <p className="ax-text-muted ax-urun-form__ipucu">
                Seçili ürün tipi için işçilik alanları genellikle kullanılmaz.
              </p>
            ) : null}
            <div className="ax-form-grid">
              <FormField label="İşçilik Türü" htmlFor="urunIscilikTuru">
                <Input
                  id="urunIscilikTuru"
                  value={form.IscilikTuru ?? ''}
                  onChange={(e) => onAlan('IscilikTuru', e.target.value)}
                  maxLength={50}
                />
              </FormField>
              <FormField label="İşçilik Tutarı" htmlFor="urunIscilikTutari">
                <Input
                  id="urunIscilikTutari"
                  type="number"
                  step="any"
                  value={sayiInput(form.IscilikTutari)}
                  onChange={(e) => onAlan('IscilikTutari', sayiOku(e.target.value))}
                />
              </FormField>
            </div>
          </section>
        </div>
      </section>

      <section id="urun-bolum-barkod" className="ax-bolum" data-bolum="barkod">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('barkod')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <UrunBarkodPaneli barkodlar={form.Barkodlar ?? []} onDegistir={onBarkodlar} />
        </div>
      </section>

      <section id="urun-bolum-tas" className="ax-bolum" data-bolum="tas">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('tas')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          {!tasMi ? (
            <EmptyState
              baslik="Taş bilgisi uygulanmaz"
              aciklama="Seçili ürün tipine taş satırı eklenemez. Takı, Taş veya Diğer tipini seçin."
            />
          ) : (
            <UrunTasPaneli
              taslar={form.Taslar ?? []}
              tasTurleri={tasTurleri}
              onDegistir={onTaslar}
            />
          )}
        </div>
      </section>

      <section id="urun-bolum-bilesen" className="ax-bolum" data-bolum="bilesen">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('bilesen')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <UrunBilesenPaneli
            bilesenler={form.Bilesenler ?? []}
            birimler={birimler}
            onDegistir={onBilesenler}
          />
        </div>
      </section>

      <section id="urun-bolum-varyant" className="ax-bolum" data-bolum="varyant">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('varyant')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <UrunVaryantPaneli
            anaUrunId={form.AnaUrunId}
            anaUrunAdi={anaUrunAdi}
            anaUrunNo={anaUrunNo}
            varyantEtiketi={form.VaryantEtiketi ?? ''}
            onVaryantEtiketi={(v) => onAlan('VaryantEtiketi', v)}
            duzenlemeMi={duzenlemeMi}
            varyantlar={varyantlar}
            onYeniVaryant={onYeniVaryant}
            onVaryantGoster={onVaryantGoster}
          />
        </div>
      </section>

      <section id="urun-bolum-sertifika" className="ax-bolum" data-bolum="sertifika">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('sertifika')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <UrunSertifikaPaneli
            sertifikalar={form.Sertifikalar ?? []}
            onDegistir={onSertifikalar}
          />
        </div>
      </section>

      <section id="urun-bolum-fiyat" className="ax-bolum" data-bolum="fiyat">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('fiyat')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <section className="ax-form-section ax-form-section--ilk">
            <h3 className="ax-form-section__title">Maliyet Bileşenleri</h3>
            <div className="ax-form-grid">
              <FormField
                label="Taş Maliyeti"
                htmlFor="urunTasMaliyeti"
                aciklama="Birim başına, TRY"
              >
                <Input
                  id="urunTasMaliyeti"
                  type="number"
                  step="any"
                  value={sayiInput(form.TasMaliyeti ?? 0)}
                  onChange={(e) => onAlan('TasMaliyeti', sayiOku(e.target.value) ?? 0)}
                />
              </FormField>
              <FormField
                label="Diğer Ek Maliyet"
                htmlFor="urunDigerMaliyet"
                aciklama="Birim başına, TRY"
              >
                <Input
                  id="urunDigerMaliyet"
                  type="number"
                  step="any"
                  value={sayiInput(form.DigerMaliyet ?? 0)}
                  onChange={(e) => onAlan('DigerMaliyet', sayiOku(e.target.value) ?? 0)}
                />
              </FormField>
            </div>
          </section>

          <section className="ax-form-section">
            <h3 className="ax-form-section__title">Fire</h3>
            <div className="ax-form-grid">
              <FormField label="Fire Hesap Tipi" htmlFor="urunFireTipi">
                <Select
                  id="urunFireTipi"
                  options={URUN_FIRE_TIPLERI.map((t) => ({ value: t.deger, label: t.etiket }))}
                  value={form.FireHesapTipi ?? 'Yok'}
                  onChange={(e) => onAlan('FireHesapTipi', e.target.value)}
                />
              </FormField>
              {form.FireHesapTipi !== 'Yok' && (
                <>
                  <FormField
                    label={form.FireHesapTipi === 'Yuzde' ? 'Fire Oranı (%)' : 'Fire Miktarı (gram)'}
                    htmlFor="urunFireDegeri"
                  >
                    <Input
                      id="urunFireDegeri"
                      type="number"
                      step="any"
                      value={sayiInput(form.FireDegeri)}
                      onChange={(e) => onAlan('FireDegeri', sayiOku(e.target.value))}
                    />
                  </FormField>
                  <FormField
                    label="Fire Aşaması"
                    htmlFor="urunFireAsamasi"
                    aciklama="Fire yalnızca bu tek aşamada uygulanır"
                  >
                    <Select
                      id="urunFireAsamasi"
                      options={URUN_FIRE_ASAMALARI.filter((a) => a.deger !== 'Yok').map((a) => ({
                        value: a.deger,
                        label: a.etiket,
                      }))}
                      value={form.FireAsamasi && form.FireAsamasi !== 'Yok' ? form.FireAsamasi : 'Maliyet'}
                      onChange={(e) => onAlan('FireAsamasi', e.target.value)}
                    />
                  </FormField>
                </>
              )}
            </div>
            {form.FireHesapTipi !== 'Yok' && (
              <p className="ax-text-muted ax-urun-form__ipucu">
                {form.FireAsamasi === 'Alis'
                  ? 'Alışta kredilendirilen gramdan düşülür.'
                  : 'Maliyet hesabına ek TRY maliyeti olarak eklenir.'}
              </p>
            )}
          </section>

          <section className="ax-form-section">
            <h3 className="ax-form-section__title">Satış Fiyatı</h3>
            <div className="ax-form-grid">
              <FormField label="Fiyatlandırma Yöntemi" htmlFor="urunFiyatTipi">
                <Select
                  id="urunFiyatTipi"
                  options={URUN_SATIS_FIYATI_TIPLERI.map((t) => ({ value: t.deger, label: t.etiket }))}
                  value={form.SatisFiyatiTipi ?? 'Sabit'}
                  onChange={(e) => onAlan('SatisFiyatiTipi', e.target.value)}
                />
              </FormField>
              {form.SatisFiyatiTipi !== 'Otomatik' && (
                <FormField
                  label={
                    form.SatisFiyatiTipi === 'MaliyetYuzdeKar'
                      ? 'Kâr Oranı (%)'
                      : form.SatisFiyatiTipi === 'MaliyetSabitKar'
                        ? 'Kâr Tutarı (TRY)'
                        : 'Sabit Fiyat (TRY)'
                  }
                  htmlFor="urunFiyatDegeri"
                >
                  <Input
                    id="urunFiyatDegeri"
                    type="number"
                    step="any"
                    value={sayiInput(form.SatisFiyatiDegeri)}
                    onChange={(e) => onAlan('SatisFiyatiDegeri', sayiOku(e.target.value))}
                  />
                </FormField>
              )}
            </div>
            {form.SatisFiyatiTipi === 'Otomatik' && (
              <p className="ax-text-muted ax-urun-form__ipucu">
                Satış fiyatı, güncel has altın satış kuru + işçilik + taş/diğer maliyetten otomatik hesaplanır.
              </p>
            )}
          </section>

          {duzenlemeMi && (
            <section className="ax-form-section">
              <h3 className="ax-form-section__title">Önizleme</h3>
              <p className="ax-text-muted ax-urun-form__ipucu">
                Kaydedilmiş ürün verisiyle, güncel kur üzerinden hesaplanır. Alanları değiştirdikten
                sonra önce kaydedip ardından yeniden hesaplayın.
              </p>
              <Button type="button" variant="secondary" loading={fiyatHesaplaniyor} onClick={onFiyatiOnizle}>
                Hesapla
              </Button>
              {fiyatHata && <div className="hata" style={{ marginTop: 8 }}>{fiyatHata}</div>}
              {fiyatOnizleme && (
                <div className="ax-form-grid" style={{ marginTop: 12 }}>
                  <FormField label="Has Gram" htmlFor="onizlemeHasGram">
                    <Input id="onizlemeHasGram" value={sayiInput(fiyatOnizleme.HasGram)} readOnly disabled />
                  </FormField>
                  <FormField label="Altın Maliyeti" htmlFor="onizlemeAltinMaliyeti">
                    <Input id="onizlemeAltinMaliyeti" value={sayiInput(fiyatOnizleme.AltinMaliyeti)} readOnly disabled />
                  </FormField>
                  <FormField label="Fire Miktarı (gram)" htmlFor="onizlemeFireMiktari">
                    <Input id="onizlemeFireMiktari" value={sayiInput(fiyatOnizleme.FireMiktariGram)} readOnly disabled />
                  </FormField>
                  <FormField label="Fire Maliyeti" htmlFor="onizlemeFireMaliyeti">
                    <Input id="onizlemeFireMaliyeti" value={sayiInput(fiyatOnizleme.FireMaliyeti)} readOnly disabled />
                  </FormField>
                  <FormField label="Toplam Maliyet" htmlFor="onizlemeToplamMaliyet">
                    <Input id="onizlemeToplamMaliyet" value={sayiInput(fiyatOnizleme.ToplamMaliyet)} readOnly disabled />
                  </FormField>
                  <FormField label="Satış Fiyatı" htmlFor="onizlemeSatisFiyati">
                    <Input id="onizlemeSatisFiyati" value={sayiInput(fiyatOnizleme.SatisFiyati)} readOnly disabled />
                  </FormField>
                  <FormField label="Brüt Kâr" htmlFor="onizlemeBrutKar">
                    <Input id="onizlemeBrutKar" value={sayiInput(fiyatOnizleme.BrutKar)} readOnly disabled />
                  </FormField>
                  <FormField label="Kâr Oranı (%)" htmlFor="onizlemeKarOrani">
                    <Input id="onizlemeKarOrani" value={sayiInput(fiyatOnizleme.KarOraniYuzde)} readOnly disabled />
                  </FormField>
                </div>
              )}
            </section>
          )}
        </div>
      </section>

      <section id="urun-bolum-gorsel" className="ax-bolum" data-bolum="gorsel">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('gorsel')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <UrunGorselPaneli
            gorselDosyaId={form.GorselDosyaId}
            gorselAdi={form.GorselAdi}
            onDegistir={(dosyaId, dosyaAdi) => {
              onAlan('GorselDosyaId', dosyaId)
              onAlan('GorselAdi', dosyaAdi)
            }}
          />
        </div>
      </section>

      <section id="urun-bolum-aciklama" className="ax-bolum" data-bolum="aciklama">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('aciklama')}</h2>
        </div>
        <div className="ax-urun-form__govde">
          <section className="ax-form-section ax-form-section--ilk">
            <h3 className="ax-form-section__title">Açıklama</h3>
            <FormField label="Açıklama" htmlFor="urunAciklama" className="ax-field--full">
              <Textarea
                id="urunAciklama"
                value={form.Aciklama ?? ''}
                onChange={(e) => onAlan('Aciklama', e.target.value)}
                rows={5}
                maxLength={1000}
              />
            </FormField>
          </section>
        </div>
      </section>

      </div>
      </div>

      <div className="ax-kaydet-cubugu">
        <span className="ax-kaydet-cubugu__not">
          {duzenlemeMi ? 'Değişiklikler kaydedilince ürüne uygulanır.' : 'Zorunlu alanları doldurup kaydedin.'}
        </span>
        <div className="ax-kaydet-cubugu__aksiyonlar">
          <Button type="button" variant="secondary" onClick={onIptal} disabled={kaydediliyor}>
            İptal
          </Button>
          <Button type="submit" variant="primary" disabled={kaydediliyor}>
            {kaydediliyor ? 'Kaydediliyor…' : duzenlemeMi ? 'Güncelle' : 'Kaydet'}
          </Button>
        </div>
      </div>
    </form>
  )
}

export default UrunFormKart
