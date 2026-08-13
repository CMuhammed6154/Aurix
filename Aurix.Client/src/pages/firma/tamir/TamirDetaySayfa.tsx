import { useNavigate, useParams } from 'react-router-dom'
import TamirDetay from '../../../components/tamir/TamirDetay'
import { Button, Loading } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useTamirDetay } from '../../../hooks/useTamirDetay'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function TamirDetaySayfa() {
  const navigate = useNavigate()
  const { id } = useParams()
  const tamirId = Number(id)

  if (!id || Number.isNaN(tamirId) || tamirId <= 0) {
    return <div className="hata">Geçersiz tamir kaydı.</div>
  }

  return (
    <TamirDetayIcerik tamirId={tamirId} onGeri={() => navigate('/firma/tamir')} />
  )
}

function TamirDetayIcerik({
  tamirId,
  onGeri,
}: {
  tamirId: number
  onGeri: () => void
}) {
  const navigate = useNavigate()
  const { oturum, yetkiKontrol } = useAuth()
  const d = useTamirDetay(tamirId)
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  if (d.yukleniyor) {
    return <Loading metin="Tamir yükleniyor…" variant="page" />
  }

  if (!d.kayit) {
    return (
      <div className="ax-page">
        {d.hata && <div className="hata">{d.hata}</div>}
        <Button variant="outline" onClick={onGeri}>
          Listeye Dön
        </Button>
      </div>
    )
  }

  const duzenleGoster =
    !d.kapaliMi && (yoneticiMi || yetkiKontrol(YetkiKodlari.Tamir.Guncelle))
  const durumGoster =
    !d.kapaliMi &&
    (yoneticiMi ||
      yetkiKontrol(YetkiKodlari.Tamir.DurumGuncelle) ||
      yetkiKontrol(YetkiKodlari.Tamir.Guncelle))
  const teslimGoster =
    !d.kapaliMi &&
    (d.kayit.Durum === 'Tamamlandi' || d.kayit.Durum === 'TeslimeHazir') &&
    (yoneticiMi ||
      yetkiKontrol(YetkiKodlari.Tamir.TeslimEt) ||
      yetkiKontrol(YetkiKodlari.Tamir.Guncelle))

  return (
    <div className="ax-page ax-tamir-sayfa">
      {d.hata && <div className="hata">{d.hata}</div>}

      <TamirDetay
        kayit={d.kayit}
        islemde={d.islemde}
        duzenleGoster={duzenleGoster}
        durumGoster={durumGoster}
        teslimGoster={teslimGoster}
        sonrakiDurumlar={d.sonrakiDurumlar}
        teslimAcik={d.teslimAcik}
        teslimTarihi={d.teslimTarihi}
        teslimAciklamasi={d.teslimAciklamasi}
        iptalOnay={d.iptalOnay}
        onDuzenle={() => navigate(`/firma/tamir/${tamirId}/duzenle`)}
        onListe={onGeri}
        onDurum={(durum) => void d.durumDegistir(durum)}
        onTeslimAc={d.setTeslimAcik}
        onTeslimTarihi={d.setTeslimTarihi}
        onTeslimAciklamasi={d.setTeslimAciklamasi}
        onTeslimOnayla={() => void d.teslimOnayla()}
        onIptalAc={d.setIptalOnay}
        onIptalOnayla={() => void d.iptalOnayla()}
      />
    </div>
  )
}

export default TamirDetaySayfa
