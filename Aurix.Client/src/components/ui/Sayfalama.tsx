import { IkonOkSol, IkonOkSag } from './Ikonlar'

type Props = {
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
  yukleniyor?: boolean
  onSayfa: (sayfa: number) => void
}

function Sayfalama({ toplamKayit, sayfa, toplamSayfa, yukleniyor = false, onSayfa }: Props) {
  if (toplamKayit <= 0) return null

  return (
    <div className="ax-sayfalama">
      <div className="ax-sayfalama__ozet">
        Toplam {toplamKayit} kayıt · Sayfa {sayfa}
        {toplamSayfa > 0 ? ` / ${toplamSayfa}` : ''}
      </div>
      <div className="ax-sayfalama__aksiyonlar">
        <button
          type="button"
          className="ax-sayfalama__ok"
          disabled={sayfa <= 1 || yukleniyor}
          onClick={() => onSayfa(sayfa - 1)}
          aria-label="Önceki sayfa"
        >
          <IkonOkSol />
        </button>
        <span className="ax-sayfalama__sayfa">
          {sayfa} / {Math.max(toplamSayfa, 1)}
        </span>
        <button
          type="button"
          className="ax-sayfalama__ok"
          disabled={yukleniyor || (toplamSayfa > 0 ? sayfa >= toplamSayfa : true)}
          onClick={() => onSayfa(sayfa + 1)}
          aria-label="Sonraki sayfa"
        >
          <IkonOkSag />
        </button>
      </div>
    </div>
  )
}

export default Sayfalama
