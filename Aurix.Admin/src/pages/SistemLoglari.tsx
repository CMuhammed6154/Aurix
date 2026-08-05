import { useCallback, useEffect, useMemo, useState } from 'react'
import Bildirim from '../components/Bildirim'
import LogDetayModal from '../components/LogDetayModal'
import {
  Badge,
  Button,
  DatePicker,
  Dropdown,
  FormField,
  Input,
  Select,
  Table,
  type TableColumn,
} from '../components/ui'
import type { Firma } from '../models/Firma'
import type { SistemLog, SistemLogFiltre } from '../models/SistemLog'
import { firmalariGetir } from '../services/FirmaServisi'
import { sistemLoglariGetir } from '../services/LogService'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

const MODULLER = [
  'Kimlik',
  'Firma',
  'Lisans',
  'LisansPaketi',
  'Sube',
  'SistemYoneticisi',
  'Guncelleme',
  'Ayar',
  'Sistem',
  'Yedekleme',
]

const bosFiltre: SistemLogFiltre = {
  BaslangicTarihi: '',
  BitisTarihi: '',
  FirmaId: '',
  Modul: '',
  KullaniciAdi: '',
  BasariliMi: '',
}

const SONUC_SECENEKLERI = [
  { value: '', label: 'Tümü' },
  { value: 'true', label: 'Başarılı' },
  { value: 'false', label: 'Başarısız' },
]

function SistemLoglari() {
  const [filtre, setFiltre] = useState<SistemLogFiltre>(bosFiltre)
  const [kayitlar, setKayitlar] = useState<SistemLog[]>([])
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [secili, setSecili] = useState<SistemLog | null>(null)

  const moduller = useMemo(() => {
    const set = new Set(MODULLER)
    kayitlar.forEach((k) => {
      if (k.Modul) set.add(k.Modul)
    })
    return Array.from(set).sort((a, b) => a.localeCompare(b, 'tr'))
  }, [kayitlar])

  const yukle = useCallback(async (aktifFiltre: SistemLogFiltre) => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await sistemLoglariGetir(aktifFiltre, 300))
    } catch {
      setHata('Sistem logları yüklenemedi.')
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

  const aktifKriterSayisi = [
    filtre.BaslangicTarihi,
    filtre.BitisTarihi,
    filtre.FirmaId,
    filtre.Modul,
    filtre.KullaniciAdi,
    filtre.BasariliMi,
  ].filter((v) => v != null && String(v).trim() !== '').length

  const kolonlar: TableColumn<SistemLog>[] = [
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (k) => tarihSaatGoster(k.OlusturmaTarihi),
    },
    {
      id: 'kullanici',
      baslik: 'Kullanıcı',
      hucre: (k) => k.KullaniciAdi || '—',
    },
    {
      id: 'firma',
      baslik: 'Firma',
      gizle: 'md',
      hucre: (k) => k.FirmaAdi || '—',
    },
    {
      id: 'modul',
      baslik: 'Modül',
      hucre: (k) => k.Modul || '—',
    },
    {
      id: 'islem',
      baslik: 'İşlem',
      hucre: (k) => k.Islem,
    },
    {
      id: 'basari',
      baslik: 'Sonuç',
      hucre: (k) => (
        <Badge variant={k.BasariliMi ? 'success' : 'danger'}>
          {k.BasariliMi ? 'Başarılı' : 'Başarısız'}
        </Badge>
      ),
    },
    {
      id: 'ip',
      baslik: 'IP',
      gizle: 'sm',
      hucre: (k) => k.IpAdresi || '—',
    },
  ]

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />

      <section className="ax-filtre-panel" aria-labelledby="log-filtre-baslik">
        <div className="ax-filtre-panel__header">
          <div>
            <h2 id="log-filtre-baslik" className="ax-filtre-panel__title">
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
          <FormField label="Başlangıç tarihi" htmlFor="log-baslangic">
            <DatePicker
              id="log-baslangic"
              value={filtre.BaslangicTarihi ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, BaslangicTarihi: e.target.value }))
              }
            />
          </FormField>
          <FormField label="Bitiş tarihi" htmlFor="log-bitis">
            <DatePicker
              id="log-bitis"
              value={filtre.BitisTarihi ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, BitisTarihi: e.target.value }))
              }
            />
          </FormField>
          <FormField label="Firma" htmlFor="log-firma">
            <Select
              id="log-firma"
              value={
                filtre.FirmaId === undefined || filtre.FirmaId === ''
                  ? ''
                  : String(filtre.FirmaId)
              }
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
          <FormField label="Modül" htmlFor="log-modul">
            <Select
              id="log-modul"
              value={filtre.Modul ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, Modul: e.target.value }))
              }
              options={[
                { value: '', label: 'Tümü' },
                ...moduller.map((m) => ({ value: m, label: m })),
              ]}
            />
          </FormField>
          <FormField label="Kullanıcı" htmlFor="log-kullanici">
            <Input
              id="log-kullanici"
              type="search"
              placeholder="Ad soyad"
              value={filtre.KullaniciAdi ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({ ...f, KullaniciAdi: e.target.value }))
              }
              onKeyDown={(e) => {
                if (e.key === 'Enter') void yukle(filtre)
              }}
            />
          </FormField>
          <FormField label="Sonuç" htmlFor="log-sonuc">
            <Select
              id="log-sonuc"
              value={filtre.BasariliMi ?? ''}
              onChange={(e) =>
                setFiltre((f) => ({
                  ...f,
                  BasariliMi: e.target.value as '' | 'true' | 'false',
                }))
              }
              options={SONUC_SECENEKLERI}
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
        baslik="Sistem Logları"
        kolonlar={kolonlar}
        veriler={kayitlar}
        anahtar={(k) => k.Id}
        yukleniyorMu={yukleniyor}
        islemBaslik="İşlem"
        satirAksiyon={(k) => (
          <Dropdown
            ariaLabel={`${k.Islem} log işlemleri`}
            ikonMu
            ogeler={[
              {
                id: 'detay',
                label: 'Detay',
                onClick: () => setSecili(k),
              },
            ]}
          />
        )}
        bosBaslik="Log kaydı yok"
        bosAciklama="Filtreleri değiştirin veya henüz kayıt bulunmuyor."
      />

      <LogDetayModal log={secili} onKapat={() => setSecili(null)} />
    </div>
  )
}

export default SistemLoglari
