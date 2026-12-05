import { useCallback, useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import {
  Badge,
  Button,
  Card,
  CardBody,
  CardHeader,
  ConfirmDialog,
  Loading,
  Table,
  durumRozetVaryanti,
  useToast,
  type TableColumn,
} from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { BelgeFisi, YazdirButonu } from '../../../components/yazdir/BelgeFisi'
import type { Satis, SatisKalem, SatisOdeme } from '../../../models/Satis'
import { odemeTipiEtiket } from '../../../utils/odemeTipleri'
import {
  satisDurumEtiket,
  satisTamamlandiMi,
  satisTaslakMi,
} from '../../../models/Satis'
import { satisGetir, satisIptalEt, satisTamamla } from '../../../services/SatisService'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function para(n: number | null | undefined, pb?: string) {
  if (n == null) return '—'
  const t = n.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
  return pb ? `${t} ${pb}` : t
}

function tarih(iso: string | null | undefined) {
  if (!iso) return '—'
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return iso.slice(0, 10)
  return d.toLocaleDateString('tr-TR')
}

function ayarMilyemGoster(ayarAdi: string | null | undefined, milyem: number | null | undefined) {
  if (!ayarAdi && milyem == null) return '—'
  if (milyem == null) return ayarAdi || '—'
  return `${ayarAdi || '—'} (${milyem.toFixed(3)})`
}

function gramGoster(brutGram: number | null | undefined, netGram: number | null | undefined) {
  if (brutGram == null && netGram == null) return '—'
  if (brutGram == null) return String(netGram)
  return `${brutGram} / ${netGram ?? '—'}`
}

function tasDigerGoster(
  tasMaliyeti: number | null | undefined,
  digerMaliyet: number | null | undefined,
  pb?: string,
) {
  const tas = tasMaliyeti ?? 0
  const diger = digerMaliyet ?? 0
  if (tas === 0 && diger === 0) return '—'
  return para(tas + diger, pb)
}

function satir(etiket: string, deger: string | number | null | undefined) {
  return (
    <div>
      <div className="ax-text-muted">{etiket}</div>
      <div>{deger === null || deger === undefined || deger === '' ? '—' : deger}</div>
    </div>
  )
}

function SatisDetaySayfa() {
  const navigate = useNavigate()
  const { id } = useParams()
  const satisId = Number(id)

  if (!id || Number.isNaN(satisId) || satisId <= 0) {
    return <div className="hata">Geçersiz satış kaydı.</div>
  }

  return <SatisDetayIcerik satisId={satisId} onGeri={() => navigate('/firma/satis')} />
}

function SatisDetayIcerik({
  satisId,
  onGeri,
}: {
  satisId: number
  onGeri: () => void
}) {
  const navigate = useNavigate()
  const toast = useToast()
  const { oturum, yetkiKontrol } = useAuth()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const [kayit, setKayit] = useState<Satis | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [islemde, setIslemde] = useState(false)
  const [hata, setHata] = useState('')
  const [tamamlaOnay, setTamamlaOnay] = useState(false)
  const [iptalOnay, setIptalOnay] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setKayit(await satisGetir(satisId))
    } catch (e) {
      setKayit(null)
      setHata(e instanceof Error ? e.message : 'Satış yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [satisId])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function tamamlaOnayla() {
    if (islemde || !kayit) return
    setIslemde(true)
    setHata('')
    try {
      const guncel = await satisTamamla(satisId)
      setKayit(guncel)
      setTamamlaOnay(false)
      toast.basari('Satış tamamlandı.')
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Tamamlama başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  async function iptalOnayla() {
    if (islemde || !kayit) return
    setIslemde(true)
    setHata('')
    try {
      const guncel = await satisIptalEt(satisId)
      setKayit(guncel)
      setIptalOnay(false)
      toast.basari('Satış iptal edildi.')
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'İptal başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  if (yukleniyor) {
    return <Loading metin="Satış yükleniyor…" variant="page" />
  }

  if (!kayit) {
    return (
      <div className="ax-page">
        {hata && <div className="hata">{hata}</div>}
        <Button variant="outline" onClick={onGeri}>
          Listeye Dön
        </Button>
      </div>
    )
  }

  const duzenleGoster =
    satisTaslakMi(kayit.Durum) && (yoneticiMi || yetkiKontrol(YetkiKodlari.Satis.Guncelle))
  const tamamlaGoster =
    satisTaslakMi(kayit.Durum) &&
    (yoneticiMi ||
      yetkiKontrol(YetkiKodlari.Satis.Olustur) ||
      yetkiKontrol(YetkiKodlari.Satis.Ekle) ||
      yetkiKontrol(YetkiKodlari.Satis.Guncelle))
  const iptalGoster =
    satisTamamlandiMi(kayit.Durum) &&
    (yoneticiMi ||
      yetkiKontrol(YetkiKodlari.Satis.Iptal) ||
      yetkiKontrol(YetkiKodlari.Satis.Guncelle))

  const durumEtiket = satisDurumEtiket(kayit.Durum)
  const pb = kayit.ParaBirimi

  const kalemKolonlar: TableColumn<SatisKalem>[] = [
    { id: 'sira', baslik: '#', hucre: (k) => k.SiraNo },
    {
      id: 'urun',
      baslik: 'Ürün',
      hucre: (k) => (
        <span>
          <span className="ax-text-mono">{k.UrunNo || ''}</span>
          {k.UrunAdi ? ` · ${k.UrunAdi}` : ''}
        </span>
      ),
    },
    { id: 'miktar', baslik: 'Miktar', hucre: (k) => k.Miktar },
    { id: 'ayar', baslik: 'Ayar / Milyem', hucre: (k) => ayarMilyemGoster(k.AyarAdi, k.Milyem) },
    { id: 'gram', baslik: 'Brüt / Net Gram', hucre: (k) => gramGoster(k.BrutGram, k.Gram) },
    { id: 'has', baslik: 'Has', hucre: (k) => k.HasGram ?? '—' },
    { id: 'altinKuru', baslik: 'Altın Kuru', hucre: (k) => para(k.AltinKuru) },
    { id: 'fire', baslik: 'Fire', hucre: (k) => k.FireMiktari ?? '—' },
    { id: 'fiyat', baslik: 'Birim Fiyat', hucre: (k) => para(k.BirimFiyat, pb) },
    { id: 'iscilik', baslik: 'İşçilik', hucre: (k) => para(k.IscilikTutari, pb) },
    { id: 'tasDiger', baslik: 'Taş / Diğer', hucre: (k) => tasDigerGoster(k.TasMaliyeti, k.DigerMaliyet, pb) },
    { id: 'indirim', baslik: 'İndirim', hucre: (k) => para(k.IndirimTutari, pb) },
    { id: 'toplam', baslik: 'Satır Toplamı', hucre: (k) => para(k.SatirToplami, pb) },
    {
      id: 'maliyet',
      baslik: 'Maliyet',
      hucre: (k) => (k.Maliyet != null ? para(k.Maliyet, 'TRY') : '—'),
    },
    {
      id: 'brutKar',
      baslik: 'Brüt Kâr',
      hucre: (k) => (k.BrutKar != null ? para(k.BrutKar, 'TRY') : '—'),
    },
  ]

  const odemeKolonlar: TableColumn<SatisOdeme>[] = [
    { id: 'tip', baslik: 'Tip', hucre: (o) => odemeTipiEtiket(o.OdemeTipi) },
    { id: 'kasa', baslik: 'Kasa', hucre: (o) => o.KasaAdi || String(o.KasaId) },
    {
      id: 'tutar',
      baslik: 'Tutar',
      hucre: (o) => para(o.Tutar, o.ParaBirimi || pb),
    },
    {
      id: 'kasaKarsiligi',
      baslik: 'Kasa Karşılığı',
      hucre: (o) =>
        o.KurDegeri != null ? para(o.KasaTutari, o.KasaParaBirimi) : '—',
    },
    {
      id: 'kur',
      baslik: 'Kur',
      hucre: (o) =>
        o.KurDegeri != null
          ? o.KurDegeri.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 6 })
          : '—',
    },
    { id: 'aciklama', baslik: 'Açıklama', hucre: (o) => o.Aciklama || '—' },
  ]

  return (
    <div className="ax-page ax-satis-sayfa">
      {hata && <div className="hata">{hata}</div>}
      <BelgeFisi
        baslik="SATIŞ FİŞİ"
        belgeNo={kayit.SatisNo}
        tarih={tarih(kayit.SatisTarihi)}
        subeAdi={kayit.SubeAdi}
        cariAdi={kayit.CariAdi}
        satirlar={kayit.Kalemler.map((k) => ({
          ad: k.UrunAdi || k.UrunNo || 'Ürün',
          detay: k.Gram != null ? `${k.Gram} gr` : undefined,
          miktar: String(k.Miktar),
          tutar: para(k.SatirToplami),
        }))}
        ozet={[
          { etiket: 'Ara Toplam', deger: para(kayit.AraToplam, kayit.ParaBirimi) },
          { etiket: 'İndirim', deger: para(kayit.IndirimTutari, kayit.ParaBirimi) },
          { etiket: 'Genel Toplam', deger: para(kayit.GenelToplam, kayit.ParaBirimi) },
        ]}
        odemeler={kayit.Odemeler.map((o) => ({
          etiket: odemeTipiEtiket(o.OdemeTipi),
          deger: para(o.Tutar, o.ParaBirimi || kayit.ParaBirimi),
        }))}
        not={kayit.Aciklama}
      />

      <div className="ax-page__header">
        <div>
          <h1>
            <span className="ax-text-mono">{kayit.SatisNo}</span>
          </h1>
          <p>
            <Badge variant={durumRozetVaryanti(durumEtiket)}>{durumEtiket}</Badge>
            {' · '}
            {kayit.SubeAdi || 'Şube'}
            {' · '}
            {tarih(kayit.SatisTarihi)}
          </p>
        </div>
        <div className="ax-islem-grup">
          <Button variant="outline" onClick={onGeri}>
            Liste
          </Button>
          <YazdirButonu />
          {duzenleGoster ? (
            <Button
              variant="outline"
              onClick={() => navigate(`/firma/satis/${satisId}/duzenle`)}
              disabled={islemde}
            >
              Düzenle
            </Button>
          ) : null}
          {tamamlaGoster ? (
            <Button variant="primary" onClick={() => setTamamlaOnay(true)} disabled={islemde}>
              Tamamla
            </Button>
          ) : null}
          {iptalGoster ? (
            <Button variant="danger" onClick={() => setIptalOnay(true)} disabled={islemde}>
              İptal
            </Button>
          ) : null}
        </div>
      </div>

      <div className="ax-dash-grid">
        <Card>
          <CardHeader>
            <h2 className="ax-text-h3">Belge Bilgileri</h2>
          </CardHeader>
          <CardBody>
            <div className="ax-info-grid">
              {satir('Cari', kayit.CariAdi)}
              {satir('Para Birimi', kayit.ParaBirimi)}
              {satir('Ara Toplam', para(kayit.AraToplam, kayit.ParaBirimi))}
              {satir('İndirim', para(kayit.IndirimTutari, kayit.ParaBirimi))}
              {satir('Genel Toplam', para(kayit.GenelToplam, kayit.ParaBirimi))}
              {satir('Açıklama', kayit.Aciklama)}
            </div>
          </CardBody>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <h2 className="ax-text-h3">Kalemler</h2>
        </CardHeader>
        <CardBody>
          {kayit.Kalemler.length === 0 ? (
            <p className="ax-text-muted">Kalem yok.</p>
          ) : (
            <Table
              kolonlar={kalemKolonlar}
              veriler={kayit.Kalemler}
              anahtar={(k) => k.Id}
            />
          )}
        </CardBody>
      </Card>

      <Card>
        <CardHeader>
          <h2 className="ax-text-h3">Ödemeler</h2>
        </CardHeader>
        <CardBody>
          {kayit.Odemeler.length === 0 ? (
            <p className="ax-text-muted">Ödeme yok.</p>
          ) : (
            <Table
              kolonlar={odemeKolonlar}
              veriler={kayit.Odemeler}
              anahtar={(o) => o.Id}
            />
          )}
        </CardBody>
      </Card>

      <ConfirmDialog
        acik={tamamlaOnay}
        onKapat={() => setTamamlaOnay(false)}
        onOnayla={() => void tamamlaOnayla()}
        baslik="Satışı tamamla"
        aciklama="Taslak satış tamamlanacak; stok çıkışı ve kasa tahsilatı oluşur. Devam edilsin mi?"
        onayMetin="Tamamla"
        tehlikeMi={false}
        yukleniyorMu={islemde}
      />

      <ConfirmDialog
        acik={iptalOnay}
        onKapat={() => setIptalOnay(false)}
        onOnayla={() => void iptalOnayla()}
        baslik="Satışı iptal et"
        aciklama="Tamamlanmış satış iptal edilecek; stok ve kasa hareketleri tersine çevrilir. Devam edilsin mi?"
        onayMetin="İptal Et"
        tehlikeMi
        yukleniyorMu={islemde}
      />
    </div>
  )
}

export default SatisDetaySayfa
