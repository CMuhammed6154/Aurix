import { useCallback, useEffect, useState } from 'react'
import Bildirim from '../components/Bildirim'
import {
  Badge,
  Button,
  DatePicker,
  Dialog,
  Dropdown,
  EmptyState,
  FormField,
  Input,
  Loading,
  Select,
  Table,
  type TableColumn,
  durumRozetVaryanti,
} from '../components/ui'
import type { Firma } from '../models/Firma'
import type { HataLog, HataLogFiltre } from '../models/HataLog'
import { firmalariGetir } from '../services/FirmaServisi'
import {
  hataLogDetayGetir,
  hataLogDurumGuncelle,
  hataLoglariGetir,
} from '../services/HataLogServisi'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

const DURUMLAR = [
  { value: '', label: 'Tümü' },
  { value: 'Yeni', label: 'Yeni' },
  { value: 'Incelendi', label: 'İncelendi' },
  { value: 'Cozuldu', label: 'Çözüldü' },
  { value: 'GormezdenGelindi', label: 'Görmezden gelindi' },
]

const bosFiltre: HataLogFiltre = {
  BaslangicTarihi: '',
  BitisTarihi: '',
  FirmaId: '',
  HataKodu: '',
  Durum: '',
}

function durumEtiket(durum: string): string {
  const d = DURUMLAR.find((x) => x.value === durum)
  return d?.label || durum
}

function HataLoglari() {
  const [filtre, setFiltre] = useState<HataLogFiltre>(bosFiltre)
  const [kayitlar, setKayitlar] = useState<HataLog[]>([])
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [secili, setSecili] = useState<HataLog | null>(null)
  const [detayYukleniyor, setDetayYukleniyor] = useState(false)

  const yukle = useCallback(async (aktif: HataLogFiltre) => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await hataLoglariGetir(aktif, 300))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Hata logları yüklenemedi.')
      setKayitlar([])
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    let iptal = false
    async function baslat() {
      try {
        const firmaListe = await firmalariGetir()
        if (!iptal) setFirmalar(firmaListe)
      } catch {
        /* filtre firmasız da çalışır */
      }
      if (!iptal) await yukle(bosFiltre)
    }
    void baslat()
    return () => {
      iptal = true
    }
  }, [yukle])

  async function detayAc(id: string) {
    try {
      setDetayYukleniyor(true)
      setSecili(null)
      setHata('')
      setSecili(await hataLogDetayGetir(id))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Detay alınamadı.')
      setSecili(null)
    } finally {
      setDetayYukleniyor(false)
    }
  }

  async function durumDegistir(id: string, durum: string) {
    try {
      setHata('')
      setBasari('')
      const guncel = await hataLogDurumGuncelle(id, durum)
      setKayitlar((onceki) =>
        onceki.map((k) => (k.Id === id ? { ...k, Durum: guncel.Durum } : k)),
      )
      if (secili?.Id === id) setSecili(guncel)
      setBasari('Durum güncellendi.')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Durum güncellenemedi.')
    }
  }

  const kolonlar: TableColumn<HataLog>[] = [
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (k) => tarihSaatGoster(k.OlusturmaTarihi),
    },
    {
      id: 'kod',
      baslik: 'Hata Kodu',
      hucre: (k) => <code className="ax-hata-kod">{k.HataKodu}</code>,
    },
    {
      id: 'firma',
      baslik: 'Firma',
      gizle: 'md',
      hucre: (k) => k.FirmaAdi || (k.FirmaId != null ? `#${k.FirmaId}` : '—'),
    },
    {
      id: 'kullanici',
      baslik: 'Kullanıcı',
      gizle: 'sm',
      hucre: (k) => (k.KullaniciId != null ? String(k.KullaniciId) : '—'),
    },
    {
      id: 'mesaj',
      baslik: 'Mesaj',
      hucre: (k) => (
        <span className="ax-hata-mesaj" title={k.HataMesaji}>
          {k.HataMesaji}
        </span>
      ),
    },
    {
      id: 'durum',
      baslik: 'Durum',
      genislik: '120px',
      hucre: (k) => (
        <Badge variant={durumRozetVaryanti(k.Durum)}>{durumEtiket(k.Durum)}</Badge>
      ),
    },
  ]

  const aktifKriterSayisi = [
    filtre.BaslangicTarihi,
    filtre.BitisTarihi,
    filtre.FirmaId,
    filtre.Durum,
    filtre.HataKodu,
  ].filter((v) => v != null && String(v).trim() !== '').length

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <section className="ax-filtre-panel" aria-labelledby="hata-filtre-baslik">
        <div className="ax-filtre-panel__header">
          <div>
            <h2 id="hata-filtre-baslik" className="ax-filtre-panel__title">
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
          <FormField label="Başlangıç tarihi" htmlFor="hata-baslangic">
            <DatePicker
              id="hata-baslangic"
              value={filtre.BaslangicTarihi ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, BaslangicTarihi: e.target.value }))
              }
            />
          </FormField>
          <FormField label="Bitiş tarihi" htmlFor="hata-bitis">
            <DatePicker
              id="hata-bitis"
              value={filtre.BitisTarihi ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, BitisTarihi: e.target.value }))
              }
            />
          </FormField>
          <FormField label="Firma" htmlFor="hata-firma">
            <Select
              id="hata-firma"
              value={String(filtre.FirmaId ?? '')}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, FirmaId: e.target.value }))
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
          <FormField label="Durum" htmlFor="hata-durum">
            <Select
              id="hata-durum"
              value={filtre.Durum ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, Durum: e.target.value }))
              }
              options={DURUMLAR}
            />
          </FormField>
          <FormField label="Hata kodu" htmlFor="hata-kodu">
            <Input
              id="hata-kodu"
              type="search"
              placeholder="Örn. ERR_500"
              value={filtre.HataKodu ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, HataKodu: e.target.value }))
              }
              onKeyDown={(e) => {
                if (e.key === 'Enter') void yukle(filtre)
              }}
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
        baslik="Hata Logları"
        kolonlar={kolonlar}
        veriler={kayitlar}
        anahtar={(k) => k.Id}
        yukleniyorMu={yukleniyor}
        islemBaslik="İşlem"
        satirAksiyon={(k) => (
          <Dropdown
            ariaLabel={`${k.HataKodu} işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'detay',
                label: 'Detay',
                onClick: () => void detayAc(k.Id),
              },
              { id: 'sep', label: '', ayiriciMi: true },
              {
                id: 'incelendi',
                label: 'İncelendi Yap',
                onClick: () => void durumDegistir(k.Id, 'Incelendi'),
              },
              {
                id: 'cozuldu',
                label: 'Çözüldü Yap',
                onClick: () => void durumDegistir(k.Id, 'Cozuldu'),
              },
              {
                id: 'gormez',
                label: 'Görmezden Gel',
                dangerMi: true,
                onClick: () => void durumDegistir(k.Id, 'GormezdenGelindi'),
              },
            ]}
          />
        )}
        bosBaslik="Hata kaydı yok"
        bosAciklama="Filtreleri değiştirin veya henüz yakalanmış hata bulunmuyor."
      />

      <Dialog
        acik={secili !== null || detayYukleniyor}
        onKapat={() => {
          setSecili(null)
          setDetayYukleniyor(false)
        }}
        baslik="Hata detayı"
        boyut="lg"
        aksiyonlar={
          <Button
            variant="secondary"
            onClick={() => {
              setSecili(null)
              setDetayYukleniyor(false)
            }}
          >
            Kapat
          </Button>
        }
      >
        {detayYukleniyor && !secili ? (
          <Loading metin="Detay yükleniyor…" />
        ) : secili ? (
          <div className="ax-hata-detay">
            <div className="ax-status-list">
              <div className="ax-status-row">
                <span>Tarih</span>
                <strong>{tarihSaatGoster(secili.OlusturmaTarihi)}</strong>
              </div>
              <div className="ax-status-row">
                <span>Kod</span>
                <strong>{secili.HataKodu}</strong>
              </div>
              <div className="ax-status-row">
                <span>Durum</span>
                <Badge variant={durumRozetVaryanti(secili.Durum)}>
                  {durumEtiket(secili.Durum)}
                </Badge>
              </div>
              <div className="ax-status-row">
                <span>Firma</span>
                <strong>{secili.FirmaAdi || '—'}</strong>
              </div>
              <div className="ax-status-row">
                <span>Kullanıcı</span>
                <strong>{secili.KullaniciId ?? '—'}</strong>
              </div>
              <div className="ax-status-row">
                <span>İstek</span>
                <strong>
                  {secili.HttpMethod} {secili.RequestUrl}
                </strong>
              </div>
              <div className="ax-status-row">
                <span>IP</span>
                <strong>{secili.IpAdresi || '—'}</strong>
              </div>
            </div>
            <p className="ax-hata-detay__mesaj">{secili.HataMesaji}</p>
            {secili.StackTrace ? (
              <pre className="ax-hata-detay__stack">{secili.StackTrace}</pre>
            ) : (
              <EmptyState
                baslik="StackTrace yok"
                aciklama="Bu kayıtta yığın izi tutulmamış."
              />
            )}
          </div>
        ) : null}
      </Dialog>
    </div>
  )
}

export default HataLoglari
