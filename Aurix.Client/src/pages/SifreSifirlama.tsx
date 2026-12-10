import { useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { Button, FormField, Input } from '../components/ui'
import { API_TABAN_ADRESI } from '../services/apiAyarlari'
import { altAlanAdiAl, loginYoluOlustur } from '../utils/altAlanAdi'

async function mesajOku(yanit: Response, varsayilan: string): Promise<string> {
  try {
    type Govde = { mesaj?: string; Mesaj?: string; veri?: { mesaj?: string; Mesaj?: string } }
    const v = (await yanit.json()) as Govde
    // API zarfı: asıl mesaj veri içinde, üst düzey mesaj genel durum metnidir.
    return v.veri?.mesaj ?? v.veri?.Mesaj ?? v.mesaj ?? v.Mesaj ?? varsayilan
  } catch {
    return varsayilan
  }
}

async function postla(yol: string, govde: Record<string, string>, varsayilanHata: string): Promise<string> {
  const yanit = await fetch(`${API_TABAN_ADRESI}${yol}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(govde),
  })
  if (!yanit.ok) throw new Error(await mesajOku(yanit, varsayilanHata))
  return mesajOku(yanit, 'Tamamlandı.')
}

function altAlanBul(sorguAlt: string | null): string {
  if (sorguAlt) return sorguAlt
  try {
    return altAlanAdiAl()
  } catch {
    return ''
  }
}

/** E-posta ile şifre sıfırlama bağlantısı talebi. */
export function SifremiUnuttum() {
  const altAlan = useMemo(() => altAlanBul(null), [])
  const [email, setEmail] = useState('')
  const [hata, setHata] = useState('')
  const [bilgi, setBilgi] = useState('')
  const [yukleniyor, setYukleniyor] = useState(false)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setHata('')
    setBilgi('')
    if (!altAlan) return setHata('Alt alan adı çözülemedi.')
    setYukleniyor(true)
    try {
      setBilgi(await postla('/api/auth/sifremi-unuttum', { altAlanAdi: altAlan, email }, 'İstek gönderilemedi.'))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'İstek gönderilemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <div className="giris-sayfa">
      <form className="giris-kutu" onSubmit={gonder}>
        <div className="marka">AURIX</div>
        <h1>Şifremi unuttum</h1>
        <p className="aciklama">E-posta adresinizi girin; şifre sıfırlama bağlantısı gönderelim.</p>
        <FormField label="E-posta" htmlFor="sifreUnuttumEmail" zorunluMu>
          <Input
            id="sifreUnuttumEmail"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            autoComplete="username"
            required
          />
        </FormField>
        {hata && <div className="hata">{hata}</div>}
        {bilgi && <p className="aciklama">{bilgi}</p>}
        <Button type="submit" variant="primary" loading={yukleniyor} disabled={!altAlan}>
          Bağlantı gönder
        </Button>
        <p className="aciklama">
          <Link to={loginYoluOlustur(altAlan)}>Girişe dön</Link>
        </p>
      </form>
    </div>
  )
}

/** E-postadaki bağlantıdan yeni şifre belirleme. */
export function SifreSifirla() {
  const [sorgu] = useSearchParams()
  const token = sorgu.get('token') ?? ''
  const altAlan = useMemo(() => altAlanBul(sorgu.get('alt')), [sorgu])
  const [sifre, setSifre] = useState('')
  const [tekrar, setTekrar] = useState('')
  const [hata, setHata] = useState('')
  const [tamam, setTamam] = useState(false)
  const [yukleniyor, setYukleniyor] = useState(false)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setHata('')
    if (sifre !== tekrar) return setHata('Şifreler eşleşmiyor.')
    setYukleniyor(true)
    try {
      await postla('/api/auth/sifre-sifirla', { altAlanAdi: altAlan, token, yeniSifre: sifre }, 'Şifre güncellenemedi.')
      setTamam(true)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şifre güncellenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <div className="giris-sayfa">
      <form className="giris-kutu" onSubmit={gonder}>
        <div className="marka">AURIX</div>
        <h1>Yeni şifre belirle</h1>
        {tamam ? (
          <>
            <p className="aciklama">Şifreniz güncellendi. Yeni şifrenizle giriş yapabilirsiniz.</p>
            <Link to={loginYoluOlustur(altAlan)}>Girişe git</Link>
          </>
        ) : !token || !altAlan ? (
          <div className="hata">Sıfırlama bağlantısı geçersiz. Lütfen yeni bir bağlantı isteyin.</div>
        ) : (
          <>
            <p className="aciklama">En az 8 karakter; büyük harf, küçük harf ve rakam içermelidir.</p>
            <FormField label="Yeni şifre" htmlFor="yeniSifre" zorunluMu>
              <Input
                id="yeniSifre"
                type="password"
                value={sifre}
                onChange={(e) => setSifre(e.target.value)}
                autoComplete="new-password"
                required
              />
            </FormField>
            <FormField label="Yeni şifre (tekrar)" htmlFor="yeniSifreTekrar" zorunluMu>
              <Input
                id="yeniSifreTekrar"
                type="password"
                value={tekrar}
                onChange={(e) => setTekrar(e.target.value)}
                autoComplete="new-password"
                required
              />
            </FormField>
            {hata && <div className="hata">{hata}</div>}
            <Button type="submit" variant="primary" loading={yukleniyor}>
              Şifreyi güncelle
            </Button>
          </>
        )}
      </form>
    </div>
  )
}
