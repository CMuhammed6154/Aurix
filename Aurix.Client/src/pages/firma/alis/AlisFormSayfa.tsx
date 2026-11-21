import { Navigate, useParams } from 'react-router-dom'
import AlisForm from '../../../components/alis/AlisForm'
import { useAuth } from '../../../auth/AuthContext'
import { useAlisForm } from '../../../hooks/useAlisForm'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function AlisFormSayfa() {
  const { id } = useParams()
  const { oturum, yetkiKontrol } = useAuth()
  const alisId = id ? Number(id) : undefined
  const duzenlemeMi = alisId != null && !Number.isNaN(alisId) && alisId > 0
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  if (duzenlemeMi && !(yoneticiMi || yetkiKontrol(YetkiKodlari.Alis.Guncelle))) {
    return <Navigate to="/firma/yetkisiz" replace />
  }
  if (
    !duzenlemeMi &&
    !(
      yoneticiMi ||
      yetkiKontrol(YetkiKodlari.Alis.Olustur) ||
      yetkiKontrol(YetkiKodlari.Alis.Ekle)
    )
  ) {
    return <Navigate to="/firma/yetkisiz" replace />
  }

  return <AlisFormIcerik alisId={duzenlemeMi ? alisId : undefined} />
}

function AlisFormIcerik({ alisId }: { alisId?: number }) {
  const f = useAlisForm(alisId)

  return (
    <div className="ax-page ax-alis-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>{f.duzenlemeMi ? 'Alış Düzenle' : 'Yeni Alış'}</h1>
          <p>
            {f.duzenlemeMi
              ? 'Taslak alış belgesini güncelleyin.'
              : 'Yeni alış belgesi oluşturun (taslak veya hemen tamamla).'}
          </p>
        </div>
      </div>

      <AlisForm
        baslik={f.duzenlemeMi ? 'Alış Bilgileri' : 'Yeni Alış Belgesi'}
        form={f.form}
        alisNo={f.alisNo}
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
        araToplam={f.araToplam}
        genelToplam={f.genelToplam}
        odemeToplam={f.odemeToplam}
        onAlan={f.alanGuncelle}
        onKalem={f.kalemGuncelle}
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

export default AlisFormSayfa
