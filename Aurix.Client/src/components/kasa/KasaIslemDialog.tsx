import { DatePicker, Dialog, FormField, Input, Select, Textarea } from '../ui'
import type { SelectOption } from '../ui'
import type { CariListe } from '../../models/Cari'
import type { KasaListe } from '../../models/Kasa'
import { KASA_ISLEM_TIPLERI } from '../../models/Kasa'

export type KasaIslemFormState = {
  KasaId: number | ''
  HareketTipi: string
  Tutar: string
  HareketTarihi: string
  CariId: number | ''
  Aciklama: string
}

type Props = {
  acik: boolean
  form: KasaIslemFormState
  kasalar: KasaListe[]
  cariler: CariListe[]
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  onAlan: <K extends keyof KasaIslemFormState>(alan: K, deger: KasaIslemFormState[K]) => void
  onKaydet: () => void
  onKapat: () => void
}

function KasaIslemDialog({
  acik,
  form,
  kasalar,
  cariler,
  kaydediliyor,
  hata,
  alanHatalari,
  onAlan,
  onKaydet,
  onKapat,
}: Props) {
  const kasaSecenekleri: SelectOption[] = [
    { value: '', label: 'Kasa seçin' },
    ...kasalar
      .filter((k) => k.AktifMi)
      .map((k) => ({
        value: String(k.Id),
        label: `${k.KasaKodu} — ${k.KasaAdi} (${k.ParaBirimi})`,
      })),
  ]
  const tipSecenekleri: SelectOption[] = KASA_ISLEM_TIPLERI.map((t) => ({
    value: t.value,
    label: t.label,
  }))
  const cariSecenekleri: SelectOption[] = [
    { value: '', label: 'Cari (opsiyonel / zorunlu)' },
    ...cariler.map((c) => ({
      value: String(c.Id),
      label: `${c.CariNo} — ${c.GorunenAd}`,
    })),
  ]
  const secili = kasalar.find((k) => k.Id === form.KasaId)
  const cariZorunlu = form.HareketTipi === 'Tahsilat' || form.HareketTipi === 'Odeme'

  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik="Kasa İşlemi"
      boyut="md"
      onKaydet={onKaydet}
      kaydetMetin="Kaydet"
      kaydediliyorMu={kaydediliyor}
      kapatmaEngelliMi={kaydediliyor}
    >
      <div className="ax-form-card">
        {hata ? <div className="hata">{hata}</div> : null}
        <FormField label="Kasa" htmlFor="islemKasa" zorunluMu hata={alanHatalari.KasaId}>
          <Select
            id="islemKasa"
            options={kasaSecenekleri}
            value={form.KasaId === '' ? '' : String(form.KasaId)}
            onChange={(e) => onAlan('KasaId', e.target.value ? Number(e.target.value) : '')}
          />
        </FormField>
        {secili ? (
          <p className="ax-muted">
            Bakiye: {secili.Bakiye.toLocaleString('tr-TR', { minimumFractionDigits: 2 })}{' '}
            {secili.ParaBirimi}
          </p>
        ) : null}
        <FormField label="Hareket Türü" htmlFor="islemTip" zorunluMu hata={alanHatalari.HareketTipi}>
          <Select
            id="islemTip"
            options={tipSecenekleri}
            value={form.HareketTipi}
            onChange={(e) => onAlan('HareketTipi', e.target.value)}
          />
        </FormField>
        <FormField label="Tutar" htmlFor="islemTutar" zorunluMu hata={alanHatalari.Tutar}>
          <Input
            id="islemTutar"
            type="number"
            min={0}
            step="0.01"
            value={form.Tutar}
            onChange={(e) => onAlan('Tutar', e.target.value)}
          />
        </FormField>
        <FormField
          label="Tarih"
          htmlFor="islemTarih"
          zorunluMu
          hata={alanHatalari.HareketTarihi}
        >
          <DatePicker
            id="islemTarih"
            value={form.HareketTarihi}
            onChange={(e) => onAlan('HareketTarihi', e.target.value)}
          />
        </FormField>
        <FormField
          label="Cari"
          htmlFor="islemCari"
          zorunluMu={cariZorunlu}
          hata={alanHatalari.CariId}
        >
          <Select
            id="islemCari"
            options={cariSecenekleri}
            value={form.CariId === '' ? '' : String(form.CariId)}
            onChange={(e) => onAlan('CariId', e.target.value ? Number(e.target.value) : '')}
          />
        </FormField>
        <FormField label="Açıklama" htmlFor="islemAciklama">
          <Textarea
            id="islemAciklama"
            value={form.Aciklama}
            onChange={(e) => onAlan('Aciklama', e.target.value)}
            rows={3}
          />
        </FormField>
      </div>
    </Dialog>
  )
}

export default KasaIslemDialog
