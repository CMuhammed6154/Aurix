import { useEffect, useState } from 'react'
import { Button, Loading } from '../../../components/ui'
import { sinifBirlestir } from '../../../utils/sinifBirlestir'
import { temaUygula, temaYerelKaydet } from '../../../utils/temaUygula'
import { useAuth } from '../../../auth/AuthContext'
import {
  kullaniciTercihiGetir,
  kullaniciTercihiGuncelle,
} from '../../../services/KullaniciTercihiService'
import {
  TEMA_SECENEKLERI,
  YOGUNLUK_SECENEKLERI,
  type KullaniciTemasi,
  type KullaniciYogunlugu,
} from '../../../models/KullaniciTercihi'

function GorunumTercihi() {
  const { oturum } = useAuth()
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basariMetni, setBasariMetni] = useState('')
  const [tema, setTema] = useState<KullaniciTemasi>('KlasikAltin')
  const [yogunluk, setYogunluk] = useState<KullaniciYogunlugu>('Normal')

  useEffect(() => {
    let aktif = true
    kullaniciTercihiGetir()
      .then((t) => {
        if (!aktif) return
        setTema(t.Tema)
        setYogunluk(t.Yogunluk)
      })
      .catch(() => {
        if (aktif) setHata('Tercihler alınamadı, varsayılan görünüm uygulanıyor.')
      })
      .finally(() => {
        if (aktif) setYukleniyor(false)
      })
    return () => {
      aktif = false
    }
  }, [])

  async function kaydet(yeniTema: KullaniciTemasi, yeniYogunluk: KullaniciYogunlugu) {
    setKaydediliyor(true)
    setHata('')
    setBasariMetni('')
    try {
      await kullaniciTercihiGuncelle(yeniTema, yeniYogunluk)
      temaUygula(yeniTema, yeniYogunluk)
      if (oturum?.KullaniciId) {
        temaYerelKaydet(oturum.KullaniciId, yeniTema, yeniYogunluk)
      }
      setBasariMetni('Görünüm tercihi kaydedildi.')
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Görünüm tercihi kaydedilemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  if (yukleniyor) {
    return <Loading metin="Görünüm tercihi yükleniyor…" />
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Görünüm Tercihi</h1>
          <p>Kendi hesabınız için tema ve ekran yoğunluğu seçin. Diğer kullanıcıları etkilemez.</p>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}
      {basariMetni && <p className="ax-text-success">{basariMetni}</p>}

      <div className="ax-form-card">
        <h2 className="ax-form-card__title">Tema</h2>
        <div className="ax-tema-secim-grid">
          {TEMA_SECENEKLERI.map((s) => (
            <button
              key={s.deger}
              type="button"
              disabled={kaydediliyor}
              className={sinifBirlestir(
                'ax-tema-secim-kart',
                tema === s.deger && 'ax-tema-secim-kart--secili',
              )}
              onClick={() => {
                setTema(s.deger)
                void kaydet(s.deger, yogunluk)
              }}
            >
              <span
                className="ax-tema-secim-kart__ornek"
                data-tema-onizleme={s.deger}
                aria-hidden
              />
              <span className="ax-tema-secim-kart__metin">
                <strong>{s.etiket}</strong>
                <span>{s.aciklama}</span>
              </span>
            </button>
          ))}
        </div>
      </div>

      <div className="ax-form-card">
        <h2 className="ax-form-card__title">Yoğunluk</h2>
        <div className="ax-tema-secim-grid ax-tema-secim-grid--yogunluk">
          {YOGUNLUK_SECENEKLERI.map((s) => (
            <button
              key={s.deger}
              type="button"
              disabled={kaydediliyor}
              className={sinifBirlestir(
                'ax-tema-secim-kart',
                yogunluk === s.deger && 'ax-tema-secim-kart--secili',
              )}
              onClick={() => {
                setYogunluk(s.deger)
                void kaydet(tema, s.deger)
              }}
            >
              <span className="ax-tema-secim-kart__metin">
                <strong>{s.etiket}</strong>
                <span>{s.aciklama}</span>
              </span>
            </button>
          ))}
        </div>
      </div>

      <div className="ax-urun-form__aksiyonlar">
        <Button type="button" variant="ghost" disabled={kaydediliyor} onClick={() => history.back()}>
          Geri
        </Button>
      </div>
    </div>
  )
}

export default GorunumTercihi
