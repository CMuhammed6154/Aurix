import type { FormEvent } from 'react'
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
  UrunFormSekme,
  UrunGrubu,
  UrunOlustur,
  UrunTasOlustur,
  UrunSertifikaOlustur,
} from '../../models/Urun'
import {
  URUN_ENTEGRASYON_DURUMLARI,
  URUN_FORM_SEKMELER,
  URUN_TIPLERI,
  urunIscilikUygunMu,
  urunMetalBilgisiUygunMu,
  urunTasBilgisiUygunMu,
} from '../../models/Urun'
import type { UrunFormAlanHatalari } from '../../hooks/useUrunForm'
import UrunBarkodPaneli from './UrunBarkodPaneli'
import UrunTasPaneli from './UrunTasPaneli'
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
  onAlan: <K extends keyof UrunOlustur>(alan: K, deger: UrunOlustur[K]) => void
  onBarkodlar: (barkodlar: UrunBarkodOlustur[]) => void
  onTaslar: (taslar: UrunTasOlustur[]) => void
  onSertifikalar: (sertifikalar: UrunSertifikaOlustur[]) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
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
  onAlan,
  onBarkodlar,
  onTaslar,
  onSertifikalar,
  onSubmit,
  onIptal,
}: Props) {
  if (yukleniyor) {
    return <Loading metin="Form yükleniyor…" />
  }

  const tip = form.UrunTipi
  const metalMi = urunMetalBilgisiUygunMu(tip)
  const iscilikMi = urunIscilikUygunMu(tip)
  const tasMi = urunTasBilgisiUygunMu(tip)

  const tipSecenekleri: SelectOption[] = URUN_TIPLERI.map((t) => ({
    value: t.deger,
    label: t.etiket,
  }))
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
  const entegrasyonSecenekleri: SelectOption[] = URUN_ENTEGRASYON_DURUMLARI.map((d) => ({
    value: d.deger,
    label: d.etiket,
  }))

  return (
    <form className="ax-form-card ax-urun-form" onSubmit={onSubmit} noValidate>
      <div className="ax-urun-form__baslik">
        <h2 className="ax-form-card__title">{baslik}</h2>
        {duzenlemeMi && urunNo ? (
          <span className="ax-text-mono ax-urun-form__no">{urunNo}</span>
        ) : null}
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-tabs ax-urun-form__tabs" role="tablist">
        {URUN_FORM_SEKMELER.map((s) => (
          <button
            key={s.id}
            type="button"
            role="tab"
            aria-selected={sekme === s.id}
            className={sinifBirlestir('ax-tabs__btn', sekme === s.id && 'ax-tabs__btn--active')}
            onClick={() => onSekme(s.id)}
          >
            {s.etiket}
          </button>
        ))}
      </div>

      {sekme === 'genel' && (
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
            </div>
          </section>
        </div>
      )}

      {sekme === 'maden' && (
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
              <FormField label="Gram" htmlFor="urunGram">
                <Input
                  id="urunGram"
                  type="number"
                  step="any"
                  value={sayiInput(form.Gram)}
                  onChange={(e) => onAlan('Gram', sayiOku(e.target.value))}
                />
              </FormField>
              <FormField label="Has Gram" htmlFor="urunHasGram">
                <Input
                  id="urunHasGram"
                  type="number"
                  step="any"
                  value={sayiInput(form.HasGram)}
                  onChange={(e) => onAlan('HasGram', sayiOku(e.target.value))}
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
      )}

      {sekme === 'barkod' && (
        <div className="ax-urun-form__govde">
          <UrunBarkodPaneli barkodlar={form.Barkodlar ?? []} onDegistir={onBarkodlar} />
        </div>
      )}

      {sekme === 'tas' && (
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
      )}

      {sekme === 'sertifika' && (
        <div className="ax-urun-form__govde">
          <UrunSertifikaPaneli
            sertifikalar={form.Sertifikalar ?? []}
            onDegistir={onSertifikalar}
          />
        </div>
      )}

      {sekme === 'entegrasyon' && (
        <div className="ax-urun-form__govde">
          <section className="ax-form-section ax-form-section--ilk">
            <h3 className="ax-form-section__title">Entegrasyon</h3>
            <p className="ax-text-muted ax-urun-form__ipucu">
              Logo, Paraşüt, Mikro gibi sistemler için alanlar. Bu aşamada yalnızca kayıt edilir.
            </p>
            <div className="ax-form-grid">
              <FormField label="Muhasebe Kodu" htmlFor="urunMuhasebe">
                <Input
                  id="urunMuhasebe"
                  value={form.MuhasebeKodu ?? ''}
                  onChange={(e) => onAlan('MuhasebeKodu', e.target.value)}
                  maxLength={50}
                />
              </FormField>
              <FormField label="Dış Sistem ID" htmlFor="urunDisSistem">
                <Input
                  id="urunDisSistem"
                  value={form.DisSistemId ?? ''}
                  onChange={(e) => onAlan('DisSistemId', e.target.value)}
                  maxLength={100}
                />
              </FormField>
              <FormField label="Entegrasyon Durumu" htmlFor="urunEntegrasyon">
                <Select
                  id="urunEntegrasyon"
                  options={entegrasyonSecenekleri}
                  value={form.EntegrasyonDurumu || 'Eslesmedi'}
                  onChange={(e) => onAlan('EntegrasyonDurumu', e.target.value)}
                />
              </FormField>
            </div>
          </section>
        </div>
      )}

      {sekme === 'aciklama' && (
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
      )}

      <div className="ax-urun-form__aksiyonlar">
        <Button type="button" variant="outline" onClick={onIptal} disabled={kaydediliyor}>
          İptal
        </Button>
        <Button type="submit" variant="primary" disabled={kaydediliyor}>
          {kaydediliyor ? 'Kaydediliyor…' : duzenlemeMi ? 'Güncelle' : 'Kaydet'}
        </Button>
      </div>
    </form>
  )
}

export default UrunFormKart
