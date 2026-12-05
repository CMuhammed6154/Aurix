import { useState, type FormEvent } from 'react'
import {
  Button,
  Card,
  CardBody,
  CardHeader,
  FormField,
  Input,
  useToast,
} from '../../components/ui'
import { useAuth } from '../../auth/AuthContext'
import { kendiSifremiDegistir } from '../../services/KullaniciService'

function ProfilSayfa() {
  const toast = useToast()
  const { oturum, aktifSube } = useAuth()
  const [mevcut, setMevcut] = useState('')
  const [yeni, setYeni] = useState('')
  const [tekrar, setTekrar] = useState('')
  const [hata, setHata] = useState('')
  const [islemde, setIslemde] = useState(false)

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setHata('')
    if (!mevcut || !yeni) {
      setHata('Mevcut ve yeni parola zorunludur.')
      return
    }
    if (yeni !== tekrar) {
      setHata('Yeni parola ve tekrarı aynı olmalıdır.')
      return
    }
    setIslemde(true)
    try {
      await kendiSifremiDegistir(mevcut, yeni)
      toast.basari('Parolanız değiştirildi.')
      setMevcut('')
      setYeni('')
      setTekrar('')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Parola değiştirilemedi.')
    } finally {
      setIslemde(false)
    }
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Profilim</h1>
          <p>Hesap bilgilerinizi görüntüleyin ve parolanızı değiştirin.</p>
        </div>
      </div>

      <div className="ax-dash-grid">
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Hesap Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              <div>
                <div className="ax-text-muted">Ad Soyad</div>
                <div>{oturum?.AdSoyad || '—'}</div>
              </div>
              <div>
                <div className="ax-text-muted">E-posta</div>
                <div>{oturum?.Email || '—'}</div>
              </div>
              <div>
                <div className="ax-text-muted">Firma</div>
                <div>{oturum?.FirmaAdi || '—'}</div>
              </div>
              <div>
                <div className="ax-text-muted">Aktif Şube</div>
                <div>{aktifSube?.SubeAdi || '—'}</div>
              </div>
              <div>
                <div className="ax-text-muted">Roller</div>
                <div>{oturum?.Roller?.join(', ') || '—'}</div>
              </div>
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Parola Değiştir</h2>
          </CardHeader>
          <CardBody>
            <form onSubmit={(e) => void kaydet(e)} className="ax-form-stack">
              {hata && <div className="hata">{hata}</div>}
              <FormField label="Mevcut parola" htmlFor="mevcutSifre">
                <Input
                  id="mevcutSifre"
                  type="password"
                  autoComplete="current-password"
                  value={mevcut}
                  onChange={(e) => setMevcut(e.target.value)}
                />
              </FormField>
              <FormField label="Yeni parola" htmlFor="yeniSifre">
                <Input
                  id="yeniSifre"
                  type="password"
                  autoComplete="new-password"
                  value={yeni}
                  onChange={(e) => setYeni(e.target.value)}
                />
              </FormField>
              <FormField label="Yeni parola (tekrar)" htmlFor="tekrarSifre">
                <Input
                  id="tekrarSifre"
                  type="password"
                  autoComplete="new-password"
                  value={tekrar}
                  onChange={(e) => setTekrar(e.target.value)}
                />
              </FormField>
              <div>
                <Button type="submit" variant="primary" disabled={islemde}>
                  {islemde ? 'Kaydediliyor…' : 'Parolayı Değiştir'}
                </Button>
              </div>
            </form>
          </CardBody>
        </Card>
      </div>
    </div>
  )
}

export default ProfilSayfa
