import { useState } from 'react'
import type { FormEvent } from 'react'
import { useAuth } from '../../auth/AuthContext'
import type { CariBakiye, CariHareket, CariHareketOlustur } from '../../models/Cari'
import { CARI_HAREKET_TIPLERI } from '../../models/Cari'
import {
  Button,
  DatePicker,
  Dialog,
  EmptyState,
  FormField,
  Input,
  Loading,
  Select,
  Table,
  Textarea,
  type SelectOption,
  type TableColumn,
} from '../ui'

type Props = {
  hareketler: CariHareket[]
  yukleniyor: boolean
  baslangicTarihi: string
  bitisTarihi: string
  hareketTipi: string
  sayfa: number
  toplam: number
  bakiye: CariBakiye
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onTip: (v: string) => void
  onSayfa: (s: number) => void
  onYenile: () => void
  hareketEkleAcik: boolean
  onHareketEkleAcikDegis: (acik: boolean) => void
  hareketKaydediliyor: boolean
  onHareketEkle: (istek: CariHareketOlustur) => Promise<void>
}

const bugun = () => new Date().toISOString().slice(0, 10)

const hareketEkleTipSecenekleri: SelectOption[] = CARI_HAREKET_TIPLERI.map((t) => ({
  value: t.deger,
  label: t.etiket,
}))

const bosHareketForm: CariHareketOlustur = {
  HareketTarihi: bugun(),
  HareketTipi: 'Acilis',
  Borc: 0,
  Alacak: 0,
  Aciklama: '',
}

const tipSecenekleri: SelectOption[] = [
  { value: '', label: 'Tüm işlemler' },
  ...CARI_HAREKET_TIPLERI.map((t) => ({ value: t.deger, label: t.etiket })),
]

function para(n: number) {
  return n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function tarihGoster(iso: string) {
  try {
    return new Date(iso).toLocaleDateString('tr-TR')
  } catch {
    return iso
  }
}

function CariHareketPaneli({
  hareketler,
  yukleniyor,
  baslangicTarihi,
  bitisTarihi,
  hareketTipi,
  sayfa,
  toplam,
  bakiye,
  onBaslangic,
  onBitis,
  onTip,
  onSayfa,
  onYenile,
  hareketEkleAcik,
  onHareketEkleAcikDegis,
  hareketKaydediliyor,
  onHareketEkle,
}: Props) {
  const { oturum, aktifSube, aktifSubeSec } = useAuth()
  const subeler = oturum?.Subeler ?? []
  const cokluSube = subeler.length > 1

  const [form, setForm] = useState<CariHareketOlustur>(bosHareketForm)
  const [formHata, setFormHata] = useState('')

  function formAc() {
    setForm(bosHareketForm)
    setFormHata('')
    onHareketEkleAcikDegis(true)
  }

  async function kaydet() {
    setFormHata('')
    if (form.Borc <= 0 && form.Alacak <= 0) {
      setFormHata('Borç veya alacak tutarından en az biri sıfırdan büyük olmalıdır.')
      return
    }
    try {
      await onHareketEkle(form)
    } catch (err) {
      setFormHata(err instanceof Error ? err.message : 'Hareket eklenemedi.')
    }
  }

  function formGonder(e: FormEvent) {
    e.preventDefault()
    void kaydet()
  }

  const subeAdi = (subeId: number) =>
    subeler.find((s) => s.SubeId === subeId)?.SubeAdi ?? String(subeId)

  const subeSecenekleri: SelectOption[] = subeler.map((s) => ({
    value: String(s.SubeId),
    label: s.SubeAdi,
  }))

  const kolonlar: TableColumn<CariHareket>[] = [
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (h) => tarihGoster(h.HareketTarihi),
    },
    {
      id: 'sube',
      baslik: 'Şube',
      gizle: 'sm',
      hucre: (h) => subeAdi(h.SubeId),
    },
    { id: 'tip', baslik: 'Tip', hucre: (h) => h.HareketTipi },
    {
      id: 'aciklama',
      baslik: 'Açıklama',
      hucre: (h) => h.Aciklama || '—',
    },
    {
      id: 'borc',
      baslik: 'Borç',
      hucre: (h) => (h.Borc > 0 ? para(h.Borc) : '—'),
    },
    {
      id: 'alacak',
      baslik: 'Alacak',
      hucre: (h) => (h.Alacak > 0 ? para(h.Alacak) : '—'),
    },
  ]

  return (
    <div>
      <div className="ax-filtre-satir" style={{ marginBottom: '1rem' }}>
        {cokluSube && aktifSube && (
          <Select
            options={subeSecenekleri}
            value={String(aktifSube.SubeId)}
            onChange={(e) => {
              aktifSubeSec(Number(e.target.value))
              onSayfa(1)
            }}
            aria-label="Şube"
          />
        )}
        {!cokluSube && aktifSube && (
          <span className="ax-text-muted">Şube: {aktifSube.SubeAdi}</span>
        )}
        <DatePicker
          value={baslangicTarihi}
          onChange={(e) => onBaslangic(e.target.value)}
          aria-label="Başlangıç"
        />
        <DatePicker
          value={bitisTarihi}
          onChange={(e) => onBitis(e.target.value)}
          aria-label="Bitiş"
        />
        <Select
          options={tipSecenekleri}
          value={hareketTipi}
          onChange={(e) => {
            onTip(e.target.value)
            onSayfa(1)
          }}
          aria-label="Hareket tipi"
        />
        <Button variant="outline" size="sm" onClick={onYenile}>
          Uygula
        </Button>
        <Button variant="primary" size="sm" onClick={formAc}>
          Hareket Ekle
        </Button>
      </div>

      <div className="ax-stat-grid ax-stat-grid--3" style={{ marginBottom: '1rem' }}>
        <div className="ax-form-card" style={{ padding: '0.75rem 1rem' }}>
          <div className="ax-text-muted">Borç toplamı (seçili filtre)</div>
          <strong>{para(bakiye.ToplamBorc)}</strong>
        </div>
        <div className="ax-form-card" style={{ padding: '0.75rem 1rem' }}>
          <div className="ax-text-muted">Alacak toplamı (seçili filtre)</div>
          <strong>{para(bakiye.ToplamAlacak)}</strong>
        </div>
        <div className="ax-form-card" style={{ padding: '0.75rem 1rem' }}>
          <div className="ax-text-muted">Net (Borç − Alacak, seçili filtre)</div>
          <strong
            className={
              bakiye.NetBakiye > 0
                ? 'ax-text-danger ax-text-value'
                : bakiye.NetBakiye < 0
                  ? 'ax-text-success ax-text-value'
                  : 'ax-text-value'
            }
          >
            {para(bakiye.NetBakiye)}
          </strong>
        </div>
      </div>

      <Dialog
        acik={hareketEkleAcik}
        onKapat={() => onHareketEkleAcikDegis(false)}
        baslik="Cari Hareket Ekle"
        onKaydet={() => void kaydet()}
        kaydetMetin="Kaydet"
        kaydediliyorMu={hareketKaydediliyor}
      >
        <form id="cari-hareket-ekle-form" className="ax-form-grid" onSubmit={formGonder}>
          {formHata && <div className="hata ax-field--full">{formHata}</div>}
          <FormField label="Hareket Tarihi" zorunluMu>
            <DatePicker
              value={form.HareketTarihi}
              onChange={(e) => setForm({ ...form, HareketTarihi: e.target.value })}
            />
          </FormField>
          <FormField label="Hareket Tipi" zorunluMu>
            <Select
              options={hareketEkleTipSecenekleri}
              value={form.HareketTipi}
              onChange={(e) => setForm({ ...form, HareketTipi: e.target.value })}
            />
          </FormField>
          <FormField label="Borç Tutarı" aciklama="Cari bize borçlanıyorsa doldurun">
            <Input
              type="number"
              min={0}
              step="0.01"
              value={form.Borc || ''}
              onChange={(e) => setForm({ ...form, Borc: Number(e.target.value) || 0 })}
            />
          </FormField>
          <FormField label="Alacak Tutarı" aciklama="Cariye borcumuz azalıyorsa (ödeme/tahsilat) doldurun">
            <Input
              type="number"
              min={0}
              step="0.01"
              value={form.Alacak || ''}
              onChange={(e) => setForm({ ...form, Alacak: Number(e.target.value) || 0 })}
            />
          </FormField>
          <FormField label="Açıklama" className="ax-field--full">
            <Textarea
              value={form.Aciklama ?? ''}
              onChange={(e) => setForm({ ...form, Aciklama: e.target.value })}
              rows={2}
            />
          </FormField>
        </form>
      </Dialog>

      {yukleniyor ? (
        <Loading metin="Hareketler yükleniyor…" />
      ) : hareketler.length === 0 ? (
        <EmptyState
          baslik="Hareket yok"
          aciklama="Seçilen filtrelerde cari hareket bulunamadı."
        />
      ) : (
        <>
          <Table kolonlar={kolonlar} veriler={hareketler} anahtar={(h) => h.Id} />
          {toplam > 20 && (
            <div className="ax-sayfalama">
              <Button
                variant="outline"
                size="sm"
                disabled={sayfa <= 1}
                onClick={() => onSayfa(sayfa - 1)}
              >
                Önceki
              </Button>
              <span className="ax-text-muted">
                Sayfa {sayfa} · {toplam} kayıt
              </span>
              <Button
                variant="outline"
                size="sm"
                disabled={sayfa * 20 >= toplam}
                onClick={() => onSayfa(sayfa + 1)}
              >
                Sonraki
              </Button>
            </div>
          )}
        </>
      )}
    </div>
  )
}

export default CariHareketPaneli
