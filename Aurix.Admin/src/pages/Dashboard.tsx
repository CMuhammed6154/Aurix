import { useEffect, useState } from 'react'
import Bildirim from '../components/Bildirim'
import type { Dashboard as DashboardVeri } from '../models/Dashboard'
import { dashboardGetir } from '../services/DashboardServisi'
import { tarihGoster, tarihSaatGoster } from '../utils/tarihYardimcisi'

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
        if (!iptal) {
          setVeri(dashboard)
        }
      } catch {
        if (!iptal) {
          setHata('Dashboard verileri yüklenemedi. API çalışıyor mu kontrol edin.')
          setVeri(bosDashboard)
        }
      } finally {
        if (!iptal) {
          setYukleniyor(false)
        }
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [])

  return (
    <div className="sayfa">
      <Bildirim tip="hata" mesaj={hata} />
      {yukleniyor && <p className="bolum-aciklama">Yükleniyor...</p>}

      <section className="kart-izgara">
        <article className="ozet-kart">
          <h2>Toplam Firma</h2>
          <p className="ozet-deger">{veri.ToplamFirma}</p>
        </article>
        <article className="ozet-kart">
          <h2>Aktif Firma</h2>
          <p className="ozet-deger">{veri.AktifFirma}</p>
        </article>
        <article className="ozet-kart">
          <h2>Pasif Firma</h2>
          <p className="ozet-deger">{veri.PasifFirma}</p>
        </article>
        <article className="ozet-kart">
          <h2>Aktif Lisans</h2>
          <p className="ozet-deger">{veri.AktifLisans}</p>
        </article>
      </section>

      <section className="panel-bolum">
        <h2>Yaklaşan Lisans Bitişleri</h2>
        <div className="tablo-sarici">
          <table>
            <thead>
              <tr>
                <th>Firma</th>
                <th>Paket Adı</th>
                <th>Bitiş Tarihi</th>
                <th>Durum</th>
              </tr>
            </thead>
            <tbody>
              {veri.YaklasanLisanslar.length === 0 ? (
                <tr>
                  <td colSpan={4} className="bos-satir">
                    Kayıt bulunamadı.
                  </td>
                </tr>
              ) : (
                veri.YaklasanLisanslar.map((lisans, index) => (
                  <tr key={`${lisans.FirmaId}-${lisans.PaketAdi}-${index}`}>
                    <td>{lisans.FirmaAdi}</td>
                    <td>{lisans.PaketAdi}</td>
                    <td>{tarihGoster(lisans.BitisTarihi)}</td>
                    <td>{lisans.AktifMi ? 'Aktif' : 'Pasif'}</td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>

      <section className="panel-bolum">
        <h2>Son Oluşturulan Firmalar</h2>
        <div className="tablo-sarici">
          <table>
            <thead>
              <tr>
                <th>Firma Adı</th>
                <th>Alt Alan Adı</th>
                <th>Durum</th>
                <th>Oluşturma Tarihi</th>
              </tr>
            </thead>
            <tbody>
              {veri.SonFirmalar.length === 0 ? (
                <tr>
                  <td colSpan={4} className="bos-satir">
                    Kayıt bulunamadı.
                  </td>
                </tr>
              ) : (
                veri.SonFirmalar.map((firma, index) => (
                  <tr key={`${firma.AltAlanAdi}-${index}`}>
                    <td>{firma.FirmaAdi}</td>
                    <td>{firma.AltAlanAdi}</td>
                    <td>{firma.AktifMi ? 'Aktif' : 'Pasif'}</td>
                    <td>{tarihSaatGoster(firma.OlusturmaTarihi)}</td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>

      <section className="panel-bolum">
        <h2>Son Sistem İşlemleri</h2>
        <div className="tablo-sarici">
          <table>
            <thead>
              <tr>
                <th>İşlem</th>
                <th>Açıklama</th>
                <th>Yönetici</th>
                <th>Tarih</th>
              </tr>
            </thead>
            <tbody>
              {veri.SonSistemIslemleri.length === 0 ? (
                <tr>
                  <td colSpan={4} className="bos-satir">
                    Kayıt bulunamadı.
                  </td>
                </tr>
              ) : (
                veri.SonSistemIslemleri.map((islem) => (
                  <tr key={islem.Id}>
                    <td>{islem.Islem}</td>
                    <td>{islem.Aciklama}</td>
                    <td>{islem.KullaniciAdi || '—'}</td>
                    <td>{tarihSaatGoster(islem.OlusturmaTarihi)}</td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  )
}

export default Dashboard
