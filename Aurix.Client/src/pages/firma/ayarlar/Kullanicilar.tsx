import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import KullaniciForm from '../../../components/KullaniciForm'
import {
  Avatar,
  Badge,
  Button,
  EmptyState,
  FormField,
  Input,
  Loading,
  Select,
  StatCard,
  Table,
  type TableColumn,
} from '../../../components/ui'
import type {
  FirmaKullanici,
  FirmaOturumSube,
  FirmaRol,
} from '../../../models/FirmaAyarlar'
import {
  firmaSubeleriniGetir,
  kullaniciGuncelle,
  kullaniciOlustur,
  kullaniciPasifYap,
  kullaniciSifreDegistir,
  kullanicilariGetir,
} from '../../../services/KullaniciService'
import { rolleriGetir } from '../../../services/RolService'
import { sinifBirlestir } from '../../../utils/sinifBirlestir'

type DurumFiltresi = 'tumu' | 'aktif' | 'pasif'

function KullanicilarSayfasi() {
  const [liste, setListe] = useState<FirmaKullanici[]>([])
  const [roller, setRoller] = useState<FirmaRol[]>([])
  const [subeler, setSubeler] = useState<FirmaOturumSube[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenen, setDuzenlenen] = useState<FirmaKullanici | null>(null)
  const [sifreKullanici, setSifreKullanici] = useState<FirmaKullanici | null>(null)
  const [yeniSifre, setYeniSifre] = useState('')
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [arama, setArama] = useState('')
  const [durumFiltresi, setDurumFiltresi] = useState<DurumFiltresi>('tumu')

  const [adSoyad, setAdSoyad] = useState('')
  const [email, setEmail] = useState('')
  const [sifre, setSifre] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [rolIdleri, setRolIdleri] = useState<number[]>([])
  const [subeIdleri, setSubeIdleri] = useState<number[]>([])

  async function yukle() {
    setYukleniyor(true)
    setHata('')
    try {
      const [kullanicilar, rolListesi, subeListesi] = await Promise.all([
        kullanicilariGetir(),
        rolleriGetir(),
        firmaSubeleriniGetir(),
      ])
      setListe(kullanicilar)
      setRoller(rolListesi)
      setSubeler(subeListesi)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Veriler yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  useEffect(() => {
    void yukle()
  }, [])

  function formuSifirla() {
    setFormAcik(false)
    setDuzenlenen(null)
    setAdSoyad('')
    setEmail('')
    setSifre('')
    setAktifMi(true)
    setRolIdleri([])
    setSubeIdleri([])
  }

  function yeniAc() {
    setSifreKullanici(null)
    formuSifirla()
    setFormAcik(true)
    setBasari('')
    setHata('')
  }

  function duzenleAc(k: FirmaKullanici) {
    setSifreKullanici(null)
    setDuzenlenen(k)
    setFormAcik(true)
    setAdSoyad(k.AdSoyad)
    setEmail(k.Email)
    setSifre('')
    setAktifMi(k.AktifMi)
    setRolIdleri([...k.RolIdleri])
    setSubeIdleri(k.Subeler.map((s) => s.SubeId))
    setBasari('')
    setHata('')
  }

  function toggleId(listeId: number[], id: number, setFn: (v: number[]) => void) {
    setFn(listeId.includes(id) ? listeId.filter((x) => x !== id) : [...listeId, id])
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')
    setBasari('')
    try {
      if (duzenlenen) {
        await kullaniciGuncelle(duzenlenen.Id, {
          AdSoyad: adSoyad,
          Email: email,
          RolIdleri: rolIdleri,
          SubeIdleri: subeIdleri,
          AktifMi: aktifMi,
        })
        setBasari('Kullanıcı güncellendi.')
      } else {
        await kullaniciOlustur({
          AdSoyad: adSoyad,
          Email: email,
          Sifre: sifre,
          RolIdleri: rolIdleri,
          SubeIdleri: subeIdleri,
          AktifMi: aktifMi,
        })
        setBasari('Kullanıcı oluşturuldu.')
      }
      formuSifirla()
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function pasifYap(id: number) {
    try {
      setHata('')
      await kullaniciPasifYap(id)
      setBasari('Kullanıcı pasif yapıldı.')
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Pasif yapılamadı.')
    }
  }

  async function sifreKaydet(e: FormEvent) {
    e.preventDefault()
    if (!sifreKullanici) return
    try {
      setKaydediliyor(true)
      setHata('')
      await kullaniciSifreDegistir(sifreKullanici.Id, yeniSifre)
      setBasari('Şifre güncellendi.')
      setSifreKullanici(null)
      setYeniSifre('')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şifre değiştirilemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  const aktifSayisi = liste.filter((k) => k.AktifMi).length
  const pasifSayisi = liste.length - aktifSayisi

  const filtrelenmis = useMemo(() => {
    const metin = arama.trim().toLowerCase()
    return liste.filter((k) => {
      const aramaUyuyor =
        metin === '' ||
        k.AdSoyad.toLowerCase().includes(metin) ||
        k.Email.toLowerCase().includes(metin) ||
        k.Roller.some((r) => r.toLowerCase().includes(metin)) ||
        k.Subeler.some((s) => s.SubeAdi.toLowerCase().includes(metin))

      const durumUyuyor =
        durumFiltresi === 'tumu' ||
        (durumFiltresi === 'aktif' && k.AktifMi) ||
        (durumFiltresi === 'pasif' && !k.AktifMi)

      return aramaUyuyor && durumUyuyor
    })
  }, [liste, arama, durumFiltresi])

  const kolonlar: TableColumn<FirmaKullanici>[] = [
    {
      id: 'kullanici',
      baslik: 'Kullanıcı',
      hucre: (k) => (
        <div className="ax-kullanici-hucre">
          <Avatar ad={k.AdSoyad} size="sm" />
          <div className="ax-kullanici-hucre__metin">
            <div className="ax-kullanici-hucre__ad">{k.AdSoyad}</div>
            <div className="ax-kullanici-hucre__email">{k.Email}</div>
          </div>
        </div>
      ),
    },
    {
      id: 'rol',
      baslik: 'Rol',
      hucre: (k) =>
        k.Roller.length > 0 ? (
          <div className="ax-badge-grup">
            {k.Roller.map((rol) => (
              <Badge key={rol} variant="neutral">
                {rol}
              </Badge>
            ))}
          </div>
        ) : (
          <span className="ax-text-muted">Atanmadı</span>
        ),
    },
    {
      id: 'sube',
      baslik: 'Şube',
      gizle: 'sm',
      hucre: (k) =>
        k.Subeler.length > 0 ? (
          <span className="ax-kullanici-sube">
            {k.Subeler.map((s) => s.SubeAdi).join(', ')}
          </span>
        ) : (
          <span className="ax-text-muted">Atanmadı</span>
        ),
    },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (k) => (
        <span
          className={sinifBirlestir(
            'ax-durum-nokta',
            k.AktifMi ? 'ax-durum-nokta--aktif' : 'ax-durum-nokta--pasif',
          )}
        >
          {k.AktifMi ? 'Aktif' : 'Pasif'}
        </span>
      ),
    },
    {
      id: 'islem',
      baslik: 'İşlemler',
      hizala: 'right',
      hucre: (k) => (
        <div className="ax-table__actions ax-islem-yan">
          <button
            type="button"
            className="ax-islem-link"
            onClick={() => duzenleAc(k)}
          >
            Düzenle
          </button>
          <button
            type="button"
            className="ax-islem-link"
            onClick={() => {
              setFormAcik(false)
              setSifreKullanici(k)
              setYeniSifre('')
              setHata('')
            }}
          >
            Şifre
          </button>
          <button
            type="button"
            className="ax-islem-link ax-islem-link--tehlike"
            disabled={!k.AktifMi}
            onClick={() => void pasifYap(k.Id)}
          >
            Pasif
          </button>
        </div>
      ),
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Kullanıcılar</h1>
          <p>Firma personelini, rollerini ve şube erişimlerini yönetin.</p>
        </div>
        <Button variant="primary" onClick={yeniAc}>
          Yeni Kullanıcı
        </Button>
      </div>

      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      <section className="ax-stat-grid ax-stat-grid--3">
        <StatCard
          baslik="Toplam Kullanıcı"
          deger={liste.length}
          aciklama="Kayıtlı tüm hesaplar"
          ikon="◇"
        />
        <StatCard
          baslik="Aktif"
          deger={aktifSayisi}
          aciklama="Giriş yapabilir"
          ikon="●"
          trend={<span className="ax-stat-card__trend--up">Canlı hesaplar</span>}
        />
        <StatCard
          baslik="Pasif"
          deger={pasifSayisi}
          aciklama="Erişimi kapalı"
          ikon="○"
        />
      </section>

      {formAcik && (
        <KullaniciForm
          baslik={duzenlenen ? 'Kullanıcı Düzenle' : 'Yeni Kullanıcı'}
          adSoyad={adSoyad}
          email={email}
          sifre={sifre}
          sifreGoster={!duzenlenen}
          aktifMi={aktifMi}
          rolIdleri={rolIdleri}
          subeIdleri={subeIdleri}
          roller={roller}
          subeler={subeler}
          kaydediliyor={kaydediliyor}
          onAdSoyad={setAdSoyad}
          onEmail={setEmail}
          onSifre={setSifre}
          onAktifMi={setAktifMi}
          onRolToggle={(id) => toggleId(rolIdleri, id, setRolIdleri)}
          onSubeToggle={(id) => toggleId(subeIdleri, id, setSubeIdleri)}
          onSubmit={(e) => void kaydet(e)}
          onIptal={formuSifirla}
        />
      )}

      {sifreKullanici && (
        <form className="ax-form-card" onSubmit={(e) => void sifreKaydet(e)}>
          <h3 className="ax-form-card__title">
            Şifre Değiştir — {sifreKullanici.AdSoyad}
          </h3>
          <p className="ax-text-muted">
            Yeni şifre en az 8 karakter olmalı; büyük harf, küçük harf ve rakam içermelidir.
          </p>
          <FormField label="Yeni Şifre" htmlFor="yeniSifre" zorunluMu>
            <Input
              id="yeniSifre"
              type="password"
              value={yeniSifre}
              onChange={(e) => setYeniSifre(e.target.value)}
              required
              minLength={8}
              autoComplete="new-password"
            />
          </FormField>
          <div className="ax-form-actions">
            <Button type="submit" variant="primary" loading={kaydediliyor}>
              Kaydet
            </Button>
            <Button
              type="button"
              variant="secondary"
              onClick={() => {
                setSifreKullanici(null)
                setYeniSifre('')
              }}
            >
              İptal
            </Button>
          </div>
        </form>
      )}

      {yukleniyor ? (
        <Loading blokMu metin="Kullanıcılar yükleniyor…" />
      ) : liste.length === 0 ? (
        <EmptyState
          baslik="Henüz kullanıcı yok"
          aciklama="İlk kullanıcıyı ekleyerek firma panel erişimini tanımlayın."
          aksiyon={
            <Button variant="primary" onClick={yeniAc}>
              Yeni Kullanıcı
            </Button>
          }
        />
      ) : (
        <Table
          baslik="Kullanıcı Listesi"
          kolonlar={kolonlar}
          veriler={filtrelenmis}
          anahtar={(k) => k.Id}
          bosBaslik="Sonuç bulunamadı"
          bosAciklama="Arama veya durum filtresini değiştirin."
          filtreAlani={
            <div className="ax-filtre-satir">
              <Input
                type="search"
                placeholder="Ad, e-posta, rol veya şube ara…"
                value={arama}
                onChange={(e) => setArama(e.target.value)}
                aria-label="Kullanıcı ara"
              />
              <Select
                value={durumFiltresi}
                onChange={(e) => setDurumFiltresi(e.target.value as DurumFiltresi)}
                aria-label="Durum filtresi"
                options={[
                  { value: 'tumu', label: 'Tüm durumlar' },
                  { value: 'aktif', label: 'Aktif' },
                  { value: 'pasif', label: 'Pasif' },
                ]}
              />
            </div>
          }
        />
      )}
    </div>
  )
}

export default KullanicilarSayfasi
