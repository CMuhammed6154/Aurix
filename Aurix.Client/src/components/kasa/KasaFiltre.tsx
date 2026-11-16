import { AramaKutusu, DatePicker, Select } from '../ui'
import type { SelectOption } from '../ui'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import { KASA_HAREKET_TIPLERI, KASA_PARA_BIRIMLERI, type KasaListe } from '../../models/Kasa'
import type { KasaSekme } from '../../hooks/useKasalar'

type Props = {
  sekme: KasaSekme
  arama: string
  subeFiltresi: number | ''
  kasaFiltresi: number | ''
  paraBirimiFiltresi: string
  hareketTipiFiltresi: string
  aktifMiFiltresi: boolean | ''
  baslangicTarihi: string
  bitisTarihi: string
  subeler: FirmaSubeOzet[]
  kasalar: KasaListe[]
  onArama: (v: string) => void
  onSube: (v: number | '') => void
  onKasa: (v: number | '') => void
  onParaBirimi: (v: string) => void
  onHareketTipi: (v: string) => void
  onAktifMi: (v: boolean | '') => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onSekme: (v: KasaSekme) => void
}

function KasaFiltre(props: Props) {
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm şubeler' },
    ...props.subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]
  const kasaSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm kasalar' },
    ...props.kasalar.map((k) => ({
      value: String(k.Id),
      label: `${k.KasaKodu} — ${k.KasaAdi}`,
    })),
  ]
  const paraSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm para birimleri' },
    ...KASA_PARA_BIRIMLERI.map((p) => ({ value: p, label: p })),
  ]
  const tipSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm hareketler' },
    ...KASA_HAREKET_TIPLERI.map((t) => ({ value: t.value, label: t.label })),
  ]
  const durumSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm durumlar' },
    { value: 'true', label: 'Aktif' },
    { value: 'false', label: 'Pasif' },
  ]

  return (
    <div className="ax-filtre-satir ax-stok-filtre">
      <div className="ax-tabs ax-tabs--gömülü" role="tablist" aria-label="Kasa görünümü">
        <button
          type="button"
          role="tab"
          aria-selected={props.sekme === 'kasalar'}
          className={sinifBirlestir('ax-tabs__btn', props.sekme === 'kasalar' && 'ax-tabs__btn--active')}
          onClick={() => props.onSekme('kasalar')}
        >
          Kasalar
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={props.sekme === 'hareket'}
          className={sinifBirlestir('ax-tabs__btn', props.sekme === 'hareket' && 'ax-tabs__btn--active')}
          onClick={() => props.onSekme('hareket')}
        >
          Hareketler
        </button>
      </div>
      {props.sekme === 'kasalar' ? (
        <AramaKutusu
          className="ax-stok-filtre__arama"
          placeholder="Kasa adı veya kodu…"
          value={props.arama}
          onChange={props.onArama}
          aria-label="Kasa ara"
        />
      ) : (
        <>
          <Select
            options={kasaSecenekleri}
            value={props.kasaFiltresi === '' ? '' : String(props.kasaFiltresi)}
            onChange={(e) => props.onKasa(e.target.value ? Number(e.target.value) : '')}
            aria-label="Kasa"
          />
          <Select
            options={tipSecenekleri}
            value={props.hareketTipiFiltresi}
            onChange={(e) => props.onHareketTipi(e.target.value)}
            aria-label="Hareket tipi"
          />
          <DatePicker
            value={props.baslangicTarihi}
            onChange={(e) => props.onBaslangic(e.target.value)}
            aria-label="Başlangıç"
          />
          <DatePicker
            value={props.bitisTarihi}
            onChange={(e) => props.onBitis(e.target.value)}
            aria-label="Bitiş"
          />
        </>
      )}
      <Select
        options={subeSecenekleri}
        value={props.subeFiltresi === '' ? '' : String(props.subeFiltresi)}
        onChange={(e) => props.onSube(e.target.value ? Number(e.target.value) : '')}
        aria-label="Şube"
      />
      <Select
        options={paraSecenekleri}
        value={props.paraBirimiFiltresi}
        onChange={(e) => props.onParaBirimi(e.target.value)}
        aria-label="Para birimi"
      />
      {props.sekme === 'kasalar' ? (
        <Select
          options={durumSecenekleri}
          value={props.aktifMiFiltresi === '' ? '' : String(props.aktifMiFiltresi)}
          onChange={(e) => {
            if (e.target.value === '') props.onAktifMi('')
            else props.onAktifMi(e.target.value === 'true')
          }}
          aria-label="Durum"
        />
      ) : null}
    </div>
  )
}

export default KasaFiltre
