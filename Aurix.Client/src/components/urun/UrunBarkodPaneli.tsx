import { useState } from 'react'
import type { FormEvent, KeyboardEvent } from 'react'
import type { UrunBarkodOlustur } from '../../models/Urun'
import { URUN_BARKOD_TIPLERI } from '../../models/Urun'
import { Badge, Button, EmptyState, FormField, Input, Select, type SelectOption } from '../ui'

type Props = {
  barkodlar: UrunBarkodOlustur[]
  onDegistir: (barkodlar: UrunBarkodOlustur[]) => void
  saltOkunurMu?: boolean
}

const tipSecenekleri: SelectOption[] = URUN_BARKOD_TIPLERI.map((t) => ({
  value: t.deger,
  label: t.etiket,
}))

function tipEtiket(tip?: string) {
  return URUN_BARKOD_TIPLERI.find((t) => t.deger === tip)?.etiket ?? tip ?? '—'
}

function UrunBarkodPaneli({ barkodlar, onDegistir, saltOkunurMu }: Props) {
  const [barkod, setBarkod] = useState('')
  const [barkodTipi, setBarkodTipi] = useState('Ana')
  const [hata, setHata] = useState('')
  const [duzenlenenIndex, setDuzenlenenIndex] = useState<number | null>(null)

  function ekleVeyaGuncelle(e?: FormEvent) {
    e?.preventDefault()
    const temiz = barkod.trim()
    if (!temiz) {
      setHata('Barkod giriniz.')
      return
    }
    const ayni = barkodlar.findIndex(
      (b, i) => b.Barkod.trim().toLowerCase() === temiz.toLowerCase() && i !== duzenlenenIndex,
    )
    if (ayni >= 0) {
      setHata('Bu barkod zaten ekli.')
      return
    }

    const kayit: UrunBarkodOlustur = {
      Barkod: temiz,
      BarkodTipi: barkodTipi || (barkodlar.length === 0 ? 'Ana' : 'Ek'),
      AktifMi: true,
    }

    if (duzenlenenIndex != null) {
      const sonraki = [...barkodlar]
      sonraki[duzenlenenIndex] = { ...sonraki[duzenlenenIndex], ...kayit }
      onDegistir(sonraki)
    } else {
      onDegistir([...barkodlar, kayit])
    }

    setBarkod('')
    setBarkodTipi(barkodlar.length === 0 && duzenlenenIndex == null ? 'Ek' : barkodTipi)
    setDuzenlenenIndex(null)
    setHata('')
  }

  function duzenleAc(index: number) {
    const b = barkodlar[index]
    setBarkod(b.Barkod)
    setBarkodTipi(b.BarkodTipi || 'Ek')
    setDuzenlenenIndex(index)
    setHata('')
  }

  function sil(index: number) {
    onDegistir(barkodlar.filter((_, i) => i !== index))
    if (duzenlenenIndex === index) {
      setBarkod('')
      setDuzenlenenIndex(null)
    }
  }

  function iptalDuzenle() {
    setBarkod('')
    setDuzenlenenIndex(null)
    setHata('')
  }

  function klavye(e: KeyboardEvent<HTMLInputElement>) {
    if (e.key === 'Enter') {
      e.preventDefault()
      ekleVeyaGuncelle()
    }
  }

  return (
    <div className="ax-urun-barkod">
      <div className="ax-urun-bolum-baslik">
        <div>
          <h2 className="ax-urun-bolum-baslik__title">Barkodlar</h2>
          <p className="ax-text-muted ax-urun-bolum-baslik__aciklama">
            Bir ürüne birden fazla barkod ekleyebilirsiniz.
          </p>
        </div>
      </div>

      {!saltOkunurMu ? (
        <div className="ax-urun-barkod__ekle" onKeyDown={(e) => { if (e.key === 'Enter' && (e.target as HTMLElement).tagName === 'INPUT') { e.preventDefault(); ekleVeyaGuncelle() } }}>
          <FormField label="Barkod" htmlFor="urunBarkodHizli" hata={hata || undefined} className="ax-urun-barkod__alan">
            <div className="ax-urun-barkod__satir">
              <Input
                id="urunBarkodHizli"
                value={barkod}
                onChange={(e) => {
                  setBarkod(e.target.value)
                  if (hata) setHata('')
                }}
                onKeyDown={klavye}
                placeholder="Barkod girin"
                maxLength={64}
                aria-invalid={Boolean(hata)}
              />
              <Select
                options={tipSecenekleri}
                value={barkodTipi}
                onChange={(e) => setBarkodTipi(e.target.value)}
                aria-label="Barkod tipi"
              />
              <Button type="button" variant="primary" size="sm" onClick={() => ekleVeyaGuncelle()}>
                {duzenlenenIndex != null ? 'Güncelle' : '+ Ekle'}
              </Button>
              {duzenlenenIndex != null ? (
                <Button type="button" variant="ghost" size="sm" onClick={iptalDuzenle}>
                  Vazgeç
                </Button>
              ) : null}
            </div>
          </FormField>
        </div>
      ) : null}

      {barkodlar.length === 0 ? (
        <EmptyState
          baslik="Barkod yok"
          aciklama={
            saltOkunurMu
              ? 'Bu ürüne henüz barkod tanımlanmamış.'
              : 'Yukarıdaki alana barkod yazıp Ekle ile listeye ekleyin.'
          }
        />
      ) : (
        <ul className="ax-urun-barkod__liste" aria-label="Barkod listesi">
          {barkodlar.map((b, i) => (
            <li key={`${b.Barkod}-${i}`} className="ax-urun-barkod__oge">
              <span className="ax-text-mono ax-urun-barkod__kod">{b.Barkod}</span>
              <Badge variant="neutral">{tipEtiket(b.BarkodTipi)}</Badge>
              {!(b.AktifMi ?? true) ? <Badge variant="warning">Pasif</Badge> : null}
              {!saltOkunurMu ? (
                <div className="ax-urun-barkod__islem">
                  <button type="button" className="ax-islem-link" onClick={() => duzenleAc(i)}>
                    Düzenle
                  </button>
                  <button
                    type="button"
                    className="ax-islem-link ax-islem-link--tehlike"
                    onClick={() => sil(i)}
                  >
                    Sil
                  </button>
                </div>
              ) : null}
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}

export default UrunBarkodPaneli
