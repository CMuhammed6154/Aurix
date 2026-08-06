import LogDetayModal from '../LogDetayModal'
import LogTablosu from '../LogTablosu'
import { Card, CardBody, CardHeader } from '../ui'
import type { SistemLog } from '../../models/SistemLog'

type Props = {
  loglar: SistemLog[]
  logYukleniyor: boolean
  seciliLog: SistemLog | null
  onDetay: (log: SistemLog) => void
  onKapat: () => void
}

function FirmaDetayGecmisSekme({
  loglar,
  logYukleniyor,
  seciliLog,
  onDetay,
  onKapat,
}: Props) {
  return (
    <Card>
      <CardHeader>
        <div>
          <h2 className="ax-text-h3">İşlem Geçmişi</h2>
          <p className="ax-text-muted">Bu firmaya ait sistem logları.</p>
        </div>
      </CardHeader>
      <CardBody>
        <LogTablosu
          kayitlar={loglar}
          yukleniyor={logYukleniyor}
          onDetay={onDetay}
          firmaKolonuGizle
        />
        <LogDetayModal log={seciliLog} onKapat={onKapat} />
      </CardBody>
    </Card>
  )
}

export default FirmaDetayGecmisSekme
