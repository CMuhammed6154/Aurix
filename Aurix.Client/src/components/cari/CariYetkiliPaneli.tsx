import { useState } from 'react'
import type { FormEvent } from 'react'
import type { CariYetkili } from '../../models/Cari'
import {
  Button,
  EmptyState,
  FormField,
  Input,
  Table,
  type TableColumn,
} from '../ui'

type Props = {
  yetkililer: CariYetkili[]
  islemde: boolean
  onKaydet: (
    istek: { AdSoyad: string; Telefon: string; Email: string; Aciklama: string },
    yetkiliId?: number,
  ) => Promise<void>
  onSil: (yetkili: CariYetkili) => void
}

const bos = { AdSoyad: '', Telefon: '', Email: '', Aciklama: '' }

function CariYetkiliPaneli({ yetkililer, islemde, onKaydet, onSil }: Props) {
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenenId, setDuzenlenenId] = useState<number | undefined>()
  const [form, setForm] = useState(bos)

  function yeniAc() {
    setDuzenlenenId(undefined)
    setForm(bos)
    setFormAcik(true)
  }

  function duzenleAc(y: CariYetkili) {
    setDuzenlenenId(y.Id)
    setForm({
      AdSoyad: y.AdSoyad,
      Telefon: y.Telefon,
      Email: y.Email,
      Aciklama: y.Aciklama,
    })
    setFormAcik(true)
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (!form.AdSoyad.trim()) return
    await onKaydet(form, duzenlenenId)
    setFormAcik(false)
    setForm(bos)
  }

  const kolonlar: TableColumn<CariYetkili>[] = [
    { id: 'ad', baslik: 'Ad Soyad', hucre: (y) => y.AdSoyad },
    { id: 'tel', baslik: 'Telefon', hucre: (y) => y.Telefon || '—' },
    { id: 'email', baslik: 'E-posta', gizle: 'sm', hucre: (y) => y.Email || '—' },
    {
      id: 'islem',
      baslik: 'İşlem',
      hucre: (y) => (
        <div className="ax-islem-grup">
          <button type="button" className="ax-islem-link" onClick={() => duzenleAc(y)}>
            Düzenle
          </button>
          <button
            type="button"
            className="ax-islem-link ax-islem-link--tehlike"
            onClick={() => onSil(y)}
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
        <h2 style={{ margin: 0, fontSize: '1.1rem' }}>Yetkililer</h2>
        <Button variant="primary" size="sm" onClick={yeniAc}>
          Yetkili Ekle
        </Button>
      </div>

      {formAcik && (
        <form className="ax-form-card" onSubmit={(e) => void kaydet(e)}>
          <div className="ax-form-grid">
            <FormField label="Ad Soyad" zorunluMu>
              <Input
                value={form.AdSoyad}
                onChange={(e) => setForm({ ...form, AdSoyad: e.target.value })}
                required
              />
            </FormField>
            <FormField label="Telefon">
              <Input
                value={form.Telefon}
                onChange={(e) => setForm({ ...form, Telefon: e.target.value })}
              />
            </FormField>
            <FormField label="E-posta">
              <Input
                type="email"
                value={form.Email}
                onChange={(e) => setForm({ ...form, Email: e.target.value })}
              />
            </FormField>
            <FormField label="Açıklama" className="ax-field--full">
              <Input
                value={form.Aciklama}
                onChange={(e) => setForm({ ...form, Aciklama: e.target.value })}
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

      {yetkililer.length === 0 && !formAcik ? (
        <EmptyState baslik="Yetkili yok" aciklama="Bu cari için henüz yetkili eklenmedi." />
      ) : (
        yetkililer.length > 0 && (
          <Table kolonlar={kolonlar} veriler={yetkililer} anahtar={(y) => y.Id} />
        )
      )}
    </div>
  )
}

export default CariYetkiliPaneli
