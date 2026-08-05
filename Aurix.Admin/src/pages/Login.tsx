import { useState } from 'react'
import type { FormEvent } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import { Button, FormField, Input } from '../components/ui'
import { girisYap } from '../services/KimlikServisi'
import { tokenVarMi } from '../services/oturumDeposu'

function Login() {
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [sifre, setSifre] = useState('')
  const [hata, setHata] = useState('')
  const [yukleniyor, setYukleniyor] = useState(false)

  if (tokenVarMi()) {
    return <Navigate to="/yonetim" replace />
  }

  async function formuGonder(e: FormEvent) {
    e.preventDefault()
    setHata('')
    setYukleniyor(true)

    try {
      await girisYap(email, sifre)
      navigate('/yonetim', { replace: true })
    } catch {
      setHata('E-posta veya şifre hatalı.')
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <div className="giris-sayfa">
      <form className="giris-kutu" onSubmit={formuGonder}>
        <div className="marka">AURIX</div>
        <h1>Yönetim Paneli</h1>
        <p className="aciklama">Sistem yöneticisi girişi</p>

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

        {hata && <div className="hata">{hata}</div>}

        <Button type="submit" variant="primary" loading={yukleniyor}>
          Giriş Yap
        </Button>
      </form>
    </div>
  )
}

export default Login
