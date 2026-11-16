import { useState } from 'react'
import { Dropdown, useToast, type DropdownItem } from '../ui'
import type { RaporFiltre } from '../../services/RaporService'
import { raporDisaAktar } from '../../services/RaporService'

type Props = {
  /** Backend export yolu, örn. "satis/export", "cari/hareket/export". */
  yol: string
  filtre: RaporFiltre
  devreDisi?: boolean
}

/** C-17: Ortak, tekrar kullanılabilir rapor dışa aktarma menüsü (CSV/XLSX/PDF, mevcut filtrelerle). */
function RaporDisaAktarMenusu({ yol, filtre, devreDisi = false }: Props) {
  const toast = useToast()
  const [indiriliyor, setIndiriliyor] = useState(false)

  async function disaAktar(format: 'csv' | 'xlsx' | 'pdf') {
    setIndiriliyor(true)
    try {
      await raporDisaAktar(yol, filtre, format)
    } catch (e) {
      toast.hata(e instanceof Error ? e.message : 'Rapor dışa aktarılamadı.')
    } finally {
      setIndiriliyor(false)
    }
  }

  const ogeler: DropdownItem[] = [
    { id: 'csv', label: 'CSV (.csv)', onClick: () => void disaAktar('csv') },
    { id: 'xlsx', label: 'Excel (.xlsx)', onClick: () => void disaAktar('xlsx') },
    { id: 'pdf', label: 'PDF (.pdf)', onClick: () => void disaAktar('pdf') },
  ]

  return (
    <Dropdown
      ariaLabel="Dışa aktar"
      hizalama="right"
      tetikleyici={indiriliyor ? 'İndiriliyor…' : 'Dışa Aktar ▾'}
      ogeler={devreDisi || indiriliyor ? [] : ogeler}
    />
  )
}

export default RaporDisaAktarMenusu
