import { useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { Button, FormField, Input } from '../components/ui'
import type { FirmaOturum } from '../models/FirmaOturum'
import { firmaGirisYap } from '../services/FirmaAuthService'
import { altAlanAdiAl, loginYoluOlustur, yoldanAltAlanAl } from '../utils/altAlanAdi'

function Login() {
  const navigate = useNavigate()
  const { girisYapildi, oturum, oturumuAyarla } = useAuth()
  const [email, setEmail] = useState('')
  const [sifre, setSifre] = useState('')
  const [hata, setHata] = useState('')
  const [yukleniyor, setYukleniyor] = useState(false)
  const [bekleyenOturum, setBekleyenOturum] = useState<FirmaOturum | null>(null)

  const altAlanBilgi = useMemo(() => {
    try {
      return { deger: altAlanAdiAl(), hata: '' }
    } catch (err) {
      return {
        deger: '',
        hata: err instanceof Error ? err.message : 'Alt alan adı çözülemedi.',
      }
    }
  }, [])

  // Eski bağlantı /login?altAlanAdi=colak → /colak (yeni biçime yönlendir)
  if (!yoldanAltAlanAl() && altAlanBilgi.deger && window.location.search.includes('altAlanAdi=')) {
    return <Navigate to={loginYoluOlustur(altAlanBilgi.deger)} replace />
  }

  // Başka bir firmanın oturumu açıkken farklı firma girişine gidildiyse yeniden giriş istenir (izolasyon).
  const farkliFirma = Boolean(altAlanBilgi.deger && oturum?.AltAlanAdi && oturum.AltAlanAdi !== altAlanBilgi.deger)
  if (girisYapildi && !farkliFirma) {
    return <Navigate to="/firma/dashboard" replace />
  }

  async function formuGonder(e: FormEvent) {
    e.preventDefault()
    setHata('')

    if (!altAlanBilgi.deger) {
      setHata(altAlanBilgi.hata || 'Alt alan adı bulunamadı.')
      return
    }

    setYukleniyor(true)
    try {
      const oturum = await firmaGirisYap(email, sifre, altAlanBilgi.deger)
      if (oturum.Subeler.length > 1) {
        // Birden fazla şubesi olan kullanıcı, oturum kaydedilmeden önce şube seçer.
        setBekleyenOturum(oturum)
        return
      }
      oturumuAyarla(oturum)
      navigate('/firma/dashboard', { replace: true })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'E-posta veya şifre hatalı.')
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <div className="giris-sayfa">
      <aside className="giris-marka" aria-hidden="true">
        <div className="giris-marka__logo">
          <span className="giris-marka__isaret">A</span>
          <span className="giris-marka__ad">AURIX</span>
        </div>
        <div className="giris-marka__metin">
          <h2>Kuyumculukta tüm işleriniz tek ekranda.</h2>
          <p>Stok, cari, alış-satış, kasa ve banka yönetimi; canlı altın ve döviz kurlarıyla birlikte.</p>
          <ul>
            <li>Gram, ayar ve fire takibi</li>
            <li>Çok şubeli, rol bazlı yetkilendirme</li>
            <li>Anlık raporlar ve kâr analizi</li>
          </ul>
        </div>
        <small>© Aurix — Kuyumcu ERP</small>
      </aside>
      {bekleyenOturum ? (
        <div className="giris-kutu">
          <div className="marka">AURIX</div>
          <h1>Şube seçin</h1>
          <p className="aciklama">Hangi şubede çalışacaksınız? Daha sonra üst çubuktan değiştirebilirsiniz.</p>
          <div className="giris-sube-liste">
            {bekleyenOturum.Subeler.map((s) => (
              <Button
                key={s.SubeId}
                variant={s.SubeId === bekleyenOturum.AktifSubeId ? 'primary' : 'outline'}
                onClick={() => {
                  oturumuAyarla({ ...bekleyenOturum, AktifSubeId: s.SubeId })
                  navigate('/firma/dashboard', { replace: true })
                }}
              >
                {s.SubeAdi}
              </Button>
            ))}
          </div>
        </div>
      ) : (
      <form className="giris-kutu" onSubmit={formuGonder}>
        <div className="marka">AURIX</div>
        <h1>Hoş geldiniz</h1>
        <p className="aciklama">
          {altAlanBilgi.deger
            ? `${altAlanBilgi.deger} hesabına giriş`
            : 'Alt alan adı çözülemedi'}
        </p>

        <FormField label="E-posta" htmlFor="email" zorunluMu>
          <Input
            id="email"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            autoComplete="username"
            required
          />
        </FormField>

        <FormField label="Şifre" htmlFor="sifre" zorunluMu>
          <Input
            id="sifre"
            type="password"
            value={sifre}
            onChange={(e) => setSifre(e.target.value)}
            autoComplete="current-password"
            required
          />
        </FormField>

        {(hata || altAlanBilgi.hata) && (
          <div className="hata">{hata || altAlanBilgi.hata}</div>
        )}

        <Button
          type="submit"
          variant="primary"
          loading={yukleniyor}
          disabled={!altAlanBilgi.deger}
        >
          Giriş Yap
        </Button>
        <p className="aciklama">
          <Link to={altAlanBilgi.deger ? `/sifremi-unuttum?altAlanAdi=${encodeURIComponent(altAlanBilgi.deger)}` : '/sifremi-unuttum'}>Şifremi unuttum</Link>
        </p>
      </form>
      )}
    </div>
  )
}

export default Login
