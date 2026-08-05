import { useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { Button, FormField, Input } from '../components/ui'
import { firmaGirisYap } from '../services/FirmaAuthService'
import { altAlanAdiAl } from '../utils/altAlanAdi'

function Login() {
  const navigate = useNavigate()
  const { girisYapildi, oturumuAyarla } = useAuth()
  const [email, setEmail] = useState('')
  const [sifre, setSifre] = useState('')
  const [hata, setHata] = useState('')
  const [yukleniyor, setYukleniyor] = useState(false)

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

  if (girisYapildi) {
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
      <form className="giris-kutu" onSubmit={formuGonder}>
        <div className="marka">AURIX</div>
        <h1>Firma Girişi</h1>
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
      </form>
    </div>
  )
}

export default Login
