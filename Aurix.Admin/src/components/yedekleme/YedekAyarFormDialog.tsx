import { Dialog, FormField, Input, Select } from '../ui'
import type { Firma } from '../../models/Firma'
import type { YedeklemeAyarKaydet } from '../../models/YedeklemeAyar'
import { YedekPeriyotlari } from './yedeklemeYardimci'

type Props = {
  acik: boolean
  islemde: boolean
  duzenlenenAyarId: string | null
  firmalar: Firma[]
  ayarForm: YedeklemeAyarKaydet
  onAyarForm: (guncelle: (f: YedeklemeAyarKaydet) => YedeklemeAyarKaydet) => void
  onKapat: () => void
  onKaydet: () => void
}

function YedekAyarFormDialog({
  acik,
  islemde,
  duzenlenenAyarId,
  firmalar,
  ayarForm,
  onAyarForm,
  onKapat,
  onKaydet,
}: Props) {
  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik={duzenlenenAyarId ? 'Zamanlama Düzenle' : 'Zamanlama Ekle'}
      kaydediliyorMu={islemde}
      onKaydet={onKaydet}
    >
      <div className="ax-form-grid">
        <FormField label="Hedef" htmlFor="ayar-hedef" className="ax-field--full">
          <Select
            id="ayar-hedef"
            value={ayarForm.FirmaId ? String(ayarForm.FirmaId) : ''}
            onChange={(e) =>
              onAyarForm((f) => ({
                ...f,
                FirmaId: e.target.value ? Number(e.target.value) : null,
              }))
            }
            disabled={!!duzenlenenAyarId}
            aranabilirMi
            options={[
              { value: '', label: 'Merkez (aurix_merkez)' },
              ...firmalar.map((f) => ({
                value: String(f.Id),
                label: f.FirmaAdi,
              })),
            ]}
          />
        </FormField>
        <FormField label="Periyot" htmlFor="ayar-periyot">
          <Select
            id="ayar-periyot"
            value={ayarForm.YedeklemePeriyodu}
            onChange={(e) =>
              onAyarForm((f) => ({ ...f, YedeklemePeriyodu: e.target.value }))
            }
            options={YedekPeriyotlari}
          />
        </FormField>
        <FormField label="Çalışma saati (UTC)" htmlFor="ayar-saat">
          <Input
            id="ayar-saat"
            type="time"
            value={ayarForm.CalismaSaati}
            onChange={(e) =>
              onAyarForm((f) => ({ ...f, CalismaSaati: e.target.value }))
            }
          />
        </FormField>
        <FormField label="Saklama (gün)" htmlFor="ayar-saklama">
          <Input
            id="ayar-saklama"
            type="number"
            min={1}
            max={3650}
            value={String(ayarForm.SaklamaGunSayisi)}
            onChange={(e) =>
              onAyarForm((f) => ({
                ...f,
                SaklamaGunSayisi: Number(e.target.value) || 30,
              }))
            }
          />
        </FormField>
        <FormField label="Durum" htmlFor="ayar-aktif">
          <Select
            id="ayar-aktif"
            value={ayarForm.AktifMi ? '1' : '0'}
            onChange={(e) =>
              onAyarForm((f) => ({ ...f, AktifMi: e.target.value === '1' }))
            }
            options={[
              { value: '1', label: 'Aktif' },
              { value: '0', label: 'Pasif' },
            ]}
          />
        </FormField>
      </div>
    </Dialog>
  )
}

export default YedekAyarFormDialog
