import { useCallback, useEffect, useState } from 'react'
import {
  Badge,
  Button,
  Dialog,
  FormField,
  Input,
  Loading,
  Select,
  Table,
  Textarea,
  useToast,
  type TableColumn,
} from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { carileriGetir } from '../../../services/CariService'
import { kasalariGetir } from '../../../services/KasaService'
import { cekSenetDurum, cekSenetListele, cekSenetOlustur } from '../../../services/TakipService'
import { CEK_DURUM_ETIKET, type CekSenet } from '../../../models/Takip'
import type { CariListe } from '../../../models/Cari'
import type { KasaListe } from '../../../models/Kasa'
import { csvIndir } from '../../../utils/csvDisaAktar'

const para = (n: number, pb: string) =>
  `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${pb}`
const tarih = (iso: string) => new Date(iso).toLocaleDateString('tr-TR')

function vadeRozeti(k: CekSenet) {
  if (k.Durum !== 'Beklemede') return <Badge variant="neutral">{CEK_DURUM_ETIKET[k.Durum] ?? k.Durum}</Badge>
  if (k.KalanGun < 0) return <Badge variant="danger">{-k.KalanGun} gün gecikti</Badge>
  if (k.KalanGun <= 7) return <Badge variant="warning">{k.KalanGun} gün kaldı</Badge>
  return <Badge variant="info">{k.KalanGun} gün</Badge>
}

const BOS_FORM = {
  Tur: 'Cek',
  Yon: 'Alinan',
  BelgeNo: '',
  CariId: '',
  Tutar: '',
  VadeTarihi: '',
  BankaAdi: '',
  Aciklama: '',
}

/** Çek / senet portföyü: vade ve tahsil/ödeme takibi. */
function CekSenetSayfa() {
  const toast = useToast()
  const { aktifSube } = useAuth()
  const [liste, setListe] = useState<CekSenet[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [durum, setDurum] = useState('Beklemede')
  const [yon, setYon] = useState('')
  const [yaklasan, setYaklasan] = useState(false)
  const [yeniAcik, setYeniAcik] = useState(false)
  const [form, setForm] = useState(BOS_FORM)
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [islem, setIslem] = useState<{ kayit: CekSenet; durum: string } | null>(null)
  const [kasaId, setKasaId] = useState('')
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const bitis = yaklasan ? new Date(Date.now() + 7 * 86400000).toISOString().slice(0, 10) : undefined
      const s = await cekSenetListele({ durum, yon, vadeBitis: bitis })
      setListe(s.Veriler)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Liste alınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }, [durum, yon, yaklasan])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    void (async () => {
      try {
        const [c, k] = await Promise.all([
          carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 500 }),
          kasalariGetir({ subeId: aktifSube?.SubeId ?? null, aktifMi: true, sayfa: 1, sayfaBoyutu: 100 }),
        ])
        setCariler(c.veriler)
        setKasalar(k.veriler)
      } catch {
        /* seçim listeleri yüklenemezse form yine açılır */
      }
    })()
  }, [aktifSube?.SubeId])

  async function kaydet() {
    const tutar = Number(form.Tutar.replace(',', '.'))
    if (!Number.isFinite(tutar) || tutar <= 0) return toast.hata('Tutar sıfırdan büyük olmalıdır.')
    if (!form.VadeTarihi) return toast.hata('Vade tarihi zorunludur.')
    setIslemde(true)
    try {
      await cekSenetOlustur({
        Tur: form.Tur,
        Yon: form.Yon,
        BelgeNo: form.BelgeNo,
        CariId: form.CariId ? Number(form.CariId) : null,
        Tutar: tutar,
        VadeTarihi: form.VadeTarihi,
        BankaAdi: form.BankaAdi,
        Aciklama: form.Aciklama,
      })
      toast.basari('Kayıt eklendi.')
      setYeniAcik(false)
      setForm(BOS_FORM)
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Kaydedilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function durumKaydet() {
    if (!islem) return
    setIslemde(true)
    try {
      await cekSenetDurum(
        islem.kayit.Id,
        islem.durum,
        islem.durum === 'Tamamlandi' && kasaId ? Number(kasaId) : null,
      )
      toast.basari('Durum güncellendi.')
      setIslem(null)
      setKasaId('')
      await yukle()
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Güncellenemedi.')
    } finally {
      setIslemde(false)
    }
  }

  const kolonlar: TableColumn<CekSenet>[] = [
    { id: 'tur', baslik: 'Tür', hucre: (k) => `${k.Tur === 'Cek' ? 'Çek' : 'Senet'} · ${k.Yon === 'Alinan' ? 'Alınan' : 'Verilen'}` },
    { id: 'no', baslik: 'Belge No', hucre: (k) => k.BelgeNo || '—' },
    { id: 'cari', baslik: 'Cari', hucre: (k) => k.CariAdi || '—' },
    { id: 'banka', baslik: 'Banka', hucre: (k) => k.BankaAdi || '—' },
    { id: 'vade', baslik: 'Vade', hucre: (k) => tarih(k.VadeTarihi) },
    { id: 'kalan', baslik: 'Durum', hucre: vadeRozeti },
    { id: 'tutar', baslik: 'Tutar', hucre: (k) => para(k.Tutar, k.ParaBirimi) },
    {
      id: 'islem',
      baslik: '',
      hucre: (k) =>
        k.Durum === 'Beklemede' ? (
          <div className="ax-islem-grup">
            <Button size="sm" variant="primary" onClick={() => setIslem({ kayit: k, durum: 'Tamamlandi' })}>
              {k.Yon === 'Alinan' ? 'Tahsil edildi' : 'Ödendi'}
            </Button>
            <Button size="sm" variant="outline" onClick={() => setIslem({ kayit: k, durum: 'Karsiliksiz' })}>
              Karşılıksız
            </Button>
            <Button size="sm" variant="outline" onClick={() => setIslem({ kayit: k, durum: 'Iptal' })}>
              İptal
            </Button>
          </div>
        ) : null,
    },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Çek / Senet</h1>
          <p>Alınan ve verilen çek/senetlerin vade ve tahsilat takibi.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={liste.length === 0}
            onClick={() =>
              csvIndir('cek-senet', [
                { baslik: 'Tür', deger: (k) => k.Tur },
                { baslik: 'Yön', deger: (k) => k.Yon },
                { baslik: 'Belge No', deger: (k) => k.BelgeNo },
                { baslik: 'Cari', deger: (k) => k.CariAdi },
                { baslik: 'Vade', deger: (k) => k.VadeTarihi?.slice(0, 10) },
                { baslik: 'Tutar', deger: (k) => k.Tutar },
                { baslik: 'Durum', deger: (k) => k.Durum },
              ], liste)
            }
          >
            Excel'e Aktar
          </Button>
          <Button variant="primary" onClick={() => setYeniAcik(true)}>
            Yeni Çek / Senet
          </Button>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}

      <div className="ax-filtre-panel">
        <div className="ax-form-grid">
          <FormField label="Durum" htmlFor="csDurum">
            <Select
              id="csDurum"
              value={durum}
              onChange={(e) => setDurum(e.target.value)}
              options={[
                { value: '', label: 'Tümü' },
                { value: 'Beklemede', label: 'Beklemede' },
                { value: 'Tamamlandi', label: 'Tamamlandı' },
                { value: 'Karsiliksiz', label: 'Karşılıksız' },
                { value: 'Iptal', label: 'İptal' },
              ]}
            />
          </FormField>
          <FormField label="Yön" htmlFor="csYon">
            <Select
              id="csYon"
              value={yon}
              onChange={(e) => setYon(e.target.value)}
              options={[
                { value: '', label: 'Tümü' },
                { value: 'Alinan', label: 'Alınan' },
                { value: 'Verilen', label: 'Verilen' },
              ]}
            />
          </FormField>
          <FormField label="Vade" htmlFor="csYaklasan">
            <Button variant={yaklasan ? 'primary' : 'outline'} onClick={() => setYaklasan((v) => !v)}>
              Vadesi 7 gün içinde / geçmiş
            </Button>
          </FormField>
        </div>
      </div>

      {yukleniyor ? (
        <Loading />
      ) : (
        <Table kolonlar={kolonlar} veriler={liste} anahtar={(k) => k.Id} />
      )}

      <Dialog
        acik={yeniAcik}
        onKapat={() => setYeniAcik(false)}
        baslik="Yeni çek / senet"
        boyut="lg"
        onKaydet={() => void kaydet()}
        kaydetMetin="Kaydet"
        kaydediliyorMu={islemde}
      >
        <div className="ax-form-grid">
          <FormField label="Tür" htmlFor="csTur">
            <Select
              id="csTur"
              value={form.Tur}
              onChange={(e) => setForm({ ...form, Tur: e.target.value })}
              options={[
                { value: 'Cek', label: 'Çek' },
                { value: 'Senet', label: 'Senet' },
              ]}
            />
          </FormField>
          <FormField label="Yön" htmlFor="csFYon">
            <Select
              id="csFYon"
              value={form.Yon}
              onChange={(e) => setForm({ ...form, Yon: e.target.value })}
              options={[
                { value: 'Alinan', label: 'Alınan (müşteriden)' },
                { value: 'Verilen', label: 'Verilen (tedarikçiye)' },
              ]}
            />
          </FormField>
          <FormField label="Cari" htmlFor="csCari">
            <Select
              id="csCari"
              aranabilirMi
              placeholder="Cari seçin"
              value={form.CariId}
              onChange={(e) => setForm({ ...form, CariId: e.target.value })}
              options={cariler.map((c) => ({ value: String(c.Id), label: c.GorunenAd }))}
            />
          </FormField>
          <FormField label="Belge no" htmlFor="csNo">
            <Input id="csNo" value={form.BelgeNo} onChange={(e) => setForm({ ...form, BelgeNo: e.target.value })} />
          </FormField>
          <FormField label="Tutar (TRY)" htmlFor="csTutar" zorunluMu>
            <Input id="csTutar" inputMode="decimal" value={form.Tutar} onChange={(e) => setForm({ ...form, Tutar: e.target.value })} />
          </FormField>
          <FormField label="Vade tarihi" htmlFor="csVade" zorunluMu>
            <Input id="csVade" type="date" value={form.VadeTarihi} onChange={(e) => setForm({ ...form, VadeTarihi: e.target.value })} />
          </FormField>
          <FormField label="Banka" htmlFor="csBanka">
            <Input id="csBanka" value={form.BankaAdi} onChange={(e) => setForm({ ...form, BankaAdi: e.target.value })} />
          </FormField>
          <FormField label="Açıklama" htmlFor="csAciklama">
            <Textarea id="csAciklama" value={form.Aciklama} onChange={(e) => setForm({ ...form, Aciklama: e.target.value })} />
          </FormField>
        </div>
      </Dialog>

      <Dialog
        acik={islem != null}
        onKapat={() => setIslem(null)}
        baslik={islem ? `${CEK_DURUM_ETIKET[islem.durum] ?? islem.durum} olarak işaretle` : ''}
        onKaydet={() => void durumKaydet()}
        kaydetMetin="Onayla"
        kaydediliyorMu={islemde}
      >
        {islem?.durum === 'Tamamlandi' ? (
          <FormField
            label={islem.kayit.Yon === 'Alinan' ? 'Tahsilatın yazılacağı kasa (opsiyonel)' : 'Ödemenin çıkacağı kasa (opsiyonel)'}
            htmlFor="csKasa"
          >
            <Select
              id="csKasa"
              placeholder="Kasa hareketi oluşturma"
              value={kasaId}
              onChange={(e) => setKasaId(e.target.value)}
              options={kasalar
                .filter((k) => k.ParaBirimi === islem.kayit.ParaBirimi)
                .map((k) => ({ value: String(k.Id), label: `${k.KasaAdi} (${k.ParaBirimi})` }))}
            />
          </FormField>
        ) : (
          <p>Bu işlem geri alınamaz. Devam edilsin mi?</p>
        )}
      </Dialog>
    </div>
  )
}

export default CekSenetSayfa
