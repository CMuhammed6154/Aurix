import type { FormEvent } from 'react'
import { Button, DatePicker, FormField, Input, Select, Textarea, Loading } from '../ui'
import type { SelectOption } from '../ui'
import type { CariListe } from '../../models/Cari'
import type { KasaListe } from '../../models/Kasa'
import type { Ayar, UrunListe } from '../../models/Urun'
import { hasGramOnizle } from '../../models/Urun'
import { PARA_BIRIMLERI, alisDurumEtiket, alisKalemSatirToplami } from '../../models/Alis'
import { ODEME_TIPLERI } from '../../utils/odemeTipleri'
import type {
  AlisFormState,
  AlisKalemFormSatir,
  AlisOdemeFormSatir,
} from '../../hooks/useAlisForm'

type Props = {
  baslik: string
  form: AlisFormState
  alisNo: string
  durum: string
  duzenlemeMi: boolean
  yukleniyor: boolean
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  cariler: CariListe[]
  urunler: UrunListe[]
  kasalar: KasaListe[]
  ayarlar: Ayar[]
  araToplam: number
  genelToplam: number
  odemeToplam: number
  onAlan: <K extends keyof AlisFormState>(alan: K, deger: AlisFormState[K]) => void
  onKalem: (index: number, alan: keyof AlisKalemFormSatir, deger: string | number) => void
  onKalemEkle: () => void
  onKalemSil: (index: number) => void
  onOdeme: (index: number, alan: keyof AlisOdemeFormSatir, deger: string | number) => void
  onOdemeEkle: () => void
  onOdemeSil: (index: number) => void
  onKaydetTaslak: (e: FormEvent) => void
  onKaydetTamamla: () => void
  onIptal: () => void
}

function para(n: number, pb: string) {
  return `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
}

function ayarOnizleMetni(k: AlisKalemFormSatir, urunler: UrunListe[], ayarlar: Ayar[]): string {
  if (k.UrunId === '') return ''
  const urun = urunler.find((u) => u.Id === k.UrunId)
  if (!urun?.AyarId) return ''
  const ayar = ayarlar.find((a) => a.Id === urun.AyarId)
  const milyem = ayar?.Milyem
  const gram = Number(String(k.Gram).replace(',', '.')) || null
  const has = hasGramOnizle(gram, milyem)
  const parcalar = [`Ayar: ${urun.AyarAdi ?? ayar?.Ad ?? '—'}`]
  if (milyem != null) parcalar.push(`Milyem: ${milyem.toFixed(3)}`)
  if (has != null) parcalar.push(`Has önizleme: ${has.toLocaleString('tr-TR', { maximumFractionDigits: 4 })} gr`)
  return parcalar.join(' · ')
}

function satirToplam(k: AlisKalemFormSatir): number {
  const miktar = Number(String(k.Miktar).replace(',', '.')) || 0
  const birim = Number(String(k.BirimFiyat).replace(',', '.')) || 0
  const indirim = Number(String(k.IndirimTutari).replace(',', '.')) || 0
  const iscilik = Number(String(k.IscilikTutari).replace(',', '.')) || 0
  const tas = Number(String(k.TasMaliyeti).replace(',', '.')) || 0
  const diger = Number(String(k.DigerMaliyet).replace(',', '.')) || 0
  return alisKalemSatirToplami(miktar, birim, indirim, iscilik, tas, diger)
}

function AlisForm({
  baslik,
  form,
  alisNo,
  durum,
  duzenlemeMi,
  yukleniyor,
  kaydediliyor,
  hata,
  alanHatalari,
  cariler,
  urunler,
  kasalar,
  ayarlar,
  araToplam,
  genelToplam,
  odemeToplam,
  onAlan,
  onKalem,
  onKalemEkle,
  onKalemSil,
  onOdeme,
  onOdemeEkle,
  onOdemeSil,
  onKaydetTaslak,
  onKaydetTamamla,
  onIptal,
}: Props) {
  if (yukleniyor) {
    return <Loading metin="Alış formu yükleniyor…" variant="page" />
  }

  const cariSecenekleri: SelectOption[] = [
    { value: '', label: 'Tedarikçi seçin' },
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
  // Kasa para birimi alış para biriminden farklı olabilir — ödeme anında kur üzerinden
  // çevrilir (bkz. detay sayfasındaki "Kasa Karşılığı" ve "Kur" kolonları).
  const kasaSecenekleri: SelectOption[] = [
    { value: '', label: 'Kasa seçin' },
    ...kasalar.map((k) => ({
      value: String(k.Id),
      label: `${k.KasaKodu} — ${k.KasaAdi} (${k.ParaBirimi})`,
    })),
  ]
  const odemeTipiSecenekleri: SelectOption[] = ODEME_TIPLERI.map((o) => ({
    value: o.value,
    label: o.label,
  }))
  const paraSecenekleri: SelectOption[] = PARA_BIRIMLERI.map((p) => ({
    value: p,
    label: p,
  }))

  return (
    <form className="ax-form-card ax-alis-form" onSubmit={onKaydetTaslak} noValidate>
      <div className="ax-urun-form__baslik">
        <h2 className="ax-form-card__title">{baslik}</h2>
        {duzenlemeMi ? (
          <p className="ax-text-muted">
            <span className="ax-text-mono">{alisNo}</span>
            {' · '}
            {alisDurumEtiket(durum)}
          </p>
        ) : null}
      </div>

      {hata ? <div className="hata">{hata}</div> : null}
      {alanHatalari.SubeId ? <div className="hata">{alanHatalari.SubeId}</div> : null}

      <section className="ax-form-section ax-form-section--ilk">
        <h3 className="ax-form-section__title">Belge</h3>
        <div className="ax-form-grid">
          <FormField label="Tedarikçi" htmlFor="alisCari" zorunluMu hata={alanHatalari.CariId}>
            <Select
              id="alisCari"
              options={cariSecenekleri}
              value={form.CariId === '' ? '' : String(form.CariId)}
              onChange={(e) =>
                onAlan('CariId', e.target.value ? Number(e.target.value) : '')
              }
              disabled={kaydediliyor}
            />
          </FormField>
          <FormField
            label="Alış Tarihi"
            htmlFor="alisTarih"
            zorunluMu
            hata={alanHatalari.AlisTarihi}
          >
            <DatePicker
              id="alisTarih"
              value={form.AlisTarihi}
              onChange={(e) => onAlan('AlisTarihi', e.target.value)}
              disabled={kaydediliyor}
              hataMi={Boolean(alanHatalari.AlisTarihi)}
            />
          </FormField>
          <FormField
            label="Para Birimi"
            htmlFor="alisPb"
            zorunluMu
            hata={alanHatalari.ParaBirimi}
          >
            <Select
              id="alisPb"
              options={paraSecenekleri}
              value={form.ParaBirimi}
              onChange={(e) => onAlan('ParaBirimi', e.target.value)}
              disabled={duzenlemeMi || kaydediliyor}
              hataMi={Boolean(alanHatalari.ParaBirimi)}
            />
          </FormField>
          <FormField
            label="Belge İndirimi"
            htmlFor="alisIndirim"
            hata={alanHatalari.IndirimTutari}
          >
            <Input
              id="alisIndirim"
              inputMode="decimal"
              value={form.IndirimTutari}
              onChange={(e) => onAlan('IndirimTutari', e.target.value)}
              disabled={kaydediliyor}
              hataMi={Boolean(alanHatalari.IndirimTutari)}
            />
          </FormField>
          <FormField label="Açıklama" htmlFor="alisAciklama" className="ax-field--full">
            <Textarea
              id="alisAciklama"
              value={form.Aciklama}
              onChange={(e) => onAlan('Aciklama', e.target.value)}
              disabled={kaydediliyor}
              rows={2}
            />
          </FormField>
        </div>
      </section>

      <section className="ax-form-section">
        <div className="ax-urun-form__baslik" style={{ marginBottom: '0.75rem' }}>
          <h3 className="ax-form-section__title">Kalemler</h3>
          <Button type="button" variant="outline" size="sm" onClick={onKalemEkle} disabled={kaydediliyor}>
            Satır Ekle
          </Button>
        </div>
        {alanHatalari.Kalemler ? <div className="hata">{alanHatalari.Kalemler}</div> : null}
        <div className="ax-alis-kalemler">
          {form.Kalemler.map((k, i) => (
            <div key={i} className="ax-form-grid ax-alis-kalem-satir">
              <FormField
                label="Ürün"
                htmlFor={`kalemUrun_${i}`}
                zorunluMu
                hata={alanHatalari[`Kalem_${i}_UrunId`]}
              >
                <Select
                  id={`kalemUrun_${i}`}
                  options={urunSecenekleri}
                  value={k.UrunId === '' ? '' : String(k.UrunId)}
                  onChange={(e) => {
                    const yeniUrunId = e.target.value ? Number(e.target.value) : ''
                    onKalem(i, 'UrunId', yeniUrunId)
                    if (yeniUrunId !== '' && !k.IscilikTutari) {
                      const urun = urunler.find((u) => u.Id === yeniUrunId)
                      if (urun?.IscilikTutari != null) {
                        onKalem(i, 'IscilikTutari', String(urun.IscilikTutari))
                      }
                    }
                  }}
                  disabled={kaydediliyor}
                  hataMi={Boolean(alanHatalari[`Kalem_${i}_UrunId`])}
                />
              </FormField>
              <FormField label="Miktar" htmlFor={`kalemMiktar_${i}`} hata={alanHatalari[`Kalem_${i}_Miktar`]}>
                <Input
                  id={`kalemMiktar_${i}`}
                  inputMode="decimal"
                  value={k.Miktar}
                  onChange={(e) => onKalem(i, 'Miktar', e.target.value)}
                  disabled={kaydediliyor}
                />
              </FormField>
              <FormField
                label="Gram"
                htmlFor={`kalemGram_${i}`}
                aciklama={ayarOnizleMetni(k, urunler, ayarlar) || undefined}
              >
                <Input
                  id={`kalemGram_${i}`}
                  inputMode="decimal"
                  value={k.Gram}
                  onChange={(e) => onKalem(i, 'Gram', e.target.value)}
                  disabled={kaydediliyor}
                />
              </FormField>
              <FormField label="Has" htmlFor={`kalemHas_${i}`}>
                <Input
                  id={`kalemHas_${i}`}
                  inputMode="decimal"
                  value={k.HasGram}
                  onChange={(e) => onKalem(i, 'HasGram', e.target.value)}
                  disabled={kaydediliyor}
                />
              </FormField>
              <FormField
                label="Birim Fiyat"
                htmlFor={`kalemFiyat_${i}`}
                hata={alanHatalari[`Kalem_${i}_BirimFiyat`]}
              >
                <Input
                  id={`kalemFiyat_${i}`}
                  inputMode="decimal"
                  value={k.BirimFiyat}
                  onChange={(e) => onKalem(i, 'BirimFiyat', e.target.value)}
                  disabled={kaydediliyor}
                />
              </FormField>
              <FormField
                label="İşçilik"
                htmlFor={`kalemIscilik_${i}`}
                aciklama="Adet başına — ürün kartından gelir, değiştirilebilir"
                hata={alanHatalari[`Kalem_${i}_IscilikTutari`]}
              >
                <Input
                  id={`kalemIscilik_${i}`}
                  inputMode="decimal"
                  value={k.IscilikTutari}
                  onChange={(e) => onKalem(i, 'IscilikTutari', e.target.value)}
                  disabled={kaydediliyor}
                  hataMi={Boolean(alanHatalari[`Kalem_${i}_IscilikTutari`])}
                />
              </FormField>
              <FormField
                label="Taş Maliyeti"
                htmlFor={`kalemTas_${i}`}
                aciklama="Adet başına — C-18 stok maliyeti bileşeni"
                hata={alanHatalari[`Kalem_${i}_TasMaliyeti`]}
              >
                <Input
                  id={`kalemTas_${i}`}
                  inputMode="decimal"
                  value={k.TasMaliyeti}
                  onChange={(e) => onKalem(i, 'TasMaliyeti', e.target.value)}
                  disabled={kaydediliyor}
                  hataMi={Boolean(alanHatalari[`Kalem_${i}_TasMaliyeti`])}
                />
              </FormField>
              <FormField
                label="Diğer Maliyet"
                htmlFor={`kalemDiger_${i}`}
                aciklama="Adet başına — C-18 stok maliyeti bileşeni"
                hata={alanHatalari[`Kalem_${i}_DigerMaliyet`]}
              >
                <Input
                  id={`kalemDiger_${i}`}
                  inputMode="decimal"
                  value={k.DigerMaliyet}
                  onChange={(e) => onKalem(i, 'DigerMaliyet', e.target.value)}
                  disabled={kaydediliyor}
                  hataMi={Boolean(alanHatalari[`Kalem_${i}_DigerMaliyet`])}
                />
              </FormField>
              <FormField
                label="İndirim"
                htmlFor={`kalemIndirim_${i}`}
                hata={alanHatalari[`Kalem_${i}_IndirimTutari`]}
              >
                <Input
                  id={`kalemIndirim_${i}`}
                  inputMode="decimal"
                  value={k.IndirimTutari}
                  onChange={(e) => onKalem(i, 'IndirimTutari', e.target.value)}
                  disabled={kaydediliyor}
                />
              </FormField>
              <FormField label="Satır Toplamı" htmlFor={`kalemToplam_${i}`}>
                <Input
                  id={`kalemToplam_${i}`}
                  value={para(satirToplam(k), form.ParaBirimi)}
                  readOnly
                  disabled
                />
              </FormField>
              <div className="ax-field" style={{ alignSelf: 'end' }}>
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  onClick={() => onKalemSil(i)}
                  disabled={kaydediliyor || form.Kalemler.length <= 1}
                >
                  Sil
                </Button>
              </div>
            </div>
          ))}
        </div>
      </section>

      <section className="ax-form-section">
        <div className="ax-urun-form__baslik" style={{ marginBottom: '0.75rem' }}>
          <h3 className="ax-form-section__title">Ödemeler</h3>
          <Button type="button" variant="outline" size="sm" onClick={onOdemeEkle} disabled={kaydediliyor}>
            Ödeme Ekle
          </Button>
        </div>
        {alanHatalari.Odemeler ? <div className="hata">{alanHatalari.Odemeler}</div> : null}
        <div className="ax-alis-odemeler">
          {form.Odemeler.map((o, i) => (
            <div key={i} className="ax-form-grid ax-alis-odeme-satir">
              <FormField
                label="Kasa"
                htmlFor={`odemeKasa_${i}`}
                zorunluMu
                hata={alanHatalari[`Odeme_${i}_KasaId`]}
              >
                <Select
                  id={`odemeKasa_${i}`}
                  options={kasaSecenekleri}
                  value={o.KasaId === '' ? '' : String(o.KasaId)}
                  onChange={(e) =>
                    onOdeme(i, 'KasaId', e.target.value ? Number(e.target.value) : '')
                  }
                  disabled={kaydediliyor}
                  hataMi={Boolean(alanHatalari[`Odeme_${i}_KasaId`])}
                />
              </FormField>
              <FormField label="Ödeme Tipi" htmlFor={`odemeTipi_${i}`}>
                <Select
                  id={`odemeTipi_${i}`}
                  options={odemeTipiSecenekleri}
                  value={o.OdemeTipi}
                  onChange={(e) => onOdeme(i, 'OdemeTipi', e.target.value)}
                  disabled={kaydediliyor}
                />
              </FormField>
              <FormField label="Tutar" htmlFor={`odemeTutar_${i}`} hata={alanHatalari[`Odeme_${i}_Tutar`]}>
                <Input
                  id={`odemeTutar_${i}`}
                  inputMode="decimal"
                  value={o.Tutar}
                  onChange={(e) => onOdeme(i, 'Tutar', e.target.value)}
                  disabled={kaydediliyor}
                />
              </FormField>
              <FormField label="Açıklama" htmlFor={`odemeAciklama_${i}`}>
                <Input
                  id={`odemeAciklama_${i}`}
                  value={o.Aciklama}
                  onChange={(e) => onOdeme(i, 'Aciklama', e.target.value)}
                  disabled={kaydediliyor}
                />
              </FormField>
              <div className="ax-field" style={{ alignSelf: 'end' }}>
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  onClick={() => onOdemeSil(i)}
                  disabled={kaydediliyor || form.Odemeler.length <= 1}
                >
                  Sil
                </Button>
              </div>
            </div>
          ))}
        </div>
      </section>

      <section className="ax-form-section">
        <h3 className="ax-form-section__title">Toplamlar</h3>
        <div className="ax-info-grid">
          <div>
            <div className="ax-text-muted">Ara Toplam</div>
            <div>{para(araToplam, form.ParaBirimi)}</div>
          </div>
          <div>
            <div className="ax-text-muted">Genel Toplam</div>
            <div>
              <strong>{para(genelToplam, form.ParaBirimi)}</strong>
            </div>
          </div>
          <div>
            <div className="ax-text-muted">Ödeme Toplamı</div>
            <div>{para(odemeToplam, form.ParaBirimi)}</div>
          </div>
        </div>
      </section>

      <div className="ax-urun-form__aksiyonlar">
        <Button type="button" variant="ghost" onClick={onIptal} disabled={kaydediliyor}>
          Vazgeç
        </Button>
        <Button type="submit" variant="secondary" disabled={kaydediliyor}>
          {kaydediliyor ? 'Kaydediliyor…' : 'Kaydet Taslak'}
        </Button>
        <Button type="button" variant="primary" disabled={kaydediliyor} onClick={onKaydetTamamla}>
          {kaydediliyor ? 'Kaydediliyor…' : 'Kaydet ve Tamamla'}
        </Button>
      </div>
    </form>
  )
}

export default AlisForm
