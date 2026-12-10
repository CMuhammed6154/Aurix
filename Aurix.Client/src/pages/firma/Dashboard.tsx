import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { useAuth } from '../../auth/AuthContext'
import {
  Badge,
  Card,
  CardBody,
  CardHeader,
  EmptyState,
  Loading,
  StatCard,
} from '../../components/ui'
import type { Bildirim } from '../../models/Bildirim'
import DashboardAnaliz from '../../components/dashboard/DashboardAnaliz'
import { bildirimleriGetir } from '../../services/BildirimService'
import { kullanicilariGetir } from '../../services/KullaniciService'
import { raporOzetGetir, type RaporOzet } from '../../services/RaporService'
import { paraFormat } from '../../hooks/useRaporFiltre'
import { SayfaKodlari, firmaYoneticiMi, sayfaGorebilirMi } from '../../utils/yetkiYardimcisi'

function tarihKisa(deger: string): string {
  try {
    return new Intl.DateTimeFormat('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
    }).format(new Date(deger))
  } catch {
    return deger
  }
}

function Dashboard() {
  const { oturum, aktifSube } = useAuth()
  const [kullaniciSayisi, setKullaniciSayisi] = useState<number | null>(null)
  const [duyurular, setDuyurular] = useState<Bildirim[]>([])
  const [duyuruYukleniyor, setDuyuruYukleniyor] = useState(true)
  const [raporOzet, setRaporOzet] = useState<RaporOzet | null>(null)
  const [raporYukleniyor, setRaporYukleniyor] = useState(false)
  const [raporHata, setRaporHata] = useState<string | null>(null)

  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)
  const ayarlarGorebilir =
    yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.AYARLAR)
  const raporGorebilir =
    yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.RAPOR)
  const kurGorebilir =
    yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, SayfaKodlari.KUR)

  useEffect(() => {
    let iptal = false

    async function yukle() {
      setDuyuruYukleniyor(true)
      try {
        const bildirim = await bildirimleriGetir()
        if (!iptal) setDuyurular(Array.isArray(bildirim?.Ogeler) ? bildirim.Ogeler.slice(0, 5) : [])
      } catch {
        if (!iptal) setDuyurular([])
      } finally {
        if (!iptal) setDuyuruYukleniyor(false)
      }

      if (raporGorebilir) {
        setRaporYukleniyor(true)
        setRaporHata(null)
        try {
          const ozet = await raporOzetGetir()
          if (!iptal) setRaporOzet(ozet)
        } catch (e) {
          if (!iptal) {
            setRaporOzet(null)
            setRaporHata(e instanceof Error ? e.message : 'Özet verileri alınamadı.')
          }
        } finally {
          if (!iptal) setRaporYukleniyor(false)
        }
      } else {
        setRaporOzet(null)
        setRaporHata(null)
        setRaporYukleniyor(false)
      }

      if (!ayarlarGorebilir) return
      try {
        const liste = await kullanicilariGetir()
        if (!iptal) setKullaniciSayisi(Array.isArray(liste) ? liste.length : 0)
      } catch {
        if (!iptal) setKullaniciSayisi(null)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [ayarlarGorebilir, raporGorebilir])

  const subeSayisi = oturum?.Subeler?.length ?? 0

  const bugunMetni = new Intl.DateTimeFormat('tr-TR', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
    weekday: 'long',
  }).format(new Date())

  const izinli = (kod: string) => yoneticiMi || sayfaGorebilirMi(oturum?.Yetkiler, kod)
  const hizliIslemler = [
    izinli(SayfaKodlari.SATIS) && {
      yol: '/firma/satis/yeni',
      etiket: 'Yeni satış',
      aciklama: 'Satış belgesi oluştur',
    },
    izinli(SayfaKodlari.ALIS) && {
      yol: '/firma/alis/yeni',
      etiket: 'Yeni alış',
      aciklama: 'Alış belgesi oluştur',
    },
    izinli(SayfaKodlari.CARI) && {
      yol: '/firma/cari/yeni',
      etiket: 'Yeni cari',
      aciklama: 'Müşteri veya tedarikçi ekle',
    },
    izinli(SayfaKodlari.URUN) && {
      yol: '/firma/urunler/yeni',
      etiket: 'Yeni ürün',
      aciklama: 'Ürün kartı oluştur',
    },
    izinli(SayfaKodlari.TAMIR) && {
      yol: '/firma/tamir/yeni',
      etiket: 'Yeni tamir',
      aciklama: 'Tamir kaydı aç',
    },
  ].filter((x): x is { yol: string; etiket: string; aciklama: string } => Boolean(x))

  const fallbackKartlar = (
    <section className="ax-stat-grid">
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
  )

  return (
    <div className="ax-page">
      <section className="ax-dash-hero">
        <div>
          <p className="ax-dash-hero__tarih">{bugunMetni}</p>
          <h1>Hoş geldiniz, {oturum?.AdSoyad || oturum?.KullaniciAdi || 'Kullanıcı'}</h1>
          <p className="ax-dash-hero__alt">
            {oturum?.FirmaAdi}
            {aktifSube?.SubeAdi ? ` · ${aktifSube.SubeAdi}` : ''}
          </p>
        </div>
        {kurGorebilir && (
          <Link to="/firma/kur" className="ax-btn ax-btn--primary">
            Canlı kurları aç
          </Link>
        )}
      </section>

      {hizliIslemler.length > 0 && (
        <section className="ax-hizli-islem" aria-label="Hızlı işlemler">
          {hizliIslemler.map((h) => (
            <Link key={h.yol} to={h.yol} className="ax-hizli-islem__oge">
              <span className="ax-hizli-islem__artı" aria-hidden>
                +
              </span>
              <span>
                <strong>{h.etiket}</strong>
                <small>{h.aciklama}</small>
              </span>
            </Link>
          ))}
        </section>
      )}
      {raporGorebilir && raporHata ? <div className="hata">{raporHata}</div> : null}
      {raporGorebilir && raporYukleniyor ? (
        <Loading blokMu metin="Özet yükleniyor…" />
      ) : null}

      {raporGorebilir && raporOzet ? (
        <section className="ax-stat-grid">
          <StatCard
            baslik="Bugün satış"
            deger={paraFormat(raporOzet.BugunSatisToplam)}
            aciklama={`${raporOzet.BugunSatisAdet ?? 0} belge`}
            ikon="◆"
            trend={
              <Link to="/firma/raporlar/satis" className="ax-stat-card__trend--up">
                Rapor
              </Link>
            }
          />
          <StatCard
            baslik="Bugün alış"
            deger={paraFormat(raporOzet.BugunAlisToplam)}
            aciklama={`${raporOzet.BugunAlisAdet ?? 0} belge`}
            ikon="◇"
            trend={
              <Link to="/firma/raporlar/alis" className="ax-stat-card__trend--up">
                Rapor
              </Link>
            }
          />
          <StatCard
            baslik="Tahsilat / Ödeme"
            deger={paraFormat(raporOzet.BugunTahsilat)}
            aciklama={`Ödeme ${paraFormat(raporOzet.BugunOdeme)}`}
            ikon="●"
            trend={
              <Link to="/firma/raporlar/kasa" className="ax-stat-card__trend--up">
                Kasa
              </Link>
            }
          />
          <StatCard
            baslik="Kasa / Açık tamir"
            deger={paraFormat(raporOzet.KasaToplamBakiye)}
            aciklama={`${raporOzet.AcikTamirSayisi ?? 0} açık tamir · ${raporOzet.SifirStokluUrunSayisi ?? 0} sıfır stok`}
            ikon="▣"
            trend={
              <Link to="/firma/raporlar" className="ax-stat-card__trend--up">
                Genel bakış
              </Link>
            }
          />
        </section>
      ) : (
        !raporYukleniyor && !raporHata && fallbackKartlar
      )}

      {raporGorebilir && !raporYukleniyor && raporHata ? (
        <EmptyState
          baslik="Özet yüklenemedi"
          aciklama="Bu durum boş veri değil; sunucu veya yetki hatası olabilir. Sayfayı yenileyin."
        />
      ) : null}

      <DashboardAnaliz raporOzet={raporOzet} satisGorebilir={izinli(SayfaKodlari.SATIS)} kurGorebilir={kurGorebilir} kasaGorebilir={izinli(SayfaKodlari.KASA)} bankaGorebilir={izinli(SayfaKodlari.BANKA)} stokGorebilir={izinli(SayfaKodlari.STOK)} />

      <section className="ax-dash-grid--3">
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Kısayollar</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-kisayol-liste">
              {kurGorebilir && <Link to="/firma/kur">Canlı altın ve döviz kurları</Link>}
              {raporGorebilir && <Link to="/firma/raporlar">Raporlar — genel bakış</Link>}
              {izinli(SayfaKodlari.STOK) && <Link to="/firma/stok">Stok durumu</Link>}
              {izinli(SayfaKodlari.KASA) && <Link to="/firma/kasa">Kasa hareketleri</Link>}
              {izinli(SayfaKodlari.BANKA) && <Link to="/firma/banka">Banka hesapları</Link>}
            </div>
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
                  {(oturum?.Roller ?? []).join(', ') || '—'}
                </Badge>
              </div>
              {raporGorebilir && raporOzet ? (
                <div className="ax-status-row">
                  <span>Cari / Ürün</span>
                  <strong>
                    {raporOzet.CariSayisi ?? 0} / {raporOzet.UrunSayisi ?? 0}
                  </strong>
                </div>
              ) : null}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Duyurular</h2>
          </CardHeader>
          <CardBody>
            {duyuruYukleniyor ? (
              <Loading metin="Duyurular yükleniyor…" />
            ) : duyurular.length === 0 ? (
              <EmptyState
                baslik="Duyuru yok"
                aciklama="Firma içi paylaşılan duyurular burada görünür."
                aksiyon={
                  ayarlarGorebilir ? (
                    <Link
                      to="/firma/duyurular"
                      className="ax-btn ax-btn--secondary ax-btn--sm"
                    >
                      Duyuru paylaş
                    </Link>
                  ) : undefined
                }
              />
            ) : (
              <div className="ax-bildirim-yonetim-liste" style={{ border: 'none' }}>
                {duyurular.map((b) => (
                  <div
                    key={b.Id}
                    className="ax-bildirim-yonetim-oge"
                    style={{ paddingLeft: 0, paddingRight: 0 }}
                  >
                    <div className="ax-bildirim-yonetim-oge__ust">
                      <strong>{b.Baslik}</strong>
                      <span className="ax-bildirim-yonetim-oge__meta" style={{ marginTop: 0 }}>
                        {tarihKisa(b.OlusturmaTarihi)}
                      </span>
                    </div>
                    {b.Mesaj && (
                      <p className="ax-bildirim-yonetim-oge__mesaj">{b.Mesaj}</p>
                    )}
                  </div>
                ))}
                {ayarlarGorebilir && (
                  <div style={{ marginTop: 12 }}>
                    <Link
                      to="/firma/duyurular"
                      className="ax-btn ax-btn--secondary ax-btn--sm"
                    >
                      Tüm duyurular
                    </Link>
                  </div>
                )}
              </div>
            )}
          </CardBody>
        </Card>
      </section>
    </div>
  )
}

export default Dashboard


