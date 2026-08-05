import { Card, CardBody, EmptyState } from '../components/ui'

function Ayarlar() {
  return (
    <div className="ax-page">
      <Card>
        <CardBody>
          <EmptyState
            baslik="Sistem ayarları"
            aciklama="Bu bölüm yol haritasındaki sonraki adımlarda etkinleştirilecektir. Mevcut yapı korunmuştur."
            ikon="⚙"
          />
        </CardBody>
      </Card>
    </div>
  )
}

export default Ayarlar
