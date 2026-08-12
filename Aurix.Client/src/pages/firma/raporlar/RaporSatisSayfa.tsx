import BelgeRaporSayfa from './BelgeRaporSayfa'

function RaporSatisSayfa() {
  return (
    <BelgeRaporSayfa
      baslik="Satış raporu"
      aciklama="Satış belgelerinin özeti ve detay listesi."
      apiYol="satis"
      csvAd="satis-raporu"
    />
  )
}

export default RaporSatisSayfa
