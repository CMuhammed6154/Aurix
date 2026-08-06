import { Link } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import FirmaDetayBaslik from '../components/firma/FirmaDetayBaslik'
import FirmaDetayGecmisSekme from '../components/firma/FirmaDetayGecmisSekme'
import FirmaDetayGenelSekme from '../components/firma/FirmaDetayGenelSekme'
import FirmaDetayLisansSekme from '../components/firma/FirmaDetayLisansSekme'
import { Loading } from '../components/ui'
import { FIRMA_DETAY_SEKMELER, useFirmaDetay } from '../hooks/useFirmaDetay'
import { sinifBirlestir } from '../utils/sinifBirlestir'
import SubeListesi from './SubeListesi'

function FirmaDetay() {
  const d = useFirmaDetay()

  if (d.yukleniyor) {
    return (
      <div className="ax-page">
        <Loading blokMu metin="Firma detayı yükleniyor…" />
      </div>
    )
  }

  if (!d.firma) {
    return (
      <div className="ax-page">
        <Bildirim tip="hata" mesaj={d.hata || 'Firma bulunamadı.'} />
        <Link to="/yonetim/firmalar" className="ax-btn ax-btn--secondary">
          Firmalara Dön
        </Link>
      </div>
    )
  }

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={d.hata} />
      <Bildirim tip="basari" mesaj={d.basari} />

      <FirmaDetayBaslik
        firma={d.firma}
        islemde={d.islemde}
        onDuzenle={d.duzenle}
        onAktifPasif={() => void (d.firma!.AktifMi ? d.pasifYap() : d.aktifYap())}
      />

      <div className="ax-tabs" role="tablist">
        {FIRMA_DETAY_SEKMELER.map((s) => (
          <button
            key={s.id}
            type="button"
            role="tab"
            aria-selected={d.sekme === s.id}
            className={sinifBirlestir(
              'ax-tabs__btn',
              d.sekme === s.id && 'ax-tabs__btn--active',
            )}
            onClick={() => d.sekmeDegistir(s.id)}
          >
            {s.etiket}
          </button>
        ))}
      </div>

      {d.sekme === 'genel' && (
        <FirmaDetayGenelSekme firma={d.firma} aktifLisans={d.aktifLisans} />
      )}

      {d.sekme === 'lisans' && (
        <FirmaDetayLisansSekme
          firma={d.firma}
          islemde={d.islemde}
          onLisansEkle={d.lisansEkle}
          onLisansDuzenle={d.lisansDuzenle}
          onLisansPasif={(id) => void d.lisansPasifEt(id)}
        />
      )}

      {d.sekme === 'subeler' && <SubeListesi firmaId={d.firma.Id} />}

      {d.sekme === 'gecmis' && (
        <FirmaDetayGecmisSekme
          loglar={d.loglar}
          logYukleniyor={d.logYukleniyor}
          seciliLog={d.seciliLog}
          onDetay={d.setSeciliLog}
          onKapat={() => d.setSeciliLog(null)}
        />
      )}
    </div>
  )
}

export default FirmaDetay
