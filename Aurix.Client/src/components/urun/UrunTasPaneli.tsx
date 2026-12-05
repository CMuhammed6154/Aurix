import { useState } from 'react'
import type { FormEvent } from 'react'
import type { TasTanim, UrunTasOlustur } from '../../models/Urun'
import {
  Button,
  EmptyState,
  FormField,
  Input,
  Select,
  Textarea,
  Table,
  type SelectOption,
  type TableColumn,
} from '../ui'

type Props = {
  taslar: UrunTasOlustur[]
  tasTurleri: TasTanim[]
  onDegistir: (taslar: UrunTasOlustur[]) => void
  saltOkunurMu?: boolean
  tasAdlari?: Record<number, string>
}

const bos = (varsayilanTasId?: number): UrunTasOlustur => ({
  TasId: varsayilanTasId ?? 0,
  Adet: 1,
  Karat: null,
  Renk: '',
  Berraklik: '',
  Kesim: '',
  Aciklama: '',
})

function sayiInput(deger: number | null | undefined): string {
  return deger == null ? '' : String(deger)
}

function sayiOku(raw: string): number | null {
  const t = raw.trim()
  if (!t) return null
  const n = Number(t.replace(',', '.'))
  return Number.isFinite(n) ? n : null
}

function UrunTasPaneli({
  taslar,
  tasTurleri,
  onDegistir,
  saltOkunurMu,
  tasAdlari,
}: Props) {
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenenIndex, setDuzenlenenIndex] = useState<number | undefined>()
  const [form, setForm] = useState<UrunTasOlustur>(bos(tasTurleri[0]?.Id))
  const [hata, setHata] = useState('')

  const tasSecenekleri: SelectOption[] = tasTurleri.map((t) => ({
    value: String(t.Id),
    label: t.Ad,
  }))

  function tasAdi(tasId: number) {
    return (
      tasAdlari?.[tasId] ??
      tasTurleri.find((t) => t.Id === tasId)?.Ad ??
      `Taş #${tasId}`
    )
  }

  function yeniAc() {
    setDuzenlenenIndex(undefined)
    setForm(bos(tasTurleri[0]?.Id))
    setHata('')
    setFormAcik(true)
  }

  function duzenleAc(index: number) {
    const t = taslar[index]
    setDuzenlenenIndex(index)
    setForm({
      TasId: t.TasId,
      Adet: t.Adet,
      Karat: t.Karat,
      Renk: t.Renk ?? '',
      Berraklik: t.Berraklik ?? '',
      Kesim: t.Kesim ?? '',
      Aciklama: t.Aciklama ?? '',
    })
    setHata('')
    setFormAcik(true)
  }

  function kaydet(e?: FormEvent) {
    e?.preventDefault()
    if (!form.TasId) {
      setHata('Taş türü seçiniz.')
      return
    }
    if (form.Adet < 1) {
      setHata('Adet en az 1 olmalıdır.')
      return
    }
    if (form.Karat != null && form.Karat < 0) {
      setHata('Karat negatif olamaz.')
      return
    }
    const temiz: UrunTasOlustur = {
      TasId: form.TasId,
      Adet: form.Adet,
      Karat: form.Karat,
      Renk: form.Renk?.trim() || '',
      Berraklik: form.Berraklik?.trim() || '',
      Kesim: form.Kesim?.trim() || '',
      Aciklama: form.Aciklama?.trim() || '',
    }
    const sonraki = [...taslar]
    if (duzenlenenIndex != null) {
      sonraki[duzenlenenIndex] = temiz
    } else {
      sonraki.push(temiz)
    }
    onDegistir(sonraki)
    setFormAcik(false)
    setHata('')
  }

  function sil(index: number) {
    onDegistir(taslar.filter((_, i) => i !== index))
  }

  type Satir = UrunTasOlustur & { _i: number }
  const satirlar: Satir[] = taslar.map((t, i) => ({ ...t, _i: i }))

  const kolonlar: TableColumn<Satir>[] = [
    { id: 'tur', baslik: 'Taş Türü', hucre: (t) => tasAdi(t.TasId) },
    { id: 'adet', baslik: 'Adet', hucre: (t) => t.Adet },
    {
      id: 'karat',
      baslik: 'Karat',
      hucre: (t) =>
        t.Karat != null
          ? t.Karat.toLocaleString('tr-TR', { maximumFractionDigits: 4 })
          : '—',
    },
    { id: 'renk', baslik: 'Renk', hucre: (t) => t.Renk || '—' },
    { id: 'berraklik', baslik: 'Berraklık', hucre: (t) => t.Berraklik || '—' },
    { id: 'kesim', baslik: 'Kesim', hucre: (t) => t.Kesim || '—' },
  ]

  if (!saltOkunurMu) {
    kolonlar.push({
      id: 'islem',
      baslik: 'İşlemler',
      hucre: (t) => (
        <div className="ax-islem-grup">
          <button type="button" className="ax-islem-link" onClick={() => duzenleAc(t._i)}>
            Düzenle
          </button>
          <button
            type="button"
            className="ax-islem-link ax-islem-link--tehlike"
            onClick={() => sil(t._i)}
          >
            Kaldır
          </button>
        </div>
      ),
    })
  }

  return (
    <div className="ax-urun-tas">
      <div className="ax-urun-bolum-baslik">
        <div>
          <h2 className="ax-urun-bolum-baslik__title">Taşlar</h2>
          <p className="ax-text-muted ax-urun-bolum-baslik__aciklama">
            Ürüne birden fazla taş kaydı ekleyebilirsiniz.
          </p>
        </div>
        {!saltOkunurMu ? (
          <Button
            variant="primary"
            size="sm"
            onClick={yeniAc}
            disabled={tasTurleri.length === 0}
          >
            Taş Ekle
          </Button>
        ) : null}
      </div>

      {formAcik && !saltOkunurMu ? (
        <div className="ax-form-card ax-urun-tas__form" onKeyDown={(e) => { if (e.key === 'Enter' && (e.target as HTMLElement).tagName === 'INPUT') { e.preventDefault(); kaydet() } }}>
          {hata ? <div className="hata">{hata}</div> : null}
          <div className="ax-form-grid">
            <FormField label="Taş Türü" zorunluMu>
              <Select
                options={tasSecenekleri}
                value={form.TasId ? String(form.TasId) : ''}
                onChange={(e) =>
                  setForm({ ...form, TasId: e.target.value ? Number(e.target.value) : 0 })
                }
              />
            </FormField>
            <FormField label="Adet" zorunluMu>
              <Input
                type="number"
                min={1}
                value={String(form.Adet)}
                onChange={(e) =>
                  setForm({ ...form, Adet: Math.max(1, Number(e.target.value) || 1) })
                }
                required
              />
            </FormField>
            <FormField label="Karat">
              <Input
                type="number"
                step="any"
                value={sayiInput(form.Karat)}
                onChange={(e) => setForm({ ...form, Karat: sayiOku(e.target.value) })}
              />
            </FormField>
            <FormField label="Renk">
              <Input
                value={form.Renk ?? ''}
                onChange={(e) => setForm({ ...form, Renk: e.target.value })}
                maxLength={50}
              />
            </FormField>
            <FormField label="Berraklık">
              <Input
                value={form.Berraklik ?? ''}
                onChange={(e) => setForm({ ...form, Berraklik: e.target.value })}
                maxLength={50}
              />
            </FormField>
            <FormField label="Kesim">
              <Input
                value={form.Kesim ?? ''}
                onChange={(e) => setForm({ ...form, Kesim: e.target.value })}
                maxLength={50}
              />
            </FormField>
            <FormField label="Açıklama" className="ax-field--full">
              <Textarea
                value={form.Aciklama ?? ''}
                onChange={(e) => setForm({ ...form, Aciklama: e.target.value })}
                maxLength={250}
                rows={2}
              />
            </FormField>
          </div>
          <div className="ax-islem-grup ax-urun-tas__aksiyon">
            <Button type="button" variant="ghost" size="sm" onClick={() => setFormAcik(false)}>
              Vazgeç
            </Button>
            <Button type="button" variant="primary" size="sm" onClick={() => kaydet()}>
              {duzenlenenIndex != null ? 'Güncelle' : 'Ekle'}
            </Button>
          </div>
        </div>
      ) : null}

      {satirlar.length === 0 ? (
        <EmptyState
          baslik="Taş yok"
          aciklama={
            saltOkunurMu
              ? 'Bu ürüne taş bilgisi girilmemiş.'
              : 'Taş Ekle ile ürünün taş bilgilerini tanımlayın.'
          }
        />
      ) : (
        <div className="ax-urun-tas__tablo">
          <Table kolonlar={kolonlar} veriler={satirlar} anahtar={(t) => t._i} />
        </div>
      )}
    </div>
  )
}

export default UrunTasPaneli
