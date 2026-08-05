import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { useAuth } from '../../auth/AuthContext'
import {
  Badge,
  Card,
  CardBody,
  CardHeader,
  EmptyState,
  StatCard,
} from '../../components/ui'
import { kullanicilariGetir } from '../../services/KullaniciService'
import { SayfaKodlari, sayfaGorebilirMi } from '../../utils/yetkiYardimcisi'

function Dashboard() {
  const { oturum, aktifSube } = useAuth()
  const [kullaniciSayisi, setKullaniciSayisi] = useState<number | null>(null)

  const yoneticiMi =
    oturum?.Roller.some(
      (r) => r === 'Admin' || r === 'Yönetici' || r === 'Firma Sahibi',
    ) ?? false
  const ayarlarGorebilir =
    yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.AYARLAR)

  useEffect(() => {
    if (!ayarlarGorebilir) return
    let iptal = false
    async function yukle() {
      try {
        const liste = await kullanicilariGetir()
        if (!iptal) setKullaniciSayisi(liste.length)
      } catch {
        if (!iptal) setKullaniciSayisi(null)
      }
    }
    void yukle()
    return () => {
      iptal = true
    }
  }, [ayarlarGorebilir])

  const subeSayisi = oturum?.Subeler.length ?? 0

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Hoş geldiniz</h1>
          <p>
            {oturum?.AdSoyad || oturum?.KullaniciAdi || 'Kullanıcı'} ·{' '}
            {oturum?.FirmaAdi}
          </p>
        </div>
      </div>

      <section className="ax-stat-grid" style={{ gridTemplateColumns: 'repeat(4, minmax(0, 1fr))' }}>
        <StatCard
          baslik="Firma Bilgisi"
          deger={oturum?.FirmaAdi ?? '—'}
          aciklama={oturum?.AltAlanAdi ? `@${oturum.AltAlanAdi}` : 'Firma hesabı'}
          ikon="◆"
          trend={<span>Aktif oturum</span>}
        />
        <StatCard
          baslik="Aktif Şube"
          deger={aktifSube?.SubeAdi ?? '—'}
          aciklama={`${subeSayisi} şube tanımlı`}
          ikon="●"
          trend={<span>Çalışma birimi</span>}
        />
        <StatCard
          baslik="Kullanıcı Sayısı"
          deger={kullaniciSayisi ?? '—'}
          aciklama={ayarlarGorebilir ? 'Kayıtlı kullanıcılar' : 'Yetki gerekli'}
          ikon="◇"
          trend={<span className="ax-stat-card__trend--up">Panel erişimi</span>}
        />
        <StatCard
          baslik="Lisans Durumu"
          deger="Aktif"
          aciklama="Firma paneli erişimi açık"
          ikon="✓"
          trend={<span className="ax-stat-card__trend--up">Geçerli</span>}
        />
      </section>

      <section className="ax-dash-grid--3">
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Son İşlemler</h2>
          </CardHeader>
          <CardBody>
            <EmptyState
              baslik="İşlem kaydı yakında"
              aciklama="Firma paneli işlem geçmişi sonraki aşamada eklenecektir."
            />
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Sistem Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-status-list">
              <div className="ax-status-row">
                <span>Firma</span>
                <strong>{oturum?.FirmaAdi ?? '—'}</strong>
              </div>
              <div className="ax-status-row">
                <span>Kullanıcı</span>
                <strong>{oturum?.KullaniciAdi ?? '—'}</strong>
              </div>
              <div className="ax-status-row">
                <span>Aktif şube</span>
                <Badge variant="gold">{aktifSube?.SubeAdi ?? '—'}</Badge>
              </div>
              <div className="ax-status-row">
                <span>Rol</span>
                <Badge variant="info">
                  {oturum?.Roller.join(', ') || '—'}
                </Badge>
              </div>
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Duyurular</h2>
          </CardHeader>
          <CardBody>
            <EmptyState
              baslik="Duyuru yok"
              aciklama="Sistem duyuruları burada listelenecektir."
              aksiyon={
                ayarlarGorebilir ? (
                  <Link
                    to="/firma/ayarlar/firma"
                    className="ax-btn ax-btn--secondary ax-btn--sm"
                  >
                    Ayarlara Git
                  </Link>
                ) : undefined
              }
            />
          </CardBody>
        </Card>
      </section>
    </div>
  )
}

export default Dashboard
