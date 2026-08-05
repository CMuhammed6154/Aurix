import { useCallback, useEffect, useState } from 'react'
import Bildirim from '../components/Bildirim'
import {
  Badge,
  Button,
  Dialog,
  Dropdown,
  FormField,
  Input,
  Select,
  Table,
  type TableColumn,
} from '../components/ui'
import type { Firma } from '../models/Firma'
import type { YedekFiltre, YedekKayit } from '../models/YedekKayit'
import type { YedeklemeAyar, YedeklemeAyarKaydet } from '../models/YedeklemeAyar'
import { firmalariGetir } from '../services/FirmaServisi'
import {
  yedekAl,
  yedekAyarGuncelle,
  yedekAyarKaydet,
  yedekAyarSil,
  yedekAyarlariGetir,
  yedekIndir,
  yedekSil,
  yedekleriGetir,
} from '../services/YedeklemeServisi'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

const bosFiltre: YedekFiltre = { FirmaId: '', Durum: '' }

const DURUMLAR = [
  { value: '', label: 'Tümü' },
  { value: 'Tamamlandi', label: 'Tamamlandı' },
  { value: 'DevamEdiyor', label: 'Devam ediyor' },
  { value: 'Hata', label: 'Hata' },
  { value: 'Bekliyor', label: 'Bekliyor' },
]

const PERIYOTLAR = [
  { value: 'Gunluk', label: 'Günlük' },
  { value: 'Haftalik', label: 'Haftalık' },
  { value: 'Aylik', label: 'Aylık' },
]

const bosAyarForm: YedeklemeAyarKaydet = {
  FirmaId: null,
  AktifMi: true,
  YedeklemePeriyodu: 'Gunluk',
  CalismaSaati: '03:00',
  SaklamaGunSayisi: 30,
}

function durumEtiket(durum: string): string {
  return DURUMLAR.find((d) => d.value === durum)?.label || durum
}

function durumRozet(durum: string): 'success' | 'warning' | 'danger' | 'neutral' {
  switch (durum) {
    case 'Tamamlandi':
      return 'success'
    case 'DevamEdiyor':
    case 'Bekliyor':
      return 'warning'
    case 'Hata':
      return 'danger'
    default:
      return 'neutral'
  }
}

function boyutGoster(bayt: number): string {
  if (bayt <= 0) return '—'
  if (bayt < 1024) return `${bayt} B`
  if (bayt < 1024 * 1024) return `${(bayt / 1024).toFixed(1)} KB`
  return `${(bayt / (1024 * 1024)).toFixed(2)} MB`
}

function periyotEtiket(p: string): string {
  return PERIYOTLAR.find((x) => x.value === p)?.label || p
}

function Yedekleme() {
  const [filtre, setFiltre] = useState<YedekFiltre>(bosFiltre)
  const [kayitlar, setKayitlar] = useState<YedekKayit[]>([])
  const [ayarlar, setAyarlar] = useState<YedeklemeAyar[]>([])
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [ayarYukleniyor, setAyarYukleniyor] = useState(true)
  const [islemde, setIslemde] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [dialogAcik, setDialogAcik] = useState(false)
  const [secilenFirmaId, setSecilenFirmaId] = useState('')
  const [ayarDialogAcik, setAyarDialogAcik] = useState(false)
  const [duzenlenenAyarId, setDuzenlenenAyarId] = useState<string | null>(null)
  const [ayarForm, setAyarForm] = useState<YedeklemeAyarKaydet>(bosAyarForm)

  const yukle = useCallback(async (aktif: YedekFiltre) => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await yedekleriGetir(aktif))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Yedekler yüklenemedi.')
      setKayitlar([])
    } finally {
      setYukleniyor(false)
    }
  }, [])

  const ayarlariYukle = useCallback(async () => {
    try {
      setAyarYukleniyor(true)
      setAyarlar(await yedekAyarlariGetir())
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Yedekleme ayarları yüklenemedi.')
      setAyarlar([])
    } finally {
      setAyarYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    let iptal = false
    async function baslat() {
      try {
        const liste = await firmalariGetir()
        if (!iptal) setFirmalar(liste)
      } catch {
        /* filtre firmasız da çalışır */
      }
      if (!iptal) {
        await Promise.all([yukle(bosFiltre), ayarlariYukle()])
      }
    }
    void baslat()
    return () => {
      iptal = true
    }
  }, [yukle, ayarlariYukle])

  async function yedekBaslat() {
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      const firmaId = secilenFirmaId ? Number(secilenFirmaId) : null
      const kayit = await yedekAl(firmaId)
      setDialogAcik(false)
      setSecilenFirmaId('')
      if (kayit.Durum === 'Tamamlandi') {
        setBasari(
          kayit.FirmaId
            ? 'Firma yedeği oluşturuldu.'
            : 'Merkez veritabanı yedeği oluşturuldu.',
        )
      } else {
        setHata(kayit.HataMesaji || 'Yedek tamamlanamadı.')
      }
      await yukle(filtre)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Yedek alınamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function indir(k: YedekKayit) {
    try {
      setHata('')
      await yedekIndir(k.Id, k.DosyaAdi)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'İndirme başarısız.')
    }
  }

  async function sil(k: YedekKayit) {
    if (!window.confirm(`"${k.DosyaAdi}" yedeğini silmek istiyor musunuz?`)) return
    try {
      setHata('')
      setBasari('')
      await yedekSil(k.Id)
      setBasari('Yedek silindi.')
      await yukle(filtre)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Silme başarısız.')
    }
  }

  function ayarDialogAc(ayar?: YedeklemeAyar) {
    if (ayar) {
      setDuzenlenenAyarId(ayar.Id)
      setAyarForm({
        FirmaId: ayar.FirmaId,
        AktifMi: ayar.AktifMi,
        YedeklemePeriyodu: ayar.YedeklemePeriyodu,
        CalismaSaati: ayar.CalismaSaati,
        SaklamaGunSayisi: ayar.SaklamaGunSayisi,
      })
    } else {
      setDuzenlenenAyarId(null)
      setAyarForm(bosAyarForm)
    }
    setAyarDialogAcik(true)
  }

  async function ayarKaydet() {
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      if (duzenlenenAyarId) {
        await yedekAyarGuncelle(duzenlenenAyarId, ayarForm)
        setBasari('Otomatik yedek ayarı güncellendi.')
      } else {
        await yedekAyarKaydet(ayarForm)
        setBasari('Otomatik yedek ayarı oluşturuldu.')
      }
      setAyarDialogAcik(false)
      await ayarlariYukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Ayar kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function ayarSil(a: YedeklemeAyar) {
    if (!window.confirm(`"${a.FirmaAdi}" otomatik yedek ayarını silmek istiyor musunuz?`)) {
      return
    }
    try {
      setHata('')
      setBasari('')
      await yedekAyarSil(a.Id)
      setBasari('Otomatik yedek ayarı silindi.')
      await ayarlariYukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Ayar silinemedi.')
    }
  }

  const aktifKriterSayisi = [filtre.FirmaId, filtre.Durum].filter(
    (v) => v != null && String(v).trim() !== '',
  ).length

  const kolonlar: TableColumn<YedekKayit>[] = [
    { id: 'firma', baslik: 'Firma', hucre: (k) => k.FirmaAdi || '—' },
    {
      id: 'tarih',
      baslik: 'Yedek Tarihi',
      hucre: (k) => tarihSaatGoster(k.OlusturmaTarihi),
    },
    { id: 'boyut', baslik: 'Boyut', hucre: (k) => boyutGoster(k.DosyaBoyutu) },
    {
      id: 'tur',
      baslik: 'Tür',
      gizle: 'md',
      hucre: (k) => k.YedekTuru,
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (k) => (
        <Badge variant={durumRozet(k.Durum)}>{durumEtiket(k.Durum)}</Badge>
      ),
    },
  ]

  const ayarKolonlar: TableColumn<YedeklemeAyar>[] = [
    { id: 'firma', baslik: 'Firma', hucre: (a) => a.FirmaAdi || '—' },
    {
      id: 'periyot',
      baslik: 'Periyot',
      hucre: (a) => periyotEtiket(a.YedeklemePeriyodu),
    },
    { id: 'saat', baslik: 'Saat', hucre: (a) => a.CalismaSaati },
    {
      id: 'saklama',
      baslik: 'Saklama (gün)',
      gizle: 'md',
      hucre: (a) => a.SaklamaGunSayisi,
    },
    {
      id: 'sonraki',
      baslik: 'Sonraki çalışma',
      gizle: 'sm',
      hucre: (a) =>
        a.SonrakiCalismaTarihi ? tarihSaatGoster(a.SonrakiCalismaTarihi) : '—',
    },
    {
      id: 'aktif',
      baslik: 'Durum',
      hucre: (a) => (
        <Badge variant={a.AktifMi ? 'success' : 'neutral'}>
          {a.AktifMi ? 'Aktif' : 'Pasif'}
        </Badge>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <section className="ax-filtre-panel" aria-labelledby="yedek-filtre-baslik">
        <div className="ax-filtre-panel__header">
          <div>
            <h2 id="yedek-filtre-baslik" className="ax-filtre-panel__title">
              Arama kriterleri
            </h2>
          </div>
          {aktifKriterSayisi > 0 ? (
            <span className="ax-filtre-panel__badge">
              {aktifKriterSayisi} aktif filtre
            </span>
          ) : null}
        </div>

        <div className="ax-filtre-panel__grid">
          <FormField label="Firma" htmlFor="yedek-firma">
            <Select
              id="yedek-firma"
              value={String(filtre.FirmaId ?? '')}
              onChange={(e) =>
                setFiltre((f) => ({
                  ...f,
                  FirmaId: e.target.value ? Number(e.target.value) : '',
                }))
              }
              placeholder="Tümü"
              aranabilirMi
              options={[
                { value: '', label: 'Tümü' },
                ...firmalar.map((f) => ({
                  value: String(f.Id),
                  label: f.FirmaAdi,
                })),
              ]}
            />
          </FormField>
          <FormField label="Durum" htmlFor="yedek-durum">
            <Select
              id="yedek-durum"
              value={filtre.Durum ?? ''}
              onChange={(e) => setFiltre((f) => ({ ...f, Durum: e.target.value }))}
              options={DURUMLAR}
            />
          </FormField>
        </div>

        <div className="ax-filtre-panel__actions">
          <Button
            type="button"
            variant="secondary"
            onClick={() => {
              setFiltre(bosFiltre)
              void yukle(bosFiltre)
            }}
          >
            Temizle
          </Button>
          <Button type="button" onClick={() => void yukle(filtre)}>
            Sorgula
          </Button>
        </div>
      </section>

      <Table
        baslik="Yedek geçmişi"
        kolonlar={kolonlar}
        veriler={kayitlar}
        anahtar={(k) => k.Id}
        yukleniyorMu={yukleniyor}
        islemBaslik="İşlem"
        ustAksiyon={
          <button
            type="button"
            className="ax-btn ax-btn--primary"
            onClick={() => {
              setSecilenFirmaId('')
              setDialogAcik(true)
              void firmalariGetir()
                .then(setFirmalar)
                .catch(() => undefined)
            }}
          >
            Yedek Al
          </button>
        }
        satirAksiyon={(k) => (
          <Dropdown
            ariaLabel={`${k.DosyaAdi} işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'indir',
                label: 'İndir',
                disabledMi: k.Durum !== 'Tamamlandi',
                onClick: () => void indir(k),
              },
              { id: 'sep', label: '', ayiriciMi: true },
              {
                id: 'sil',
                label: 'Sil',
                dangerMi: true,
                onClick: () => void sil(k),
              },
            ]}
          />
        )}
        bosBaslik="Yedek kaydı yok"
        bosAciklama="Yedek Al ile merkez veya firma veritabanı yedeği oluşturun."
      />

      <div style={{ marginTop: 'var(--ax-space-5)' }}>
        <Table
          baslik="Otomatik yedekleme"
          kolonlar={ayarKolonlar}
          veriler={ayarlar}
          anahtar={(a) => a.Id}
          yukleniyorMu={ayarYukleniyor}
          islemBaslik="İşlem"
          ustAksiyon={
            <button
              type="button"
              className="ax-btn ax-btn--primary"
              onClick={() => ayarDialogAc()}
            >
              Zamanlama Ekle
            </button>
          }
          satirAksiyon={(a) => (
            <Dropdown
              ariaLabel={`${a.FirmaAdi} ayar işlemleri`}
              ikonMu
              ogeler={[
                {
                  id: 'duzenle',
                  label: 'Düzenle',
                  onClick: () => ayarDialogAc(a),
                },
                { id: 'sep', label: '', ayiriciMi: true },
                {
                  id: 'sil',
                  label: 'Sil',
                  dangerMi: true,
                  onClick: () => void ayarSil(a),
                },
              ]}
            />
          )}
          bosBaslik="Zamanlama yok"
          bosAciklama="Zamanlama Ekle ile otomatik pg_dump planı tanımlayın."
        />
      </div>

      <Dialog
        acik={dialogAcik}
        onKapat={() => !islemde && setDialogAcik(false)}
        baslik="Yedek Al"
        kaydediliyorMu={islemde}
        kaydetMetin={islemde ? 'Alınıyor…' : 'Yedek Al'}
        onKaydet={() => void yedekBaslat()}
      >
        <FormField label="Hedef" htmlFor="yedek-hedef">
          <Select
            id="yedek-hedef"
            value={secilenFirmaId}
            onChange={(e) => setSecilenFirmaId(e.target.value)}
            placeholder="Merkez veritabanı"
            aranabilirMi
            options={[
              { value: '', label: 'Merkez (aurix_merkez)' },
              ...firmalar.map((f) => ({
                value: String(f.Id),
                label: f.FirmaAdi,
              })),
            ]}
          />
        </FormField>
      </Dialog>

      <Dialog
        acik={ayarDialogAcik}
        onKapat={() => !islemde && setAyarDialogAcik(false)}
        baslik={duzenlenenAyarId ? 'Zamanlama Düzenle' : 'Zamanlama Ekle'}
        kaydediliyorMu={islemde}
        onKaydet={() => void ayarKaydet()}
      >
        <div className="ax-form-grid">
          <FormField
            label="Hedef"
            htmlFor="ayar-hedef"
            className="ax-field--full"
          >
            <Select
              id="ayar-hedef"
              value={ayarForm.FirmaId ? String(ayarForm.FirmaId) : ''}
              onChange={(e) =>
                setAyarForm((f) => ({
                  ...f,
                  FirmaId: e.target.value ? Number(e.target.value) : null,
                }))
              }
              disabled={!!duzenlenenAyarId}
              aranabilirMi
              options={[
                { value: '', label: 'Merkez (aurix_merkez)' },
                ...firmalar.map((f) => ({
                  value: String(f.Id),
                  label: f.FirmaAdi,
                })),
              ]}
            />
          </FormField>
          <FormField label="Periyot" htmlFor="ayar-periyot">
            <Select
              id="ayar-periyot"
              value={ayarForm.YedeklemePeriyodu}
              onChange={(e) =>
                setAyarForm((f) => ({ ...f, YedeklemePeriyodu: e.target.value }))
              }
              options={PERIYOTLAR}
            />
          </FormField>
          <FormField label="Çalışma saati (UTC)" htmlFor="ayar-saat">
            <Input
              id="ayar-saat"
              type="time"
              value={ayarForm.CalismaSaati}
              onChange={(e) =>
                setAyarForm((f) => ({ ...f, CalismaSaati: e.target.value }))
              }
            />
          </FormField>
          <FormField label="Saklama (gün)" htmlFor="ayar-saklama">
            <Input
              id="ayar-saklama"
              type="number"
              min={1}
              max={3650}
              value={String(ayarForm.SaklamaGunSayisi)}
              onChange={(e) =>
                setAyarForm((f) => ({
                  ...f,
                  SaklamaGunSayisi: Number(e.target.value) || 30,
                }))
              }
            />
          </FormField>
          <FormField label="Durum" htmlFor="ayar-aktif">
            <Select
              id="ayar-aktif"
              value={ayarForm.AktifMi ? '1' : '0'}
              onChange={(e) =>
                setAyarForm((f) => ({ ...f, AktifMi: e.target.value === '1' }))
              }
              options={[
                { value: '1', label: 'Aktif' },
                { value: '0', label: 'Pasif' },
              ]}
            />
          </FormField>
        </div>
      </Dialog>
    </div>
  )
}

export default Yedekleme
