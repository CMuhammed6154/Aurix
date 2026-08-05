import type { SistemLogFiltre } from '../models/SistemLog'
import type { Firma } from '../models/Firma'

type Props = {
  filtre: SistemLogFiltre
  firmalar: Firma[]
  moduller: string[]
  onChange: (filtre: SistemLogFiltre) => void
  onAra: () => void
  onTemizle: () => void
}

function FiltrePaneli({ filtre, firmalar, moduller, onChange, onAra, onTemizle }: Props) {
  return (
    <div className="form-kutu genis filtre-paneli">
      <div className="filtre-grid">
        <label htmlFor="logBaslangic">
          Başlangıç
          <input
            id="logBaslangic"
            type="date"
            value={filtre.BaslangicTarihi ?? ''}
            onChange={(e) => onChange({ ...filtre, BaslangicTarihi: e.target.value })}
          />
        </label>

        <label htmlFor="logBitis">
          Bitiş
          <input
            id="logBitis"
            type="date"
            value={filtre.BitisTarihi ?? ''}
            onChange={(e) => onChange({ ...filtre, BitisTarihi: e.target.value })}
          />
        </label>

        <label htmlFor="logFirma">
          Firma
          <select
            id="logFirma"
            value={filtre.FirmaId === undefined || filtre.FirmaId === '' ? '' : filtre.FirmaId}
            onChange={(e) =>
              onChange({
                ...filtre,
                FirmaId: e.target.value ? Number(e.target.value) : '',
              })
            }
          >
            <option value="">Tümü</option>
            {firmalar.map((f) => (
              <option key={f.Id} value={f.Id}>
                {f.FirmaAdi}
              </option>
            ))}
          </select>
        </label>

        <label htmlFor="logModul">
          Modül
          <select
            id="logModul"
            value={filtre.Modul ?? ''}
            onChange={(e) => onChange({ ...filtre, Modul: e.target.value })}
          >
            <option value="">Tümü</option>
            {moduller.map((m) => (
              <option key={m} value={m}>
                {m}
              </option>
            ))}
          </select>
        </label>

        <label htmlFor="logKullanici">
          Kullanıcı
          <input
            id="logKullanici"
            type="text"
            value={filtre.KullaniciAdi ?? ''}
            onChange={(e) => onChange({ ...filtre, KullaniciAdi: e.target.value })}
            placeholder="Ad soyad"
          />
        </label>

        <label htmlFor="logBasari">
          Sonuç
          <select
            id="logBasari"
            value={filtre.BasariliMi ?? ''}
            onChange={(e) =>
              onChange({
                ...filtre,
                BasariliMi: e.target.value as '' | 'true' | 'false',
              })
            }
          >
            <option value="">Tümü</option>
            <option value="true">Başarılı</option>
            <option value="false">Başarısız</option>
          </select>
        </label>
      </div>

      <div className="form-aksiyonlar">
        <button type="button" className="birincil-dugme" onClick={onAra}>
          Filtrele
        </button>
        <button type="button" className="ikincil-dugme" onClick={onTemizle}>
          Temizle
        </button>
      </div>
    </div>
  )
}

export default FiltrePaneli
