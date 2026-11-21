import { Navigate, useParams } from 'react-router-dom'
import SatisForm from '../../../components/satis/SatisForm'
import { useAuth } from '../../../auth/AuthContext'
import { useSatisForm } from '../../../hooks/useSatisForm'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function SatisFormSayfa() {
  const { id } = useParams()
  const { oturum, yetkiKontrol } = useAuth()
  const satisId = id ? Number(id) : undefined
  const duzenlemeMi = satisId != null && !Number.isNaN(satisId) && satisId > 0
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  if (duzenlemeMi && !(yoneticiMi || yetkiKontrol(YetkiKodlari.Satis.Guncelle))) {
    return <Navigate to="/firma/yetkisiz" replace />
  }
  if (
    !duzenlemeMi &&
    !(
      yoneticiMi ||
      yetkiKontrol(YetkiKodlari.Satis.Olustur) ||
      yetkiKontrol(YetkiKodlari.Satis.Ekle)
    )
  ) {
    return <Navigate to="/firma/yetkisiz" replace />
  }

  return <SatisFormIcerik satisId={duzenlemeMi ? satisId : undefined} />
}

function SatisFormIcerik({ satisId }: { satisId?: number }) {
  const f = useSatisForm(satisId)

  return (
    <div className="ax-page ax-satis-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>{f.duzenlemeMi ? 'Satış Düzenle' : 'Yeni Satış'}</h1>
          <p>
            {f.duzenlemeMi
              ? 'Taslak satış belgesini güncelleyin.'
              : 'Yeni satış belgesi oluşturun (taslak veya hemen tamamla).'}
          </p>
        </div>
      </div>

      <SatisForm
        baslik={f.duzenlemeMi ? 'Satış Bilgileri' : 'Yeni Satış Belgesi'}
        form={f.form}
        satisNo={f.satisNo}
        durum={f.durum}
        duzenlemeMi={f.duzenlemeMi}
        yukleniyor={f.yukleniyor}
        kaydediliyor={f.kaydediliyor}
        hata={f.hata}
        alanHatalari={f.alanHatalari}
        cariler={f.cariler}
        urunler={f.urunler}
        kasalar={f.kasalar}
        ayarlar={f.ayarlar}
        fiyatKaynaklari={f.fiyatKaynaklari}
        araToplam={f.araToplam}
        genelToplam={f.genelToplam}
        odemeToplam={f.odemeToplam}
        onAlan={f.alanGuncelle}
        onKalem={f.kalemGuncelle}
        onKalemUrunSecildi={f.kalemUrunSecildi}
        onKalemEkle={f.kalemEkle}
        onKalemSil={f.kalemSil}
        onOdeme={f.odemeGuncelle}
        onOdemeEkle={f.odemeEkle}
        onOdemeSil={f.odemeSil}
        onKaydetTaslak={(e) => void f.kaydet(false, e)}
        onKaydetTamamla={() => void f.kaydet(true)}
        onIptal={f.iptal}
      />
    </div>
  )
}

export default SatisFormSayfa
