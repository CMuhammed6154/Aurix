import { AramaKutusu, DatePicker, Select } from '../ui'
import type { SelectOption } from '../ui'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import { BANKA_HAREKET_TIPLERI, BANKA_PARA_BIRIMLERI, type BankaHesapListe } from '../../models/Banka'
import type { BankaSekme } from '../../hooks/useBankaHesaplari'

type Props = {
  sekme: BankaSekme
  arama: string
  subeFiltresi: number | ''
  hesapFiltresi: number | ''
  paraBirimiFiltresi: string
  hareketTipiFiltresi: string
  aktifMiFiltresi: boolean | ''
  baslangicTarihi: string
  bitisTarihi: string
  subeler: FirmaSubeOzet[]
  hesaplar: BankaHesapListe[]
  onArama: (v: string) => void
  onSube: (v: number | '') => void
  onHesap: (v: number | '') => void
  onParaBirimi: (v: string) => void
  onHareketTipi: (v: string) => void
  onAktifMi: (v: boolean | '') => void
  onBaslangic: (v: string) => void
  onBitis: (v: string) => void
  onSekme: (v: BankaSekme) => void
}

function BankaFiltre(props: Props) {
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm şubeler' },
    ...props.subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]
  const hesapSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm hesaplar' },
    ...props.hesaplar.map((h) => ({
      value: String(h.Id),
      label: `${h.BankaAdi} — ${h.HesapAdi}`,
    })),
  ]
  const paraSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm para birimleri' },
    ...BANKA_PARA_BIRIMLERI.map((p) => ({ value: p, label: p })),
  ]
  const tipSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm hareketler' },
    ...BANKA_HAREKET_TIPLERI.map((t) => ({ value: t.value, label: t.label })),
  ]
  const durumSecenekleri: SelectOption[] = [
    { value: '', label: 'Tüm durumlar' },
    { value: 'true', label: 'Aktif' },
    { value: 'false', label: 'Pasif' },
  ]

  return (
    <div className="ax-filtre-satir ax-stok-filtre">
      <div className="ax-tabs ax-tabs--gömülü" role="tablist" aria-label="Banka görünümü">
        <button
          type="button"
          role="tab"
          aria-selected={props.sekme === 'hesaplar'}
          className={sinifBirlestir(
            'ax-tabs__btn',
            props.sekme === 'hesaplar' && 'ax-tabs__btn--active',
          )}
          onClick={() => props.onSekme('hesaplar')}
        >
          Hesaplar
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={props.sekme === 'hareket'}
          className={sinifBirlestir(
            'ax-tabs__btn',
            props.sekme === 'hareket' && 'ax-tabs__btn--active',
          )}
          onClick={() => props.onSekme('hareket')}
        >
          Hareketler
        </button>
      </div>
      {props.sekme === 'hesaplar' ? (
        <AramaKutusu
          className="ax-stok-filtre__arama"
          placeholder="Banka, hesap adı veya IBAN…"
          value={props.arama}
          onChange={props.onArama}
          aria-label="Banka hesabı ara"
        />
      ) : (
        <>
          <Select
            options={hesapSecenekleri}
            value={props.hesapFiltresi === '' ? '' : String(props.hesapFiltresi)}
            onChange={(e) => props.onHesap(e.target.value ? Number(e.target.value) : '')}
            aria-label="Banka hesabı"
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
      {props.sekme === 'hesaplar' ? (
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

export default BankaFiltre
