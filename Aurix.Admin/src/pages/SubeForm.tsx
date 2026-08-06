import Bildirim from '../components/Bildirim'
import SubeKayitFormu from '../components/sube/SubeKayitFormu'
import { Loading } from '../components/ui'
import { useSubeForm } from '../hooks/useSubeForm'

function SubeForm() {
  const s = useSubeForm()

  if (s.yukleniyor) {
    return (
      <div className="ax-page">
        <Loading blokMu metin="Şube bilgileri yükleniyor…" />
      </div>
    )
  }

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={s.hata} />

      <SubeKayitFormu
        form={s.form}
        duzenlemeMi={s.duzenlemeMi}
        kaydediliyor={s.kaydediliyor}
        alanHatalari={s.alanHatalari}
        geriYol={s.geriYol}
        onAlanGuncelle={s.alanGuncelle}
        onKaydet={(e) => void s.kaydet(e)}
      />
    </div>
  )
}

export default SubeForm
