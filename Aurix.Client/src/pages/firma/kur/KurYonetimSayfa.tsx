import { type FormEvent, useState } from 'react'
import {
  Button,
  DatePicker,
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
import { useGuncelKurlar, useKurGecmisi, kurKaydet, kurRevizeEt } from '../../../hooks/useKurlar'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function bugun(): string {
  return new Date().toISOString().slice(0, 10)
}

function para(n: number) {
  return n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 6 })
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

  const [sekme, setSekme] = useState<'guncel' | 'yonetim' | 'gecmis'>('guncel')
  const [turFiltre, setTurFiltre] = useState('')
  const guncel = useGuncelKurlar(turFiltre || undefined)
  const gecmis = useKurGecmisi()

  const [form, setForm] = useState({
    KurTuru: 'Doviz',
    Kod: 'USD',
    Ad: 'Amerikan Doları',
    Alis: '',
    Satis: '',
    ParaBirimi: 'TRY',
    Tarih: bugun(),
  })
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [revizyonId, setRevizyonId] = useState<number | null>(null)
  const [revAlis, setRevAlis] = useState('')
  const [revSatis, setRevSatis] = useState('')

  const turSecenekleri: SelectOption[] = [
    { value: '', label: 'Tümü' },
    ...KUR_TURLERI.map((t) => ({ value: t.deger, label: t.etiket })),
  ]
  const formTur: SelectOption[] = KUR_TURLERI.map((t) => ({ value: t.deger, label: t.etiket }))
  const paraSecenekleri: SelectOption[] = KUR_PARA_ONERILEN.map((p) => ({ value: p, label: p }))

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (kaydediliyor) return
    const alis = Number(String(form.Alis).replace(',', '.'))
    const satis = Number(String(form.Satis).replace(',', '.'))
    if (!form.Kod.trim() || !form.Ad.trim() || Number.isNaN(alis) || Number.isNaN(satis)) {
      toast.hata('Kod, ad, alış ve satış zorunludur.')
      return
    }
    setKaydediliyor(true)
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
      toast.basari('Kur kaydedildi.')
      await guncel.yenile()
      if (gecmisGoster) await gecmis.yenile()
      setSekme('guncel')
    } catch (err) {
      toast.hata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function revizyonKaydet() {
    if (revizyonId == null || kaydediliyor) return
    const alis = Number(String(revAlis).replace(',', '.'))
    const satis = Number(String(revSatis).replace(',', '.'))
    if (Number.isNaN(alis) || Number.isNaN(satis)) {
      toast.hata('Alış ve satış geçerli olmalıdır.')
      return
    }
    setKaydediliyor(true)
    try {
      await kurRevizeEt(revizyonId, { Alis: alis, Satis: satis, Tarih: bugun(), Kaynak: 'Manuel' })
      toast.basari('Kur revizyonu eklendi.')
      setRevizyonId(null)
      await guncel.yenile()
      if (gecmisGoster) await gecmis.yenile()
    } catch (err) {
      toast.hata(err instanceof Error ? err.message : 'Revizyon başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  function kodOneriUygula(tur: string) {
    const list = tur === 'Altin' ? KUR_KOD_ONERILEN.Altin : KUR_KOD_ONERILEN.Doviz
    const kod = list[0]
    setForm((f) => ({
      ...f,
      KurTuru: tur,
      Kod: kod,
      Ad: tur === 'Altin' ? 'Has Altın' : 'Amerikan Doları',
    }))
  }

  const guncelKolonlar: TableColumn<KurListe>[] = [
    { id: 'kod', baslik: 'Kur', hucre: (r) => `${r.Kod} — ${r.Ad}` },
    { id: 'tur', baslik: 'Tür', hucre: (r) => kurTuruEtiket(r.KurTuru) },
    { id: 'alis', baslik: 'Alış', hucre: (r) => para(r.Alis) },
    { id: 'satis', baslik: 'Satış', hucre: (r) => para(r.Satis) },
    { id: 'pb', baslik: 'PB', hucre: (r) => r.ParaBirimi },
    {
      id: 'zaman',
      baslik: 'Güncelleme',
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
    { id: 'alis', baslik: 'Alış', hucre: (r) => para(r.Alis) },
    { id: 'satis', baslik: 'Satış', hucre: (r) => para(r.Satis) },
    { id: 'kaynak', baslik: 'Kaynak', hucre: (r) => kurKaynakEtiket(r.Kaynak) },
    { id: 'kullanici', baslik: 'Kullanıcı', hucre: (r) => r.OlusturanKullaniciAd || '—' },
  ]

  const aktifFiltre =
    (gecmis.kurTuru ? 1 : 0) +
    (gecmis.kod ? 1 : 0) +
    (gecmis.baslangicTarihi ? 1 : 0) +
    (gecmis.bitisTarihi ? 1 : 0)

  return (
    <div className="ax-page ax-kur-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Altın / Döviz Kurları</h1>
          <p>Firma geneli manuel kur girişi ve geçmiş (işlemler için).</p>
        </div>
      </div>

      <div style={{ display: 'flex', gap: '0.5rem', marginBottom: '1rem', flexWrap: 'wrap' }}>
        <Button
          variant={sekme === 'guncel' ? 'primary' : 'outline'}
          size="sm"
          onClick={() => setSekme('guncel')}
        >
          Güncel Kurlar
        </Button>
        {ekleGoster || guncelleGoster ? (
          <Button
            variant={sekme === 'yonetim' ? 'primary' : 'outline'}
            size="sm"
            onClick={() => setSekme('yonetim')}
          >
            Kur Yönetimi
          </Button>
        ) : null}
        {gecmisGoster ? (
          <Button
            variant={sekme === 'gecmis' ? 'primary' : 'outline'}
            size="sm"
            onClick={() => setSekme('gecmis')}
          >
            Kur Geçmişi
          </Button>
        ) : null}
      </div>

      {sekme === 'guncel' ? (
        <>
          <div className="ax-filtre-panel" style={{ marginBottom: '1rem' }}>
            <FormField label="Kur türü" htmlFor="kurTurFiltre">
              <Select
                id="kurTurFiltre"
                options={turSecenekleri}
                value={turFiltre}
                onChange={(e) => setTurFiltre(e.target.value)}
              />
            </FormField>
          </div>
          {guncel.hata ? <div className="hata">{guncel.hata}</div> : null}
          {guncel.yukleniyor ? (
            <Loading metin="Kurlar yükleniyor…" />
          ) : (
            <Table
              baslik="Güncel kurlar"
              kolonlar={guncelKolonlar}
              veriler={guncel.liste}
              anahtar={(r) => r.Id}
              satirAksiyon={
                guncelleGoster
                  ? (r) => (
                      <Button
                        size="sm"
                        variant="outline"
                        onClick={() => {
                          setRevizyonId(r.Id)
                          setRevAlis(String(r.Alis))
                          setRevSatis(String(r.Satis))
                          setSekme('yonetim')
                        }}
                      >
                        Revizyon
                      </Button>
                    )
                  : undefined
              }
            />
          )}
        </>
      ) : null}

      {sekme === 'yonetim' ? (
        <div className="ax-form-card">
          <h2 className="ax-form-section__title">
            {revizyonId != null ? 'Kur Revizyonu' : 'Yeni Kur Girişi'}
          </h2>
          {revizyonId != null ? (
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
              <div className="ax-field--full" style={{ display: 'flex', gap: '0.5rem' }}>
                <Button variant="primary" onClick={() => void revizyonKaydet()} disabled={kaydediliyor}>
                  Revizyon Kaydet
                </Button>
                <Button variant="secondary" onClick={() => setRevizyonId(null)}>
                  İptal
                </Button>
              </div>
            </div>
          ) : (
            <form onSubmit={(e) => void kaydet(e)}>
              <div className="ax-form-grid">
                <FormField label="Kur türü" htmlFor="kurTur" zorunluMu>
                  <Select
                    id="kurTur"
                    options={formTur}
                    value={form.KurTuru}
                    onChange={(e) => kodOneriUygula(e.target.value)}
                  />
                </FormField>
                <FormField label="Kod" htmlFor="kurKod" zorunluMu>
                  <Input
                    id="kurKod"
                    value={form.Kod}
                    onChange={(e) => setForm({ ...form, Kod: e.target.value.toUpperCase() })}
                  />
                </FormField>
                <FormField label="Ad" htmlFor="kurAd" zorunluMu>
                  <Input
                    id="kurAd"
                    value={form.Ad}
                    onChange={(e) => setForm({ ...form, Ad: e.target.value })}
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
                <FormField label="Para birimi" htmlFor="kurPb" zorunluMu>
                  <Select
                    id="kurPb"
                    options={paraSecenekleri}
                    value={form.ParaBirimi}
                    onChange={(e) => setForm({ ...form, ParaBirimi: e.target.value })}
                  />
                </FormField>
                <FormField label="Tarih" htmlFor="kurTarih" zorunluMu>
                  <DatePicker
                    id="kurTarih"
                    value={form.Tarih}
                    onChange={(e) => setForm({ ...form, Tarih: e.target.value })}
                  />
                </FormField>
              </div>
              <div style={{ marginTop: '1rem' }}>
                <Button type="submit" variant="primary" disabled={kaydediliyor || !ekleGoster}>
                  Kaydet
                </Button>
              </div>
            </form>
          )}
        </div>
      ) : null}

      {sekme === 'gecmis' ? (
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
      ) : null}
    </div>
  )
}

export default KurYonetimSayfa
