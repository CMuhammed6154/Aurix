import BelgeRaporSayfa from './BelgeRaporSayfa'

function RaporAlisSayfa() {
  return (
    <BelgeRaporSayfa
      baslik="Alış raporu"
      aciklama="Alış belgelerinin özeti ve detay listesi."
      apiYol="alis"
      csvAd="alis-raporu"
    />
  )
}

export default RaporAlisSayfa
