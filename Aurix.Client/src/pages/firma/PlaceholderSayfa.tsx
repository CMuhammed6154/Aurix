import { EmptyState } from '../../components/ui'

type Props = {
  baslik: string
}

function PlaceholderSayfa({ baslik }: Props) {
  return (
    <div className="ax-page">
      <EmptyState
        baslik={baslik}
        aciklama="Bu ERP modülü sonraki aşamada geliştirilecektir."
        ikon="◆"
      />
    </div>
  )
}

export default PlaceholderSayfa
