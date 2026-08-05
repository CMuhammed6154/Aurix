import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import {
  Button,
  FormField,
  DatePicker,
  Select,
} from '../components/ui'
import type { Firma } from '../models/Firma'
import type { LisansPaketi } from '../models/LisansPaketi'
import { firmalariGetir } from '../services/FirmaServisi'
import { lisansPaketleriniGetir } from '../services/LisansPaketiService'
import { lisansGetir, lisansGuncelle, lisansOlustur } from '../services/LisansServisi'

function YeniLisans() {
  const navigate = useNavigate()
  const { id } = useParams()
  const [searchParams] = useSearchParams()
  const duzenlemeId = id ? Number(id) : null
  const duzenlemeModu = duzenlemeId !== null && !Number.isNaN(duzenlemeId)

  const oncedenSeciliFirmaId = searchParams.get('firmaId')
  const donusFirmaId =
    searchParams.get('donusFirma') ?? oncedenSeciliFirmaId ?? null
  const donusYolu = useMemo(
    () =>
      donusFirmaId
        ? `/yonetim/firmalar/detay/${donusFirmaId}?sekme=lisans`
        : '/yonetim/lisanslar',
    [donusFirmaId],
  )

  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [paketler, setPaketler] = useState<LisansPaketi[]>([])
  const [firmaId, setFirmaId] = useState(oncedenSeciliFirmaId ?? '')
  const [lisansPaketiId, setLisansPaketiId] = useState('')
  const [baslangicTarihi, setBaslangicTarihi] = useState('')
  const [bitisTarihi, setBitisTarihi] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})

  const secilenPaket = paketler.find((p) => p.Id === lisansPaketiId) ?? null
  const firmaKilitliMi = Boolean(oncedenSeciliFirmaId) && !duzenlemeModu

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        const [firmaVeri, paketVeri] = await Promise.all([
          firmalariGetir(),
          lisansPaketleriniGetir(false),
        ])
        if (!iptal) {
          setFirmalar(firmaVeri)
          setPaketler(paketVeri)
          if (!duzenlemeModu) {
            if (oncedenSeciliFirmaId) setFirmaId(oncedenSeciliFirmaId)
            const standart = paketVeri.find((p) => p.PaketAdi === 'Standart' && p.AktifMi)
            setLisansPaketiId(standart?.Id ?? paketVeri.find((p) => p.AktifMi)?.Id ?? '')
          }
        }
      } catch {
        if (!iptal) setHata('Firmalar veya paketler yüklenemedi.')
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeModu, oncedenSeciliFirmaId])

  useEffect(() => {
    if (duzenlemeId === null || Number.isNaN(duzenlemeId)) return

    const lisansId = duzenlemeId
    let iptal = false

    async function yukle() {
      try {
        setHata('')
        const lisans = await lisansGetir(lisansId)
        if (!iptal) {
          setFirmaId(String(lisans.FirmaId))
          setLisansPaketiId(lisans.LisansPaketiId)
          setBaslangicTarihi(lisans.BaslangicTarihi.slice(0, 10))
          setBitisTarihi(lisans.BitisTarihi.slice(0, 10))
          setAktifMi(lisans.AktifMi)
        }
      } catch {
        if (!iptal) setHata('Lisans bilgileri yüklenemedi.')
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeId])

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')

    const hatalar: Record<string, string> = {}
    const secilenFirmaId = Number(firmaId)
    if (!secilenFirmaId) hatalar.firmaId = 'Firma seçimi zorunludur.'
    if (!lisansPaketiId) hatalar.lisansPaketiId = 'Lisans paketi seçimi zorunludur.'
    if (!baslangicTarihi) hatalar.baslangicTarihi = 'Başlangıç tarihi zorunludur.'
    if (!bitisTarihi) hatalar.bitisTarihi = 'Bitiş tarihi zorunludur.'
    setAlanHatalari(hatalar)

    if (Object.keys(hatalar).length > 0) {
      setHata(Object.values(hatalar)[0])
      setKaydediliyor(false)
      return
    }

    try {
      if (duzenlemeModu && duzenlemeId !== null) {
        await lisansGuncelle(duzenlemeId, {
          FirmaId: secilenFirmaId,
          LisansPaketiId: lisansPaketiId,
          BaslangicTarihi: baslangicTarihi,
          BitisTarihi: bitisTarihi,
          AktifMi: aktifMi,
        })
      } else {
        await lisansOlustur({
          FirmaId: secilenFirmaId,
          LisansPaketiId: lisansPaketiId,
          BaslangicTarihi: baslangicTarihi,
          BitisTarihi: bitisTarihi,
        })
      }

      navigate(donusYolu)
    } catch (err) {
      setHata(
        err instanceof Error
          ? err.message
          : duzenlemeModu
            ? 'Lisans güncellenemedi.'
            : 'Lisans oluşturulamadı.',
      )
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <div className="ax-page">
      <form className="ax-form-card" onSubmit={kaydet} noValidate>
        <h2 className="ax-form-card__title">
          {duzenlemeModu ? 'Lisans Düzenle' : 'Yeni Lisans'}
        </h2>
        <p className="ax-text-muted">
          Firma lisans süresini ve paketini tanımlayın.
        </p>

        <div className="ax-form-grid">
          <FormField
            label="Firma"
            htmlFor="firmaId"
            zorunluMu
            hata={alanHatalari.firmaId}
          >
            <Select
              id="firmaId"
              value={firmaId}
              onChange={(e) => setFirmaId(e.target.value)}
              hataMi={!!alanHatalari.firmaId}
              placeholder="Firma seçin"
              aranabilirMi
              disabled={firmaKilitliMi}
              options={firmalar.map((f) => ({
                value: String(f.Id),
                label: f.FirmaAdi,
              }))}
            />
          </FormField>

          <FormField
            label="Lisans Paketi"
            htmlFor="lisansPaketiId"
            zorunluMu
            hata={alanHatalari.lisansPaketiId}
            aciklama={
              secilenPaket
                ? `Max kullanıcı: ${secilenPaket.MaksimumKullaniciSayisi} · Max şube: ${secilenPaket.MaksimumSubeSayisi}`
                : undefined
            }
          >
            <Select
              id="lisansPaketiId"
              value={lisansPaketiId}
              onChange={(e) => setLisansPaketiId(e.target.value)}
              hataMi={!!alanHatalari.lisansPaketiId}
              placeholder="Paket seçin"
              options={paketler.map((p) => ({
                value: p.Id,
                label: `${p.PaketAdi}${!p.AktifMi ? ' (Pasif)' : ''}`,
              }))}
            />
          </FormField>

          <FormField
            label="Başlangıç Tarihi"
            htmlFor="baslangicTarihi"
            zorunluMu
            hata={alanHatalari.baslangicTarihi}
          >
            <DatePicker
              id="baslangicTarihi"
              value={baslangicTarihi}
              onChange={(e) => setBaslangicTarihi(e.target.value)}
              hataMi={!!alanHatalari.baslangicTarihi}
            />
          </FormField>

          <FormField
            label="Bitiş Tarihi"
            htmlFor="bitisTarihi"
            zorunluMu
            hata={alanHatalari.bitisTarihi}
          >
            <DatePicker
              id="bitisTarihi"
              value={bitisTarihi}
              onChange={(e) => setBitisTarihi(e.target.value)}
              hataMi={!!alanHatalari.bitisTarihi}
            />
          </FormField>

          {duzenlemeModu && (
            <FormField label="Durum" htmlFor="aktifMi">
              <Select
                id="aktifMi"
                value={aktifMi ? 'aktif' : 'pasif'}
                onChange={(e) => setAktifMi(e.target.value === 'aktif')}
                options={[
                  { value: 'aktif', label: 'Aktif' },
                  { value: 'pasif', label: 'Pasif' },
                ]}
              />
            </FormField>
          )}
        </div>

        {hata && <div className="hata">{hata}</div>}

        <div className="ax-form-actions">
          <Button type="submit" variant="primary" loading={kaydediliyor}>
            Kaydet
          </Button>
          <Link to={donusYolu} className="ax-btn ax-btn--secondary">
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default YeniLisans
