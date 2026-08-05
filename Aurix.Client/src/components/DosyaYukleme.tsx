import { useRef, useState } from 'react'
import type { ChangeEvent } from 'react'
import type { DosyaBilgisi, DosyaTuru } from '../models/DosyaBilgisi'
import { dosyaYukle } from '../services/DosyaService'
import { Button } from './ui'
import { sinifBirlestir } from '../utils/sinifBirlestir'

type Props = {
  dosyaTuru?: DosyaTuru
  kabulEdilen?: string
  etiket?: string
  aciklama?: string
  disabled?: boolean
  className?: string
  onYuklendi: (dosya: DosyaBilgisi) => void
}

/** Ortak dosya yükleme: seçim, durum, hata ve başarı bildirimi */
function DosyaYukleme({
  dosyaTuru = 'dokuman',
  kabulEdilen,
  etiket = 'Dosya seç',
  aciklama,
  disabled = false,
  className,
  onYuklendi,
}: Props) {
  const inputRef = useRef<HTMLInputElement>(null)
  const [yukleniyor, setYukleniyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [secilenAd, setSecilenAd] = useState('')

  async function dosyaSecildi(e: ChangeEvent<HTMLInputElement>) {
    const dosya = e.target.files?.[0]
    e.target.value = ''
    if (!dosya) return

    setSecilenAd(dosya.name)
    setHata('')
    setBasari('')
    setYukleniyor(true)

    try {
      const sonuc = await dosyaYukle(dosya, dosyaTuru)
      setBasari(`Yüklendi: ${sonuc.OrjinalDosyaAdi}`)
      onYuklendi(sonuc)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Dosya yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <div className={sinifBirlestir('ax-dosya-yukleme', className)}>
      {aciklama && <p className="ax-text-muted" style={{ margin: 0 }}>{aciklama}</p>}

      <div className="ax-dosya-yukleme__satir">
        <input
          ref={inputRef}
          type="file"
          accept={kabulEdilen}
          hidden
          disabled={disabled || yukleniyor}
          onChange={(e) => void dosyaSecildi(e)}
        />
        <Button
          type="button"
          variant="secondary"
          loading={yukleniyor}
          disabled={disabled || yukleniyor}
          onClick={() => inputRef.current?.click()}
        >
          {etiket}
        </Button>
        {secilenAd && (
          <span className="ax-dosya-yukleme__ad" title={secilenAd}>
            {secilenAd}
          </span>
        )}
      </div>

      {hata && (
        <p className="ax-field__error" role="alert">
          {hata}
        </p>
      )}
      {basari && !hata && (
        <p className="ax-dosya-yukleme__basari" role="status">
          {basari}
        </p>
      )}
    </div>
  )
}

export default DosyaYukleme
