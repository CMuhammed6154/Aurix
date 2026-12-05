import { useAuth } from '../../auth/AuthContext'
import { Button } from '../ui'

export type FisSatiri = {
  ad: string
  detay?: string
  miktar?: string
  tutar: string
}

type Props = {
  baslik: string
  belgeNo: string
  tarih: string
  subeAdi?: string | null
  cariAdi?: string | null
  satirlar: FisSatiri[]
  ozet: { etiket: string; deger: string }[]
  odemeler?: { etiket: string; deger: string }[]
  not?: string | null
}

/**
 * Yazdırılabilir belge fişi. Ekranda gizlidir; tarayıcı yazdırma (Ctrl+P / Yazdır düğmesi)
 * sırasında yalnızca bu alan görünür (bkz. premium-yazdir.css). Termal fiş ve A4 için uygundur.
 */
export function BelgeFisi({
  baslik,
  belgeNo,
  tarih,
  subeAdi,
  cariAdi,
  satirlar,
  ozet,
  odemeler,
  not,
}: Props) {
  const { oturum } = useAuth()
  return (
    <section className="ax-fis" aria-hidden>
      <header className="ax-fis__ust">
        <h2>{oturum?.FirmaAdi ?? 'Aurix'}</h2>
        {subeAdi ? <p>{subeAdi}</p> : null}
        <strong>{baslik}</strong>
      </header>
      <dl className="ax-fis__meta">
        <div>
          <dt>Belge No</dt>
          <dd>{belgeNo}</dd>
        </div>
        <div>
          <dt>Tarih</dt>
          <dd>{tarih}</dd>
        </div>
        {cariAdi ? (
          <div>
            <dt>Cari</dt>
            <dd>{cariAdi}</dd>
          </div>
        ) : null}
      </dl>
      <table className="ax-fis__tablo">
        <thead>
          <tr>
            <th>Ürün / Açıklama</th>
            <th>Miktar</th>
            <th>Tutar</th>
          </tr>
        </thead>
        <tbody>
          {satirlar.map((s, i) => (
            <tr key={i}>
              <td>
                {s.ad}
                {s.detay ? <small>{s.detay}</small> : null}
              </td>
              <td>{s.miktar ?? ''}</td>
              <td>{s.tutar}</td>
            </tr>
          ))}
        </tbody>
      </table>
      <dl className="ax-fis__ozet">
        {ozet.map((o) => (
          <div key={o.etiket}>
            <dt>{o.etiket}</dt>
            <dd>{o.deger}</dd>
          </div>
        ))}
      </dl>
      {odemeler && odemeler.length > 0 ? (
        <>
          <p className="ax-fis__alt-baslik">Ödemeler</p>
          <dl className="ax-fis__ozet">
            {odemeler.map((o, i) => (
              <div key={i}>
                <dt>{o.etiket}</dt>
                <dd>{o.deger}</dd>
              </div>
            ))}
          </dl>
        </>
      ) : null}
      {not ? <p className="ax-fis__not">{not}</p> : null}
      <footer className="ax-fis__alt">Bizi tercih ettiğiniz için teşekkür ederiz.</footer>
    </section>
  )
}

export function YazdirButonu({ metin = 'Yazdır' }: { metin?: string }) {
  return (
    <Button variant="outline" onClick={() => window.print()}>
      {metin}
    </Button>
  )
}
