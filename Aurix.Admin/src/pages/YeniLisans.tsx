import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import type { Firma } from '../models/Firma'
import type { LisansPaketi } from '../models/LisansPaketi'
import { firmalariGetir } from '../services/FirmaServisi'
import { lisansPaketleriniGetir } from '../services/LisansPaketiService'
import { lisansGetir, lisansGuncelle, lisansOlustur } from '../services/LisansServisi'

function YeniLisans() {
  const navigate = useNavigate()
  const { id } = useParams()
  const duzenlemeId = id ? Number(id) : null
  const duzenlemeModu = duzenlemeId !== null && !Number.isNaN(duzenlemeId)

  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [paketler, setPaketler] = useState<LisansPaketi[]>([])
  const [firmaId, setFirmaId] = useState('')
  const [lisansPaketiId, setLisansPaketiId] = useState('')
  const [baslangicTarihi, setBaslangicTarihi] = useState('')
  const [bitisTarihi, setBitisTarihi] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')

  const secilenPaket = paketler.find((p) => p.Id === lisansPaketiId) ?? null

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        const [firmaVeri, paketVeri] = await Promise.all([
          firmalariGetir(),
          lisansPaketleriniGetir(false),
        ])
        if (!iptal) {
          setFirmalar(firmaVeri)
          setPaketler(paketVeri)
          if (!duzenlemeModu) {
            const standart = paketVeri.find((p) => p.PaketAdi === 'Standart' && p.AktifMi)
            setLisansPaketiId(standart?.Id ?? paketVeri.find((p) => p.AktifMi)?.Id ?? '')
          }
        }
      } catch {
        if (!iptal) {
          setHata('Firmalar veya paketler yüklenemedi.')
        }
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeModu])

  useEffect(() => {
    if (duzenlemeId === null || Number.isNaN(duzenlemeId)) {
      return
    }

    const lisansId = duzenlemeId
    let iptal = false

    async function yukle() {
      try {
        setHata('')
        const lisans = await lisansGetir(lisansId)
        if (!iptal) {
          setFirmaId(String(lisans.FirmaId))
          setLisansPaketiId(lisans.LisansPaketiId)
          setBaslangicTarihi(lisans.BaslangicTarihi.slice(0, 10))
          setBitisTarihi(lisans.BitisTarihi.slice(0, 10))
          setAktifMi(lisans.AktifMi)
        }
      } catch {
        if (!iptal) {
          setHata('Lisans bilgileri yüklenemedi.')
        }
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeId])

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')

    const secilenFirmaId = Number(firmaId)
    if (!secilenFirmaId) {
      setHata('Firma seçimi zorunludur.')
      setKaydediliyor(false)
      return
    }
    if (!lisansPaketiId) {
      setHata('Lisans paketi seçimi zorunludur.')
      setKaydediliyor(false)
      return
    }

    try {
      if (duzenlemeModu && duzenlemeId !== null) {
        await lisansGuncelle(duzenlemeId, {
          FirmaId: secilenFirmaId,
          LisansPaketiId: lisansPaketiId,
          BaslangicTarihi: baslangicTarihi,
          BitisTarihi: bitisTarihi,
          AktifMi: aktifMi,
        })
      } else {
        await lisansOlustur({
          FirmaId: secilenFirmaId,
          LisansPaketiId: lisansPaketiId,
          BaslangicTarihi: baslangicTarihi,
          BitisTarihi: bitisTarihi,
        })
      }

      navigate('/yonetim/lisanslar')
    } catch (err) {
      setHata(
        err instanceof Error
          ? err.message
          : duzenlemeModu
            ? 'Lisans güncellenemedi.'
            : 'Lisans oluşturulamadı.',
      )
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <div className="sayfa">
      <form className="form-kutu" onSubmit={kaydet}>
        <label htmlFor="firmaId">Firma</label>
        <select
          id="firmaId"
          value={firmaId}
          onChange={(e) => setFirmaId(e.target.value)}
          required
        >
          <option value="">Firma seçin</option>
          {firmalar.map((firma) => (
            <option key={firma.Id} value={firma.Id}>
              {firma.FirmaAdi}
            </option>
          ))}
        </select>

        <label htmlFor="lisansPaketiId">Lisans Paketi</label>
        <select
          id="lisansPaketiId"
          value={lisansPaketiId}
          onChange={(e) => setLisansPaketiId(e.target.value)}
          required
        >
          <option value="">Paket seçin</option>
          {paketler.map((paket) => (
            <option key={paket.Id} value={paket.Id}>
              {paket.PaketAdi}
              {!paket.AktifMi ? ' (Pasif)' : ''}
            </option>
          ))}
        </select>
        {secilenPaket && (
          <p className="bolum-aciklama">
            Max kullanıcı: {secilenPaket.MaksimumKullaniciSayisi} · Max şube:{' '}
            {secilenPaket.MaksimumSubeSayisi}
          </p>
        )}

        <label htmlFor="baslangicTarihi">Başlangıç Tarihi</label>
        <input
          id="baslangicTarihi"
          type="date"
          value={baslangicTarihi}
          onChange={(e) => setBaslangicTarihi(e.target.value)}
          required
        />

        <label htmlFor="bitisTarihi">Bitiş Tarihi</label>
        <input
          id="bitisTarihi"
          type="date"
          value={bitisTarihi}
          onChange={(e) => setBitisTarihi(e.target.value)}
          required
        />

        {duzenlemeModu && (
          <>
            <label htmlFor="aktifMi">Durum</label>
            <select
              id="aktifMi"
              value={aktifMi ? 'aktif' : 'pasif'}
              onChange={(e) => setAktifMi(e.target.value === 'aktif')}
            >
              <option value="aktif">Aktif</option>
              <option value="pasif">Pasif</option>
            </select>
          </>
        )}

        {hata && <div className="hata">{hata}</div>}

        <div className="form-aksiyonlar">
          <button className="birincil-dugme" type="submit" disabled={kaydediliyor}>
            Kaydet
          </button>
          <Link className="ikincil-dugme" to="/yonetim/lisanslar">
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default YeniLisans
