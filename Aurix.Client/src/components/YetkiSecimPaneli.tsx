import { useMemo } from 'react'
import type { FirmaRolSayfaYetki } from '../models/FirmaAyarlar'

type Alan = 'GorebilirMi' | 'EkleyebilirMi' | 'GuncelleyebilirMi' | 'SilebilirMi'

type Props = {
  baslik: string
  sayfaYetkileri: FirmaRolSayfaYetki[]
  kaydediliyor: boolean
  onDegistir: (sayfaId: number, degisim: Partial<FirmaRolSayfaYetki>) => void
  onKaydet: () => void
  onIptal: () => void
}

const SUTUNLAR: { alan: Alan; baslik: string }[] = [
  { alan: 'GorebilirMi', baslik: 'Görüntüle' },
  { alan: 'EkleyebilirMi', baslik: 'Ekle' },
  { alan: 'GuncelleyebilirMi', baslik: 'Güncelle' },
  { alan: 'SilebilirMi', baslik: 'Sil' },
]

/** Alanı değiştirirken tutarlılığı korur: eylem seçilirse Görüntüle de açılır, Görüntüle kapanırsa eylemler kapanır. */
function degisimHesapla(alan: Alan, deger: boolean): Partial<FirmaRolSayfaYetki> {
  if (alan === 'GorebilirMi') {
    return deger
      ? { GorebilirMi: true }
      : { GorebilirMi: false, EkleyebilirMi: false, GuncelleyebilirMi: false, SilebilirMi: false }
  }
  return deger ? { [alan]: true, GorebilirMi: true } : { [alan]: false }
}

function YetkiSecimPaneli({
  baslik,
  sayfaYetkileri,
  kaydediliyor,
  onDegistir,
  onKaydet,
  onIptal,
}: Props) {
  // Ana sayfalar sıra numarasına göre; her ana sayfanın altında alt sayfaları.
  const satirlar = useMemo(() => {
    const ana = sayfaYetkileri
      .filter((s) => !s.UstSayfaKodu)
      .sort((a, b) => a.SiraNo - b.SiraNo)
    const sonuc: { satir: FirmaRolSayfaYetki; alt: boolean }[] = []
    const kullanilan = new Set<number>()
    for (const a of ana) {
      sonuc.push({ satir: a, alt: false })
      kullanilan.add(a.SayfaId)
      for (const c of sayfaYetkileri
        .filter((s) => s.UstSayfaKodu === a.SayfaKodu)
        .sort((x, y) => x.SiraNo - y.SiraNo)) {
        sonuc.push({ satir: c, alt: true })
        kullanilan.add(c.SayfaId)
      }
    }
    for (const s of sayfaYetkileri) {
      if (!kullanilan.has(s.SayfaId)) {
        sonuc.push({ satir: s, alt: !!s.UstSayfaKodu })
      }
    }
    return sonuc
  }, [sayfaYetkileri])

  function tumu(satir: FirmaRolSayfaYetki, deger: boolean) {
    onDegistir(
      satir.SayfaId,
      deger
        ? { GorebilirMi: true, EkleyebilirMi: true, GuncelleyebilirMi: true, SilebilirMi: true }
        : { GorebilirMi: false, EkleyebilirMi: false, GuncelleyebilirMi: false, SilebilirMi: false },
    )
  }

  return (
    <div className="form-kutu firma-form firma-form-genis">
      <h3>{baslik}</h3>
      <p className="bolum-aciklama">
        Her sayfa ve alt sayfa için görüntüleme, ekleme, güncelleme ve silme yetkisini ayrı ayrı
        seçin.
      </p>

      <div className="tablo-sarici">
        <table>
          <thead>
            <tr>
              <th>Sayfa</th>
              {SUTUNLAR.map((s) => (
                <th key={s.alan}>{s.baslik}</th>
              ))}
              <th>Tümü</th>
            </tr>
          </thead>
          <tbody>
            {satirlar.map(({ satir, alt }) => {
              const hepsi =
                satir.GorebilirMi &&
                satir.EkleyebilirMi &&
                satir.GuncelleyebilirMi &&
                satir.SilebilirMi
              return (
                <tr key={satir.SayfaId} className={alt ? 'yetki-alt-satir' : undefined}>
                  <td style={alt ? { paddingLeft: 32 } : undefined}>
                    {alt ? <span>↳ {satir.SayfaAdi}</span> : <strong>{satir.SayfaAdi}</strong>}
                    <div className="yetki-kod-etiket">{satir.SayfaKodu}</div>
                  </td>
                  {SUTUNLAR.map((s) => (
                    <td key={s.alan}>
                      <input
                        type="checkbox"
                        aria-label={`${satir.SayfaAdi} ${s.baslik}`}
                        checked={satir[s.alan]}
                        onChange={(e) =>
                          onDegistir(satir.SayfaId, degisimHesapla(s.alan, e.target.checked))
                        }
                      />
                    </td>
                  ))}
                  <td>
                    <input
                      type="checkbox"
                      aria-label={`${satir.SayfaAdi} tümü`}
                      checked={hepsi}
                      onChange={(e) => tumu(satir, e.target.checked)}
                    />
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>

      <div className="form-aksiyonlar">
        <button
          type="button"
          className="birincil-dugme"
          onClick={onKaydet}
          disabled={kaydediliyor}
        >
          {kaydediliyor ? 'Kaydediliyor...' : 'Kaydet'}
        </button>
        <button type="button" className="ikincil-dugme" onClick={onIptal}>
          İptal
        </button>
      </div>
    </div>
  )
}

export default YetkiSecimPaneli
