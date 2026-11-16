import { DatePicker, Dialog, FormField, Input, Select, Textarea } from '../ui'
import type { SelectOption } from '../ui'
import type { CariListe } from '../../models/Cari'
import type { BankaHesapListe } from '../../models/Banka'
import { BANKA_ISLEM_TIPLERI } from '../../models/Banka'

export type BankaIslemFormState = {
  BankaHesapId: number | ''
  HareketTipi: string
  Tutar: string
  HareketTarihi: string
  CariId: number | ''
  Aciklama: string
}

type Props = {
  acik: boolean
  form: BankaIslemFormState
  hesaplar: BankaHesapListe[]
  cariler: CariListe[]
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  onAlan: <K extends keyof BankaIslemFormState>(alan: K, deger: BankaIslemFormState[K]) => void
  onKaydet: () => void
  onKapat: () => void
}

function BankaIslemDialog({
  acik,
  form,
  hesaplar,
  cariler,
  kaydediliyor,
  hata,
  alanHatalari,
  onAlan,
  onKaydet,
  onKapat,
}: Props) {
  const hesapSecenekleri: SelectOption[] = [
    { value: '', label: 'Hesap seçin' },
    ...hesaplar
      .filter((h) => h.AktifMi)
      .map((h) => ({
        value: String(h.Id),
        label: `${h.BankaAdi} — ${h.HesapAdi} (${h.ParaBirimi})`,
      })),
  ]
  const tipSecenekleri: SelectOption[] = BANKA_ISLEM_TIPLERI.map((t) => ({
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
  const secili = hesaplar.find((h) => h.Id === form.BankaHesapId)
  const cariZorunlu = form.HareketTipi === 'Tahsilat' || form.HareketTipi === 'Odeme'

  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik="Banka İşlemi"
      boyut="md"
      onKaydet={onKaydet}
      kaydetMetin="Kaydet"
      kaydediliyorMu={kaydediliyor}
      kapatmaEngelliMi={kaydediliyor}
    >
      <div className="ax-form-card">
        {hata ? <div className="hata">{hata}</div> : null}
        <FormField label="Banka Hesabı" htmlFor="islemHesap" zorunluMu hata={alanHatalari.BankaHesapId}>
          <Select
            id="islemHesap"
            options={hesapSecenekleri}
            value={form.BankaHesapId === '' ? '' : String(form.BankaHesapId)}
            onChange={(e) => onAlan('BankaHesapId', e.target.value ? Number(e.target.value) : '')}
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

export default BankaIslemDialog
