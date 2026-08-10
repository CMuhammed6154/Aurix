import type { FormEvent } from 'react'
import { Button, DatePicker, FormField, Input, Select, Textarea, Loading } from '../ui'
import type { SelectOption } from '../ui'
import type { CariListe } from '../../models/Cari'
import type { UrunListe } from '../../models/Urun'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { TamirFormState } from '../../hooks/useTamirForm'
import { tamirDurumEtiket } from '../../models/Tamir'

type Props = {
  baslik: string
  form: TamirFormState
  tamirNo: string
  durum: string
  duzenlemeMi: boolean
  yukleniyor: boolean
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  cariler: CariListe[]
  urunler: UrunListe[]
  subeler: FirmaSubeOzet[]
  onAlan: <K extends keyof TamirFormState>(alan: K, deger: TamirFormState[K]) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
}

function TamirForm({
  baslik,
  form,
  tamirNo,
  durum,
  duzenlemeMi,
  yukleniyor,
  kaydediliyor,
  hata,
  alanHatalari,
  cariler,
  urunler,
  subeler,
  onAlan,
  onSubmit,
  onIptal,
}: Props) {
  if (yukleniyor) {
    return <Loading metin="Tamir formu yükleniyor…" variant="page" />
  }

  const cariSecenekleri: SelectOption[] = [
    { value: '', label: 'Müşteri seçin' },
    ...cariler.map((c) => ({
      value: String(c.Id),
      label: `${c.CariNo} — ${c.GorunenAd}`,
    })),
  ]
  const urunSecenekleri: SelectOption[] = [
    { value: '', label: 'Ürün seçin' },
    ...urunler.map((u) => ({
      value: String(u.Id),
      label: `${u.UrunNo} — ${u.UrunAdi}`,
    })),
  ]
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Şube seçin' },
    ...subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]

  return (
    <form className="ax-form-card ax-tamir-form" onSubmit={onSubmit} noValidate>
      <div className="ax-urun-form__baslik">
        <h2 className="ax-form-card__title">{baslik}</h2>
        {duzenlemeMi ? (
          <p className="ax-text-muted">
            <span className="ax-text-mono">{tamirNo}</span>
            {' · '}
            {tamirDurumEtiket(durum)}
          </p>
        ) : null}
      </div>

      {hata ? <div className="hata">{hata}</div> : null}

      <section className="ax-form-section ax-form-section--ilk">
        <h3 className="ax-form-section__title">Müşteri / Ürün / Şube</h3>
        <div className="ax-form-grid">
          <FormField label="Müşteri" htmlFor="tamirCari" zorunluMu hata={alanHatalari.CariId}>
            <Select
              id="tamirCari"
              options={cariSecenekleri}
              value={form.CariId === '' ? '' : String(form.CariId)}
              onChange={(e) =>
                onAlan('CariId', e.target.value ? Number(e.target.value) : '')
              }
              disabled={duzenlemeMi || kaydediliyor}
              hataMi={Boolean(alanHatalari.CariId)}
            />
          </FormField>
          <FormField label="Ürün" htmlFor="tamirUrun" zorunluMu hata={alanHatalari.UrunId}>
            <Select
              id="tamirUrun"
              options={urunSecenekleri}
              value={form.UrunId === '' ? '' : String(form.UrunId)}
              onChange={(e) =>
                onAlan('UrunId', e.target.value ? Number(e.target.value) : '')
              }
              disabled={duzenlemeMi || kaydediliyor}
              hataMi={Boolean(alanHatalari.UrunId)}
            />
          </FormField>
          <FormField label="Şube" htmlFor="tamirSube" zorunluMu hata={alanHatalari.SubeId}>
            <Select
              id="tamirSube"
              options={subeSecenekleri}
              value={form.SubeId === '' ? '' : String(form.SubeId)}
              onChange={(e) =>
                onAlan('SubeId', e.target.value ? Number(e.target.value) : '')
              }
              disabled={duzenlemeMi || kaydediliyor}
              hataMi={Boolean(alanHatalari.SubeId)}
            />
          </FormField>
        </div>
      </section>

      <section className="ax-form-section">
        <h3 className="ax-form-section__title">Teslim Alma</h3>
        <div className="ax-form-grid">
          <FormField
            label="Kabul Tarihi"
            htmlFor="tamirKabul"
            zorunluMu
            hata={alanHatalari.KabulTarihi}
          >
            <DatePicker
              id="tamirKabul"
              value={form.KabulTarihi}
              onChange={(e) => onAlan('KabulTarihi', e.target.value)}
              disabled={kaydediliyor}
              hataMi={Boolean(alanHatalari.KabulTarihi)}
            />
          </FormField>
          <FormField
            label="Teslim Alma Açıklaması"
            htmlFor="tamirTeslimAlma"
            className="ax-field--full"
          >
            <Textarea
              id="tamirTeslimAlma"
              value={form.TeslimAlmaAciklamasi}
              onChange={(e) => onAlan('TeslimAlmaAciklamasi', e.target.value)}
              disabled={kaydediliyor}
              rows={3}
            />
          </FormField>
        </div>
      </section>

      <section className="ax-form-section">
        <h3 className="ax-form-section__title">Tamir</h3>
        <div className="ax-form-grid">
          <FormField
            label="Yapılacak İşlem"
            htmlFor="tamirIslem"
            className="ax-field--full"
          >
            <Input
              id="tamirIslem"
              value={form.YapilacakIslem}
              onChange={(e) => onAlan('YapilacakIslem', e.target.value)}
              disabled={kaydediliyor}
              maxLength={500}
            />
          </FormField>
          <FormField
            label="Tahmini Teslim Tarihi"
            htmlFor="tamirTahmini"
            hata={alanHatalari.TahminiTeslimTarihi}
          >
            <DatePicker
              id="tamirTahmini"
              value={form.TahminiTeslimTarihi}
              onChange={(e) => onAlan('TahminiTeslimTarihi', e.target.value)}
              disabled={kaydediliyor}
              hataMi={Boolean(alanHatalari.TahminiTeslimTarihi)}
            />
          </FormField>
        </div>
      </section>

      <section className="ax-form-section">
        <h3 className="ax-form-section__title">Fiyat</h3>
        <div className="ax-form-grid">
          <FormField label="Maliyet" htmlFor="tamirMaliyet" hata={alanHatalari.Maliyet}>
            <Input
              id="tamirMaliyet"
              inputMode="decimal"
              value={form.Maliyet}
              onChange={(e) => onAlan('Maliyet', e.target.value)}
              disabled={kaydediliyor}
              hataMi={Boolean(alanHatalari.Maliyet)}
            />
          </FormField>
          <FormField
            label="Müşteri Fiyatı"
            htmlFor="tamirMusteriFiyat"
            hata={alanHatalari.MusteriFiyati}
          >
            <Input
              id="tamirMusteriFiyat"
              inputMode="decimal"
              value={form.MusteriFiyati}
              onChange={(e) => onAlan('MusteriFiyati', e.target.value)}
              disabled={kaydediliyor}
              hataMi={Boolean(alanHatalari.MusteriFiyati)}
            />
          </FormField>
        </div>
      </section>

      <section className="ax-form-section">
        <h3 className="ax-form-section__title">Diğer</h3>
        <FormField label="Açıklama" htmlFor="tamirAciklama" className="ax-field--full">
          <Textarea
            id="tamirAciklama"
            value={form.Aciklama}
            onChange={(e) => onAlan('Aciklama', e.target.value)}
            disabled={kaydediliyor}
            rows={3}
          />
        </FormField>
      </section>

      <div className="ax-urun-form__aksiyonlar">
        <Button type="button" variant="outline" onClick={onIptal} disabled={kaydediliyor}>
          İptal
        </Button>
        <Button type="submit" variant="primary" disabled={kaydediliyor}>
          {kaydediliyor ? 'Kaydediliyor…' : 'Kaydet'}
        </Button>
      </div>
    </form>
  )
}

export default TamirForm
