import { PARA_BIRIMLERI, TARIH_FORMATLARI } from '../models/FirmaAyar'
import type { FirmaOturumSube } from '../models/FirmaAyarlar'

type Props = {
  varsayilanSubeId: number | null
  paraBirimi: string
  tarihFormati: string
  subeler: FirmaOturumSube[]
  onVarsayilanSubeId: (v: number | null) => void
  onParaBirimi: (v: string) => void
  onTarihFormati: (v: string) => void
}

function SistemAyarForm(props: Props) {
  return (
    <section className="firma-ayar-bolum">
      <h2>Sistem Ayarları</h2>

      <div className="form-satir-3">
        <div className="form-alan">
          <label htmlFor="varsayilanSube">Varsayılan Şube</label>
          <select
            id="varsayilanSube"
            value={props.varsayilanSubeId ?? ''}
            onChange={(e) =>
              props.onVarsayilanSubeId(e.target.value ? Number(e.target.value) : null)
            }
          >
            <option value="">Seçiniz</option>
            {props.subeler.map((sube) => (
              <option key={sube.SubeId} value={sube.SubeId}>
                {sube.SubeAdi}
              </option>
            ))}
          </select>
        </div>

        <div className="form-alan">
          <label htmlFor="tarihFormati">Tarih Formatı</label>
          <select
            id="tarihFormati"
            value={props.tarihFormati}
            onChange={(e) => props.onTarihFormati(e.target.value)}
          >
            {TARIH_FORMATLARI.map((format) => (
              <option key={format} value={format}>
                {format}
              </option>
            ))}
          </select>
        </div>

        <div className="form-alan">
          <label htmlFor="paraBirimi">Para Birimi</label>
          <select
            id="paraBirimi"
            value={props.paraBirimi}
            onChange={(e) => props.onParaBirimi(e.target.value)}
          >
            {PARA_BIRIMLERI.map((birim) => (
              <option key={birim} value={birim}>
                {birim}
              </option>
            ))}
          </select>
        </div>
      </div>
    </section>
  )
}

export default SistemAyarForm
