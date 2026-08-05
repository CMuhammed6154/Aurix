import Toast from './ui/Toast'

type BildirimTipi = 'basari' | 'hata'

type Props = {
  tip: BildirimTipi
  mesaj: string
}

/** Sayfa içi bildirim — ortak Toast görünümünü kullanır */
function Bildirim({ tip, mesaj }: Props) {
  if (!mesaj) {
    return null
  }

  return (
    <div className="ax-bildirim">
      <Toast tip={tip === 'basari' ? 'success' : 'error'} mesaj={mesaj} />
    </div>
  )
}

export default Bildirim
