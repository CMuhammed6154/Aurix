import { useState } from 'react'
import type { FormEvent } from 'react'
import type { Birim, UrunBilesenOlustur } from '../../models/Urun'
import { URUN_BILESEN_TURLERI } from '../../models/Urun'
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
  bilesenler: UrunBilesenOlustur[]
  birimler: Birim[]
  onDegistir: (bilesenler: UrunBilesenOlustur[]) => void
  saltOkunurMu?: boolean
  birimAdlari?: Record<number, string>
}

const bos = (): UrunBilesenOlustur => ({
  BilesenTuru: URUN_BILESEN_TURLERI[0].deger,
  Aciklama: '',
  Agirlik: null,
  Adet: 1,
  BirimId: null,
  BirimMaliyet: null,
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

function bilesenTuruEtiket(deger: string): string {
  return URUN_BILESEN_TURLERI.find((t) => t.deger === deger)?.etiket ?? deger
}

function UrunBilesenPaneli({ bilesenler, birimler, onDegistir, saltOkunurMu, birimAdlari }: Props) {
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenenIndex, setDuzenlenenIndex] = useState<number | undefined>()
  const [form, setForm] = useState<UrunBilesenOlustur>(bos())
  const [hata, setHata] = useState('')

  const turSecenekleri: SelectOption[] = URUN_BILESEN_TURLERI.map((t) => ({
    value: t.deger,
    label: t.etiket,
  }))
  const birimSecenekleri: SelectOption[] = [
    { value: '', label: 'Seçiniz' },
    ...birimler.map((b) => ({ value: String(b.Id), label: b.Ad })),
  ]

  function birimAdi(birimId?: number | null) {
    if (!birimId) return '—'
    return birimAdlari?.[birimId] ?? birimler.find((b) => b.Id === birimId)?.Ad ?? '—'
  }

  function yeniAc() {
    setDuzenlenenIndex(undefined)
    setForm(bos())
    setHata('')
    setFormAcik(true)
  }

  function duzenleAc(index: number) {
    const b = bilesenler[index]
    setDuzenlenenIndex(index)
    setForm({
      BilesenTuru: b.BilesenTuru,
      Aciklama: b.Aciklama ?? '',
      Agirlik: b.Agirlik,
      Adet: b.Adet,
      BirimId: b.BirimId,
      BirimMaliyet: b.BirimMaliyet,
    })
    setHata('')
    setFormAcik(true)
  }

  function kaydet(e?: FormEvent) {
    e?.preventDefault()
    if (!form.BilesenTuru) {
      setHata('Bileşen türü seçiniz.')
      return
    }
    if (form.Adet < 1) {
      setHata('Adet en az 1 olmalıdır.')
      return
    }
    if (form.Agirlik != null && form.Agirlik < 0) {
      setHata('Ağırlık negatif olamaz.')
      return
    }
    if (form.BirimMaliyet != null && form.BirimMaliyet < 0) {
      setHata('Birim maliyet negatif olamaz.')
      return
    }
    const temiz: UrunBilesenOlustur = {
      BilesenTuru: form.BilesenTuru,
      Aciklama: form.Aciklama?.trim() || '',
      Agirlik: form.Agirlik,
      Adet: form.Adet,
      BirimId: form.BirimId,
      BirimMaliyet: form.BirimMaliyet,
    }
    const sonraki = [...bilesenler]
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
    onDegistir(bilesenler.filter((_, i) => i !== index))
  }

  type Satir = UrunBilesenOlustur & { _i: number }
  const satirlar: Satir[] = bilesenler.map((b, i) => ({ ...b, _i: i }))

  const kolonlar: TableColumn<Satir>[] = [
    { id: 'tur', baslik: 'Bileşen Türü', hucre: (b) => bilesenTuruEtiket(b.BilesenTuru) },
    { id: 'aciklama', baslik: 'Açıklama', hucre: (b) => b.Aciklama || '—' },
    {
      id: 'agirlik',
      baslik: 'Ağırlık (gr)',
      hucre: (b) =>
        b.Agirlik != null ? b.Agirlik.toLocaleString('tr-TR', { maximumFractionDigits: 4 }) : '—',
    },
    { id: 'adet', baslik: 'Adet', hucre: (b) => b.Adet },
    { id: 'birim', baslik: 'Birim', hucre: (b) => birimAdi(b.BirimId) },
    {
      id: 'maliyet',
      baslik: 'Toplam Maliyet',
      hucre: (b) =>
        b.BirimMaliyet != null
          ? (b.BirimMaliyet * (b.Agirlik ?? b.Adet)).toLocaleString('tr-TR', {
              maximumFractionDigits: 2,
            })
          : '—',
    },
  ]

  if (!saltOkunurMu) {
    kolonlar.push({
      id: 'islem',
      baslik: 'İşlemler',
      hucre: (b) => (
        <div className="ax-islem-grup">
          <button type="button" className="ax-islem-link" onClick={() => duzenleAc(b._i)}>
            Düzenle
          </button>
          <button
            type="button"
            className="ax-islem-link ax-islem-link--tehlike"
            onClick={() => sil(b._i)}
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
          <h2 className="ax-urun-bolum-baslik__title">Bileşenler</h2>
          <p className="ax-text-muted ax-urun-bolum-baslik__aciklama">
            Altın dışı metal ve diğer malzeme bileşenlerini (örn. gümüş kilit, çerçeve) ekleyin.
            Değerli taşlar Taşlar sekmesinde yönetilir.
          </p>
        </div>
        {!saltOkunurMu ? (
          <Button variant="primary" size="sm" onClick={yeniAc}>
            Bileşen Ekle
          </Button>
        ) : null}
      </div>

      {formAcik && !saltOkunurMu ? (
        <div className="ax-form-card ax-urun-tas__form" onKeyDown={(e) => { if (e.key === 'Enter' && (e.target as HTMLElement).tagName === 'INPUT') { e.preventDefault(); kaydet() } }}>
          {hata ? <div className="hata">{hata}</div> : null}
          <div className="ax-form-grid">
            <FormField label="Bileşen Türü" zorunluMu>
              <Select
                options={turSecenekleri}
                value={form.BilesenTuru}
                onChange={(e) => setForm({ ...form, BilesenTuru: e.target.value })}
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
            <FormField label="Ağırlık (gram)">
              <Input
                type="number"
                step="any"
                value={sayiInput(form.Agirlik)}
                onChange={(e) => setForm({ ...form, Agirlik: sayiOku(e.target.value) })}
              />
            </FormField>
            <FormField label="Birim">
              <Select
                options={birimSecenekleri}
                value={form.BirimId == null ? '' : String(form.BirimId)}
                onChange={(e) =>
                  setForm({ ...form, BirimId: e.target.value ? Number(e.target.value) : null })
                }
              />
            </FormField>
            <FormField label="Birim Maliyet (TRY)">
              <Input
                type="number"
                step="any"
                value={sayiInput(form.BirimMaliyet)}
                onChange={(e) => setForm({ ...form, BirimMaliyet: sayiOku(e.target.value) })}
              />
            </FormField>
            <FormField label="Açıklama" className="ax-field--full">
              <Textarea
                value={form.Aciklama ?? ''}
                onChange={(e) => setForm({ ...form, Aciklama: e.target.value })}
                maxLength={500}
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
          baslik="Bileşen yok"
          aciklama={
            saltOkunurMu
              ? 'Bu ürüne taş dışı bileşen girilmemiş.'
              : 'Bileşen Ekle ile ürünün altın dışı metal / diğer malzeme bilgilerini tanımlayın.'
          }
        />
      ) : (
        <div className="ax-urun-tas__tablo">
          <Table kolonlar={kolonlar} veriler={satirlar} anahtar={(b) => b._i} />
        </div>
      )}
    </div>
  )
}

export default UrunBilesenPaneli
