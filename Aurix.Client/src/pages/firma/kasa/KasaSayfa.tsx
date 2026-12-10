import { useEffect, useState } from 'react'
import KasaFormDialog, { type KasaFormState } from '../../../components/kasa/KasaFormDialog'
import KasaIslemDialog, { type KasaIslemFormState } from '../../../components/kasa/KasaIslemDialog'
import KasaListeTablo from '../../../components/kasa/KasaListeTablo'
import KasaTransferDialog, {
  type KasaTransferFormState,
} from '../../../components/kasa/KasaTransferDialog'
import { Button, useToast } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useKasalar } from '../../../hooks/useKasalar'
import type { CariListe } from '../../../models/Cari'
import type { KasaListe } from '../../../models/Kasa'
import { carileriGetir } from '../../../services/CariService'
import {
  kasaGuncelle,
  kasaHareketOlustur,
  kasaOlustur,
  kasalariGetir,
  kasaTransferYap,
} from '../../../services/KasaService'
import { csvIndir } from '../../../utils/csvDisaAktar'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function bugun(): string {
  return new Date().toISOString().slice(0, 10)
}

function KasaSayfa() {
  const { oturum, yetkiKontrol } = useAuth()
  const toast = useToast()
  const k = useKasalar()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const ekleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Kasa.Ekle)
  const duzenleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Kasa.Guncelle)
  const islemGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Kasa.Hareket) ||
    yetkiKontrol(YetkiKodlari.Kasa.Ekle)
  const transferGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Kasa.Transfer) ||
    yetkiKontrol(YetkiKodlari.Kasa.Hareket) ||
    yetkiKontrol(YetkiKodlari.Kasa.Ekle)

  const [formAcik, setFormAcik] = useState(false)
  const [islemAcik, setIslemAcik] = useState(false)
  const [transferAcik, setTransferAcik] = useState(false)
  const [form, setForm] = useState<KasaFormState>({
    SubeId: oturum?.AktifSubeId ?? '',
    KasaAdi: '',
    KasaKodu: '',
    ParaBirimi: 'TRY',
    Aciklama: '',
    AktifMi: true,
  })
  const [islemForm, setIslemForm] = useState<KasaIslemFormState>({
    KasaId: '',
    HareketTipi: 'KasaGirisi',
    Tutar: '',
    HareketTarihi: bugun(),
    CariId: '',
    Aciklama: '',
  })
  const [transferForm, setTransferForm] = useState<KasaTransferFormState>({
    KaynakKasaId: '',
    HedefKasaId: '',
    Tutar: '',
    HareketTarihi: bugun(),
    Aciklama: '',
  })
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [dialogHata, setDialogHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [tumKasalar, setTumKasalar] = useState<KasaListe[]>([])

  useEffect(() => {
    void (async () => {
      try {
        const [c, kas] = await Promise.all([
          carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 }),
          kasalariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 }),
        ])
        setCariler(c.veriler)
        setTumKasalar(kas.veriler)
      } catch {
        setCariler([])
        setTumKasalar([])
      }
    })()
  }, [])

  const formAlan = <K extends keyof KasaFormState>(alan: K, deger: KasaFormState[K]) => {
    setForm((f) => ({ ...f, [alan]: deger }))
  }
  const islemAlan = <K extends keyof KasaIslemFormState>(
    alan: K,
    deger: KasaIslemFormState[K],
  ) => {
    setIslemForm((f) => ({ ...f, [alan]: deger }))
  }
  const transferAlan = <K extends keyof KasaTransferFormState>(
    alan: K,
    deger: KasaTransferFormState[K],
  ) => {
    setTransferForm((f) => ({ ...f, [alan]: deger }))
  }

  const yeniAc = () => {
    setForm({
      SubeId: oturum?.AktifSubeId ?? '',
      KasaAdi: '',
      KasaKodu: '',
      ParaBirimi: 'TRY',
      Aciklama: '',
      AktifMi: true,
    })
    setDialogHata('')
    setAlanHatalari({})
    setFormAcik(true)
  }

  const duzenleAc = (satir: KasaListe) => {
    setForm({
      Id: satir.Id,
      SubeId: satir.SubeId,
      KasaAdi: satir.KasaAdi,
      KasaKodu: satir.KasaKodu,
      ParaBirimi: satir.ParaBirimi,
      Aciklama: '',
      AktifMi: satir.AktifMi,
    })
    setDialogHata('')
    setAlanHatalari({})
    setFormAcik(true)
  }

  const islemAc = (satir?: KasaListe) => {
    setIslemForm({
      KasaId: satir?.Id ?? '',
      HareketTipi: 'KasaGirisi',
      Tutar: '',
      HareketTarihi: bugun(),
      CariId: '',
      Aciklama: '',
    })
    setDialogHata('')
    setAlanHatalari({})
    setIslemAcik(true)
  }

  const transferAcFn = (satir?: KasaListe) => {
    setTransferForm({
      KaynakKasaId: satir?.Id ?? '',
      HedefKasaId: '',
      Tutar: '',
      HareketTarihi: bugun(),
      Aciklama: '',
    })
    setDialogHata('')
    setAlanHatalari({})
    setTransferAcik(true)
  }

  const formKaydet = async () => {
    const hatalar: Record<string, string> = {}
    if (form.SubeId === '') hatalar.SubeId = 'Şube zorunludur.'
    if (!form.KasaAdi.trim()) hatalar.KasaAdi = 'Kasa adı zorunludur.'
    if (!form.KasaKodu.trim()) hatalar.KasaKodu = 'Kasa kodu zorunludur.'
    if (!form.ParaBirimi) hatalar.ParaBirimi = 'Para birimi zorunludur.'
    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) return

    setKaydediliyor(true)
    setDialogHata('')
    try {
      if (form.Id) {
        await kasaGuncelle(form.Id, {
          KasaAdi: form.KasaAdi,
          KasaKodu: form.KasaKodu,
          Aciklama: form.Aciklama,
          AktifMi: form.AktifMi,
        })
        toast.basari('Kasa güncellendi.')
      } else {
        await kasaOlustur({
          SubeId: form.SubeId as number,
          KasaAdi: form.KasaAdi,
          KasaKodu: form.KasaKodu,
          ParaBirimi: form.ParaBirimi,
          Aciklama: form.Aciklama,
        })
        toast.basari('Kasa oluşturuldu.')
      }
      setFormAcik(false)
      const kas = await kasalariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 })
      setTumKasalar(kas.veriler)
      await k.yenile()
    } catch (e) {
      setDialogHata(e instanceof Error ? e.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  const islemKaydet = async () => {
    const hatalar: Record<string, string> = {}
    if (islemForm.KasaId === '') hatalar.KasaId = 'Kasa zorunludur.'
    const tutar = Number(islemForm.Tutar.replace(',', '.'))
    if (!(tutar > 0)) hatalar.Tutar = 'Tutar sıfırdan büyük olmalıdır.'
    if (!islemForm.HareketTarihi) hatalar.HareketTarihi = 'Tarih zorunludur.'
    if (
      (islemForm.HareketTipi === 'Tahsilat' || islemForm.HareketTipi === 'Odeme') &&
      islemForm.CariId === ''
    ) {
      hatalar.CariId = 'Cari zorunludur.'
    }
    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) return

    setKaydediliyor(true)
    setDialogHata('')
    try {
      await kasaHareketOlustur({
        KasaId: islemForm.KasaId as number,
        HareketTipi: islemForm.HareketTipi,
        Tutar: tutar,
        HareketTarihi: islemForm.HareketTarihi,
        CariId: islemForm.CariId === '' ? null : islemForm.CariId,
        Aciklama: islemForm.Aciklama,
      })
      toast.basari('Kasa hareketi kaydedildi.')
      setIslemAcik(false)
      const kas = await kasalariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 })
      setTumKasalar(kas.veriler)
      await k.yenile()
    } catch (e) {
      setDialogHata(e instanceof Error ? e.message : 'İşlem başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  const transferKaydet = async () => {
    const hatalar: Record<string, string> = {}
    if (transferForm.KaynakKasaId === '') hatalar.KaynakKasaId = 'Kaynak kasa zorunludur.'
    if (transferForm.HedefKasaId === '') hatalar.HedefKasaId = 'Hedef kasa zorunludur.'
    if (
      transferForm.KaynakKasaId !== '' &&
      transferForm.HedefKasaId !== '' &&
      transferForm.KaynakKasaId === transferForm.HedefKasaId
    ) {
      hatalar.HedefKasaId = 'Kaynak ve hedef kasa aynı olamaz.'
    }
    const tutar = Number(transferForm.Tutar.replace(',', '.'))
    if (!(tutar > 0)) hatalar.Tutar = 'Tutar sıfırdan büyük olmalıdır.'
    if (!transferForm.HareketTarihi) hatalar.HareketTarihi = 'Tarih zorunludur.'
    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) return

    setKaydediliyor(true)
    setDialogHata('')
    try {
      await kasaTransferYap({
        KaynakKasaId: transferForm.KaynakKasaId as number,
        HedefKasaId: transferForm.HedefKasaId as number,
        Tutar: tutar,
        HareketTarihi: transferForm.HareketTarihi,
        Aciklama: transferForm.Aciklama,
      })
      toast.basari('Transfer tamamlandı.')
      setTransferAcik(false)
      const kas = await kasalariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 })
      setTumKasalar(kas.veriler)
      await k.yenile()
    } catch (e) {
      setDialogHata(e instanceof Error ? e.message : 'Transfer başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <div className="ax-page ax-kasa-sayfa">
      <div className="ax-page__header">
        <div>
          <h1>Kasa</h1>
          <p>Şube kasaları, bakiye, hareket ve transfer işlemleri.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={k.sekme === 'kasalar' ? k.liste.length === 0 : k.hareketler.length === 0}
            onClick={() =>
              k.sekme === 'kasalar'
                ? csvIndir('kasalar', [
                    { baslik: 'Kasa', deger: (x) => x.KasaAdi },
                    { baslik: 'Kod', deger: (x) => x.KasaKodu },
                    { baslik: 'Şube', deger: (x) => x.SubeAdi },
                    { baslik: 'Para Birimi', deger: (x) => x.ParaBirimi },
                    { baslik: 'Bakiye', deger: (x) => x.Bakiye },
                    { baslik: 'Durum', deger: (x) => (x.AktifMi ? 'Aktif' : 'Pasif') },
                  ], k.liste)
                : csvIndir('kasa-hareketleri', [
                    { baslik: 'Tarih', deger: (x) => x.HareketTarihi?.slice(0, 10) },
                    { baslik: 'Kasa', deger: (x) => x.KasaAdi },
                    { baslik: 'Tip', deger: (x) => x.HareketTipi },
                    { baslik: 'Cari', deger: (x) => x.CariAdi },
                    { baslik: 'Tutar', deger: (x) => x.Tutar },
                    { baslik: 'Para Birimi', deger: (x) => x.ParaBirimi },
                    { baslik: 'Önceki Bakiye', deger: (x) => x.OncekiBakiye },
                    { baslik: 'Sonraki Bakiye', deger: (x) => x.SonrakiBakiye },
                    { baslik: 'Açıklama', deger: (x) => x.Aciklama },
                  ], k.hareketler)
            }
          >
            Excel'e Aktar
          </Button>
          {ekleGoster ? (
            <Button variant="primary" onClick={yeniAc}>
              Yeni Kasa
            </Button>
          ) : null}
          {islemGoster ? (
            <Button variant="secondary" onClick={() => islemAc()}>
              Kasa İşlemi
            </Button>
          ) : null}
          {transferGoster ? (
            <Button variant="secondary" onClick={() => transferAcFn()}>
              Transfer
            </Button>
          ) : null}
        </div>
      </div>

      {k.hata && <div className="hata">{k.hata}</div>}

      <KasaListeTablo
        sekme={k.sekme}
        yukleniyor={k.yukleniyor}
        liste={k.liste}
        hareketler={k.hareketler}
        filtreKasalar={tumKasalar}
        toplamKayit={k.toplamKayit}
        sayfa={k.sayfa}
        sayfaBoyutu={k.sayfaBoyutu}
        arama={k.arama}
        subeFiltresi={k.subeFiltresi}
        kasaFiltresi={k.kasaFiltresi}
        paraBirimiFiltresi={k.paraBirimiFiltresi}
        hareketTipiFiltresi={k.hareketTipiFiltresi}
        aktifMiFiltresi={k.aktifMiFiltresi}
        baslangicTarihi={k.baslangicTarihi}
        bitisTarihi={k.bitisTarihi}
        subeler={oturum?.Subeler ?? []}
        duzenleGoster={duzenleGoster}
        islemGoster={islemGoster}
        transferGoster={transferGoster}
        onArama={k.setArama}
        onSube={k.setSubeFiltresi}
        onKasa={k.setKasaFiltresi}
        onParaBirimi={k.setParaBirimiFiltresi}
        onHareketTipi={k.setHareketTipiFiltresi}
        onAktifMi={k.setAktifMiFiltresi}
        onBaslangic={k.setBaslangicTarihi}
        onBitis={k.setBitisTarihi}
        onSekme={k.setSekme}
        onSayfa={k.setSayfa}
        onDuzenle={duzenleAc}
        onIslem={islemAc}
        onTransfer={transferAcFn}
      />

      {formAcik ? (
        <KasaFormDialog
          acik
          form={form}
          subeler={oturum?.Subeler ?? []}
          kaydediliyor={kaydediliyor}
          hata={dialogHata}
          alanHatalari={alanHatalari}
          onAlan={formAlan}
          onKaydet={() => void formKaydet()}
          onKapat={() => setFormAcik(false)}
        />
      ) : null}

      {islemAcik ? (
        <KasaIslemDialog
          acik
          form={islemForm}
          kasalar={tumKasalar}
          cariler={cariler}
          kaydediliyor={kaydediliyor}
          hata={dialogHata}
          alanHatalari={alanHatalari}
          onAlan={islemAlan}
          onKaydet={() => void islemKaydet()}
          onKapat={() => setIslemAcik(false)}
        />
      ) : null}

      {transferAcik ? (
        <KasaTransferDialog
          acik
          form={transferForm}
          kasalar={tumKasalar}
          kaydediliyor={kaydediliyor}
          hata={dialogHata}
          alanHatalari={alanHatalari}
          onAlan={transferAlan}
          onKaydet={() => void transferKaydet()}
          onKapat={() => setTransferAcik(false)}
        />
      ) : null}
    </div>
  )
}

export default KasaSayfa
