import { type FormEvent, useMemo, useState } from 'react'
import {
  Badge,
  Button,
  ConfirmDialog,
  DatePicker,
  Dialog,
  Dropdown,
  FormField,
  Input,
  Loading,
  Select,
  Table,
  useToast,
  type SelectOption,
  type TableColumn,
} from '../../../components/ui'
import {
  KUR_KOD_ONERILEN,
  KUR_PARA_ONERILEN,
  KUR_TURLERI,
  kurKaynakEtiket,
  kurTuruEtiket,
  type KurListe,
} from '../../../models/Kur'
import { useAuth } from '../../../auth/AuthContext'
import {
  kurKaydet,
  kurRevizeEt,
  kurSil,
  useGuncelKurlar,
  useKurGecmisi,
} from '../../../hooks/useKurlar'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'
import './kur-canli.css'

const KOD_ADLARI: Record<string, string> = {
  USD: 'Amerikan Doları',
  EUR: 'Euro',
  GBP: 'İngiliz Sterlini',
  HAS: 'Has Altın',
  A24: '24 Ayar Altın',
  A22: '22 Ayar Altın',
  A18: '18 Ayar Altın',
  A14: '14 Ayar Altın',
}

function bugun(): string {
  return new Date().toISOString().slice(0, 10)
}

function para(n: number) {
  return n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 6 })
}

function sayiOku(raw: string): number {
  return Number(String(raw).trim().replace(',', '.'))
}

const BOS_FORM = {
  KurTuru: 'Doviz',
  Kod: 'USD',
  Ad: 'Amerikan Doları',
  Alis: '',
  Satis: '',
  ParaBirimi: 'TRY',
  Tarih: bugun(),
}

function KurYonetimSayfa() {
  const toast = useToast()
  const { oturum, yetkiKontrol } = useAuth()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)
  const ekleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Kur.Ekle)
  const guncelleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Kur.Guncelle)
  const gecmisGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Kur.GecmisGoruntule) ||
    yetkiKontrol(YetkiKodlari.Kur.Goruntule)

  const [gorunum, setGorunum] = useState<'kurlar' | 'gecmis'>('kurlar')
  const [turFiltre, setTurFiltre] = useState('')
  const [arama, setArama] = useState('')
  const guncel = useGuncelKurlar(turFiltre || undefined)
  const gecmis = useKurGecmisi()

  const [secili, setSecili] = useState<Set<number>>(new Set())
  const [yeniAcik, setYeniAcik] = useState(false)
  const [form, setForm] = useState(BOS_FORM)
  const [revizyon, setRevizyon] = useState<KurListe | null>(null)
  const [revAlis, setRevAlis] = useState('')
  const [revSatis, setRevSatis] = useState('')
  const [silinecek, setSilinecek] = useState<KurListe[] | null>(null)
  const [islemde, setIslemde] = useState(false)

  const turSecenekleri: SelectOption[] = [
    { value: '', label: 'Tümü' },
    ...KUR_TURLERI.map((t) => ({ value: t.deger, label: t.etiket })),
  ]
  const formTur: SelectOption[] = KUR_TURLERI.map((t) => ({ value: t.deger, label: t.etiket }))
  const paraSecenekleri: SelectOption[] = KUR_PARA_ONERILEN.map((p) => ({ value: p, label: p }))

  const gorunenListe = useMemo(() => {
    const q = arama.trim().toLocaleLowerCase('tr-TR')
    if (!q) return guncel.liste
    return guncel.liste.filter(
      (r) =>
        r.Kod.toLocaleLowerCase('tr-TR').includes(q) || r.Ad.toLocaleLowerCase('tr-TR').includes(q),
    )
  }, [guncel.liste, arama])

  const hepsiSecili =
    gorunenListe.length > 0 && gorunenListe.every((r) => secili.has(r.Id))

  function secimDegistir(id: number) {
    setSecili((onceki) => {
      const yeni = new Set(onceki)
      if (yeni.has(id)) yeni.delete(id)
      else yeni.add(id)
      return yeni
    })
  }

  function tumunuSec() {
    setSecili(hepsiSecili ? new Set() : new Set(gorunenListe.map((r) => r.Id)))
  }

  async function tumunuYenile() {
    await guncel.yenile()
    if (gecmisGoster) await gecmis.yenile()
  }

  function yeniAc() {
    setForm({ ...BOS_FORM, Tarih: bugun() })
    setYeniAcik(true)
  }

  function turSec(tur: string) {
    const kod = tur === 'Altin' ? KUR_KOD_ONERILEN.Altin[0] : KUR_KOD_ONERILEN.Doviz[0]
    setForm((f) => ({
      ...f,
      KurTuru: tur,
      Kod: kod,
      Ad: KOD_ADLARI[kod] ?? '',
      ParaBirimi: 'TRY',
    }))
  }

  function kodSec(kod: string) {
    setForm((f) => ({ ...f, Kod: kod, Ad: KOD_ADLARI[kod] ?? f.Ad }))
  }

  async function kaydet(e?: FormEvent) {
    e?.preventDefault()
    if (islemde) return
    const alis = sayiOku(form.Alis)
    const satis = sayiOku(form.Satis)
    if (!form.Kod.trim() || !form.Ad.trim() || Number.isNaN(alis) || Number.isNaN(satis)) {
      toast.hata('Kod, ad, alış ve satış zorunludur.')
      return
    }
    setIslemde(true)
    try {
      await kurKaydet({
        KurTuru: form.KurTuru,
        Kod: form.Kod.trim().toUpperCase(),
        Ad: form.Ad.trim(),
        Alis: alis,
        Satis: satis,
        ParaBirimi: form.ParaBirimi,
        Tarih: form.Tarih,
        Kaynak: 'Manuel',
      })
      toast.basari('Kur eklendi.')
      setYeniAcik(false)
      await tumunuYenile()
    } catch (err) {
      toast.hata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  function revizyonAc(r: KurListe) {
    setRevizyon(r)
    setRevAlis(String(r.Alis))
    setRevSatis(String(r.Satis))
  }

  async function revizyonKaydet() {
    if (!revizyon || islemde) return
    const alis = sayiOku(revAlis)
    const satis = sayiOku(revSatis)
    if (Number.isNaN(alis) || Number.isNaN(satis)) {
      toast.hata('Alış ve satış geçerli olmalıdır.')
      return
    }
    setIslemde(true)
    try {
      await kurRevizeEt(revizyon.Id, { Alis: alis, Satis: satis, Tarih: bugun(), Kaynak: 'Manuel' })
      toast.basari('Kur güncellendi.')
      setRevizyon(null)
      await tumunuYenile()
    } catch (err) {
      toast.hata(err instanceof Error ? err.message : 'Güncelleme başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  async function silOnayla() {
    if (!silinecek || islemde) return
    setIslemde(true)
    let basarili = 0
    let hata = ''
    for (const r of silinecek) {
      try {
        await kurSil(r.Id)
        basarili += 1
      } catch (err) {
        hata = err instanceof Error ? err.message : 'Silme başarısız.'
      }
    }
    setIslemde(false)
    setSilinecek(null)
    setSecili(new Set())
    if (basarili > 0) toast.basari(`${basarili} kur silindi.`)
    if (hata) toast.hata(hata)
    await tumunuYenile()
  }

  const kolonlar: TableColumn<KurListe>[] = [
    {
      id: 'sec',
      baslik: '',
      genislik: '44px',
      hucre: (r) => (
        <input
          type="checkbox"
          aria-label={`${r.Kod} seç`}
          checked={secili.has(r.Id)}
          onChange={() => secimDegistir(r.Id)}
        />
      ),
    },
    {
      id: 'kod',
      baslik: 'Kur',
      hucre: (r) => (
        <div className="ax-kur-yon-ad">
          <strong>{r.Kod}</strong>
          <span>{r.Ad}</span>
        </div>
      ),
    },
    {
      id: 'tur',
      baslik: 'Tür',
      hucre: (r) => (
        <Badge variant={r.KurTuru === 'Altin' ? 'gold' : 'info'}>{kurTuruEtiket(r.KurTuru)}</Badge>
      ),
    },
    { id: 'alis', baslik: 'Alış', hizala: 'right', hucre: (r) => para(r.Alis) },
    { id: 'satis', baslik: 'Satış', hizala: 'right', hucre: (r) => para(r.Satis) },
    { id: 'pb', baslik: 'PB', hucre: (r) => r.ParaBirimi },
    { id: 'kaynak', baslik: 'Kaynak', hucre: (r) => kurKaynakEtiket(r.Kaynak) },
    {
      id: 'zaman',
      baslik: 'Güncelleme',
      gizle: 'md',
      hucre: (r) => new Date(r.OlusturmaTarihi).toLocaleString('tr-TR'),
    },
  ]

  const gecmisKolonlar: TableColumn<KurListe>[] = [
    {
      id: 'tarih',
      baslik: 'Tarih',
      hucre: (r) => new Date(r.Tarih).toLocaleDateString('tr-TR'),
    },
    { id: 'kod', baslik: 'Kod', hucre: (r) => r.Kod },
    { id: 'alis', baslik: 'Alış', hizala: 'right', hucre: (r) => para(r.Alis) },
    { id: 'satis', baslik: 'Satış', hizala: 'right', hucre: (r) => para(r.Satis) },
    { id: 'kaynak', baslik: 'Kaynak', hucre: (r) => kurKaynakEtiket(r.Kaynak) },
    {
      id: 'durum',
      baslik: 'Durum',
      hucre: (r) =>
        r.AktifMi ? <Badge variant="success">Aktif</Badge> : <Badge variant="neutral">Pasif</Badge>,
    },
    { id: 'kullanici', baslik: 'Kullanıcı', hucre: (r) => r.OlusturanKullaniciAd || '—' },
  ]

  const aktifFiltre =
    (gecmis.kurTuru ? 1 : 0) +
    (gecmis.kod ? 1 : 0) +
    (gecmis.baslangicTarihi ? 1 : 0) +
    (gecmis.bitisTarihi ? 1 : 0)

  const seciliListe = guncel.liste.filter((r) => secili.has(r.Id))
  const kodOnerileri =
    form.KurTuru === 'Altin' ? KUR_KOD_ONERILEN.Altin : KUR_KOD_ONERILEN.Doviz

  return (
    <div className="ax-page ax-kur-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Kur Yönetimi</h1>
          <p>Firmanın işlemlerde kullandığı altın ve döviz kurlarını görün, ekleyin, güncelleyin veya silin.</p>
        </div>
        {ekleGoster ? (
          <Button variant="primary" onClick={yeniAc}>
            + Yeni kur ekle
          </Button>
        ) : null}
      </div>

      {gecmisGoster ? (
        <div className="ax-tabs ax-tabs--gömülü" role="tablist" aria-label="Kur görünümü">
          <button
            type="button"
            role="tab"
            aria-selected={gorunum === 'kurlar'}
            className={`ax-tabs__btn${gorunum === 'kurlar' ? ' ax-tabs__btn--active' : ''}`}
            onClick={() => setGorunum('kurlar')}
          >
            Kurlar
          </button>
          <button
            type="button"
            role="tab"
            aria-selected={gorunum === 'gecmis'}
            className={`ax-tabs__btn${gorunum === 'gecmis' ? ' ax-tabs__btn--active' : ''}`}
            onClick={() => setGorunum('gecmis')}
          >
            Geçmiş
          </button>
        </div>
      ) : null}

      {gorunum === 'kurlar' ? (
        <>
          <div className="ax-kur-arac">
            <div className="ax-kur-arac__filtreler">
              <Input
                aria-label="Kur ara"
                placeholder="Kod veya ad ara…"
                value={arama}
                onChange={(e) => setArama(e.target.value)}
              />
              <Select
                aria-label="Kur türü"
                options={turSecenekleri}
                value={turFiltre}
                onChange={(e) => {
                  setTurFiltre(e.target.value)
                  setSecili(new Set())
                }}
              />
            </div>
            <div className="ax-kur-arac__secim">
              <label className="ax-kur-arac__hepsi">
                <input type="checkbox" checked={hepsiSecili} onChange={tumunuSec} />
                Tümünü seç
              </label>
              {guncelleGoster ? (
                <Button
                  variant="danger"
                  size="sm"
                  disabled={seciliListe.length === 0}
                  onClick={() => setSilinecek(seciliListe)}
                >
                  Seçilenleri sil{seciliListe.length > 0 ? ` (${seciliListe.length})` : ''}
                </Button>
              ) : null}
            </div>
          </div>

          {guncel.hata ? <div className="hata">{guncel.hata}</div> : null}
          {guncel.yukleniyor ? (
            <Loading metin="Kurlar yükleniyor…" />
          ) : (
            <Table
              kolonlar={kolonlar}
              veriler={gorunenListe}
              anahtar={(r) => r.Id}
              sayfaBoyutu={Math.max(gorunenListe.length, 10)}
              bosBaslik="Kayıtlı kur yok"
              bosAciklama={
                ekleGoster
                  ? '“Yeni kur ekle” ile ilk kurunuzu tanımlayın.'
                  : 'Henüz tanımlı kur bulunmuyor.'
              }
              satirAksiyon={
                guncelleGoster
                  ? (r) => (
                      <Dropdown
                        ikonMu
                        ariaLabel={`${r.Kod} işlemleri`}
                        ogeler={[
                          { id: 'rev', label: 'Fiyatı güncelle', onClick: () => revizyonAc(r) },
                          { id: 'ay', label: '', ayiriciMi: true },
                          {
                            id: 'sil',
                            label: 'Sil',
                            dangerMi: true,
                            onClick: () => setSilinecek([r]),
                          },
                        ]}
                      />
                    )
                  : undefined
              }
            />
          )}
        </>
      ) : (
        <>
          <div className="ax-filtre-panel">
            <div className="ax-filtre-panel__baslik">
              <h2>Arama kriterleri</h2>
              {aktifFiltre > 0 ? (
                <span className="ax-filtre-panel__badge">{aktifFiltre} aktif filtre</span>
              ) : null}
            </div>
            <div className="ax-form-grid">
              <FormField label="Kur türü" htmlFor="gecTur">
                <Select
                  id="gecTur"
                  options={turSecenekleri}
                  value={gecmis.kurTuru}
                  onChange={(e) => {
                    gecmis.setKurTuru(e.target.value)
                    gecmis.setSayfa(1)
                  }}
                />
              </FormField>
              <FormField label="Kod" htmlFor="gecKod">
                <Input
                  id="gecKod"
                  value={gecmis.kod}
                  onChange={(e) => gecmis.setKod(e.target.value.toUpperCase())}
                  placeholder="USD, A22…"
                />
              </FormField>
              <FormField label="Başlangıç" htmlFor="gecBas">
                <DatePicker
                  id="gecBas"
                  value={gecmis.baslangicTarihi}
                  onChange={(e) => gecmis.setBaslangicTarihi(e.target.value)}
                />
              </FormField>
              <FormField label="Bitiş" htmlFor="gecBit">
                <DatePicker
                  id="gecBit"
                  value={gecmis.bitisTarihi}
                  onChange={(e) => gecmis.setBitisTarihi(e.target.value)}
                />
              </FormField>
            </div>
            <div className="ax-filtre-panel__aksiyonlar">
              <Button variant="secondary" onClick={() => gecmis.temizle()}>
                Temizle
              </Button>
              <Button variant="primary" onClick={() => void gecmis.yenile()}>
                Sorgula
              </Button>
            </div>
          </div>
          {gecmis.hata ? <div className="hata">{gecmis.hata}</div> : null}
          {gecmis.yukleniyor ? (
            <Loading metin="Geçmiş yükleniyor…" />
          ) : (
            <Table
              baslik="Kur geçmişi"
              kolonlar={gecmisKolonlar}
              veriler={gecmis.liste}
              anahtar={(r) => r.Id}
              sayfa={gecmis.sayfa}
              sayfaBoyutu={20}
              toplamKayit={gecmis.toplamKayit}
              onSayfaDegisti={gecmis.setSayfa}
            />
          )}
        </>
      )}

      <Dialog
        acik={yeniAcik}
        onKapat={() => setYeniAcik(false)}
        baslik="Yeni kur ekle"
        boyut="lg"
        onKaydet={() => void kaydet()}
        kaydetMetin="Kur ekle"
        kaydediliyorMu={islemde}
      >
        <form onSubmit={(e) => void kaydet(e)} noValidate>
          <div className="ax-form-grid">
            <FormField label="Kur türü" htmlFor="kurTur" zorunluMu>
              <Select
                id="kurTur"
                options={formTur}
                value={form.KurTuru}
                onChange={(e) => turSec(e.target.value)}
              />
            </FormField>
            <FormField label="Kod" htmlFor="kurKod" zorunluMu aciklama="Hızlı seçim için aşağıdaki kodlara tıklayın">
              <Input
                id="kurKod"
                value={form.Kod}
                onChange={(e) => setForm({ ...form, Kod: e.target.value.toUpperCase() })}
              />
            </FormField>
            <div className="ax-field--full ax-kur-kod-chips" role="group" aria-label="Hızlı kod seçimi">
              {kodOnerileri.map((k) => (
                <button
                  key={k}
                  type="button"
                  className={`ax-kur-kod-chip${form.Kod === k ? ' ax-kur-kod-chip--aktif' : ''}`}
                  onClick={() => kodSec(k)}
                >
                  {k}
                </button>
              ))}
            </div>
            <FormField label="Ad" htmlFor="kurAd" zorunluMu>
              <Input
                id="kurAd"
                value={form.Ad}
                onChange={(e) => setForm({ ...form, Ad: e.target.value })}
              />
            </FormField>
            <FormField label="Para birimi" htmlFor="kurPb" zorunluMu>
              <Select
                id="kurPb"
                options={paraSecenekleri}
                value={form.ParaBirimi}
                onChange={(e) => setForm({ ...form, ParaBirimi: e.target.value })}
              />
            </FormField>
            <FormField label="Alış" htmlFor="kurAlis" zorunluMu>
              <Input
                id="kurAlis"
                inputMode="decimal"
                value={form.Alis}
                onChange={(e) => setForm({ ...form, Alis: e.target.value })}
              />
            </FormField>
            <FormField label="Satış" htmlFor="kurSatis" zorunluMu>
              <Input
                id="kurSatis"
                inputMode="decimal"
                value={form.Satis}
                onChange={(e) => setForm({ ...form, Satis: e.target.value })}
              />
            </FormField>
            <FormField label="Geçerlilik tarihi" htmlFor="kurTarih" zorunluMu>
              <DatePicker
                id="kurTarih"
                value={form.Tarih}
                onChange={(e) => setForm({ ...form, Tarih: e.target.value })}
              />
            </FormField>
          </div>
        </form>
      </Dialog>

      <Dialog
        acik={revizyon != null}
        onKapat={() => setRevizyon(null)}
        baslik={revizyon ? `${revizyon.Kod} — fiyatı güncelle` : 'Fiyatı güncelle'}
        onKaydet={() => void revizyonKaydet()}
        kaydetMetin="Güncelle"
        kaydediliyorMu={islemde}
      >
        <p className="ax-text-muted" style={{ marginTop: 0 }}>
          Eski fiyat geçmişte saklanır; yeni fiyat bugünden itibaren geçerli olur.
        </p>
        <div className="ax-form-grid">
          <FormField label="Alış" htmlFor="revAlis" zorunluMu>
            <Input
              id="revAlis"
              inputMode="decimal"
              value={revAlis}
              onChange={(e) => setRevAlis(e.target.value)}
            />
          </FormField>
          <FormField label="Satış" htmlFor="revSatis" zorunluMu>
            <Input
              id="revSatis"
              inputMode="decimal"
              value={revSatis}
              onChange={(e) => setRevSatis(e.target.value)}
            />
          </FormField>
        </div>
      </Dialog>

      <ConfirmDialog
        acik={silinecek != null}
        onKapat={() => setSilinecek(null)}
        onOnayla={() => void silOnayla()}
        baslik="Kur silinsin mi?"
        aciklama={
          silinecek ? (
            <>
              <strong>{silinecek.map((r) => r.Kod).join(', ')}</strong> güncel listeden kaldırılacak.
              Geçmiş kayıtlar korunur; geçmiş belgelerdeki tutarlar etkilenmez.
            </>
          ) : null
        }
        onayMetin="Sil"
        yukleniyorMu={islemde}
      />
    </div>
  )
}

export default KurYonetimSayfa
