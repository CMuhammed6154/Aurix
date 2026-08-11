import { DatePicker, Dialog, FormField, Input, Select, Textarea } from '../ui'
import type { SelectOption } from '../ui'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import type { UrunListe } from '../../models/Urun'
import type { StokHareketModu } from '../../models/Stok'
import type { StokHareketFormState } from '../../hooks/useStokHareketForm'

type Props = {
  acik: boolean
  modu: StokHareketModu
  form: StokHareketFormState
  subeler: FirmaSubeOzet[]
  urunler: UrunListe[]
  mevcutMiktar: number | null
  mevcutGram: number | null
  mevcutHasGram: number | null
  bakiyeYukleniyor: boolean
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  onAlan: <K extends keyof StokHareketFormState>(alan: K, deger: StokHareketFormState[K]) => void
  onKaydet: () => void
  onKapat: () => void
}

function sayiGoster(n: number | null | undefined) {
  if (n == null) return '—'
  return n.toLocaleString('tr-TR', { maximumFractionDigits: 4 })
}

function StokHareketDialog({
  acik,
  modu,
  form,
  subeler,
  urunler,
  mevcutMiktar,
  mevcutGram,
  mevcutHasGram,
  bakiyeYukleniyor,
  kaydediliyor,
  hata,
  alanHatalari,
  onAlan,
  onKaydet,
  onKapat,
}: Props) {
  const baslik = modu === 'giris' ? 'Stok Girişi' : 'Stok Çıkışı'
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Şube seçin' },
    ...subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]
  const urunSecenekleri: SelectOption[] = [
    { value: '', label: 'Ürün seçin' },
    ...urunler.map((u) => ({
      value: String(u.Id),
      label: `${u.UrunNo} — ${u.UrunAdi}`,
    })),
  ]

  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik={baslik}
      boyut="lg"
      onKaydet={onKaydet}
      kaydetMetin={modu === 'giris' ? 'Giriş Yap' : 'Çıkış Yap'}
      kaydediliyorMu={kaydediliyor}
      kapatmaEngelliMi={kaydediliyor}
    >
      <div className="ax-stok-hareket-form">
        {hata ? <div className="hata">{hata}</div> : null}

        <FormField label="Şube" htmlFor="stokSube" zorunluMu hata={alanHatalari.SubeId}>
          <Select
            id="stokSube"
            options={subeSecenekleri}
            value={form.SubeId === '' ? '' : String(form.SubeId)}
            onChange={(e) => onAlan('SubeId', e.target.value ? Number(e.target.value) : '')}
            aria-label="Şube"
          />
        </FormField>

        <FormField label="Ürün" htmlFor="stokUrun" zorunluMu hata={alanHatalari.UrunId}>
          <Select
            id="stokUrun"
            options={urunSecenekleri}
            value={form.UrunId === '' ? '' : String(form.UrunId)}
            onChange={(e) => onAlan('UrunId', e.target.value ? Number(e.target.value) : '')}
            aria-label="Ürün"
          />
        </FormField>

        {modu === 'cikis' ? (
          <div className="ax-stok-mevcut">
            <p className="ax-text-muted">
              Mevcut stok
              {bakiyeYukleniyor ? ' yükleniyor…' : ''}
            </p>
            <div className="ax-stok-mevcut__grid">
              <span>
                Miktar: <strong>{sayiGoster(mevcutMiktar)}</strong>
              </span>
              <span>
                Gram: <strong>{sayiGoster(mevcutGram)}</strong>
              </span>
              <span>
                Has: <strong>{sayiGoster(mevcutHasGram)}</strong>
              </span>
            </div>
            <p className="ax-text-muted ax-stok-mevcut__not">
              Gösterilen bakiye bilgilendirme amaçlıdır; kesin kontrol sunucuda yapılır.
            </p>
          </div>
        ) : null}

        <FormField label="Miktar" htmlFor="stokMiktar" zorunluMu hata={alanHatalari.Miktar}>
          <Input
            id="stokMiktar"
            type="number"
            inputMode="decimal"
            min={0}
            step="any"
            value={form.Miktar}
            onChange={(e) => onAlan('Miktar', e.target.value)}
          />
        </FormField>

        <div className="ax-form-grid">
          <FormField label="Gram" htmlFor="stokGram" hata={alanHatalari.Gram}>
            <Input
              id="stokGram"
              type="number"
              inputMode="decimal"
              min={0}
              step="any"
              value={form.Gram}
              onChange={(e) => onAlan('Gram', e.target.value)}
            />
          </FormField>
          <FormField label="Has Gram" htmlFor="stokHasGram" hata={alanHatalari.HasGram}>
            <Input
              id="stokHasGram"
              type="number"
              inputMode="decimal"
              min={0}
              step="any"
              value={form.HasGram}
              onChange={(e) => onAlan('HasGram', e.target.value)}
            />
          </FormField>
        </div>

        <FormField
          label="İşlem Tarihi"
          htmlFor="stokHareketTarihi"
          zorunluMu
          hata={alanHatalari.HareketTarihi}
        >
          <DatePicker
            id="stokHareketTarihi"
            value={form.HareketTarihi}
            onChange={(e) => onAlan('HareketTarihi', e.target.value)}
          />
        </FormField>

        <FormField label="Açıklama" htmlFor="stokAciklama" hata={alanHatalari.Aciklama}>
          <Textarea
            id="stokAciklama"
            rows={3}
            value={form.Aciklama}
            onChange={(e) => onAlan('Aciklama', e.target.value)}
            maxLength={2000}
          />
        </FormField>
      </div>
    </Dialog>
  )
}

export default StokHareketDialog
