import { Navigate, useParams } from 'react-router-dom'
import TamirForm from '../../../components/tamir/TamirForm'
import { useAuth } from '../../../auth/AuthContext'
import { useTamirForm } from '../../../hooks/useTamirForm'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function TamirFormSayfa() {
  const { id } = useParams()
  const { oturum, yetkiKontrol } = useAuth()
  const tamirId = id ? Number(id) : undefined
  const duzenlemeMi = tamirId != null && !Number.isNaN(tamirId) && tamirId > 0
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  if (duzenlemeMi && !(yoneticiMi || yetkiKontrol(YetkiKodlari.Tamir.Guncelle))) {
    return <Navigate to="/firma/yetkisiz" replace />
  }
  if (!duzenlemeMi && !(yoneticiMi || yetkiKontrol(YetkiKodlari.Tamir.Ekle))) {
    return <Navigate to="/firma/yetkisiz" replace />
  }

  return <TamirFormIcerik tamirId={duzenlemeMi ? tamirId : undefined} />
}

function TamirFormIcerik({ tamirId }: { tamirId?: number }) {
  const f = useTamirForm(tamirId)

  return (
    <div className="ax-page ax-tamir-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>{f.duzenlemeMi ? 'Tamir Düzenle' : 'Yeni Tamir'}</h1>
          <p>
            {f.duzenlemeMi
              ? 'Tamir / servis bilgilerini güncelleyin.'
              : 'Müşteriden kabul edilen ürün için yeni tamir kaydı oluşturun.'}
          </p>
        </div>
      </div>

      <TamirForm
        baslik={f.duzenlemeMi ? 'Tamir Bilgileri' : 'Yeni Tamir Kaydı'}
        form={f.form}
        tamirNo={f.tamirNo}
        durum={f.durum}
        duzenlemeMi={f.duzenlemeMi}
        yukleniyor={f.yukleniyor}
        kaydediliyor={f.kaydediliyor}
        hata={f.hata}
        alanHatalari={f.alanHatalari}
        cariler={f.cariler}
        urunler={f.urunler}
        subeler={f.subeler}
        onAlan={f.alanGuncelle}
        onSubmit={(e) => void f.kaydet(e)}
        onIptal={f.iptal}
      />
    </div>
  )
}

export default TamirFormSayfa
