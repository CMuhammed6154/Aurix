import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Badge, Card, CardBody, CardHeader, EmptyState, Loading } from '../ui'
import type { KurListe } from '../../models/Kur'
import type { SatisListe } from '../../models/Satis'
import { paraFormat } from '../../hooks/useRaporFiltre'
import { bankaHesaplariGetir } from '../../services/BankaService'
import { kasalariGetir } from '../../services/KasaService'
import { kurGuncelListele } from '../../services/KurService'
import type { RaporOzet } from '../../services/RaporService'
import { satislariGetir } from '../../services/SatisService'
import { uyarilariGetir, type Uyari } from '../../services/UyariService'

type Props = {
  raporOzet: RaporOzet | null
  satisGorebilir: boolean
  kurGorebilir: boolean
  kasaGorebilir: boolean
  bankaGorebilir: boolean
  stokGorebilir: boolean
}

const GUN_ETIKETI = new Intl.DateTimeFormat('tr-TR', { weekday: 'short' })

function gunEtiketi(tarih: string): string {
  const d = new Date(tarih)
  return Number.isNaN(d.getTime()) ? tarih : GUN_ETIKETI.format(d)
}

function tarihKisa(deger: string): string {
  const d = new Date(deger)
  return Number.isNaN(d.getTime())
    ? deger
    : new Intl.DateTimeFormat('tr-TR', { day: '2-digit', month: '2-digit' }).format(d)
}

function durumBadge(durum: string) {
  if (durum === 'Tamamlandi') return <Badge variant="success">Tamamlandı</Badge>
  if (durum === 'Iptal') return <Badge variant="danger">İptal</Badge>
  return <Badge variant="warning">Taslak</Badge>
}

/** Son 7 gün alış / satış — API'den gelen gerçek seri (SVG, ek paket yok). */
function SatisAlisGrafik({ ozet }: { ozet: RaporOzet }) {
  const satis = ozet.Son7GunSatis
  const alis = ozet.Son7GunAlis
  const gunler = satis.length >= alis.length ? satis : alis
  if (gunler.length === 0) {
    return <EmptyState baslik="Veri yok" aciklama="Son 7 günde alış veya satış kaydı bulunmuyor." />
  }

  const alisBul = (t: string) => alis.find((a) => a.Tarih === t)?.Tutar ?? 0
  const satisBul = (t: string) => satis.find((a) => a.Tarih === t)?.Tutar ?? 0
  const enBuyuk = Math.max(1, ...gunler.flatMap((g) => [satisBul(g.Tarih), alisBul(g.Tarih)]))

  return (
    <div className="ax-dash-grafik" role="img" aria-label="Son 7 gün alış ve satış tutarları">
      <div className="ax-dash-grafik__sutunlar">
        {gunler.map((g) => {
          const s = satisBul(g.Tarih)
          const a = alisBul(g.Tarih)
          return (
            <div key={g.Tarih} className="ax-dash-grafik__gun" title={`${tarihKisa(g.Tarih)} — Satış ${paraFormat(s)} · Alış ${paraFormat(a)}`}>
              <div className="ax-dash-grafik__cubuklar">
                <span className="ax-dash-grafik__cubuk ax-dash-grafik__cubuk--satis" style={{ height: `${(s / enBuyuk) * 100}%` }} />
                <span className="ax-dash-grafik__cubuk ax-dash-grafik__cubuk--alis" style={{ height: `${(a / enBuyuk) * 100}%` }} />
              </div>
              <span className="ax-dash-grafik__etiket">{gunEtiketi(g.Tarih)}</span>
            </div>
          )
        })}
      </div>
      <div className="ax-dash-grafik__aciklama">
        <span><i className="ax-dash-grafik__nokta ax-dash-grafik__nokta--satis" /> Satış</span>
        <span><i className="ax-dash-grafik__nokta ax-dash-grafik__nokta--alis" /> Alış</span>
        <span className="ax-dash-grafik__tepe">En yüksek: {paraFormat(enBuyuk)}</span>
      </div>
    </div>
  )
}

type Bakiye = { ad: string; paraBirimi: string; bakiye: number }

function paraBirimiToplam(liste: Bakiye[]): [string, number][] {
  const m = new Map<string, number>()
  for (const b of liste) m.set(b.paraBirimi, (m.get(b.paraBirimi) ?? 0) + b.bakiye)
  return [...m.entries()]
}

function BakiyeKarti({ baslik, liste, yol }: { baslik: string; liste: Bakiye[] | null; yol: string }) {
  return (
    <Card>
      <CardHeader>
        <h2 className="ax-text-h3">{baslik}</h2>
      </CardHeader>
      <CardBody>
        {liste === null ? (
          <Loading metin="Yükleniyor…" />
        ) : liste.length === 0 ? (
          <EmptyState baslik="Kayıt yok" aciklama="Tanımlı aktif hesap bulunmuyor." />
        ) : (
          <>
            <div className="ax-dash-toplamlar">
              {paraBirimiToplam(liste).map(([pb, tutar]) => (
                <div key={pb}>
                  <small>Toplam {pb}</small>
                  <strong>{paraFormat(tutar)}</strong>
                </div>
              ))}
            </div>
            <ul className="ax-dash-uyari-liste">
              {liste.slice(0, 5).map((b, i) => (
                <li key={`${b.ad}-${i}`}>
                  <div>
                    <strong>{b.ad}</strong>
                  </div>
                  <span>
                    {paraFormat(b.bakiye)} {b.paraBirimi}
                  </span>
                </li>
              ))}
            </ul>
          </>
        )}
        <div className="ax-dash-alt-link">
          <Link to={yol}>Tümünü gör →</Link>
        </div>
      </CardBody>
    </Card>
  )
}

function DashboardAnaliz({
  raporOzet,
  satisGorebilir,
  kurGorebilir,
  kasaGorebilir,
  bankaGorebilir,
  stokGorebilir,
}: Props) {
  const [kasalar, setKasalar] = useState<Bakiye[] | null>(null)
  const [bankalar, setBankalar] = useState<Bakiye[] | null>(null)
  const [kurlar, setKurlar] = useState<KurListe[] | null>(null)
  const [satislar, setSatislar] = useState<SatisListe[] | null>(null)
  const [uyarilar, setUyarilar] = useState<Uyari[] | null>(null)

  useEffect(() => {
    let iptal = false
    if (kurGorebilir) {
      kurGuncelListele()
        .then((k) => !iptal && setKurlar(k))
        .catch(() => !iptal && setKurlar([]))
    }
    if (satisGorebilir) {
      satislariGetir({ sayfa: 1, sayfaBoyutu: 6 })
        .then((s) => !iptal && setSatislar(s.veriler))
        .catch(() => !iptal && setSatislar([]))
    }
    if (kasaGorebilir) {
      kasalariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 100 })
        .then((k) => !iptal && setKasalar(k.veriler.map((x) => ({ ad: x.KasaAdi, paraBirimi: x.ParaBirimi, bakiye: x.Bakiye }))))
        .catch(() => !iptal && setKasalar([]))
    }
    if (bankaGorebilir) {
      bankaHesaplariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 100 })
        .then((k) => !iptal && setBankalar(k.veriler.map((x) => ({ ad: `${x.BankaAdi} · ${x.HesapAdi}`, paraBirimi: x.ParaBirimi, bakiye: x.Bakiye }))))
        .catch(() => !iptal && setBankalar([]))
    }
    uyarilariGetir()
      .then((u) => !iptal && setUyarilar(u))
      .catch(() => !iptal && setUyarilar([]))
    return () => {
      iptal = true
    }
  }, [kurGorebilir, satisGorebilir, kasaGorebilir, bankaGorebilir])

  return (
    <>
      <section className="ax-dash-analiz">
        {raporOzet && (
          <Card>
            <CardHeader>
              <h2 className="ax-text-h3">Alış / Satış — son 7 gün</h2>
            </CardHeader>
            <CardBody>
              <SatisAlisGrafik ozet={raporOzet} />
            </CardBody>
          </Card>
        )}

        {kurGorebilir && (
          <Card>
            <CardHeader>
              <h2 className="ax-text-h3">Altın ve döviz kurları</h2>
            </CardHeader>
            <CardBody>
              {kurlar === null ? (
                <Loading metin="Kurlar yükleniyor…" />
              ) : kurlar.length === 0 ? (
                <EmptyState baslik="Kur girilmemiş" aciklama="Güncel kur kaydı bulunmuyor." />
              ) : (
                <table className="ax-table ax-dash-mini-tablo">
                  <thead>
                    <tr>
                      <th>Kur</th>
                      <th className="ax-dash-sag">Alış</th>
                      <th className="ax-dash-sag">Satış</th>
                    </tr>
                  </thead>
                  <tbody>
                    {kurlar.slice(0, 7).map((k) => (
                      <tr key={k.Id}>
                        <td>{k.Ad}</td>
                        <td className="ax-dash-sag">{paraFormat(k.Alis)}</td>
                        <td className="ax-dash-sag">{paraFormat(k.Satis)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
              <div className="ax-dash-alt-link">
                <Link to="/firma/kur">Tüm kurlar →</Link>
              </div>
            </CardBody>
          </Card>
        )}
      </section>

      {(kasaGorebilir || bankaGorebilir || (stokGorebilir && raporOzet)) && (
        <section className="ax-dash-analiz ax-dash-analiz--3">
          {kasaGorebilir && <BakiyeKarti baslik="Kasa durumu" liste={kasalar} yol="/firma/kasa" />}
          {bankaGorebilir && <BakiyeKarti baslik="Banka durumu" liste={bankalar} yol="/firma/banka" />}
          {stokGorebilir && raporOzet && (
            <Card>
              <CardHeader>
                <h2 className="ax-text-h3">Stok durumu</h2>
              </CardHeader>
              <CardBody>
                <div className="ax-dash-toplamlar">
                  <div>
                    <small>Toplam ürün</small>
                    <strong>{raporOzet.UrunSayisi}</strong>
                  </div>
                  <div>
                    <small>Sıfır stoklu</small>
                    <strong>{raporOzet.SifirStokluUrunSayisi}</strong>
                  </div>
                </div>
                <div className="ax-dash-alt-link">
                  <Link to="/firma/stok">Stok listesi →</Link>
                </div>
              </CardBody>
            </Card>
          )}
        </section>
      )}

      <section className="ax-dash-analiz">
        {satisGorebilir && (
          <Card>
            <CardHeader>
              <h2 className="ax-text-h3">Son işlemler</h2>
            </CardHeader>
            <CardBody>
              {satislar === null ? (
                <Loading metin="İşlemler yükleniyor…" />
              ) : satislar.length === 0 ? (
                <EmptyState baslik="İşlem yok" aciklama="Henüz satış kaydı bulunmuyor." />
              ) : (
                <table className="ax-table ax-dash-mini-tablo">
                  <thead>
                    <tr>
                      <th>Satış no</th>
                      <th>Cari</th>
                      <th>Tarih</th>
                      <th className="ax-dash-sag">Tutar</th>
                      <th>Durum</th>
                    </tr>
                  </thead>
                  <tbody>
                    {satislar.map((s) => (
                      <tr key={s.Id}>
                        <td>
                          <Link to={`/firma/satis/${s.Id}`}>{s.SatisNo}</Link>
                        </td>
                        <td>{s.CariAdi || '—'}</td>
                        <td>{tarihKisa(s.SatisTarihi)}</td>
                        <td className="ax-dash-sag">
                          {paraFormat(s.GenelToplam)} {s.ParaBirimi}
                        </td>
                        <td>{durumBadge(s.Durum)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </CardBody>
          </Card>
        )}

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Bekleyen işlemler ve uyarılar</h2>
          </CardHeader>
          <CardBody>
            {uyarilar === null ? (
              <Loading metin="Uyarılar yükleniyor…" />
            ) : uyarilar.length === 0 ? (
              <EmptyState baslik="Bekleyen işlem yok" aciklama="Kritik stok, vadesi yaklaşan çek/senet gibi uyarılar burada görünür." />
            ) : (
              <ul className="ax-dash-uyari-liste">
                {uyarilar.map((u, i) => (
                  <li key={`${u.Tur}-${i}`}>
                    <Badge variant={u.Seviye === 'Kritik' ? 'danger' : u.Seviye === 'Uyari' ? 'warning' : 'info'}>
                      {u.Seviye === 'Kritik' ? 'Kritik' : u.Seviye === 'Uyari' ? 'Uyarı' : 'Bilgi'}
                    </Badge>
                    <div>
                      <strong>{u.Baslik}</strong>
                      <small>{u.Mesaj}</small>
                    </div>
                    {u.Yol && <Link to={u.Yol}>Git →</Link>}
                  </li>
                ))}
              </ul>
            )}
          </CardBody>
        </Card>
      </section>
    </>
  )
}

export default DashboardAnaliz

