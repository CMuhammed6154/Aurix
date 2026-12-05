import { useCallback, useEffect, useMemo, useState, type FormEvent } from 'react'
import {
  Button,
  Card,
  CardBody,
  FormField,
  Input,
  Select,
  Textarea,
  useToast,
} from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { carileriGetir } from '../../../services/CariService'
import { kasaHareketOlustur, kasalariGetir } from '../../../services/KasaService'
import type { CariListe } from '../../../models/Cari'
import type { KasaListe } from '../../../models/Kasa'

type Yon = 'Tahsilat' | 'Odeme'

function para(n: number, pb = 'TRY') {
  return `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
}

function bugun() {
  return new Date().toISOString().slice(0, 10)
}

/** Cari tahsilat / ödeme hızlı ekranı: kasaya giriş veya kasadan çıkış + cari bakiye hareketi. */
function TahsilatOdemeSayfa() {
  const toast = useToast()
  const { aktifSube } = useAuth()
  const [yon, setYon] = useState<Yon>('Tahsilat')
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [cariId, setCariId] = useState('')
  const [kasaId, setKasaId] = useState('')
  const [tutar, setTutar] = useState('')
  const [tarih, setTarih] = useState(bugun())
  const [aciklama, setAciklama] = useState('')
  const [hata, setHata] = useState('')
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    try {
      const [c, k] = await Promise.all([
        carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
        kasalariGetir({
          subeId: aktifSube?.SubeId ?? null,
          aktifMi: true,
          sayfa: 1,
          sayfaBoyutu: 100,
        }),
      ])
      setCariler(c.veriler)
      setKasalar(k.veriler)
      setKasaId((onceki) => onceki || (k.veriler[0] ? String(k.veriler[0].Id) : ''))
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Veriler yüklenemedi.')
    }
  }, [aktifSube?.SubeId])

  useEffect(() => {
    void yukle()
  }, [yukle])

  const seciliCari = useMemo(() => cariler.find((c) => String(c.Id) === cariId), [cariler, cariId])
  const seciliKasa = useMemo(() => kasalar.find((k) => String(k.Id) === kasaId), [kasalar, kasaId])

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setHata('')
    const sayi = Number(tutar.replace(',', '.'))
    if (!cariId) return setHata('Cari seçin.')
    if (!kasaId) return setHata('Kasa seçin.')
    if (!Number.isFinite(sayi) || sayi <= 0) return setHata('Tutar sıfırdan büyük olmalıdır.')

    setIslemde(true)
    try {
      await kasaHareketOlustur({
        KasaId: Number(kasaId),
        HareketTipi: yon,
        Tutar: sayi,
        HareketTarihi: tarih,
        CariId: Number(cariId),
        Aciklama: aciklama || null,
      })
      toast.basari(yon === 'Tahsilat' ? 'Tahsilat kaydedildi.' : 'Ödeme kaydedildi.')
      setTutar('')
      setAciklama('')
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Tahsilat / Ödeme</h1>
          <p>Cariden tahsilat alın veya cariye ödeme yapın; kasa ve cari bakiyesi birlikte güncellenir.</p>
        </div>
      </div>

      <Card className="ax-tahsilat-kart">
        <CardBody>
          <div className="ax-tabs ax-tahsilat-yon" role="tablist" aria-label="İşlem yönü">
            {(['Tahsilat', 'Odeme'] as const).map((y) => (
              <button
                key={y}
                type="button"
                role="tab"
                aria-selected={yon === y}
                className={`ax-tabs__btn${yon === y ? ' ax-tabs__btn--active' : ''}`}
                onClick={() => setYon(y)}
              >
                {y === 'Tahsilat' ? 'Tahsilat (Giriş)' : 'Ödeme (Çıkış)'}
              </button>
            ))}
          </div>
          <form onSubmit={(e) => void kaydet(e)} className="ax-form-grid ax-tahsilat-form">
            {hata && <div className="hata ax-field--full">{hata}</div>}
            <FormField label="Cari" htmlFor="tahsCari" zorunluMu className="ax-field--full">
              <Select
                id="tahsCari"
                aranabilirMi
                placeholder="Cari seçin"
                value={cariId}
                onChange={(e) => setCariId(e.target.value)}
                options={cariler.map((c) => ({ value: String(c.Id), label: `${c.GorunenAd} (${c.CariNo})` }))}
              />
            </FormField>
            {seciliCari && (
              <p className="ax-tahsilat-bakiye ax-field--full">
                <span>Güncel bakiye (Borç − Alacak)</span>
                <strong>{para(seciliCari.Bakiye)}</strong>
              </p>
            )}
            <FormField label="Kasa" htmlFor="tahsKasa" zorunluMu className="ax-field--full">
              <Select
                id="tahsKasa"
                placeholder="Kasa seçin"
                value={kasaId}
                onChange={(e) => setKasaId(e.target.value)}
                options={kasalar.map((k) => ({
                  value: String(k.Id),
                  label: `${k.KasaAdi} · ${k.ParaBirimi} · ${para(k.Bakiye, k.ParaBirimi)}`,
                }))}
              />
            </FormField>
            <FormField label={`Tutar${seciliKasa ? ` (${seciliKasa.ParaBirimi})` : ''}`} htmlFor="tahsTutar" zorunluMu>
              <Input
                id="tahsTutar"
                inputMode="decimal"
                value={tutar}
                onChange={(e) => setTutar(e.target.value)}
              />
            </FormField>
            <FormField label="Tarih" htmlFor="tahsTarih">
              <Input id="tahsTarih" type="date" value={tarih} onChange={(e) => setTarih(e.target.value)} />
            </FormField>
            <FormField label="Açıklama" htmlFor="tahsAciklama" className="ax-field--full">
              <Textarea id="tahsAciklama" rows={3} value={aciklama} onChange={(e) => setAciklama(e.target.value)} />
            </FormField>
            <div className="ax-field--full ax-tahsilat-aksiyon">
              <Button type="submit" variant="primary" disabled={islemde}>
                {islemde ? 'Kaydediliyor…' : yon === 'Tahsilat' ? 'Tahsilatı Kaydet' : 'Ödemeyi Kaydet'}
              </Button>
            </div>
          </form>
        </CardBody>
      </Card>
    </div>
  )
}

export default TahsilatOdemeSayfa
