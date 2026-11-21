import { useEffect, useState } from 'react'
import DosyaYukleme from '../DosyaYukleme'
import { dosyaOnizlemeBlobUrlAl } from '../../services/DosyaService'
import { Button } from '../ui'

type Props = {
  gorselDosyaId?: string | null
  gorselAdi?: string | null
  onDegistir: (dosyaId: string | null, dosyaAdi: string | null) => void
  saltOkunurMu?: boolean
}

function UrunGorselPaneli({ gorselDosyaId, gorselAdi, onDegistir, saltOkunurMu }: Props) {
  const [onizlemeUrl, setOnizlemeUrl] = useState('')

  useEffect(() => {
    let iptal = false
    let olusturulanBlob: string | null = null

    async function onizlemeYukle() {
      if (!gorselDosyaId) {
        setOnizlemeUrl('')
        return
      }
      const blobUrl = await dosyaOnizlemeBlobUrlAl(`/api/dosyalar/${gorselDosyaId}/indir`)
      if (iptal) {
        if (blobUrl?.startsWith('blob:')) URL.revokeObjectURL(blobUrl)
        return
      }
      if (blobUrl?.startsWith('blob:')) {
        olusturulanBlob = blobUrl
      }
      setOnizlemeUrl(blobUrl ?? '')
    }

    void onizlemeYukle()
    return () => {
      iptal = true
      if (olusturulanBlob) URL.revokeObjectURL(olusturulanBlob)
    }
  }, [gorselDosyaId])

  return (
    <div className="ax-urun-tas">
      <div className="ax-urun-bolum-baslik">
        <div>
          <h2 className="ax-urun-bolum-baslik__title">Ürün Görseli</h2>
          <p className="ax-text-muted ax-urun-bolum-baslik__aciklama">
            Ürünü temsil eden görseli yükleyin (JPG, PNG veya WEBP).
          </p>
        </div>
      </div>

      {gorselDosyaId && onizlemeUrl ? (
        <div className="ax-urun-gorsel__onizleme">
          <img src={onizlemeUrl} alt={gorselAdi ?? 'Ürün görseli'} />
          <div className="ax-islem-grup">
            <span className="ax-text-muted">{gorselAdi}</span>
            {!saltOkunurMu ? (
              <Button
                type="button"
                variant="ghost"
                size="sm"
                onClick={() => onDegistir(null, null)}
              >
                Kaldır
              </Button>
            ) : null}
          </div>
        </div>
      ) : null}

      {!gorselDosyaId && saltOkunurMu ? (
        <p className="ax-text-muted">Bu ürüne görsel eklenmemiş.</p>
      ) : null}

      {!saltOkunurMu ? (
        <DosyaYukleme
          dosyaTuru="resim"
          kabulEdilen=".jpg,.jpeg,.png,.webp"
          etiket={gorselDosyaId ? 'Görseli değiştir' : 'Görsel yükle'}
          onYuklendi={(dosya) => onDegistir(dosya.Id, dosya.OrjinalDosyaAdi)}
        />
      ) : null}
    </div>
  )
}

export default UrunGorselPaneli
