import { useEffect, type FormEvent } from 'react'
import { Button, FormField, Input, Select, Textarea, Loading } from '../ui'
import type { SelectOption } from '../ui'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import type { CariFormSekme, CariGrubu, CariOlustur } from '../../models/Cari'
import { CARI_FORM_SEKMELER, CARI_TIPLERI } from '../../models/Cari'
import type { FiyatListesi } from '../../models/FiyatListesi'

type Props = {
  baslik: string
  form: CariOlustur
  cariNo?: string
  duzenlemeMi?: boolean
  sekme: CariFormSekme
  onSekme: (s: CariFormSekme) => void
  yukleniyor?: boolean
  kaydediliyor: boolean
  hata: string
  gruplar?: CariGrubu[]
  fiyatListeleri?: FiyatListesi[]
  onAlan: <K extends keyof CariOlustur>(alan: K, deger: CariOlustur[K]) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
}

function bolumEtiketi(id: string): string {
  return CARI_FORM_SEKMELER.find((s) => s.id === id)?.etiket ?? id
}

function CariFormKart({
  baslik,
  form,
  cariNo,
  duzenlemeMi,
  sekme,
  onSekme,
  yukleniyor,
  kaydediliyor,
  hata,
  gruplar = [],
  fiyatListeleri = [],
  onAlan,
  onSubmit,
  onIptal,
}: Props) {
  // Kaydırırken sol gezintide görünen bölümü vurgula (scroll-spy).
  useEffect(() => {
    if (yukleniyor) return
    const bolumler = Array.from(document.querySelectorAll<HTMLElement>('[data-bolum]'))
    if (bolumler.length === 0 || typeof IntersectionObserver === 'undefined') return
    const gozlemci = new IntersectionObserver(
      (kayitlar) => {
        const id = kayitlar.find((k) => k.isIntersecting)?.target.getAttribute('data-bolum')
        if (id) onSekme(id as CariFormSekme)
      },
      { rootMargin: '-96px 0px -60% 0px' },
    )
    bolumler.forEach((b) => gozlemci.observe(b))
    return () => gozlemci.disconnect()
  }, [yukleniyor, onSekme])

  if (yukleniyor) {
    return <Loading metin="Form yükleniyor…" />
  }

  const kisiMi = form.CariTipi === 'Kisi'
  const grupSecenekleri: SelectOption[] = [
    { value: '', label: 'Seçiniz' },
    ...gruplar
      .filter((g) => g.AktifMi || g.Id === form.CariGrubuId)
      .map((g) => ({ value: String(g.Id), label: g.Ad })),
  ]
  const fiyatListesiSecenekleri: SelectOption[] = [
    { value: '', label: 'Standart fiyatlandırma (atanmamış)' },
    ...fiyatListeleri
      .filter((f) => f.AktifMi || f.Id === form.FiyatListesiId)
      .map((f) => ({ value: String(f.Id), label: f.Ad })),
  ]
  const firmaMi = form.CariTipi === 'Firma'

  return (
    <form className="ax-urun-form-sayfa" onSubmit={onSubmit}>
      <div className="ax-urun-form__baslik">
        <h2 className="ax-form-card__title">{baslik}</h2>
        {duzenlemeMi && cariNo ? (
          <span className="ax-text-mono ax-cari-form__no">{cariNo}</span>
        ) : null}
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-bolumlu-form">
      <nav className="ax-bolumlu-form__nav" aria-label="Form bölümleri">
        {CARI_FORM_SEKMELER.map((s) => (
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
                .getElementById(`cari-bolum-${s.id}`)
                ?.scrollIntoView({ behavior: 'smooth', block: 'start' })
            }}
          >
            {s.etiket}
          </button>
        ))}
      </nav>
      <div className="ax-bolumlu-form__icerik">

      <section id="cari-bolum-genel" className="ax-bolum" data-bolum="genel">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('genel')}</h2>
        </div>
        <div className="ax-cari-form__govde">
          <section className="ax-form-section ax-form-section--ilk">
            <h3 className="ax-form-section__title">Kimlik</h3>
            <div className="ax-form-grid">
              <FormField
                label="Cari No"
                htmlFor="cariNo"
                aciklama="Sistem tarafından otomatik üretilir"
              >
                <Input
                  id="cariNo"
                  value={duzenlemeMi ? cariNo ?? '' : 'Kaydedince atanacak'}
                  readOnly
                  disabled
                />
              </FormField>

              <FormField label="Cari Tipi" htmlFor="cariTipi" zorunluMu>
                <div
                  id="cariTipi"
                  className="ax-cari-tip-secim"
                  role="radiogroup"
                  aria-label="Cari tipi"
                >
                  {CARI_TIPLERI.map((t) => (
                    <button
                      key={t.deger}
                      type="button"
                      role="radio"
                      aria-checked={form.CariTipi === t.deger}
                      className={sinifBirlestir(
                        'ax-cari-tip-secim__btn',
                        form.CariTipi === t.deger && 'ax-cari-tip-secim__btn--aktif',
                      )}
                      onClick={() => onAlan('CariTipi', t.deger)}
                    >
                      {t.etiket}
                    </button>
                  ))}
                </div>
              </FormField>

              <FormField
                label="Ticari rol"
                htmlFor="cariTicariRol"
                aciklama="Müşteri ve tedarikçi birlikte seçilebilir; ikisi de boşsa Diğer."
                className="ax-field--full"
              >
                <div id="cariTicariRol" className="ax-cari-rol-secim">
                  <label className="ax-cari-rol-secim__oge">
                    <input
                      type="checkbox"
                      checked={form.MusteriMi}
                      onChange={(e) => onAlan('MusteriMi', e.target.checked)}
                    />
                    Müşteri
                  </label>
                  <label className="ax-cari-rol-secim__oge">
                    <input
                      type="checkbox"
                      checked={form.TedarikciMi}
                      onChange={(e) => onAlan('TedarikciMi', e.target.checked)}
                    />
                    Tedarikçi
                  </label>
                </div>
              </FormField>

              {kisiMi && (
                <FormField
                  label="Ad Soyad"
                  htmlFor="cariAdSoyad"
                  zorunluMu
                  className="ax-field--full"
                >
                  <Input
                    id="cariAdSoyad"
                    value={form.AdSoyad ?? ''}
                    onChange={(e) => onAlan('AdSoyad', e.target.value)}
                    required
                    maxLength={150}
                    autoComplete="name"
                  />
                </FormField>
              )}

              {firmaMi && (
                <>
                  <FormField label="Firma Adı" htmlFor="cariFirmaAdi" zorunluMu>
                    <Input
                      id="cariFirmaAdi"
                      value={form.FirmaAdi ?? ''}
                      onChange={(e) => onAlan('FirmaAdi', e.target.value)}
                      required
                      maxLength={250}
                    />
                  </FormField>
                  <FormField
                    label="Ünvan"
                    htmlFor="cariUnvan"
                    aciklama="Resmi ünvan (opsiyonel)"
                  >
                    <Input
                      id="cariUnvan"
                      value={form.Unvan ?? ''}
                      onChange={(e) => onAlan('Unvan', e.target.value)}
                      maxLength={250}
                    />
                  </FormField>
                </>
              )}

              <FormField
                label="Kısa Ad"
                htmlFor="cariKisaAdi"
                aciklama="Listeleme için kısa isim"
              >
                <Input
                  id="cariKisaAdi"
                  value={form.KisaAdi ?? ''}
                  onChange={(e) => onAlan('KisaAdi', e.target.value)}
                  maxLength={100}
                />
              </FormField>
            </div>
          </section>

          <section className="ax-form-section">
            <h3 className="ax-form-section__title">Ticari</h3>
            <div className="ax-form-grid">
              <FormField label="Cari Grubu" htmlFor="cariGrubu">
                <Select
                  id="cariGrubu"
                  value={form.CariGrubuId != null ? String(form.CariGrubuId) : ''}
                  onChange={(e) =>
                    onAlan(
                      'CariGrubuId',
                      e.target.value ? Number(e.target.value) : null,
                    )
                  }
                  options={grupSecenekleri}
                />
              </FormField>
              <FormField label="Özel Kod 1" htmlFor="ozelKod1">
                <Input
                  id="ozelKod1"
                  value={form.OzelKod1 ?? ''}
                  onChange={(e) => onAlan('OzelKod1', e.target.value)}
                  maxLength={50}
                />
              </FormField>
              <FormField label="Özel Kod 2" htmlFor="ozelKod2">
                <Input
                  id="ozelKod2"
                  value={form.OzelKod2 ?? ''}
                  onChange={(e) => onAlan('OzelKod2', e.target.value)}
                  maxLength={50}
                />
              </FormField>
              <FormField label="Risk Limiti" htmlFor="riskLimiti">
                <Input
                  id="riskLimiti"
                  type="number"
                  min={0}
                  step="0.01"
                  value={form.RiskLimiti ?? ''}
                  onChange={(e) =>
                    onAlan('RiskLimiti', e.target.value === '' ? null : Number(e.target.value))
                  }
                />
              </FormField>
              <FormField label="Vade (gün)" htmlFor="vadeGun">
                <Input
                  id="vadeGun"
                  type="number"
                  min={0}
                  max={3650}
                  value={form.VadeGun ?? ''}
                  onChange={(e) =>
                    onAlan('VadeGun', e.target.value === '' ? null : Number(e.target.value))
                  }
                />
              </FormField>
              <FormField
                label="Fiyat Listesi"
                htmlFor="fiyatListesi"
                aciklama="Atanmazsa standart fiyatlandırma (ürün kartı / firma varsayılanı) kullanılır"
              >
                <Select
                  id="fiyatListesi"
                  value={form.FiyatListesiId != null ? String(form.FiyatListesiId) : ''}
                  onChange={(e) =>
                    onAlan('FiyatListesiId', e.target.value ? Number(e.target.value) : null)
                  }
                  options={fiyatListesiSecenekleri}
                />
              </FormField>
              <FormField label="Özel İndirim Oranı (%)" htmlFor="ozelIndirimOrani">
                <Input
                  id="ozelIndirimOrani"
                  type="number"
                  min={0}
                  max={100}
                  step="0.01"
                  value={form.OzelIndirimOrani ?? ''}
                  onChange={(e) =>
                    onAlan('OzelIndirimOrani', e.target.value === '' ? null : Number(e.target.value))
                  }
                />
              </FormField>
            </div>
          </section>

          <section className="ax-form-section">
            <h3 className="ax-form-section__title">Not</h3>
            <div className="ax-form-grid">
              <FormField label="Açıklama" htmlFor="cariAciklama" className="ax-field--full">
                <Textarea
                  id="cariAciklama"
                  value={form.Aciklama ?? ''}
                  onChange={(e) => onAlan('Aciklama', e.target.value)}
                  rows={3}
                />
              </FormField>
            </div>
          </section>
        </div>
      </section>

      <section id="cari-bolum-vergi" className="ax-bolum" data-bolum="vergi">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('vergi')}</h2>
        </div>
        <div className="ax-cari-form__govde">
          <section className="ax-form-section ax-form-section--ilk">
            <h3 className="ax-form-section__title">Vergi / Kimlik</h3>
            <div className="ax-form-grid">
              <FormField label="Vergi Dairesi" htmlFor="vergiDairesi">
                <Input
                  id="vergiDairesi"
                  value={form.VergiDairesi ?? ''}
                  onChange={(e) => onAlan('VergiDairesi', e.target.value)}
                  maxLength={150}
                />
              </FormField>
              {firmaMi && (
                <FormField label="Vergi No" htmlFor="vergiNo" aciklama="10 veya 11 hane">
                  <Input
                    id="vergiNo"
                    value={form.VergiNumarasi ?? ''}
                    onChange={(e) => onAlan('VergiNumarasi', e.target.value)}
                    maxLength={11}
                    inputMode="numeric"
                  />
                </FormField>
              )}
              {kisiMi && (
                <FormField label="TC Kimlik No" htmlFor="tcKimlikNo">
                  <Input
                    id="tcKimlikNo"
                    value={form.TcKimlikNo ?? ''}
                    onChange={(e) => onAlan('TcKimlikNo', e.target.value)}
                    maxLength={11}
                    inputMode="numeric"
                  />
                </FormField>
              )}
            </div>
          </section>
        </div>
      </section>

      <section id="cari-bolum-iletisim" className="ax-bolum" data-bolum="iletisim">
        <div className="ax-bolum__baslik">
          <h2>{bolumEtiketi('iletisim')}</h2>
        </div>
        <div className="ax-cari-form__govde">
          <section className="ax-form-section ax-form-section--ilk">
            <h3 className="ax-form-section__title">İletişim</h3>
            <div className="ax-form-grid">
              <FormField label="Telefon" htmlFor="cariTelefon">
                <Input
                  id="cariTelefon"
                  value={form.Telefon ?? ''}
                  onChange={(e) => onAlan('Telefon', e.target.value)}
                  maxLength={50}
                  inputMode="tel"
                />
              </FormField>
              <FormField label="Telefon 2" htmlFor="cariTelefon2">
                <Input
                  id="cariTelefon2"
                  value={form.Telefon2 ?? ''}
                  onChange={(e) => onAlan('Telefon2', e.target.value)}
                  maxLength={50}
                  inputMode="tel"
                />
              </FormField>
              <FormField label="E-posta" htmlFor="cariEmail">
                <Input
                  id="cariEmail"
                  type="email"
                  value={form.Email ?? ''}
                  onChange={(e) => onAlan('Email', e.target.value)}
                  maxLength={200}
                  autoComplete="email"
                />
              </FormField>
              <FormField label="Web Sitesi" htmlFor="webSitesi">
                <Input
                  id="webSitesi"
                  value={form.WebSitesi ?? ''}
                  onChange={(e) => onAlan('WebSitesi', e.target.value)}
                  maxLength={250}
                  placeholder="https://"
                />
              </FormField>
            </div>
          </section>
        </div>
      </section>

      </div>
      </div>

      <div className="ax-kaydet-cubugu">
        <span className="ax-kaydet-cubugu__not">Zorunlu alanları doldurup kaydedin.</span>
        <div className="ax-kaydet-cubugu__aksiyonlar">
          <Button type="button" variant="secondary" onClick={onIptal} disabled={kaydediliyor}>
            İptal
          </Button>
          <Button type="submit" variant="primary" loading={kaydediliyor}>
            Kaydet
          </Button>
        </div>
      </div>
    </form>
  )
}

export default CariFormKart
