import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import AdresForm from '../../../components/AdresForm'
import FirmaBilgiForm from '../../../components/FirmaBilgiForm'
import SistemAyarForm from '../../../components/SistemAyarForm'
import type { FirmaOturumSube } from '../../../models/FirmaAyarlar'
import { firmaAyarGetir, firmaAyarGuncelle } from '../../../services/FirmaAyarService'
import { firmaSubeleriniGetir } from '../../../services/KullaniciService'

function FirmaAyarlari() {
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [subeler, setSubeler] = useState<FirmaOturumSube[]>([])

  const [firmaAdi, setFirmaAdi] = useState('')
  const [kisaAd, setKisaAd] = useState('')
  const [logoUrl, setLogoUrl] = useState('')
  const [vergiDairesi, setVergiDairesi] = useState('')
  const [vergiNo, setVergiNo] = useState('')
  const [telefon, setTelefon] = useState('')
  const [email, setEmail] = useState('')
  const [webSitesi, setWebSitesi] = useState('')
  const [adres, setAdres] = useState('')
  const [il, setIl] = useState('')
  const [ilce, setIlce] = useState('')
  const [postaKodu, setPostaKodu] = useState('')
  const [varsayilanSubeId, setVarsayilanSubeId] = useState<number | null>(null)
  const [paraBirimi, setParaBirimi] = useState('TRY')
  const [tarihFormati, setTarihFormati] = useState('dd.MM.yyyy')

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const [ayar, subeListesi] = await Promise.all([
          firmaAyarGetir(),
          firmaSubeleriniGetir(),
        ])
        if (iptal) {
          return
        }

        setFirmaAdi(ayar.FirmaAdi)
        setKisaAd(ayar.KisaAd)
        setLogoUrl(ayar.LogoUrl)
        setVergiDairesi(ayar.VergiDairesi)
        setVergiNo(ayar.VergiNo)
        setTelefon(ayar.Telefon)
        setEmail(ayar.Email)
        setWebSitesi(ayar.WebSitesi)
        setAdres(ayar.Adres)
        setIl(ayar.Il)
        setIlce(ayar.Ilce)
        setPostaKodu(ayar.PostaKodu)
        setVarsayilanSubeId(ayar.VarsayilanSubeId)
        setParaBirimi(ayar.ParaBirimi || 'TRY')
        setTarihFormati(ayar.TarihFormati || 'dd.MM.yyyy')
        setSubeler(subeListesi)
      } catch (err) {
        if (!iptal) {
          setHata(err instanceof Error ? err.message : 'Firma ayarları yüklenemedi.')
        }
      } finally {
        if (!iptal) {
          setYukleniyor(false)
        }
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [])

  function firmaBilgiDegistir(alan: string, deger: string) {
    switch (alan) {
      case 'firmaAdi':
        setFirmaAdi(deger)
        break
      case 'kisaAd':
        setKisaAd(deger)
        break
      case 'logoUrl':
        setLogoUrl(deger)
        break
      case 'vergiDairesi':
        setVergiDairesi(deger)
        break
      case 'vergiNo':
        setVergiNo(deger)
        break
      case 'telefon':
        setTelefon(deger)
        break
      case 'email':
        setEmail(deger)
        break
      case 'webSitesi':
        setWebSitesi(deger)
        break
      default:
        break
    }
  }

  function adresDegistir(alan: string, deger: string) {
    switch (alan) {
      case 'adres':
        setAdres(deger)
        break
      case 'il':
        setIl(deger)
        break
      case 'ilce':
        setIlce(deger)
        break
      case 'postaKodu':
        setPostaKodu(deger)
        break
      default:
        break
    }
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (!firmaAdi.trim()) {
      setHata('Firma adı zorunludur.')
      return
    }

    try {
      setKaydediliyor(true)
      setHata('')
      setBasari('')
      const guncel = await firmaAyarGuncelle({
        FirmaAdi: firmaAdi.trim(),
        KisaAd: kisaAd.trim(),
        LogoUrl: logoUrl.trim(),
        VergiDairesi: vergiDairesi.trim(),
        VergiNo: vergiNo.trim(),
        Telefon: telefon.trim(),
        Email: email.trim(),
        WebSitesi: webSitesi.trim(),
        Adres: adres.trim(),
        Il: il.trim(),
        Ilce: ilce.trim(),
        PostaKodu: postaKodu.trim(),
        VarsayilanSubeId: varsayilanSubeId,
        ParaBirimi: paraBirimi,
        TarihFormati: tarihFormati,
      })
      setFirmaAdi(guncel.FirmaAdi)
      setBasari('Firma bilgileri güncellendi.')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  if (yukleniyor) {
    return (
      <div className="firma-ayarlar-sayfa">
        <p className="bolum-aciklama">Yükleniyor...</p>
      </div>
    )
  }

  return (
    <div className="firma-ayarlar-sayfa">
      <div className="ust-araclar">
        <div>
          <h1>Firma Ayarları</h1>
          <p className="bolum-aciklama">
            Firmanızın genel, adres ve sistem tercihlerini yönetin.
          </p>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      <form
        className="firma-form firma-form-genis firma-ayar-form"
        onSubmit={(e) => void kaydet(e)}
        noValidate
      >
        <FirmaBilgiForm
          firmaAdi={firmaAdi}
          kisaAd={kisaAd}
          logoUrl={logoUrl}
          vergiDairesi={vergiDairesi}
          vergiNo={vergiNo}
          telefon={telefon}
          email={email}
          webSitesi={webSitesi}
          onChange={firmaBilgiDegistir}
        />

        <AdresForm
          adres={adres}
          il={il}
          ilce={ilce}
          postaKodu={postaKodu}
          onChange={adresDegistir}
        />

        <SistemAyarForm
          varsayilanSubeId={varsayilanSubeId}
          paraBirimi={paraBirimi}
          tarihFormati={tarihFormati}
          subeler={subeler}
          onVarsayilanSubeId={setVarsayilanSubeId}
          onParaBirimi={setParaBirimi}
          onTarihFormati={setTarihFormati}
        />

        <div className="form-aksiyonlar">
          <button className="birincil-dugme" type="submit" disabled={kaydediliyor}>
            {kaydediliyor ? 'Kaydediliyor...' : 'Kaydet'}
          </button>
        </div>
      </form>
    </div>
  )
}

export default FirmaAyarlari
