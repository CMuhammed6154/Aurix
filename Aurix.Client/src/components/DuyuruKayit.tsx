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
} from './ui'
import type { Bildirim, BildirimTuru } from '../models/Bildirim'
import { bildirimOlustur, bildirimleriGetir } from '../services/BildirimService'

const TUR_SECENEKLERI: { value: BildirimTuru; label: string }[] = [
  { value: 'Bilgi', label: 'Bilgi' },
  { value: 'Basari', label: 'Başarı' },
  { value: 'Uyari', label: 'Uyarı' },
  { value: 'Hata', label: 'Hata' },
]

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

function DuyuruKayit() {
  const [liste, setListe] = useState<Bildirim[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [tur, setTur] = useState<BildirimTuru>('Bilgi')
  const [baslik, setBaslik] = useState('')
  const [mesaj, setMesaj] = useState('')
  const [alanHata, setAlanHata] = useState('')

  const listeYukle = useCallback(async () => {
    const veri = await bildirimleriGetir()
    setListe(veri.Ogeler)
  }, [])

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        await listeYukle()
      } catch (err) {
        if (!iptal) {
          setHata(err instanceof Error ? err.message : 'Bildirimler yüklenemedi.')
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
    setHata('')
    setBasari('')
    setAlanHata('')

    if (!baslik.trim()) {
      setAlanHata('Başlık zorunludur.')
      return
    }

    try {
      setKaydediliyor(true)
      await bildirimOlustur({
        Baslik: baslik.trim(),
        Mesaj: mesaj.trim(),
        BildirimTuru: tur,
        KullaniciId: null,
      })
      setBasari('Duyuru paylaşıldı. Firma kullanıcıları topbar bildirimlerinde görecek.')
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
    return <Loading blokMu metin="Duyurular yükleniyor…" />
  }

  return (
    <div>
      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      <form className="ax-form-card" onSubmit={(e) => void kaydet(e)} noValidate>
        <h2 className="ax-form-card__title">Firma içi duyuru paylaş</h2>
        <p className="ax-text-muted">
          Bu duyuru yalnızca kendi firmanızdaki kullanıcılara görünür. Kullanıcı /
          ayar değişiklikleri duyuru olarak paylaşılmaz.
        </p>

        <div className="ax-form-grid">
          <FormField label="Bildirim türü" htmlFor="duyuru-tur" zorunluMu>
            <Select
              id="duyuru-tur"
              value={tur}
              onChange={(e) => setTur(e.target.value as BildirimTuru)}
              options={TUR_SECENEKLERI}
            />
          </FormField>

          <FormField label="Başlık" htmlFor="duyuru-baslik" zorunluMu hata={alanHata}>
            <Input
              id="duyuru-baslik"
              value={baslik}
              onChange={(e) => setBaslik(e.target.value)}
              hataMi={!!alanHata}
              maxLength={200}
              placeholder="Örn. Yarın şube kapalı"
            />
          </FormField>
        </div>

        <FormField label="Mesaj" htmlFor="duyuru-mesaj">
          <Textarea
            id="duyuru-mesaj"
            value={mesaj}
            onChange={(e) => setMesaj(e.target.value)}
            rows={4}
            placeholder="Firma ekibine iletmek istediğiniz metin…"
          />
        </FormField>

        <div className="ax-form-actions">
          <Button type="submit" variant="primary" loading={kaydediliyor}>
            Paylaş
          </Button>
        </div>
      </form>

      <div className="ax-form-card" style={{ marginTop: 'var(--ax-space-6)' }}>
        <h2 className="ax-form-card__title">Paylaşılan duyurular</h2>
        {liste.length === 0 ? (
          <EmptyState
            baslik="Henüz duyuru yok"
            aciklama="Yukarıdaki formdan firma ekibine ilk duyuruyu paylaşabilirsiniz."
          />
        ) : (
          <div className="ax-bildirim-yonetim-liste">
            {liste.map((b) => (
              <div key={b.Id} className="ax-bildirim-yonetim-oge">
                <div className="ax-bildirim-yonetim-oge__ust">
                  <strong>{b.Baslik}</strong>
                  <Badge variant={durumRozetVaryanti(b.BildirimTuru)}>{b.BildirimTuru}</Badge>
                </div>
                {b.Mesaj && <p className="ax-bildirim-yonetim-oge__mesaj">{b.Mesaj}</p>}
                <div className="ax-bildirim-yonetim-oge__meta">
                  <span>Firma geneli</span>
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

export default DuyuruKayit
