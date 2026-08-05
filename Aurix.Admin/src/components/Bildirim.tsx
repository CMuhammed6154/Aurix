type BildirimTipi = 'basari' | 'hata'

type Props = {
  tip: BildirimTipi
  mesaj: string
}

function Bildirim({ tip, mesaj }: Props) {
  if (!mesaj) {
    return null
  }

  return <div className={tip === 'basari' ? 'basari' : 'hata'}>{mesaj}</div>
}

export default Bildirim
