import type { FormEvent } from 'react'
import { kanonikModulAdi, modulGorunenAdi } from '../../models/LisansPaketi'
import { FormField, Input, Select, Textarea } from '../ui'

type Props = {
  paketAdi: string
  aciklama: string
  maksimumKullaniciSayisi: number
  maksimumSubeSayisi: number
  modulListesi: string[]
  modulSecenekleri: string[]
  aktifMi: boolean
  formId?: string
  onPaketAdi: (v: string) => void
  onAciklama: (v: string) => void
  onMaksimumKullaniciSayisi: (v: number) => void
  onMaksimumSubeSayisi: (v: number) => void
  onModulToggle: (modul: string, secili: boolean) => void
  onAktifMi: (v: boolean) => void
  onSubmit: (e: FormEvent) => void
}

function LisansPaketiForm(props: Props) {
  return (
    <form
      id={props.formId}
      className="ax-form-grid"
      onSubmit={props.onSubmit}
      noValidate
    >
      <FormField label="Paket adı" htmlFor="paketAdi" zorunluMu>
        <Input
          id="paketAdi"
          value={props.paketAdi}
          onChange={(e) => props.onPaketAdi(e.target.value)}
          required
        />
      </FormField>

      <FormField label="Durum" htmlFor="paketAktif">
        <Select
          id="paketAktif"
          value={props.aktifMi ? 'aktif' : 'pasif'}
          onChange={(e) => props.onAktifMi(e.target.value === 'aktif')}
          options={[
            { value: 'aktif', label: 'Aktif' },
            { value: 'pasif', label: 'Pasif' },
          ]}
        />
      </FormField>

      <FormField label="Açıklama" htmlFor="aciklama" className="ax-field--full">
        <Textarea
          id="aciklama"
          value={props.aciklama}
          onChange={(e) => props.onAciklama(e.target.value)}
          rows={3}
        />
      </FormField>

      <FormField label="Max kullanıcı" htmlFor="maxKullanici" zorunluMu>
        <Input
          id="maxKullanici"
          type="number"
          min={1}
          value={String(props.maksimumKullaniciSayisi)}
          onChange={(e) =>
            props.onMaksimumKullaniciSayisi(Number(e.target.value) || 1)
          }
          required
        />
      </FormField>

      <FormField label="Max şube" htmlFor="maxSube" zorunluMu>
        <Input
          id="maxSube"
          type="number"
          min={1}
          value={String(props.maksimumSubeSayisi)}
          onChange={(e) =>
            props.onMaksimumSubeSayisi(Number(e.target.value) || 1)
          }
          required
        />
      </FormField>

      <fieldset className="ax-field ax-field--full ax-fieldset">
        <legend className="ax-fieldset__legend">Aktif modüller</legend>
        <p className="ax-text-muted" style={{ margin: '0 0 8px' }}>
          Hiçbiri seçilmezse paket tüm modüllere sınırsız erişim verir.
        </p>
        <div className="ax-checkbox-grid">
          {props.modulSecenekleri.map((modul) => (
            <label key={modul} className="ax-checkbox" htmlFor={`modul-${modul}`}>
              <input
                id={`modul-${modul}`}
                type="checkbox"
                checked={props.modulListesi.some((m) => kanonikModulAdi(m) === modul)}
                onChange={(e) => props.onModulToggle(modul, e.target.checked)}
              />
              <span>{modulGorunenAdi(modul)}</span>
            </label>
          ))}
        </div>
      </fieldset>
    </form>
  )
}

export default LisansPaketiForm
