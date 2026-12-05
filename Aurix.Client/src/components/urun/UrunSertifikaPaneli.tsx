import { useState } from 'react'
import type { FormEvent } from 'react'
import type { UrunSertifikaOlustur } from '../../models/Urun'
import DosyaYukleme from '../DosyaYukleme'
import { dosyaOnizlemeBlobUrlAl } from '../../services/DosyaService'
import {
  Badge,
  Button,
  DatePicker,
  EmptyState,
  FormField,
  Input,
  Table,
  Textarea,
  type TableColumn,
} from '../ui'

type Props = {
  sertifikalar: UrunSertifikaOlustur[]
  onDegistir: (sertifikalar: UrunSertifikaOlustur[]) => void
  saltOkunurMu?: boolean
  /** Detay modunda pasifleştirme (index üzerinden). */
  onPasif?: (index: number) => void
  belgeUrlAl?: (index: number) => string | null | undefined
}

const bos = (): UrunSertifikaOlustur => ({
  SertifikaNo: '',
  SertifikaTuru: '',
  SertifikaKurumu: '',
  SertifikaTarihi: null,
  Aciklama: '',
  DosyaId: null,
  BelgeAdi: '',
  AktifMi: true,
})

function tarihGoster(v?: string | null) {
  if (!v) return '—'
  const d = v.slice(0, 10)
  const [y, m, gun] = d.split('-')
  if (!y || !m || !gun) return v
  return `${gun}.${m}.${y}`
}

function UrunSertifikaPaneli({
  sertifikalar,
  onDegistir,
  saltOkunurMu,
  onPasif,
  belgeUrlAl,
}: Props) {
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenenIndex, setDuzenlenenIndex] = useState<number | undefined>()
  const [form, setForm] = useState<UrunSertifikaOlustur>(bos())
  const [hata, setHata] = useState('')

  function yeniAc() {
    setDuzenlenenIndex(undefined)
    setForm(bos())
    setHata('')
    setFormAcik(true)
  }

  function duzenleAc(index: number) {
    const s = sertifikalar[index]
    setDuzenlenenIndex(index)
    setForm({
      SertifikaNo: s.SertifikaNo,
      SertifikaTuru: s.SertifikaTuru ?? '',
      SertifikaKurumu: s.SertifikaKurumu ?? '',
      SertifikaTarihi: s.SertifikaTarihi ? String(s.SertifikaTarihi).slice(0, 10) : null,
      Aciklama: s.Aciklama ?? '',
      DosyaId: s.DosyaId ?? null,
      BelgeAdi: s.BelgeAdi ?? '',
      AktifMi: s.AktifMi ?? true,
    })
    setHata('')
    setFormAcik(true)
  }

  function kaydet(e?: FormEvent) {
    e?.preventDefault()
    if (!form.SertifikaNo.trim()) {
      setHata('Sertifika numarası zorunludur.')
      return
    }
    const temiz: UrunSertifikaOlustur = {
      SertifikaNo: form.SertifikaNo.trim(),
      SertifikaTuru: form.SertifikaTuru?.trim() || '',
      SertifikaKurumu: form.SertifikaKurumu?.trim() || '',
      SertifikaTarihi: form.SertifikaTarihi || null,
      Aciklama: form.Aciklama?.trim() || '',
      DosyaId: form.DosyaId ?? null,
      BelgeAdi: form.BelgeAdi?.trim() || '',
      AktifMi: form.AktifMi ?? true,
    }
    const sonraki = [...sertifikalar]
    if (duzenlenenIndex != null) {
      sonraki[duzenlenenIndex] = { ...sonraki[duzenlenenIndex], ...temiz }
    } else {
      sonraki.push(temiz)
    }
    onDegistir(sonraki)
    setFormAcik(false)
    setHata('')
  }

  function kaldir(index: number) {
    onDegistir(sertifikalar.filter((_, i) => i !== index))
  }

  async function belgeAc(url: string, ad?: string) {
    const blobUrl = await dosyaOnizlemeBlobUrlAl(url)
    if (!blobUrl) return
    const a = document.createElement('a')
    a.href = blobUrl
    a.target = '_blank'
    a.rel = 'noreferrer'
    if (ad) a.download = ad
    a.click()
    window.setTimeout(() => URL.revokeObjectURL(blobUrl), 60_000)
  }

  type Satir = UrunSertifikaOlustur & { _i: number }
  const satirlar: Satir[] = sertifikalar.map((s, i) => ({ ...s, _i: i }))

  const kolonlar: TableColumn<Satir>[] = [
    { id: 'no', baslik: 'Sertifika No', hucre: (s) => s.SertifikaNo },
    { id: 'tur', baslik: 'Tür', hucre: (s) => s.SertifikaTuru || '—' },
    { id: 'kurum', baslik: 'Kurum', hucre: (s) => s.SertifikaKurumu || '—' },
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (s) => tarihGoster(s.SertifikaTarihi),
    },
    {
      id: 'belge',
      baslik: 'Belge',
      hucre: (s) => {
        const url =
          belgeUrlAl?.(s._i) ??
          (s.DosyaId ? `/api/dosyalar/${s.DosyaId}/indir` : null)
        if (url) {
          return (
            <button
              type="button"
              className="ax-islem-link"
              onClick={() => void belgeAc(url, s.BelgeAdi)}
            >
              {s.BelgeAdi || 'İndir'}
            </button>
          )
        }
        return s.BelgeAdi || '—'
      },
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (s) => (
        <Badge variant={s.AktifMi === false ? 'warning' : 'success'}>
          {s.AktifMi === false ? 'Pasif' : 'Aktif'}
        </Badge>
      ),
    },
  ]

  if (!saltOkunurMu) {
    kolonlar.push({
      id: 'islem',
      baslik: 'İşlemler',
      hucre: (s) => (
        <div className="ax-islem-grup">
          <button type="button" className="ax-islem-link" onClick={() => duzenleAc(s._i)}>
            Düzenle
          </button>
          {onPasif && s.AktifMi !== false ? (
            <button
              type="button"
              className="ax-islem-link ax-islem-link--tehlike"
              onClick={() => onPasif(s._i)}
            >
              Pasifleştir
            </button>
          ) : (
            <button
              type="button"
              className="ax-islem-link ax-islem-link--tehlike"
              onClick={() => kaldir(s._i)}
            >
              Kaldır
            </button>
          )}
        </div>
      ),
    })
  }

  return (
    <div className="ax-urun-tas ax-urun-sertifika">
      <div className="ax-urun-bolum-baslik">
        <div>
          <h2 className="ax-urun-bolum-baslik__title">Sertifikalar</h2>
          <p className="ax-text-muted ax-urun-bolum-baslik__aciklama">
            Ürüne birden fazla sertifika ekleyebilirsiniz. Belge Merkez dosya altyapısına yüklenir.
          </p>
        </div>
        {!saltOkunurMu ? (
          <Button variant="primary" size="sm" onClick={yeniAc}>
            Sertifika Ekle
          </Button>
        ) : null}
      </div>

      {formAcik && !saltOkunurMu ? (
        <div className="ax-form-card ax-urun-tas__form" onKeyDown={(e) => { if (e.key === 'Enter' && (e.target as HTMLElement).tagName === 'INPUT') { e.preventDefault(); kaydet() } }}>
          {hata ? <div className="hata">{hata}</div> : null}
          <div className="ax-form-grid">
            <FormField label="Sertifika No" zorunluMu>
              <Input
                value={form.SertifikaNo}
                onChange={(e) => setForm({ ...form, SertifikaNo: e.target.value })}
                maxLength={100}
                required
              />
            </FormField>
            <FormField label="Sertifika Türü">
              <Input
                value={form.SertifikaTuru ?? ''}
                onChange={(e) => setForm({ ...form, SertifikaTuru: e.target.value })}
                maxLength={100}
                placeholder="Örn. GIA, IGI"
              />
            </FormField>
            <FormField label="Sertifika Kurumu">
              <Input
                value={form.SertifikaKurumu ?? ''}
                onChange={(e) => setForm({ ...form, SertifikaKurumu: e.target.value })}
                maxLength={150}
              />
            </FormField>
            <FormField label="Sertifika Tarihi">
              <DatePicker
                value={form.SertifikaTarihi ? String(form.SertifikaTarihi).slice(0, 10) : ''}
                onChange={(e) =>
                  setForm({
                    ...form,
                    SertifikaTarihi: e.target.value ? e.target.value : null,
                  })
                }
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
            <FormField label="Belge" className="ax-field--full">
              <DosyaYukleme
                dosyaTuru="dokuman"
                kabulEdilen=".pdf,.jpg,.jpeg,.png,.webp"
                etiket="Belge yükle"
                aciklama={form.BelgeAdi ? `Seçili: ${form.BelgeAdi}` : 'PDF veya görsel yükleyin.'}
                onYuklendi={(dosya) =>
                  setForm({
                    ...form,
                    DosyaId: dosya.Id,
                    BelgeAdi: dosya.OrjinalDosyaAdi,
                  })
                }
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
          baslik="Sertifika yok"
          aciklama={
            saltOkunurMu
              ? 'Bu ürüne sertifika girilmemiş.'
              : 'Sertifika Ekle ile ürün sertifikalarını tanımlayın.'
          }
        />
      ) : (
        <div className="ax-urun-tas__tablo">
          <Table kolonlar={kolonlar} veriler={satirlar} anahtar={(s) => s._i} />
        </div>
      )}
    </div>
  )
}

export default UrunSertifikaPaneli
