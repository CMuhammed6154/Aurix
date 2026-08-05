import { useCallback, useEffect, useMemo, useState } from 'react'
import Bildirim from '../components/Bildirim'
import FiltrePaneli from '../components/FiltrePaneli'
import LogDetayModal from '../components/LogDetayModal'
import LogTablosu from '../components/LogTablosu'
import type { Firma } from '../models/Firma'
import type { SistemLog, SistemLogFiltre } from '../models/SistemLog'
import { firmalariGetir } from '../services/FirmaServisi'
import { sistemLoglariGetir } from '../services/LogService'

const MODULLER = [
  'Kimlik',
  'Firma',
  'Lisans',
  'LisansPaketi',
  'Sube',
  'SistemYoneticisi',
  'Guncelleme',
  'Ayar',
  'Sistem',
]

const bosFiltre: SistemLogFiltre = {
  BaslangicTarihi: '',
  BitisTarihi: '',
  FirmaId: '',
  Modul: '',
  KullaniciAdi: '',
  BasariliMi: '',
}

function SistemLoglari() {
  const [filtre, setFiltre] = useState<SistemLogFiltre>(bosFiltre)
  const [uygulanan, setUygulanan] = useState<SistemLogFiltre>(bosFiltre)
  const [kayitlar, setKayitlar] = useState<SistemLog[]>([])
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [secili, setSecili] = useState<SistemLog | null>(null)

  const moduller = useMemo(() => {
    const set = new Set(MODULLER)
    kayitlar.forEach((k) => {
      if (k.Modul) {
        set.add(k.Modul)
      }
    })
    return Array.from(set).sort((a, b) => a.localeCompare(b, 'tr'))
  }, [kayitlar])

  const yukle = useCallback(async (aktifFiltre: SistemLogFiltre) => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await sistemLoglariGetir(aktifFiltre, 300))
    } catch {
      setHata('Sistem logları yüklenemedi.')
      setKayitlar([])
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    let iptal = false
    async function baslat() {
      try {
        const firmaListe = await firmalariGetir()
        if (!iptal) {
          setFirmalar(firmaListe)
        }
      } catch {
        // filtre firmasız da çalışır
      }
      if (!iptal) {
        await yukle(bosFiltre)
      }
    }
    void baslat()
    return () => {
      iptal = true
    }
  }, [yukle])

  return (
    <div className="sayfa">
      <Bildirim tip="hata" mesaj={hata} />

      <FiltrePaneli
        filtre={filtre}
        firmalar={firmalar}
        moduller={moduller}
        onChange={setFiltre}
        onAra={() => {
          setUygulanan(filtre)
          void yukle(filtre)
        }}
        onTemizle={() => {
          setFiltre(bosFiltre)
          setUygulanan(bosFiltre)
          void yukle(bosFiltre)
        }}
      />

      <p className="bolum-aciklama">
        {uygulanan.FirmaId || uygulanan.Modul || uygulanan.KullaniciAdi
          ? 'Aktif filtre ile sonuçlar listeleniyor. Satıra tıklayarak detay açılır.'
          : 'Satıra tıklayarak detay açılır. Loglar silinemez ve güncellenemez.'}
      </p>

      <LogTablosu
        kayitlar={kayitlar}
        yukleniyor={yukleniyor}
        onDetay={setSecili}
      />

      <LogDetayModal log={secili} onKapat={() => setSecili(null)} />
    </div>
  )
}

export default SistemLoglari
