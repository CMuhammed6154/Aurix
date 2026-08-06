import {
  Button,
  DatePicker,
  FormField,
  Input,
  Select,
} from '../ui'
import type { Firma } from '../../models/Firma'
import type { SistemLogFiltre } from '../../models/SistemLog'
import { SONUC_SECENEKLERI } from './sistemLogYardimci'

type Props = {
  filtre: SistemLogFiltre
  firmalar: Firma[]
  moduller: string[]
  aktifKriterSayisi: number
  onFiltre: (guncelle: (f: SistemLogFiltre) => SistemLogFiltre) => void
  onTemizle: () => void
  onSorgula: () => void
}

function SistemLogFiltrePaneli({
  filtre,
  firmalar,
  moduller,
  aktifKriterSayisi,
  onFiltre,
  onTemizle,
  onSorgula,
}: Props) {
  return (
    <section className="ax-filtre-panel" aria-labelledby="log-filtre-baslik">
      <div className="ax-filtre-panel__header">
        <div>
          <h2 id="log-filtre-baslik" className="ax-filtre-panel__title">
            Arama kriterleri
          </h2>
        </div>
        {aktifKriterSayisi > 0 ? (
          <span className="ax-filtre-panel__badge">
            {aktifKriterSayisi} aktif filtre
          </span>
        ) : null}
      </div>

      <div className="ax-filtre-panel__grid">
        <FormField label="Başlangıç tarihi" htmlFor="log-baslangic">
          <DatePicker
            id="log-baslangic"
            value={filtre.BaslangicTarihi ?? ''}
            onChange={(e) =>
              onFiltre((f) => ({ ...f, BaslangicTarihi: e.target.value }))
            }
          />
        </FormField>
        <FormField label="Bitiş tarihi" htmlFor="log-bitis">
          <DatePicker
            id="log-bitis"
            value={filtre.BitisTarihi ?? ''}
            onChange={(e) =>
              onFiltre((f) => ({ ...f, BitisTarihi: e.target.value }))
            }
          />
        </FormField>
        <FormField label="Firma" htmlFor="log-firma">
          <Select
            id="log-firma"
            value={
              filtre.FirmaId === undefined || filtre.FirmaId === ''
                ? ''
                : String(filtre.FirmaId)
            }
            onChange={(e) =>
              onFiltre((f) => ({
                ...f,
                FirmaId: e.target.value ? Number(e.target.value) : '',
              }))
            }
            placeholder="Tümü"
            aranabilirMi
            options={[
              { value: '', label: 'Tümü' },
              ...firmalar.map((f) => ({
                value: String(f.Id),
                label: f.FirmaAdi,
              })),
            ]}
          />
        </FormField>
        <FormField label="Modül" htmlFor="log-modul">
          <Select
            id="log-modul"
            value={filtre.Modul ?? ''}
            onChange={(e) =>
              onFiltre((f) => ({ ...f, Modul: e.target.value }))
            }
            options={[
              { value: '', label: 'Tümü' },
              ...moduller.map((m) => ({ value: m, label: m })),
            ]}
          />
        </FormField>
        <FormField label="Kullanıcı" htmlFor="log-kullanici">
          <Input
            id="log-kullanici"
            type="search"
            placeholder="Ad soyad"
            value={filtre.KullaniciAdi ?? ''}
            onChange={(e) =>
              onFiltre((f) => ({ ...f, KullaniciAdi: e.target.value }))
            }
            onKeyDown={(e) => {
              if (e.key === 'Enter') onSorgula()
            }}
          />
        </FormField>
        <FormField label="Sonuç" htmlFor="log-sonuc">
          <Select
            id="log-sonuc"
            value={filtre.BasariliMi ?? ''}
            onChange={(e) =>
              onFiltre((f) => ({
                ...f,
                BasariliMi: e.target.value as '' | 'true' | 'false',
              }))
            }
            options={SONUC_SECENEKLERI}
          />
        </FormField>
      </div>

      <div className="ax-filtre-panel__actions">
        <Button type="button" variant="secondary" onClick={onTemizle}>
          Temizle
        </Button>
        <Button type="button" onClick={onSorgula}>
          Sorgula
        </Button>
      </div>
    </section>
  )
}

export default SistemLogFiltrePaneli
