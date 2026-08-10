import type { Urun } from '../../models/Urun'
import { urunTipEtiket } from '../../models/Urun'
import { Badge, Card, CardBody, CardHeader, durumRozetVaryanti } from '../ui'

type Props = {
  urun: Urun
}

function satir(etiket: string, deger: string | number | null | undefined) {
  return (
    <div className="ax-urun-bilgi-satir">
      <div className="ax-text-muted">{etiket}</div>
      <div className="ax-urun-bilgi-satir__deger">
        {deger === null || deger === undefined || deger === '' ? '—' : deger}
      </div>
    </div>
  )
}

function sayi(n: number | null | undefined) {
  if (n == null) return '—'
  return n.toLocaleString('tr-TR', { maximumFractionDigits: 4 })
}

function entegrasyonEtiket(d: string) {
  if (d === 'Eslesti') return 'Eşleşti'
  if (d === 'Hata') return 'Hata'
  return 'Eşleşmedi'
}

function UrunGenelBilgi({ urun }: Props) {
  return (
    <div className="ax-urun-detay-ozet">
      <div className="ax-dash-grid">
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Ürün Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Ürün No', urun.UrunNo)}
              {satir('Ürün Adı', urun.UrunAdi)}
              {satir('Ürün Tipi', urunTipEtiket(urun.UrunTipi))}
              {satir('Grup', urun.UrunGrubuAdi)}
              {satir('Birim', urun.BirimAdi)}
              {satir('Marka', urun.MarkaAdi)}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Maden / Ağırlık</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Maden', urun.MadenAdi)}
              {satir('Ayar', urun.AyarAdi)}
              {satir('Gram', sayi(urun.Gram))}
              {satir('Has Gram', sayi(urun.HasGram))}
              {satir('İşçilik Türü', urun.IscilikTuru)}
              {satir(
                'İşçilik Tutarı',
                urun.IscilikTutari != null
                  ? urun.IscilikTutari.toLocaleString('tr-TR', {
                      minimumFractionDigits: 2,
                      maximumFractionDigits: 2,
                    })
                  : null,
              )}
            </div>
          </CardBody>
        </Card>
      </div>

      <div className="ax-dash-grid" style={{ marginTop: '1rem' }}>
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Entegrasyon</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Muhasebe Kodu', urun.MuhasebeKodu)}
              {satir('Dış Sistem ID', urun.DisSistemId)}
              {satir('Entegrasyon Durumu', entegrasyonEtiket(urun.EntegrasyonDurumu))}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Durum</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-urun-durum-kart">
              <Badge variant={durumRozetVaryanti(urun.AktifMi ? 'aktif' : 'pasif')}>
                {urun.AktifMi ? 'Aktif' : 'Pasif'}
              </Badge>
              <p className="ax-text-muted">
                Ürün kartı firma ortak verisidir. Stok ve hareketler şube bazlıdır.
              </p>
            </div>
          </CardBody>
        </Card>
      </div>

      {urun.Aciklama ? (
        <div style={{ marginTop: '1rem' }}>
          <Card>
            <CardHeader>
              <h2 className="ax-text-h3">Açıklama</h2>
            </CardHeader>
            <CardBody>
              <div>{urun.Aciklama}</div>
            </CardBody>
          </Card>
        </div>
      ) : null}
    </div>
  )
}

export default UrunGenelBilgi
