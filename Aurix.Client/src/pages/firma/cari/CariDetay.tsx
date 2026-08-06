import { useNavigate, useParams } from 'react-router-dom'
import CariAdresPaneli from '../../../components/cari/CariAdresPaneli'
import CariDetaySekmeler from '../../../components/cari/CariDetaySekmeler'
import CariGenelBilgi from '../../../components/cari/CariGenelBilgi'
import CariHareketPaneli from '../../../components/cari/CariHareketPaneli'
import CariYetkiliPaneli from '../../../components/cari/CariYetkiliPaneli'
import { Button, ConfirmDialog, Loading } from '../../../components/ui'
import { useCariDetay } from '../../../hooks/useCariDetay'

function CariDetay() {
  const navigate = useNavigate()
  const { id } = useParams()
  const cariId = Number(id)

  if (!id || Number.isNaN(cariId) || cariId <= 0) {
    return <div className="hata">Geçersiz cari.</div>
  }

  return <CariDetayIcerik cariId={cariId} onGeri={() => navigate('/firma/cari')} />
}

function CariDetayIcerik({
  cariId,
  onGeri,
}: {
  cariId: number
  onGeri: () => void
}) {
  const navigate = useNavigate()
  const d = useCariDetay(cariId)

  if (d.yukleniyor) {
    return <Loading metin="Cari yükleniyor…" variant="page" />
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

  const cari = d.detay.Cari

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>{cari.GorunenAd || cari.CariNo}</h1>
          <p>
            <span className="ax-text-mono">{cari.CariNo}</span>
            {' · '}
            Cari detay ve hareketler
          </p>
        </div>
        <div className="ax-islem-grup">
          <Button variant="outline" onClick={onGeri}>
            Liste
          </Button>
          <Button
            variant="outline"
            onClick={() => navigate(`/firma/cari/${cariId}/duzenle`)}
          >
            Düzenle
          </Button>
          {cari.AktifMi && (
            <Button variant="danger" onClick={() => d.setPasifOnay(true)}>
              Pasif Yap
            </Button>
          )}
          <Button variant="danger" onClick={() => d.setSilOnay(true)}>
            Sil
          </Button>
        </div>
      </div>

      {d.hata && <div className="hata">{d.hata}</div>}
      {d.basari && <div className="basari">{d.basari}</div>}

      <CariDetaySekmeler sekme={d.sekme} onSekme={d.sekmeDegistir} />

      <div className="ax-tab-panel" style={{ marginTop: '1rem' }}>
        {d.sekme === 'genel' && <CariGenelBilgi cari={cari} />}
        {d.sekme === 'adresler' && (
          <CariAdresPaneli
            adresler={d.detay.Adresler}
            islemde={d.islemde}
            onKaydet={d.adresKaydet}
            onSil={(a) => void d.adresSil(a)}
          />
        )}
        {d.sekme === 'yetkililer' && (
          <CariYetkiliPaneli
            yetkililer={d.detay.Yetkililer}
            islemde={d.islemde}
            onKaydet={d.yetkiliKaydet}
            onSil={(y) => void d.yetkiliSil(y)}
          />
        )}
        {d.sekme === 'hareketler' && (
          <CariHareketPaneli
            hareketler={d.hareketler}
            yukleniyor={d.hareketYukleniyor}
            baslangicTarihi={d.baslangicTarihi}
            bitisTarihi={d.bitisTarihi}
            hareketTipi={d.hareketTipi}
            sayfa={d.hareketSayfa}
            toplam={d.hareketToplam}
            bakiye={d.bakiye}
            onBaslangic={d.setBaslangicTarihi}
            onBitis={d.setBitisTarihi}
            onTip={d.setHareketTipi}
            onSayfa={d.setHareketSayfa}
            onYenile={() => void d.hareketYukle()}
            hareketEkleAcik={d.hareketEkleAcik}
            onHareketEkleAcikDegis={d.setHareketEkleAcik}
            hareketKaydediliyor={d.hareketKaydediliyor}
            onHareketEkle={d.hareketEkle}
          />
        )}
      </div>

      <ConfirmDialog
        acik={d.pasifOnay}
        onKapat={() => d.setPasifOnay(false)}
        onOnayla={() => void d.pasifYap()}
        baslik="Cariyi pasife al"
        aciklama={`${cari.GorunenAd || cari.CariNo} pasife alınacak.`}
        onayMetin="Pasife Al"
        tehlikeMi
        yukleniyorMu={d.islemde}
      />

      <ConfirmDialog
        acik={d.silOnay}
        onKapat={() => d.setSilOnay(false)}
        onOnayla={() => {
          void d.sil().then((ok) => {
            if (ok) onGeri()
          })
        }}
        baslik="Cariyi sil"
        aciklama={`${cari.GorunenAd || cari.CariNo} kalıcı olarak silinecek. Hareketi varsa silme engellenir.`}
        onayMetin="Sil"
        tehlikeMi
        yukleniyorMu={d.islemde}
      />
    </div>
  )
}

export default CariDetay
