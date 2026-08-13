import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { useAuth } from '../../../auth/AuthContext'
import RaporCubukGrafik from '../../../components/rapor/RaporCubukGrafik'
import { Button, EmptyState, Loading, StatCard } from '../../../components/ui'
import { paraFormat, tarihFormat } from '../../../hooks/useRaporFiltre'
import { raporOzetGetir, type RaporOzet } from '../../../services/RaporService'

function RaporGenelSayfa() {
  const { oturum } = useAuth()
  const [ozet, setOzet] = useState<RaporOzet | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)

  useEffect(() => {
    let iptal = false
    async function yukle() {
      setYukleniyor(true)
      setHata(null)
      try {
        const veri = await raporOzetGetir()
        if (!iptal) setOzet(veri)
      } catch (e) {
        if (!iptal) {
          setOzet(null)
          setHata(e instanceof Error ? e.message : 'Özet alınamadı.')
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

  const satisSeri = (ozet?.Son7GunSatis ?? []).map((s) => ({
    etiket: tarihFormat(s.Tarih),
    deger: s.Tutar ?? 0,
  }))
  const alisSeri = (ozet?.Son7GunAlis ?? []).map((s) => ({
    etiket: tarihFormat(s.Tarih),
    deger: s.Tutar ?? 0,
  }))

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Genel bakış</h1>
          <p>
            Yetkili şubelerin bugünkü özeti
            {oturum?.FirmaAdi ? ` · ${oturum.FirmaAdi}` : ''}
          </p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button variant="secondary" onClick={() => window.print()} disabled={yukleniyor}>
            Yazdır
          </Button>
        </div>
      </div>

      {hata ? <div className="hata">{hata}</div> : null}
      {yukleniyor ? <Loading blokMu metin="Özet yükleniyor…" /> : null}

      {!yukleniyor && !hata && !ozet ? (
        <EmptyState
          baslik="Özet verisi yok"
          aciklama="Bugün için gösterilecek özet bulunamadı."
        />
      ) : null}

      {ozet ? (
        <>
          <section className="ax-stat-grid">
            <StatCard
              baslik="Bugün satış"
              deger={paraFormat(ozet.BugunSatisToplam)}
              aciklama={`${ozet.BugunSatisAdet ?? 0} belge`}
              ikon="◆"
            />
            <StatCard
              baslik="Bugün alış"
              deger={paraFormat(ozet.BugunAlisToplam)}
              aciklama={`${ozet.BugunAlisAdet ?? 0} belge`}
              ikon="◇"
            />
            <StatCard
              baslik="Bugün tahsilat"
              deger={paraFormat(ozet.BugunTahsilat)}
              aciklama="Kasa tahsilat"
              ikon="●"
            />
            <StatCard
              baslik="Bugün ödeme"
              deger={paraFormat(ozet.BugunOdeme)}
              aciklama="Kasa ödeme"
              ikon="○"
            />
            <StatCard
              baslik="Kasa toplam"
              deger={paraFormat(ozet.KasaToplamBakiye)}
              aciklama="Aktif kasalar"
              ikon="▣"
            />
            <StatCard
              baslik="Cari / Ürün"
              deger={`${ozet.CariSayisi ?? 0} / ${ozet.UrunSayisi ?? 0}`}
              aciklama="Aktif kayıtlar"
              ikon="◇"
            />
            <StatCard
              baslik="Sıfır stok"
              deger={ozet.SifirStokluUrunSayisi ?? 0}
              aciklama="Kritik stok (miktar ≤ 0)"
              ikon="!"
            />
            <StatCard
              baslik="Açık tamir"
              deger={ozet.AcikTamirSayisi ?? 0}
              aciklama="Teslim/iptal hariç"
              ikon="⚙"
            />
          </section>

          <section
            className="ax-dash-grid--3"
            style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginTop: '1rem' }}
          >
            <RaporCubukGrafik baslik="Son 7 gün satış" veri={satisSeri} />
            <RaporCubukGrafik baslik="Son 7 gün alış" veri={alisSeri} />
          </section>

          <p style={{ marginTop: '1.25rem' }} className="ax-text-muted">
            Detaylı raporlar:{' '}
            <Link to="/firma/raporlar/satis">Satış</Link>
            {' · '}
            <Link to="/firma/raporlar/alis">Alış</Link>
            {' · '}
            <Link to="/firma/raporlar/kasa">Kasa</Link>
            {' · '}
            <Link to="/firma/raporlar/stok">Stok</Link>
            {' · '}
            <Link to="/firma/raporlar/cari">Cari</Link>
            {' · '}
            <Link to="/firma/raporlar/urun">Ürün</Link>
            {' · '}
            <Link to="/firma/raporlar/tamir">Tamir</Link>
          </p>
        </>
      ) : null}
    </div>
  )
}

export default RaporGenelSayfa
