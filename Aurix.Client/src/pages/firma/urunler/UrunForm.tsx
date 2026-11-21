import { Navigate, useParams } from 'react-router-dom'
import UrunFormKart from '../../../components/urun/UrunFormKart'
import { useAuth } from '../../../auth/AuthContext'
import { useUrunForm } from '../../../hooks/useUrunForm'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function UrunForm() {
  const { id } = useParams()
  const { oturum, yetkiKontrol } = useAuth()
  const urunId = id ? Number(id) : undefined
  const duzenlemeMi = urunId != null && !Number.isNaN(urunId) && urunId > 0
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  if (duzenlemeMi && !(yoneticiMi || yetkiKontrol(YetkiKodlari.Urun.Guncelle))) {
    return <Navigate to="/firma/yetkisiz" replace />
  }
  if (!duzenlemeMi && !(yoneticiMi || yetkiKontrol(YetkiKodlari.Urun.Ekle))) {
    return <Navigate to="/firma/yetkisiz" replace />
  }

  return <UrunFormIcerik urunId={duzenlemeMi ? urunId : undefined} />
}

function UrunFormIcerik({ urunId }: { urunId?: number }) {
  const f = useUrunForm(urunId)

  return (
    <div className="ax-page ax-urun-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>{f.duzenlemeMi ? 'Ürün Düzenle' : 'Yeni Ürün'}</h1>
          <p>
            {f.duzenlemeMi
              ? 'Ürün kart bilgilerini güncelleyin.'
              : 'Firma kapsamlı yeni ürün kartı oluşturun.'}
          </p>
        </div>
      </div>

      <UrunFormKart
        baslik={f.duzenlemeMi ? 'Ürün Bilgileri' : 'Yeni Ürün Kartı'}
        form={f.form}
        urunNo={f.urunNo}
        duzenlemeMi={f.duzenlemeMi}
        sekme={f.sekme}
        onSekme={f.setSekme}
        yukleniyor={f.yukleniyor}
        kaydediliyor={f.kaydediliyor}
        hata={f.hata}
        alanHatalari={f.alanHatalari}
        gruplar={f.gruplar}
        madenler={f.madenler}
        ayarlar={f.ayarlar}
        birimler={f.birimler}
        markalar={f.markalar}
        tasTurleri={f.tasTurleri}
        anaUrunAdi={f.anaUrunAdi}
        anaUrunNo={f.anaUrunNo}
        varyantlar={f.varyantlar}
        onAlan={f.alanGuncelle}
        onBarkodlar={f.barkodlariAyarla}
        onTaslar={f.taslariAyarla}
        onBilesenler={f.bilesenleriAyarla}
        onSertifikalar={f.sertifikalariAyarla}
        onYeniVaryant={f.yeniVaryantEkle}
        onVaryantGoster={f.varyantGoster}
        onSubmit={(e) => void f.kaydet(e)}
        onIptal={f.iptal}
        fiyatOnizleme={f.fiyatOnizleme}
        fiyatHesaplaniyor={f.fiyatHesaplaniyor}
        fiyatHata={f.fiyatHata}
        onFiyatiOnizle={() => void f.fiyatiOnizle()}
      />
    </div>
  )
}

export default UrunForm
