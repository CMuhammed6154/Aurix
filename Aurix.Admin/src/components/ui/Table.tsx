import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import EmptyState from './EmptyState'
import Loading from './Loading'
import Button from './Button'

export type TableColumn<T> = {
  id: string
  baslik: string
  siralanabilirMi?: boolean
  hizala?: 'left' | 'right' | 'center'
  genislik?: string
  /** md: ≤1200px gizle | sm: ≤800px gizle */
  gizle?: 'md' | 'sm'
  hucre: (satir: T) => ReactNode
}

export type SortDurumu = {
  kolonId: string
  yon: 'asc' | 'desc'
} | null

type Props<T> = {
  kolonlar: TableColumn<T>[]
  veriler: T[]
  anahtar: (satir: T) => string | number
  baslik?: string
  filtreAlani?: ReactNode
  ustAksiyon?: ReactNode
  /** Satır sonu işlem alanı (otomatik "İşlem" kolonu) */
  satirAksiyon?: (satir: T) => ReactNode
  islemBaslik?: string
  siralama?: SortDurumu
  onSiralamaDegisti?: (sonraki: SortDurumu) => void
  sayfa?: number
  sayfaBoyutu?: number
  toplamKayit?: number
  onSayfaDegisti?: (sayfa: number) => void
  yukleniyorMu?: boolean
  bosBaslik?: string
  bosAciklama?: string
  className?: string
}

function Table<T>({
  kolonlar,
  veriler,
  anahtar,
  baslik,
  filtreAlani,
  ustAksiyon,
  satirAksiyon,
  islemBaslik = 'İşlem',
  siralama,
  onSiralamaDegisti,
  sayfa = 1,
  sayfaBoyutu = 10,
  toplamKayit,
  onSayfaDegisti,
  yukleniyorMu = false,
  bosBaslik = 'Kayıt bulunamadı',
  bosAciklama = 'Filtreleri değiştirerek tekrar deneyin.',
  className,
}: Props<T>) {
  const tumKolonlar: TableColumn<T>[] = satirAksiyon
    ? [
        ...kolonlar,
        {
          id: '__islem',
          baslik: islemBaslik,
          hizala: 'right',
          genislik: '72px',
          hucre: (satir) => (
            <div className="ax-table__actions">{satirAksiyon(satir)}</div>
          ),
        },
      ]
    : kolonlar

  const toplam = toplamKayit ?? veriler.length
  const toplamSayfa = Math.max(1, Math.ceil(toplam / sayfaBoyutu))
  const baslangic = toplam === 0 ? 0 : (sayfa - 1) * sayfaBoyutu + 1
  const bitis = Math.min(sayfa * sayfaBoyutu, toplam)

  function siralaTikla(kolonId: string) {
    if (!onSiralamaDegisti) return
    if (siralama?.kolonId === kolonId) {
      onSiralamaDegisti(siralama.yon === 'asc' ? { kolonId, yon: 'desc' } : null)
    } else {
      onSiralamaDegisti({ kolonId, yon: 'asc' })
    }
  }

  return (
    <div className={sinifBirlestir('ax-table-shell', className)}>
      {(baslik || filtreAlani || ustAksiyon) && (
        <div className="ax-table-toolbar">
          <div>
            {baslik && <h2 className="ax-table-toolbar__title">{baslik}</h2>}
          </div>
          <div className="ax-table-toolbar__filters">
            {filtreAlani}
            {ustAksiyon}
          </div>
        </div>
      )}

      <div className="ax-table-wrap">
        {yukleniyorMu ? (
          <Loading variant="table" metin="Tablo yükleniyor…" />
        ) : veriler.length === 0 ? (
          <EmptyState baslik={bosBaslik} aciklama={bosAciklama} />
        ) : (
          <table className="ax-table">
            <thead>
              <tr>
                {tumKolonlar.map((kolon) => {
                  const aktif = siralama?.kolonId === kolon.id
                  return (
                    <th
                      key={kolon.id}
                      style={{
                        width: kolon.genislik,
                        textAlign: kolon.hizala,
                      }}
                      className={sinifBirlestir(
                        kolon.siralanabilirMi && 'ax-table__sortable',
                        kolon.gizle === 'md' && 'ax-col-gizle-md',
                        kolon.gizle === 'sm' && 'ax-col-gizle-sm',
                      )}
                      onClick={() =>
                        kolon.siralanabilirMi && siralaTikla(kolon.id)
                      }
                      aria-sort={
                        aktif
                          ? siralama?.yon === 'asc'
                            ? 'ascending'
                            : 'descending'
                          : undefined
                      }
                    >
                      {kolon.baslik}
                      {kolon.siralanabilirMi && (
                        <span
                          className={sinifBirlestir(
                            'ax-table__sort',
                            aktif && 'ax-table__sort--active',
                          )}
                        >
                          {aktif ? (siralama?.yon === 'asc' ? '↑' : '↓') : '↕'}
                        </span>
                      )}
                    </th>
                  )
                })}
              </tr>
            </thead>
            <tbody>
              {veriler.map((satir) => (
                <tr key={anahtar(satir)}>
                  {tumKolonlar.map((kolon) => (
                    <td
                      key={kolon.id}
                      style={{ textAlign: kolon.hizala }}
                      className={sinifBirlestir(
                        kolon.gizle === 'md' && 'ax-col-gizle-md',
                        kolon.gizle === 'sm' && 'ax-col-gizle-sm',
                      )}
                    >
                      {kolon.hucre(satir)}
                    </td>
                  ))}
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {onSayfaDegisti && (
        <div className="ax-table-pagination">
          <span>
            {toplam === 0
              ? '0 kayıt'
              : `${baslangic}–${bitis} / ${toplam} kayıt`}
          </span>
          <div className="ax-table-pagination__controls">
            <Button
              variant="secondary"
              size="sm"
              disabled={sayfa <= 1}
              onClick={() => onSayfaDegisti(sayfa - 1)}
            >
              Önceki
            </Button>
            <span>
              {sayfa} / {toplamSayfa}
            </span>
            <Button
              variant="secondary"
              size="sm"
              disabled={sayfa >= toplamSayfa}
              onClick={() => onSayfaDegisti(sayfa + 1)}
            >
              Sonraki
            </Button>
          </div>
        </div>
      )}
    </div>
  )
}

export default Table
