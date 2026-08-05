import type { SistemLog } from '../models/SistemLog'
import { tarihSaatGoster } from '../utils/tarihYardimcisi'

type Props = {
  kayitlar: SistemLog[]
  yukleniyor: boolean
  onDetay: (log: SistemLog) => void
  firmaKolonuGizle?: boolean
}

function LogTablosu({ kayitlar, yukleniyor, onDetay, firmaKolonuGizle }: Props) {
  const kolon = firmaKolonuGizle ? 6 : 7

  return (
    <div className="tablo-sarici">
      <table>
        <thead>
          <tr>
            <th>Tarih</th>
            <th>Kullanıcı</th>
            {!firmaKolonuGizle && <th>Firma</th>}
            <th>Modül</th>
            <th>İşlem</th>
            <th>Başarılı mı</th>
            <th>IP</th>
          </tr>
        </thead>
        <tbody>
          {yukleniyor ? (
            <tr>
              <td colSpan={kolon} className="bos-satir">
                Yükleniyor...
              </td>
            </tr>
          ) : kayitlar.length === 0 ? (
            <tr>
              <td colSpan={kolon} className="bos-satir">
                Kayıt bulunamadı.
              </td>
            </tr>
          ) : (
            kayitlar.map((kayit) => (
              <tr
                key={kayit.Id}
                className="tiklanabilir-satir"
                onClick={() => onDetay(kayit)}
              >
                <td>{tarihSaatGoster(kayit.OlusturmaTarihi)}</td>
                <td>{kayit.KullaniciAdi || '—'}</td>
                {!firmaKolonuGizle && <td>{kayit.FirmaAdi || '—'}</td>}
                <td>{kayit.Modul || '—'}</td>
                <td>{kayit.Islem}</td>
                <td>{kayit.BasariliMi ? 'Evet' : 'Hayır'}</td>
                <td>{kayit.IpAdresi || '—'}</td>
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  )
}

export default LogTablosu
