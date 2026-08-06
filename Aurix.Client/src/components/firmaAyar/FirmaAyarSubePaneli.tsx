import { Badge, Button, EmptyState } from '../ui'
import type { FirmaOturumSube } from '../../models/FirmaAyarlar'
import type { SubeIletisimForm } from '../../hooks/useFirmaAyarlari'

type Props = {
  subeler: FirmaOturumSube[]
  varsayilanSubeId: number | null
  duzenlenenSubeId: number | null
  subeForm: SubeIletisimForm
  kaydediliyor: boolean
  onSubeForm: (form: SubeIletisimForm | ((onceki: SubeIletisimForm) => SubeIletisimForm)) => void
  onDuzenleAc: (sube: FirmaOturumSube) => void
  onDuzenleIptal: () => void
  onKaydet: (subeId: number) => void
}

const SUBE_ALANLARI = [
  ['YetkiliKisi', 'Yetkili kişi'],
  ['Telefon', 'Telefon'],
  ['Email', 'E-posta'],
  ['Adres', 'Adres'],
  ['Il', 'İl'],
  ['Ilce', 'İlçe'],
  ['PostaKodu', 'Posta kodu'],
  ['VergiDairesi', 'Vergi dairesi'],
  ['VergiNo', 'Vergi no'],
] as const

export default function FirmaAyarSubePaneli({
  subeler,
  varsayilanSubeId,
  duzenlenenSubeId,
  subeForm,
  kaydediliyor,
  onSubeForm,
  onDuzenleAc,
  onDuzenleIptal,
  onKaydet,
}: Props) {
  return (
    <div className="ax-form-card">
      <p className="ax-text-muted" style={{ margin: 0 }}>
        Yeni şube yalnızca Aurix Admin panelinden oluşturulur. Buradan şube iletişim
        bilgilerini güncelleyebilirsiniz; aktif/pasif ve lisans limiti Admin yönetir.
      </p>

      {subeler.length === 0 ? (
        <EmptyState
          baslik="Şube bulunamadı"
          aciklama="Bu firmaya henüz şube tanımlanmamış. Aurix Admin ile iletişime geçin."
        />
      ) : (
        <section className="ax-sube-grid">
          {subeler.map((sube) => {
            const varsayilanMi = varsayilanSubeId === sube.SubeId
            const duzenleniyor = duzenlenenSubeId === sube.SubeId
            return (
              <article key={sube.SubeId} className="ax-sube-kart">
                <div className="ax-page__header" style={{ marginBottom: 0 }}>
                  <h2 className="ax-sube-kart__baslik">{sube.SubeAdi}</h2>
                  <Badge variant={sube.AktifMi ? 'success' : 'neutral'}>
                    {sube.AktifMi ? 'Aktif' : 'Pasif'}
                  </Badge>
                </div>
                <div className="ax-sube-kart__meta">
                  <div>
                    Kod: <strong>{sube.SubeKodu || '—'}</strong>
                  </div>
                  <div>
                    Varsayılan: <strong>{varsayilanMi ? 'Evet' : 'Hayır'}</strong>
                  </div>
                  {!duzenleniyor && (
                    <>
                      <div>Yetkili: {sube.YetkiliKisi || '—'}</div>
                      <div>Telefon: {sube.Telefon || '—'}</div>
                      <div>E-posta: {sube.Email || '—'}</div>
                    </>
                  )}
                </div>

                {duzenleniyor ? (
                  <form
                    className="ax-form-grid"
                    style={{ marginTop: 12 }}
                    onSubmit={(e) => {
                      e.preventDefault()
                      onKaydet(sube.SubeId)
                    }}
                  >
                    {SUBE_ALANLARI.map(([alan, etiket]) => (
                      <label key={alan} className="ax-field">
                        <span className="ax-field__label">{etiket}</span>
                        <input
                          className="ax-input"
                          value={subeForm[alan]}
                          onChange={(e) =>
                            onSubeForm((onceki) => ({
                              ...onceki,
                              [alan]: e.target.value,
                            }))
                          }
                        />
                      </label>
                    ))}
                    <div className="ax-form-actions ax-field--full">
                      <Button type="submit" variant="primary" loading={kaydediliyor}>
                        Kaydet
                      </Button>
                      <Button type="button" variant="secondary" onClick={onDuzenleIptal}>
                        İptal
                      </Button>
                    </div>
                  </form>
                ) : (
                  <div className="ax-form-actions" style={{ marginTop: 12 }}>
                    <Button
                      type="button"
                      variant="secondary"
                      size="sm"
                      onClick={() => onDuzenleAc(sube)}
                    >
                      Düzenle
                    </Button>
                  </div>
                )}
              </article>
            )
          })}
        </section>
      )}
    </div>
  )
}
