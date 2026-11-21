import { useNavigate, useParams } from 'react-router-dom'
import UrunBarkodPaneli from '../../../components/urun/UrunBarkodPaneli'
import UrunDetaySekmeler from '../../../components/urun/UrunDetaySekmeler'
import UrunDetaySertifikaSekmesi from '../../../components/urun/UrunDetaySertifikaSekmesi'
import UrunGenelBilgi from '../../../components/urun/UrunGenelBilgi'
import UrunTasPaneli from '../../../components/urun/UrunTasPaneli'
import UrunBilesenPaneli from '../../../components/urun/UrunBilesenPaneli'
import UrunVaryantPaneli from '../../../components/urun/UrunVaryantPaneli'
import UrunGorselPaneli from '../../../components/urun/UrunGorselPaneli'
import {
  Badge,
  Button,
  ConfirmDialog,
  EmptyState,
  Loading,
  durumRozetVaryanti,
} from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useUrunDetay } from '../../../hooks/useUrunDetay'
import { urunTipEtiket } from '../../../models/Urun'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function UrunDetay() {
  const navigate = useNavigate()
  const { id } = useParams()
  const urunId = Number(id)

  if (!id || Number.isNaN(urunId) || urunId <= 0) {
    return <div className="hata">Geçersiz ürün.</div>
  }

  return <UrunDetayIcerik urunId={urunId} onGeri={() => navigate('/firma/urunler')} />
}

function UrunDetayIcerik({
  urunId,
  onGeri,
}: {
  urunId: number
  onGeri: () => void
}) {
  const navigate = useNavigate()
  const { oturum, yetkiKontrol } = useAuth()
  const d = useUrunDetay(urunId)
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const duzenleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Urun.Guncelle)
  const pasifGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Urun.PasifYap)

  if (d.yukleniyor) {
    return <Loading metin="Ürün yükleniyor…" variant="page" />
  }

  if (!d.detay) {
    return (
      <div className="ax-page">
        {d.hata && <div className="hata">{d.hata}</div>}
        <Button variant="outline" onClick={onGeri}>
          Listeye Dön
        </Button>
      </div>
    )
  }

  const urun = d.detay.Urun
  const tasAdlari = Object.fromEntries(
    d.detay.Taslar.filter((t) => t.TasAdi).map((t) => [t.TasId, t.TasAdi as string]),
  )
  const bilesenBirimAdlari = Object.fromEntries(
    d.detay.Bilesenler.filter((b) => b.BirimId && b.BirimAdi).map((b) => [b.BirimId as number, b.BirimAdi as string]),
  )

  return (
    <div className="ax-page ax-urun-sayfa">
      <div className="ax-page__header">
        <div>
          <div className="ax-urun-detay-baslik">
            <h1>{urun.UrunAdi || urun.UrunNo}</h1>
            <Badge variant={durumRozetVaryanti(urun.AktifMi ? 'aktif' : 'pasif')}>
              {urun.AktifMi ? 'Aktif' : 'Pasif'}
            </Badge>
          </div>
          <p className="ax-urun-detay-meta">
            <span className="ax-text-mono">{urun.UrunNo}</span>
            <span aria-hidden>·</span>
            <span>{urunTipEtiket(urun.UrunTipi)}</span>
            {urun.UrunGrubuAdi ? (
              <>
                <span aria-hidden>·</span>
                <span>{urun.UrunGrubuAdi}</span>
              </>
            ) : null}
          </p>
        </div>
        <div className="ax-islem-grup ax-urun-sayfa__aksiyonlar">
          <Button variant="outline" onClick={onGeri}>
            Liste
          </Button>
          {duzenleGoster ? (
            <Button
              variant="outline"
              onClick={() => navigate(`/firma/urunler/${urunId}/duzenle`)}
            >
              Düzenle
            </Button>
          ) : null}
          {pasifGoster && urun.AktifMi ? (
            <Button variant="danger" onClick={() => d.setPasifId(urun.Id)}>
              Pasifleştir
            </Button>
          ) : null}
        </div>
      </div>

      {d.hata && <div className="hata">{d.hata}</div>}

      <UrunDetaySekmeler sekme={d.sekme} onSekme={d.sekmeDegistir} />

      <div className="ax-tab-panel ax-urun-detay-panel">
        {d.sekme === 'genel' && <UrunGenelBilgi urun={urun} maliyetGorebilirMi={duzenleGoster} />}
        {d.sekme === 'barkodlar' && (
          <UrunBarkodPaneli
            barkodlar={d.detay.Barkodlar.map((b) => ({
              Barkod: b.Barkod,
              BarkodTipi: b.BarkodTipi,
              AktifMi: b.AktifMi,
            }))}
            onDegistir={() => undefined}
            saltOkunurMu
          />
        )}
        {d.sekme === 'taslar' && (
          <UrunTasPaneli
            taslar={d.detay.Taslar.map((t) => ({
              TasId: t.TasId,
              Adet: t.Adet,
              Karat: t.Karat,
              Renk: t.Renk,
              Berraklik: t.Berraklik,
              Kesim: t.Kesim,
              Aciklama: t.Aciklama,
            }))}
            tasTurleri={[]}
            tasAdlari={tasAdlari}
            onDegistir={() => undefined}
            saltOkunurMu
          />
        )}
        {d.sekme === 'bilesenler' && (
          <UrunBilesenPaneli
            bilesenler={d.detay.Bilesenler.map((b) => ({
              BilesenTuru: b.BilesenTuru,
              Aciklama: b.Aciklama,
              Agirlik: b.Agirlik,
              Adet: b.Adet,
              BirimId: b.BirimId,
              BirimMaliyet: b.BirimMaliyet,
            }))}
            birimler={[]}
            birimAdlari={bilesenBirimAdlari}
            onDegistir={() => undefined}
            saltOkunurMu
          />
        )}
        {d.sekme === 'varyantlar' && (
          <UrunVaryantPaneli
            anaUrunId={urun.AnaUrunId}
            anaUrunAdi={urun.AnaUrunAdi}
            anaUrunNo={urun.AnaUrunNo}
            varyantEtiketi={urun.VaryantEtiketi}
            onVaryantEtiketi={() => undefined}
            duzenlemeMi
            varyantlar={d.detay.Varyantlar}
            onYeniVaryant={() => navigate(`/firma/urunler/yeni?anaUrunId=${urunId}&anaUrunAdi=${encodeURIComponent(urun.UrunAdi)}&anaUrunNo=${encodeURIComponent(urun.UrunNo)}`)}
            onVaryantGoster={(id) => navigate(`/firma/urunler/${id}`)}
          />
        )}
        {d.sekme === 'sertifikalar' && <UrunDetaySertifikaSekmesi urunId={urunId} />}
        {d.sekme === 'gorsel' && (
          <UrunGorselPaneli
            gorselDosyaId={urun.GorselDosyaId}
            gorselAdi={urun.GorselAdi}
            onDegistir={() => undefined}
            saltOkunurMu
          />
        )}
        {d.sekme === 'stok' && (
          <EmptyState
            baslik="Stok bilgileri"
            aciklama="Şube bazlı stok görünümü sonraki aşamada eklenecektir."
          />
        )}
        {d.sekme === 'hareketler' && (
          <EmptyState
            baslik="Hareketler"
            aciklama="Ürün hareketleri sonraki aşamada eklenecektir."
          />
        )}
      </div>

      <ConfirmDialog
        acik={d.pasifId != null}
        onKapat={() => d.setPasifId(null)}
        onOnayla={() => void d.pasifYapOnayla()}
        baslik="Ürünü pasifleştir"
        aciklama={`${urun.UrunAdi || urun.UrunNo} pasife alınacak.`}
        onayMetin="Pasifleştir"
        tehlikeMi
        yukleniyorMu={d.islemde}
      />
    </div>
  )
}

export default UrunDetay
