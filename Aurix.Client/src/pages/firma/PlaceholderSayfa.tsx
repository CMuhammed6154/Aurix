type Props = {
  baslik: string
}

function PlaceholderSayfa({ baslik }: Props) {
  return (
    <div className="firma-placeholder">
      <h1>{baslik}</h1>
      <p>Bu modül sonraki aşamada geliştirilecektir.</p>
    </div>
  )
}

export default PlaceholderSayfa
