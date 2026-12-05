import {
  Badge,
  Button,
  Card,
  CardBody,
  CardHeader,
  ConfirmDialog,
  DatePicker,
  Dialog,
  FormField,
  Textarea,
  durumRozetVaryanti,
} from '../ui'
import { BelgeFisi, YazdirButonu } from '../yazdir/BelgeFisi'
import type { Tamir } from '../../models/Tamir'
import { tamirDurumEtiket } from '../../models/Tamir'

type Props = {
  kayit: Tamir
  islemde: boolean
  duzenleGoster: boolean
  durumGoster: boolean
  teslimGoster: boolean
  sonrakiDurumlar: string[]
  teslimAcik: boolean
  teslimTarihi: string
  teslimAciklamasi: string
  iptalOnay: boolean
  onDuzenle: () => void
  onListe: () => void
  onDurum: (durum: string) => void
  onTeslimAc: (acik: boolean) => void
  onTeslimTarihi: (v: string) => void
  onTeslimAciklamasi: (v: string) => void
  onTeslimOnayla: () => void
  onIptalAc: (acik: boolean) => void
  onIptalOnayla: () => void
}

function satir(etiket: string, deger: string | number | null | undefined) {
  return (
    <div>
      <div className="ax-text-muted">{etiket}</div>
      <div>{deger === null || deger === undefined || deger === '' ? '—' : deger}</div>
    </div>
  )
}

function para(n: number | null | undefined) {
  if (n == null) return '—'
  return `${n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ₺`
}

function tarih(iso: string | null | undefined) {
  if (!iso) return '—'
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return iso.slice(0, 10)
  return d.toLocaleDateString('tr-TR')
}

function TamirDetay({
  kayit,
  islemde,
  duzenleGoster,
  durumGoster,
  teslimGoster,
  sonrakiDurumlar,
  teslimAcik,
  teslimTarihi,
  teslimAciklamasi,
  iptalOnay,
  onDuzenle,
  onListe,
  onDurum,
  onTeslimAc,
  onTeslimTarihi,
  onTeslimAciklamasi,
  onTeslimOnayla,
  onIptalAc,
  onIptalOnayla,
}: Props) {
  const durumEtiket = tamirDurumEtiket(kayit.Durum)

  return (
    <div className="ax-tamir-detay">
      <BelgeFisi
        baslik="TAMİR KABUL FİŞİ"
        belgeNo={kayit.TamirNo}
        tarih={tarih(kayit.KabulTarihi)}
        subeAdi={kayit.SubeAdi}
        cariAdi={kayit.CariAdi}
        satirlar={[
          {
            ad: kayit.UrunAdi || kayit.UrunNo || 'Ürün',
            detay: [kayit.AyarAdi, kayit.Gram != null ? `${kayit.Gram} gr` : null, kayit.YapilacakIslem]
              .filter(Boolean)
              .join(' · '),
            miktar: '1',
            tutar: para(kayit.MusteriFiyati),
          },
        ]}
        ozet={[
          { etiket: 'Tahmini Teslim', deger: tarih(kayit.TahminiTeslimTarihi) },
          { etiket: 'Tutar', deger: para(kayit.MusteriFiyati) },
        ]}
        not={kayit.TeslimAlmaAciklamasi}
      />
      <div className="ax-page__header">
        <div>
          <h1>
            <span className="ax-text-mono">{kayit.TamirNo}</span>
          </h1>
          <p>
            <Badge variant={durumRozetVaryanti(durumEtiket)}>{durumEtiket}</Badge>
            {' · '}
            {kayit.SubeAdi || 'Şube'}
          </p>
        </div>
        <div className="ax-islem-grup">
          <Button variant="outline" onClick={onListe}>
            Liste
          </Button>
          <YazdirButonu />
          {duzenleGoster ? (
            <Button variant="outline" onClick={onDuzenle} disabled={islemde}>
              Düzenle
            </Button>
          ) : null}
          {teslimGoster ? (
            <Button variant="primary" onClick={() => onTeslimAc(true)} disabled={islemde}>
              Teslim Et
            </Button>
          ) : null}
          {durumGoster && sonrakiDurumlar.includes('Iptal') ? (
            <Button variant="danger" onClick={() => onIptalAc(true)} disabled={islemde}>
              İptal
            </Button>
          ) : null}
        </div>
      </div>

      {durumGoster && sonrakiDurumlar.filter((d) => d !== 'Iptal').length > 0 ? (
        <div className="ax-islem-grup" style={{ marginBottom: '1rem' }}>
          {sonrakiDurumlar
            .filter((d) => d !== 'Iptal')
            .map((d) => (
              <Button
                key={d}
                variant="outline"
                size="sm"
                disabled={islemde}
                onClick={() => onDurum(d)}
              >
                {tamirDurumEtiket(d)}
              </Button>
            ))}
        </div>
      ) : null}

      <div className="ax-dash-grid">
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Müşteri Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Cari No', kayit.CariKodu)}
              {satir('Müşteri', kayit.CariAdi)}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Ürün Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Ürün No', kayit.UrunNo)}
              {satir('Ürün Adı', kayit.UrunAdi)}
              {satir('Tip', kayit.UrunTipi)}
              {satir('Maden', kayit.MadenAdi)}
              {satir('Ayar', kayit.AyarAdi)}
              {satir(
                'Gram',
                kayit.Gram != null
                  ? kayit.Gram.toLocaleString('tr-TR', { maximumFractionDigits: 4 })
                  : null,
              )}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Şube</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">{satir('Şube', kayit.SubeAdi)}</div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Teslim Alma</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Kabul Tarihi', tarih(kayit.KabulTarihi))}
              {satir('Açıklama', kayit.TeslimAlmaAciklamasi)}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Tamir Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Yapılacak İşlem', kayit.YapilacakIslem)}
              {satir('Tahmini Teslim', tarih(kayit.TahminiTeslimTarihi))}
              {satir('Açıklama', kayit.Aciklama)}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Maliyet / Müşteri Fiyatı</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Maliyet', para(kayit.Maliyet))}
              {satir('Müşteri Fiyatı', para(kayit.MusteriFiyati))}
            </div>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Durum</h2>
          </CardHeader>
          <CardBody>
            <Badge variant={durumRozetVaryanti(durumEtiket)}>{durumEtiket}</Badge>
          </CardBody>
        </Card>

        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Teslim Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Teslim Tarihi', tarih(kayit.TeslimTarihi))}
              {satir('Teslim Açıklaması', kayit.TeslimAciklamasi)}
            </div>
          </CardBody>
        </Card>
      </div>

      <Dialog
        acik={teslimAcik}
        onKapat={() => onTeslimAc(false)}
        baslik="Müşteriye teslim"
      >
        <FormField label="Teslim Tarihi" htmlFor="teslimTarihi" zorunluMu>
          <DatePicker
            id="teslimTarihi"
            value={teslimTarihi}
            onChange={(e) => onTeslimTarihi(e.target.value)}
            disabled={islemde}
          />
        </FormField>
        <FormField label="Teslim Açıklaması" htmlFor="teslimAciklama">
          <Textarea
            id="teslimAciklama"
            value={teslimAciklamasi}
            onChange={(e) => onTeslimAciklamasi(e.target.value)}
            disabled={islemde}
            rows={3}
          />
        </FormField>
        <div className="ax-form-actions">
          <Button variant="outline" onClick={() => onTeslimAc(false)} disabled={islemde}>
            Vazgeç
          </Button>
          <Button variant="primary" onClick={onTeslimOnayla} disabled={islemde}>
            Teslim Et
          </Button>
        </div>
      </Dialog>

      <ConfirmDialog
        acik={iptalOnay}
        onKapat={() => onIptalAc(false)}
        onOnayla={onIptalOnayla}
        baslik="Tamir kaydını iptal et"
        aciklama="Kayıt iptal edilecek. Geçmiş korunur; kayıt yeniden açılamaz."
        onayMetin="İptal Et"
        tehlikeMi
        yukleniyorMu={islemde}
      />
    </div>
  )
}

export default TamirDetay
