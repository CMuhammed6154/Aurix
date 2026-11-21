import type { Urun } from '../../models/Urun'
import { URUN_FIRE_ASAMALARI, URUN_FIRE_TIPLERI, URUN_SATIS_FIYATI_TIPLERI, urunTipEtiket } from '../../models/Urun'
import { Badge, Card, CardBody, CardHeader, durumRozetVaryanti } from '../ui'

type Props = {
  urun: Urun
  /** Maliyet ve kâr kartı yalnızca yetkili kullanıcıya gösterilir (varsayılan: göster). */
  maliyetGorebilirMi?: boolean
}

function fiyatTipiEtiket(tip: string): string {
  return URUN_SATIS_FIYATI_TIPLERI.find((t) => t.deger === tip)?.etiket ?? tip
}

function fireTipiEtiket(tip: string): string {
  return URUN_FIRE_TIPLERI.find((t) => t.deger === tip)?.etiket ?? tip
}

function fireAsamasiEtiket(asama: string): string {
  return URUN_FIRE_ASAMALARI.find((a) => a.deger === asama)?.etiket ?? asama
}

function tutar(n: number | null | undefined): string {
  if (n == null) return '—'
  return n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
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

function UrunGenelBilgi({ urun, maliyetGorebilirMi = true }: Props) {
  const tahminiKar =
    urun.GuncelSatisFiyati != null && urun.GuncelMaliyet != null
      ? urun.GuncelSatisFiyati - urun.GuncelMaliyet
      : null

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
              {satir('Kategori', urun.KategoriAdi)}
              {satir('Grup', urun.UrunGrubuAdi)}
              {satir('Birim', urun.BirimAdi)}
              {satir('Marka', urun.MarkaAdi)}
              {satir('Model', urun.Model)}
              {satir('Koleksiyon', urun.Koleksiyon)}
              {satir('Üretici', urun.Uretici)}
              {urun.AnaUrunId
                ? satir(
                    'Ana Ürün',
                    urun.AnaUrunAdi
                      ? `${urun.AnaUrunNo ? urun.AnaUrunNo + ' — ' : ''}${urun.AnaUrunAdi}`
                      : `#${urun.AnaUrunId}`,
                  )
                : null}
              {urun.AnaUrunId ? satir('Varyant Etiketi', urun.VaryantEtiketi) : null}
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
              {urun.BrutGram != null && satir('Brüt Gram', sayi(urun.BrutGram))}
              {urun.BrutGram != null && satir('Taş Gramı', sayi(urun.TasGram))}
              {urun.BrutGram != null && satir('Diğer Bileşen Gramı', sayi(urun.DigerBilesenGram))}
              {satir(urun.BrutGram != null ? 'Net Altın Gram' : 'Gram', sayi(urun.Gram))}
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

        {maliyetGorebilirMi && (
          <Card>
            <CardHeader>
              <h2 className="ax-text-h3">Maliyet / Fiyatlandırma</h2>
            </CardHeader>
            <CardBody>
              <div className="ax-info-grid">
                {satir('Taş Maliyeti', tutar(urun.TasMaliyeti))}
                {satir('Diğer Ek Maliyet', tutar(urun.DigerMaliyet))}
                {urun.FireHesapTipi !== 'Yok' && satir('Fire Tipi', fireTipiEtiket(urun.FireHesapTipi))}
                {urun.FireHesapTipi !== 'Yok' && satir('Fire Değeri', sayi(urun.FireDegeri))}
                {urun.FireHesapTipi !== 'Yok' && satir('Fire Aşaması', fireAsamasiEtiket(urun.FireAsamasi))}
                {satir('Fiyatlandırma Yöntemi', fiyatTipiEtiket(urun.SatisFiyatiTipi))}
                {satir('Güncel Maliyet', tutar(urun.GuncelMaliyet))}
                {satir('Güncel Satış Fiyatı', tutar(urun.GuncelSatisFiyati))}
                {satir('Tahmini Kâr', tutar(tahminiKar))}
              </div>
            </CardBody>
          </Card>
        )}
      </div>

      <div className="ax-dash-grid" style={{ marginTop: '1rem' }}>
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
