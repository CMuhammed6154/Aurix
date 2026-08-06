import type { Cari } from '../../models/Cari'
import { cariTipEtiket } from '../../models/Cari'
import { Badge, durumRozetVaryanti } from '../ui'

type Props = {
  cari: Cari
}

function satir(etiket: string, deger: string | number | null | undefined) {
  return (
    <div>
      <div className="ax-text-muted">{etiket}</div>
      <div>{deger === null || deger === undefined || deger === '' ? '—' : deger}</div>
    </div>
  )
}

function CariGenelBilgi({ cari }: Props) {
  const kisiMi = cari.CariTipi === 'Kisi'

  return (
    <div className="ax-form-card">
      <div className="ax-info-grid">
        {satir('Cari No', cari.CariNo)}
        <div>
          <div className="ax-text-muted">Cari Tipi</div>
          <Badge variant="neutral">{cariTipEtiket(cari.CariTipi)}</Badge>
        </div>
        <div>
          <div className="ax-text-muted">Durum</div>
          <Badge variant={durumRozetVaryanti(cari.AktifMi ? 'Aktif' : 'Pasif')}>
            {cari.AktifMi ? 'Aktif' : 'Pasif'}
          </Badge>
        </div>
        {satir('Kısa Ad', cari.KisaAdi)}
        {kisiMi ? satir('Ad Soyad', cari.AdSoyad) : null}
        {!kisiMi ? satir('Firma Adı', cari.FirmaAdi) : null}
        {!kisiMi ? satir('Ünvan', cari.Unvan) : null}
        {satir('Cari Grubu', cari.CariGrubu)}
        {satir('Özel Kod 1', cari.OzelKod1)}
        {satir('Özel Kod 2', cari.OzelKod2)}
        {satir('Risk Limiti', cari.RiskLimiti)}
        {satir('Vade (gün)', cari.VadeGun)}
        {satir('Vergi Dairesi', cari.VergiDairesi)}
        {!kisiMi ? satir('Vergi No', cari.VergiNumarasi) : null}
        {kisiMi ? satir('TC Kimlik No', cari.TcKimlikNo) : null}
        {satir('Telefon', cari.Telefon)}
        {satir('Telefon 2', cari.Telefon2)}
        {satir('E-posta', cari.Email)}
        {satir('Web Sitesi', cari.WebSitesi)}
        <div className="ax-field--full">
          <div className="ax-text-muted">Açıklama</div>
          <div>{cari.Aciklama || '—'}</div>
        </div>
      </div>
    </div>
  )
}

export default CariGenelBilgi
