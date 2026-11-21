import { useParams } from 'react-router-dom'
import CariFormKart from '../../../components/cari/CariFormKart'
import { useCariForm } from '../../../hooks/useCariForm'

function CariForm() {
  const { id } = useParams()
  const cariId = id ? Number(id) : undefined
  const f = useCariForm(
    cariId != null && !Number.isNaN(cariId) && cariId > 0 ? cariId : undefined,
  )

  return (
    <div className="ax-page ax-cari-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>{f.duzenlemeMi ? 'Cari Düzenle' : 'Yeni Cari'}</h1>
          <p>
            {f.duzenlemeMi
              ? 'Cari kart bilgilerini güncelleyin.'
              : 'Yeni müşteri veya tedarikçi kartı oluşturun.'}
          </p>
        </div>
      </div>

      <CariFormKart
        baslik={f.duzenlemeMi ? 'Cari Bilgileri' : 'Yeni Cari Kartı'}
        form={f.form}
        cariNo={f.cariNo}
        duzenlemeMi={f.duzenlemeMi}
        sekme={f.sekme}
        onSekme={f.setSekme}
        yukleniyor={f.yukleniyor}
        kaydediliyor={f.kaydediliyor}
        hata={f.hata}
        gruplar={f.gruplar}
        fiyatListeleri={f.fiyatListeleri}
        onAlan={f.alanGuncelle}
        onSubmit={(e) => void f.kaydet(e)}
        onIptal={f.iptal}
      />
    </div>
  )
}

export default CariForm
