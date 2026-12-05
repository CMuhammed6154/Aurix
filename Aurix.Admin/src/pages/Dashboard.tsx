import { useEffect, useState } from 'react'
import Bildirim from '../components/Bildirim'
import {
  Badge,
  Card,
  CardBody,
  CardHeader,
  EmptyState,
  Loading,
  StatCard,
} from '../components/ui'
import type { Dashboard as DashboardVeri } from '../models/Dashboard'
import { dashboardGetir } from '../services/DashboardServisi'
import { tarihGoster, tarihSaatGoster } from '../utils/tarihYardimcisi'

/** Dashboard listelerinde gösterilecek en fazla kayıt. */
const SON_KAYIT_SAYISI = 5

const bosDashboard: DashboardVeri = {
  ToplamFirma: 0,
  AktifFirma: 0,
  PasifFirma: 0,
  ToplamSistemYoneticisi: 0,
  AktifLisans: 0,
  YaklasanLisanslar: [],
  SonFirmalar: [],
  SonSistemIslemleri: [],
}

function Dashboard() {
  const [veri, setVeri] = useState<DashboardVeri>(bosDashboard)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const dashboard = await dashboardGetir()
        if (!iptal) setVeri(dashboard)
      } catch {
        if (!iptal) {
          // Gerçek hata ≠ boş KPI: sıfır kartları gösterme, yalnızca hata durumu.
          setHata('Dashboard verileri yüklenemedi. API çalışıyor mu kontrol edin.')
          setVeri(bosDashboard)
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [])

  const aktifOran =
    veri.ToplamFirma > 0
      ? Math.round((veri.AktifFirma / veri.ToplamFirma) * 100)
      : 0

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />
      {yukleniyor && <Loading blokMu metin="Dashboard yükleniyor…" />}

      {!yukleniyor && hata ? (
        <EmptyState
          baslik="Dashboard yüklenemedi"
          aciklama="Sunucu veya API bağlantısı kontrol edildikten sonra sayfayı yenileyin."
        />
      ) : null}

      {!yukleniyor && !hata && (
        <>
          <section className="ax-stat-grid ax-stat-grid--5">
            <StatCard
              baslik="Toplam Firma"
              deger={veri.ToplamFirma}
              aciklama="Kayıtlı tüm firmalar"
              ikon="◆"
              trend={<span>Portföy büyüklüğü</span>}
            />
            <StatCard
              baslik="Aktif Firma"
              deger={veri.AktifFirma}
              aciklama="Hizmet alan firmalar"
              ikon="●"
              trend={
                <span className="ax-stat-card__trend--up">
                  %{aktifOran} aktif oran
                </span>
              }
            />
            <StatCard
              baslik="Pasif Firma"
              deger={veri.PasifFirma}
              aciklama="Askıya alınan kayıtlar"
              ikon="○"
              trend={<span>İzleme gerekli</span>}
            />
            <StatCard
              baslik="Aktif Lisans"
              deger={veri.AktifLisans}
              aciklama="Geçerli lisans adedi"
              ikon="◇"
              trend={<span className="ax-stat-card__trend--up">Canlı</span>}
            />
            <StatCard
              baslik="Yaklaşan Bitiş"
              deger={veri.YaklasanLisanslar.length}
              aciklama="Yakında dolacak lisanslar"
              ikon="!"
              trend={
                <span className="ax-stat-card__trend--warn">
                  Yenileme takibi
                </span>
              }
            />
          </section>

          <section className="ax-dash-grid--3">
            <Card>
              <CardHeader>
                <h2 className="ax-text-h3">Son Firmalar</h2>
              </CardHeader>
              <CardBody>
                {veri.SonFirmalar.length === 0 ? (
                  <EmptyState baslik="Firma yok" aciklama="Henüz kayıt oluşturulmadı." />
                ) : (
                  <div className="ax-table-wrap">
                    <table className="ax-table">
                      <thead>
                        <tr>
                          <th>Firma</th>
                          <th>Alt Alan</th>
                          <th>Durum</th>
                          <th>Tarih</th>
                        </tr>
                      </thead>
                      <tbody>
                        {veri.SonFirmalar.slice(0, SON_KAYIT_SAYISI).map((firma, index) => (
                          <tr key={`${firma.AltAlanAdi}-${index}`}>
                            <td>{firma.FirmaAdi}</td>
                            <td>{firma.AltAlanAdi}</td>
                            <td>
                              <Badge variant={firma.AktifMi ? 'success' : 'neutral'}>
                                {firma.AktifMi ? 'Aktif' : 'Pasif'}
                              </Badge>
                            </td>
                            <td>{tarihSaatGoster(firma.OlusturmaTarihi)}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </CardBody>
            </Card>

            <Card>
              <CardHeader>
                <h2 className="ax-text-h3">Son İşlemler</h2>
                <span className="ax-text-caption">Son {SON_KAYIT_SAYISI} kayıt</span>
              </CardHeader>
              <CardBody>
                {veri.SonSistemIslemleri.length === 0 ? (
                  <EmptyState baslik="İşlem yok" aciklama="Sistem hareketi bulunamadı." />
                ) : (
                  <div className="ax-table-wrap">
                    <table className="ax-table">
                      <thead>
                        <tr>
                          <th>İşlem</th>
                          <th>Yönetici</th>
                          <th>Tarih</th>
                        </tr>
                      </thead>
                      <tbody>
                        {veri.SonSistemIslemleri.slice(0, SON_KAYIT_SAYISI).map((islem) => (
                          <tr key={islem.Id}>
                            <td>
                              <div>{islem.Islem}</div>
                              <div className="ax-text-caption ax-kisalt-2">{islem.Aciklama}</div>
                            </td>
                            <td>{islem.KullaniciAdi || '—'}</td>
                            <td>{tarihSaatGoster(islem.OlusturmaTarihi)}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </CardBody>
            </Card>

            <Card>
              <CardHeader>
                <h2 className="ax-text-h3">Sistem Durumu</h2>
              </CardHeader>
              <CardBody>
                <div className="ax-status-list">
                  <div className="ax-status-row">
                    <span>API bağlantısı</span>
                    <Badge variant={hata ? 'danger' : 'success'}>
                      {hata ? 'Uyarı' : 'Sağlıklı'}
                    </Badge>
                  </div>
                  <div className="ax-status-row">
                    <span>Sistem yöneticisi</span>
                    <Badge variant="gold">{veri.ToplamSistemYoneticisi}</Badge>
                  </div>
                  <div className="ax-status-row">
                    <span>Aktif lisans</span>
                    <Badge variant="info">{veri.AktifLisans}</Badge>
                  </div>
                  <div className="ax-status-row">
                    <span>Yaklaşan lisans bitişi</span>
                    <Badge
                      variant={
                        veri.YaklasanLisanslar.length > 0 ? 'warning' : 'success'
                      }
                    >
                      {veri.YaklasanLisanslar.length}
                    </Badge>
                  </div>
                </div>

                {veri.YaklasanLisanslar.length > 0 && (
                  <div className="ax-table-wrap" style={{ marginTop: 16 }}>
                    <table className="ax-table">
                      <thead>
                        <tr>
                          <th>Firma</th>
                          <th>Paket</th>
                          <th>Bitiş</th>
                        </tr>
                      </thead>
                      <tbody>
                        {veri.YaklasanLisanslar.slice(0, 5).map((lisans, index) => (
                          <tr key={`${lisans.FirmaId}-${lisans.PaketAdi}-${index}`}>
                            <td>{lisans.FirmaAdi}</td>
                            <td>{lisans.PaketAdi}</td>
                            <td>{tarihGoster(lisans.BitisTarihi)}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </CardBody>
            </Card>
          </section>
        </>
      )}
    </div>
  )
}

export default Dashboard
