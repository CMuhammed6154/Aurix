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
import type { Alis, AlisKalem, AlisOdeme } from '../../../models/Alis'
import { odemeTipiEtiket } from '../../../utils/odemeTipleri'
import {
  alisDurumEtiket,
  alisTamamlandiMi,
  alisTaslakMi,
} from '../../../models/Alis'
import { alisGetir, alisIptalEt, alisTamamla } from '../../../services/AlisService'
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

function AlisDetaySayfa() {
  const navigate = useNavigate()
  const { id } = useParams()
  const alisId = Number(id)

  if (!id || Number.isNaN(alisId) || alisId <= 0) {
    return <div className="hata">Geçersiz alış kaydı.</div>
  }

  return <AlisDetayIcerik alisId={alisId} onGeri={() => navigate('/firma/alis')} />
}

function AlisDetayIcerik({
  alisId,
  onGeri,
}: {
  alisId: number
  onGeri: () => void
}) {
  const navigate = useNavigate()
  const toast = useToast()
  const { oturum, yetkiKontrol } = useAuth()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const [kayit, setKayit] = useState<Alis | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [islemde, setIslemde] = useState(false)
  const [hata, setHata] = useState('')
  const [tamamlaOnay, setTamamlaOnay] = useState(false)
  const [iptalOnay, setIptalOnay] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setKayit(await alisGetir(alisId))
    } catch (e) {
      setKayit(null)
      setHata(e instanceof Error ? e.message : 'Alış yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [alisId])

  useEffect(() => {
    void yukle()
  }, [yukle])

  async function tamamlaOnayla() {
    if (islemde || !kayit) return
    setIslemde(true)
    setHata('')
    try {
      const guncel = await alisTamamla(alisId)
      setKayit(guncel)
      setTamamlaOnay(false)
      toast.basari('Alış tamamlandı.')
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
      const guncel = await alisIptalEt(alisId)
      setKayit(guncel)
      setIptalOnay(false)
      toast.basari('Alış iptal edildi.')
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'İptal başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  if (yukleniyor) {
    return <Loading metin="Alış yükleniyor…" variant="page" />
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
    alisTaslakMi(kayit.Durum) && (yoneticiMi || yetkiKontrol(YetkiKodlari.Alis.Guncelle))
  const tamamlaGoster =
    alisTaslakMi(kayit.Durum) &&
    (yoneticiMi ||
      yetkiKontrol(YetkiKodlari.Alis.Olustur) ||
      yetkiKontrol(YetkiKodlari.Alis.Ekle) ||
      yetkiKontrol(YetkiKodlari.Alis.Guncelle))
  const iptalGoster =
    alisTamamlandiMi(kayit.Durum) &&
    (yoneticiMi ||
      yetkiKontrol(YetkiKodlari.Alis.Iptal) ||
      yetkiKontrol(YetkiKodlari.Alis.Guncelle))

  const durumEtiket = alisDurumEtiket(kayit.Durum)
  const hurdaMi = kayit.AlisTuru === 'Hurda'
  const pb = kayit.ParaBirimi

  const kalemKolonlar: TableColumn<AlisKalem>[] = [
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
  ]

  const odemeKolonlar: TableColumn<AlisOdeme>[] = [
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
    <div className="ax-page ax-alis-sayfa">
      {hata && <div className="hata">{hata}</div>}
      <BelgeFisi
        baslik={hurdaMi ? 'HURDA ALIM BELGESİ' : 'ALIŞ BELGESİ'}
        belgeNo={kayit.AlisNo}
        tarih={tarih(kayit.AlisTarihi)}
        subeAdi={kayit.SubeAdi}
        cariAdi={hurdaMi ? `${kayit.HurdaSahibiAdi} (Kimlik: ${kayit.HurdaSahibiKimlikNo})` : kayit.CariAdi}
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
            <span className="ax-text-mono">{kayit.AlisNo}</span>
          </h1>
          <p>
            <Badge variant={durumRozetVaryanti(durumEtiket)}>{durumEtiket}</Badge>
            {' · '}
            {kayit.SubeAdi || 'Şube'}
            {' · '}
            {tarih(kayit.AlisTarihi)}
          </p>
        </div>
        <div className="ax-islem-grup">
          <Button variant="outline" onClick={onGeri}>
            Liste
          </Button>
          <YazdirButonu />
          {duzenleGoster && !hurdaMi ? (
            <Button
              variant="outline"
              onClick={() => navigate(`/firma/alis/${alisId}/duzenle`)}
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
              {hurdaMi ? (
                <>
                  {satir('Belge türü', 'Hurda alışı (müşteriden)')}
                  {satir('Müşteri', kayit.HurdaSahibiAdi)}
                  {satir('Kimlik no', kayit.HurdaSahibiKimlikNo)}
                  {satir('Telefon', kayit.HurdaSahibiTelefon)}
                </>
              ) : (
                satir('Cari', kayit.CariAdi)
              )}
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
        baslik="Alışı tamamla"
        aciklama="Taslak alış tamamlanacak; stok çıkışı ve kasa tahsilatı oluşur. Devam edilsin mi?"
        onayMetin="Tamamla"
        tehlikeMi={false}
        yukleniyorMu={islemde}
      />

      <ConfirmDialog
        acik={iptalOnay}
        onKapat={() => setIptalOnay(false)}
        onOnayla={() => void iptalOnayla()}
        baslik="Alışı iptal et"
        aciklama="Tamamlanmış alış iptal edilecek; stok ve kasa hareketleri tersine çevrilir. Devam edilsin mi?"
        onayMetin="İptal Et"
        tehlikeMi
        yukleniyorMu={islemde}
      />
    </div>
  )
}

export default AlisDetaySayfa
