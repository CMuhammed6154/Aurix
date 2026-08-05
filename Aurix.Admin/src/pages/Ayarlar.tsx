import { useCallback, useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import {
  Badge,
  Button,
  EmptyState,
  FormField,
  Input,
  Loading,
  Select,
  Textarea,
  durumRozetVaryanti,
} from '../components/ui'
import type { Bildirim, BildirimTuru } from '../models/Bildirim'
import type { Firma } from '../models/Firma'
import {
  bildirimOlustur,
  bildirimYonetimListele,
} from '../services/BildirimServisi'
import { firmalariGetir } from '../services/FirmaServisi'

type Hedef = 'sistem' | 'firma' | 'tum'

const TUR_SECENEKLERI: { value: BildirimTuru; label: string }[] = [
  { value: 'Bilgi', label: 'Bilgi' },
  { value: 'Basari', label: 'Başarı' },
  { value: 'Uyari', label: 'Uyarı' },
  { value: 'Hata', label: 'Hata' },
  { value: 'Sistem', label: 'Sistem' },
]

function turRozet(tur: string) {
  return durumRozetVaryanti(tur)
}

function tarihKisa(deger: string): string {
  try {
    return new Intl.DateTimeFormat('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    }).format(new Date(deger))
  } catch {
    return deger
  }
}

function hedefEtiket(b: Bildirim, firmalar: Firma[]): string {
  if (b.FirmaId == null) return 'Sistem yöneticileri'
  const firma = firmalar.find((f) => f.Id === b.FirmaId)
  return firma ? firma.FirmaAdi : `Firma #${b.FirmaId}`
}

function Ayarlar() {
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [liste, setListe] = useState<Bildirim[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})

  const [hedef, setHedef] = useState<Hedef>('sistem')
  const [firmaId, setFirmaId] = useState('')
  const [tur, setTur] = useState<BildirimTuru>('Sistem')
  const [baslik, setBaslik] = useState('')
  const [mesaj, setMesaj] = useState('')

  const listeYukle = useCallback(async () => {
    const veri = await bildirimYonetimListele()
    setListe(veri.Ogeler)
  }, [])

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const [firmaVeri] = await Promise.all([firmalariGetir(), listeYukle()])
        if (!iptal) setFirmalar(firmaVeri)
      } catch (err) {
        if (!iptal) {
          setHata(err instanceof Error ? err.message : 'Veriler yüklenemedi.')
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [listeYukle])

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')
    setBasari('')

    const hatalar: Record<string, string> = {}
    if (!baslik.trim()) hatalar.baslik = 'Başlık zorunludur.'
    if (hedef === 'firma' && !firmaId) hatalar.firmaId = 'Firma seçimi zorunludur.'
    setAlanHatalari(hatalar)

    if (Object.keys(hatalar).length > 0) {
      setHata(Object.values(hatalar)[0])
      setKaydediliyor(false)
      return
    }

    try {
      const sonuc = await bildirimOlustur({
        Baslik: baslik.trim(),
        Mesaj: mesaj.trim(),
        BildirimTuru: tur,
        FirmaId: hedef === 'firma' ? Number(firmaId) : null,
        TumFirmalaraMi: hedef === 'tum',
      })

      setBasari(
        sonuc.Adet > 1
          ? `Duyuru ${sonuc.Adet} firmaya kaydedildi.`
          : 'Duyuru kaydedildi. Alıcılar topbar bildirimlerinde görecek.',
      )
      setBaslik('')
      setMesaj('')
      await listeYukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Duyuru kaydedilemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  if (yukleniyor) {
    return (
      <div className="ax-page">
        <Loading blokMu metin="Yükleniyor…" />
      </div>
    )
  }

  return (
    <div className="ax-page">
      <form className="ax-form-card" onSubmit={kaydet} noValidate>
        <h2 className="ax-form-card__title">Duyuru gönder</h2>
        <p className="ax-text-muted">
          Anlık duyuru oluşturun. Kayıt anında veritabanına yazılır; SQL INSERT de aynı tabloyu
          kullanır.
        </p>

        {hata && <div className="hata">{hata}</div>}
        {basari && <div className="basari">{basari}</div>}

        <div className="ax-form-grid">
          <FormField label="Hedef" htmlFor="hedef" zorunluMu>
            <Select
              id="hedef"
              value={hedef}
              onChange={(e) => setHedef(e.target.value as Hedef)}
              options={[
                { value: 'sistem', label: 'Sistem yöneticileri' },
                { value: 'firma', label: 'Belirli firma' },
                { value: 'tum', label: 'Tüm aktif firmalar' },
              ]}
            />
          </FormField>

          {hedef === 'firma' && (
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
                options={firmalar.map((f) => ({
                  value: String(f.Id),
                  label: f.FirmaAdi,
                }))}
              />
            </FormField>
          )}

          <FormField label="Bildirim türü" htmlFor="tur" zorunluMu>
            <Select
              id="tur"
              value={tur}
              onChange={(e) => setTur(e.target.value as BildirimTuru)}
              options={TUR_SECENEKLERI}
            />
          </FormField>

          <FormField
            label="Başlık"
            htmlFor="baslik"
            zorunluMu
            hata={alanHatalari.baslik}
          >
            <Input
              id="baslik"
              value={baslik}
              onChange={(e) => setBaslik(e.target.value)}
              hataMi={!!alanHatalari.baslik}
              maxLength={200}
              placeholder="Örn. Sistem bakımı"
            />
          </FormField>
        </div>

        <FormField label="Mesaj" htmlFor="mesaj">
          <Textarea
            id="mesaj"
            value={mesaj}
            onChange={(e) => setMesaj(e.target.value)}
            rows={4}
            placeholder="Duyuru metni…"
          />
        </FormField>

        <div className="ax-form-actions">
          <Button type="submit" disabled={kaydediliyor}>
            {kaydediliyor ? 'Kaydediliyor…' : 'Duyuruyu kaydet'}
          </Button>
        </div>
      </form>

      <div className="ax-form-card" style={{ marginTop: 'var(--ax-space-6)' }}>
        <h2 className="ax-form-card__title">Son gönderilenler</h2>
        <p className="ax-text-muted">
          Yalnızca admin panelinden gönderilen duyurular. Firma içi duyurular burada
          görünmez.
        </p>

        {liste.length === 0 ? (
          <EmptyState
            baslik="Henüz admin duyurusu yok"
            aciklama="Yukarıdaki formdan sistem, belirli firma veya tüm firmalara duyuru gönderin."
          />
        ) : (
          <div className="ax-bildirim-yonetim-liste">
            {liste.map((b) => (
              <div key={b.Id} className="ax-bildirim-yonetim-oge">
                <div className="ax-bildirim-yonetim-oge__ust">
                  <strong>{b.Baslik}</strong>
                  <Badge variant={turRozet(b.BildirimTuru)}>{b.BildirimTuru}</Badge>
                </div>
                {b.Mesaj && <p className="ax-bildirim-yonetim-oge__mesaj">{b.Mesaj}</p>}
                <div className="ax-bildirim-yonetim-oge__meta">
                  <span>{hedefEtiket(b, firmalar)}</span>
                  <span>{tarihKisa(b.OlusturmaTarihi)}</span>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  )
}

export default Ayarlar
