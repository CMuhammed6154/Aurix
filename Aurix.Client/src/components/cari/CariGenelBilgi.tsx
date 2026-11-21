import type { Cari } from '../../models/Cari'
import { cariTipEtiket } from '../../models/Cari'
import { Badge, Card, CardBody, CardHeader, StatCard, durumRozetVaryanti } from '../ui'

type Props = {
  cari: Cari
}

function satir(etiket: string, deger: string | number | null | undefined) {
  return (
    <div>
      <div className="ax-text-muted">{etiket}</div>
      <div>{deger === null || deger === undefined || deger === '' ? '—' : deger}</div>
    </div>
  )
}

function para(n: number) {
  return n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function CariGenelBilgi({ cari }: Props) {
  const kisiMi = cari.CariTipi === 'Kisi'
  const bakiye = cari.Bakiye ?? 0
  const riskAsildiMi = cari.RiskLimiti != null && bakiye > cari.RiskLimiti

  const bakiyeDeger =
    bakiye === 0 ? (
      <span className="ax-text-muted">0,00 ₺</span>
    ) : bakiye > 0 ? (
      <span className="ax-text-danger">{para(bakiye)} ₺</span>
    ) : (
      <span className="ax-text-success">{para(Math.abs(bakiye))} ₺</span>
    )

  return (
    <div>
      <section className="ax-stat-grid" style={{ marginBottom: '1.5rem' }}>
        <StatCard
          baslik="Güncel Bakiye"
          deger={bakiyeDeger}
          aciklama={bakiye > 0 ? 'Cari bize borçlu' : bakiye < 0 ? 'Cariye borçluyuz' : 'Hesap kapalı'}
          ikon="₺"
          trend={
            riskAsildiMi ? (
              <Badge variant="danger">Risk limiti aşıldı</Badge>
            ) : (
              <span>Tüm şubeler · tüm zamanlar</span>
            )
          }
        />
        <StatCard
          baslik="Risk Limiti"
          deger={cari.RiskLimiti != null ? `${para(cari.RiskLimiti)} ₺` : 'Tanımsız'}
          aciklama="Aşılırsa uyarı gösterilir"
          ikon="⚠"
        />
        <StatCard
          baslik="Vade"
          deger={cari.VadeGun != null ? `${cari.VadeGun} gün` : 'Tanımsız'}
          aciklama="Standart ödeme süresi"
          ikon="◷"
        />
        <StatCard
          baslik="Durum"
          deger={
            <Badge variant={durumRozetVaryanti(cari.AktifMi ? 'Aktif' : 'Pasif')}>
              {cari.AktifMi ? 'Aktif' : 'Pasif'}
            </Badge>
          }
          aciklama={cariTipEtiket(cari.CariTipi)}
          ikon="◆"
        />
      </section>

      <div className="ax-dash-grid--3">
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Kimlik Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Cari No', cari.CariNo)}
              {satir('Kısa Ad', cari.KisaAdi)}
              {kisiMi ? satir('Ad Soyad', cari.AdSoyad) : null}
              {!kisiMi ? satir('Firma Adı', cari.FirmaAdi) : null}
              {!kisiMi ? satir('Ünvan', cari.Unvan) : null}
              {satir('Vergi Dairesi', cari.VergiDairesi)}
              {!kisiMi ? satir('Vergi No', cari.VergiNumarasi) : null}
              {kisiMi ? satir('TC Kimlik No', cari.TcKimlikNo) : null}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">İletişim</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Telefon', cari.Telefon)}
              {satir('Telefon 2', cari.Telefon2)}
              {satir('E-posta', cari.Email)}
              {satir('Web Sitesi', cari.WebSitesi)}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Ticari / Diğer</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Cari Grubu', cari.CariGrubuAdi || cari.CariGrubu)}
              {satir('Fiyat Listesi', cari.FiyatListesiAdi)}
              {satir('Özel İndirim Oranı', cari.OzelIndirimOrani != null ? `%${cari.OzelIndirimOrani}` : null)}
              {satir('Özel Kod 1', cari.OzelKod1)}
              {satir('Özel Kod 2', cari.OzelKod2)}
            </div>
          </CardBody>
        </Card>
      </div>

      {cari.Aciklama && (
        <div style={{ marginTop: '1rem' }}>
          <Card>
            <CardHeader>
              <h2 className="ax-text-h3">Açıklama</h2>
            </CardHeader>
            <CardBody>
              <div>{cari.Aciklama}</div>
            </CardBody>
          </Card>
        </div>
      )}
    </div>
  )
}

export default CariGenelBilgi
