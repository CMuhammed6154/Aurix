import { useState } from 'react'
import type { FormEvent } from 'react'
import type { CariAdres } from '../../models/Cari'
import { CARI_ADRES_TIPLERI } from '../../models/Cari'
import {
  Button,
  EmptyState,
  FormField,
  Input,
  Select,
  Table,
  type TableColumn,
  type SelectOption,
} from '../ui'

type Props = {
  adresler: CariAdres[]
  islemde: boolean
  onKaydet: (
    istek: {
      AdresTipi: string
      Adres: string
      Il: string
      Ilce: string
      VarsayilanMi: boolean
    },
    adresId?: number,
  ) => Promise<void>
  onSil: (adres: CariAdres) => void
}

const tipSecenekleri: SelectOption[] = CARI_ADRES_TIPLERI.map((t) => ({
  value: t.deger,
  label: t.etiket,
}))

const bos = {
  AdresTipi: 'Fatura',
  Adres: '',
  Il: '',
  Ilce: '',
  VarsayilanMi: false,
}

function CariAdresPaneli({ adresler, islemde, onKaydet, onSil }: Props) {
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenenId, setDuzenlenenId] = useState<number | undefined>()
  const [form, setForm] = useState(bos)

  function yeniAc() {
    setDuzenlenenId(undefined)
    setForm(bos)
    setFormAcik(true)
  }

  function duzenleAc(a: CariAdres) {
    setDuzenlenenId(a.Id)
    setForm({
      AdresTipi: a.AdresTipi,
      Adres: a.Adres,
      Il: a.Il,
      Ilce: a.Ilce,
      VarsayilanMi: a.VarsayilanMi,
    })
    setFormAcik(true)
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    await onKaydet(form, duzenlenenId)
    setFormAcik(false)
    setForm(bos)
  }

  const kolonlar: TableColumn<CariAdres>[] = [
    { id: 'tip', baslik: 'Tip', hucre: (a) => a.AdresTipi },
    { id: 'adres', baslik: 'Adres', hucre: (a) => a.Adres || '—' },
    { id: 'il', baslik: 'İl / İlçe', hucre: (a) => `${a.Il || '—'} / ${a.Ilce || '—'}` },
    {
      id: 'varsayilan',
      baslik: 'Varsayılan',
      hucre: (a) => (a.VarsayilanMi ? 'Evet' : 'Hayır'),
    },
    {
      id: 'islem',
      baslik: 'İşlem',
      hucre: (a) => (
        <div className="ax-islem-grup">
          <button type="button" className="ax-islem-link" onClick={() => duzenleAc(a)}>
            Düzenle
          </button>
          <button
            type="button"
            className="ax-islem-link ax-islem-link--tehlike"
            onClick={() => onSil(a)}
          >
            Sil
          </button>
        </div>
      ),
    },
  ]

  return (
    <div>
      <div className="ax-page__header" style={{ marginBottom: '1rem' }}>
        <h2 style={{ margin: 0, fontSize: '1.1rem' }}>Adresler</h2>
        <Button variant="primary" size="sm" onClick={yeniAc}>
          Adres Ekle
        </Button>
      </div>

      {formAcik && (
        <form className="ax-form-card" onSubmit={(e) => void kaydet(e)}>
          <div className="ax-form-grid">
            <FormField label="Adres Tipi" zorunluMu>
              <Select
                options={tipSecenekleri}
                value={form.AdresTipi}
                onChange={(e) => setForm({ ...form, AdresTipi: e.target.value })}
              />
            </FormField>
            <FormField label="Varsayılan">
              <Select
                options={[
                  { value: 'true', label: 'Evet' },
                  { value: 'false', label: 'Hayır' },
                ]}
                value={form.VarsayilanMi ? 'true' : 'false'}
                onChange={(e) =>
                  setForm({ ...form, VarsayilanMi: e.target.value === 'true' })
                }
              />
            </FormField>
            <FormField label="Adres" className="ax-field--full">
              <Input
                value={form.Adres}
                onChange={(e) => setForm({ ...form, Adres: e.target.value })}
              />
            </FormField>
            <FormField label="İl">
              <Input
                value={form.Il}
                onChange={(e) => setForm({ ...form, Il: e.target.value })}
              />
            </FormField>
            <FormField label="İlçe">
              <Input
                value={form.Ilce}
                onChange={(e) => setForm({ ...form, Ilce: e.target.value })}
              />
            </FormField>
          </div>
          <div className="ax-form-actions">
            <Button type="button" variant="outline" onClick={() => setFormAcik(false)}>
              İptal
            </Button>
            <Button type="submit" variant="primary" disabled={islemde}>
              Kaydet
            </Button>
          </div>
        </form>
      )}

      {adresler.length === 0 && !formAcik ? (
        <EmptyState baslik="Adres yok" aciklama="Bu cari için henüz adres eklenmedi." />
      ) : (
        adresler.length > 0 && (
          <Table kolonlar={kolonlar} veriler={adresler} anahtar={(a) => a.Id} />
        )
      )}
    </div>
  )
}

export default CariAdresPaneli
