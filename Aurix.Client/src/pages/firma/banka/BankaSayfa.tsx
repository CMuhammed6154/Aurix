import { useEffect, useState } from 'react'
import BankaFormDialog, { type BankaFormState } from '../../../components/banka/BankaFormDialog'
import BankaIslemDialog, { type BankaIslemFormState } from '../../../components/banka/BankaIslemDialog'
import BankaListeTablo from '../../../components/banka/BankaListeTablo'
import BankaTransferDialog, {
  type BankaTransferFormState,
} from '../../../components/banka/BankaTransferDialog'
import { Button, useToast } from '../../../components/ui'
import { useAuth } from '../../../auth/AuthContext'
import { useBankaHesaplari } from '../../../hooks/useBankaHesaplari'
import type { CariListe } from '../../../models/Cari'
import type { BankaHesapListe } from '../../../models/Banka'
import { carileriGetir } from '../../../services/CariService'
import {
  bankaHesabiGuncelle,
  bankaHesabiOlustur,
  bankaHesaplariGetir,
  bankaHareketOlustur,
  bankaTransferYap,
} from '../../../services/BankaService'
import { csvIndir } from '../../../utils/csvDisaAktar'
import { YetkiKodlari, firmaYoneticiMi } from '../../../utils/yetkiYardimcisi'

function bugun(): string {
  return new Date().toISOString().slice(0, 10)
}

function BankaSayfa() {
  const { oturum, yetkiKontrol } = useAuth()
  const toast = useToast()
  const b = useBankaHesaplari()
  const yoneticiMi = firmaYoneticiMi(oturum?.Roller)

  const ekleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Banka.Ekle)
  const duzenleGoster = yoneticiMi || yetkiKontrol(YetkiKodlari.Banka.Guncelle)
  const islemGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Banka.Hareket) ||
    yetkiKontrol(YetkiKodlari.Banka.Ekle)
  const transferGoster =
    yoneticiMi ||
    yetkiKontrol(YetkiKodlari.Banka.Transfer) ||
    yetkiKontrol(YetkiKodlari.Banka.Hareket) ||
    yetkiKontrol(YetkiKodlari.Banka.Ekle)

  const [formAcik, setFormAcik] = useState(false)
  const [islemAcik, setIslemAcik] = useState(false)
  const [transferAcik, setTransferAcik] = useState(false)
  const [form, setForm] = useState<BankaFormState>({
    SubeId: oturum?.AktifSubeId ?? '',
    BankaAdi: '',
    BankaSubeAdi: '',
    BankaSubeKodu: '',
    HesapAdi: '',
    Iban: '',
    HesapNo: '',
    ParaBirimi: 'TRY',
    Aciklama: '',
    AktifMi: true,
  })
  const [islemForm, setIslemForm] = useState<BankaIslemFormState>({
    BankaHesapId: '',
    HareketTipi: 'GelenHavale',
    Tutar: '',
    HareketTarihi: bugun(),
    CariId: '',
    Aciklama: '',
  })
  const [transferForm, setTransferForm] = useState<BankaTransferFormState>({
    KaynakHesapId: '',
    HedefHesapId: '',
    Tutar: '',
    HareketTarihi: bugun(),
    Aciklama: '',
  })
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [dialogHata, setDialogHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [tumHesaplar, setTumHesaplar] = useState<BankaHesapListe[]>([])

  useEffect(() => {
    void (async () => {
      try {
        const [c, hes] = await Promise.all([
          carileriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 }),
          bankaHesaplariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 }),
        ])
        setCariler(c.veriler)
        setTumHesaplar(hes.veriler)
      } catch {
        setCariler([])
        setTumHesaplar([])
      }
    })()
  }, [])

  const formAlan = <K extends keyof BankaFormState>(alan: K, deger: BankaFormState[K]) => {
    setForm((f) => ({ ...f, [alan]: deger }))
  }
  const islemAlan = <K extends keyof BankaIslemFormState>(
    alan: K,
    deger: BankaIslemFormState[K],
  ) => {
    setIslemForm((f) => ({ ...f, [alan]: deger }))
  }
  const transferAlan = <K extends keyof BankaTransferFormState>(
    alan: K,
    deger: BankaTransferFormState[K],
  ) => {
    setTransferForm((f) => ({ ...f, [alan]: deger }))
  }

  const yeniAc = () => {
    setForm({
      SubeId: oturum?.AktifSubeId ?? '',
      BankaAdi: '',
      BankaSubeAdi: '',
      BankaSubeKodu: '',
      HesapAdi: '',
      Iban: '',
      HesapNo: '',
      ParaBirimi: 'TRY',
      Aciklama: '',
      AktifMi: true,
    })
    setDialogHata('')
    setAlanHatalari({})
    setFormAcik(true)
  }

  const duzenleAc = (satir: BankaHesapListe) => {
    setForm({
      Id: satir.Id,
      SubeId: satir.SubeId,
      BankaAdi: satir.BankaAdi,
      BankaSubeAdi: '',
      BankaSubeKodu: '',
      HesapAdi: satir.HesapAdi,
      Iban: satir.Iban,
      HesapNo: '',
      ParaBirimi: satir.ParaBirimi,
      Aciklama: '',
      AktifMi: satir.AktifMi,
    })
    setDialogHata('')
    setAlanHatalari({})
    setFormAcik(true)
  }

  const islemAc = (satir?: BankaHesapListe) => {
    setIslemForm({
      BankaHesapId: satir?.Id ?? '',
      HareketTipi: 'GelenHavale',
      Tutar: '',
      HareketTarihi: bugun(),
      CariId: '',
      Aciklama: '',
    })
    setDialogHata('')
    setAlanHatalari({})
    setIslemAcik(true)
  }

  const transferAcFn = (satir?: BankaHesapListe) => {
    setTransferForm({
      KaynakHesapId: satir?.Id ?? '',
      HedefHesapId: '',
      Tutar: '',
      HareketTarihi: bugun(),
      Aciklama: '',
    })
    setDialogHata('')
    setAlanHatalari({})
    setTransferAcik(true)
  }

  const yenidenYukle = async () => {
    const hes = await bankaHesaplariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 })
    setTumHesaplar(hes.veriler)
    await b.yenile()
  }

  const formKaydet = async () => {
    const hatalar: Record<string, string> = {}
    if (form.SubeId === '') hatalar.SubeId = 'Şube zorunludur.'
    if (!form.BankaAdi.trim()) hatalar.BankaAdi = 'Banka adı zorunludur.'
    if (!form.HesapAdi.trim()) hatalar.HesapAdi = 'Hesap adı zorunludur.'
    if (!form.Iban.trim()) hatalar.Iban = 'IBAN zorunludur.'
    if (!form.ParaBirimi) hatalar.ParaBirimi = 'Para birimi zorunludur.'
    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) return

    setKaydediliyor(true)
    setDialogHata('')
    try {
      if (form.Id) {
        await bankaHesabiGuncelle(form.Id, {
          BankaAdi: form.BankaAdi,
          BankaSubeAdi: form.BankaSubeAdi,
          BankaSubeKodu: form.BankaSubeKodu,
          HesapAdi: form.HesapAdi,
          Iban: form.Iban,
          HesapNo: form.HesapNo,
          Aciklama: form.Aciklama,
          AktifMi: form.AktifMi,
        })
        toast.basari('Banka hesabı güncellendi.')
      } else {
        await bankaHesabiOlustur({
          SubeId: form.SubeId as number,
          BankaAdi: form.BankaAdi,
          BankaSubeAdi: form.BankaSubeAdi,
          BankaSubeKodu: form.BankaSubeKodu,
          HesapAdi: form.HesapAdi,
          Iban: form.Iban,
          HesapNo: form.HesapNo,
          ParaBirimi: form.ParaBirimi,
          Aciklama: form.Aciklama,
        })
        toast.basari('Banka hesabı oluşturuldu.')
      }
      setFormAcik(false)
      await yenidenYukle()
    } catch (e) {
      setDialogHata(e instanceof Error ? e.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  const islemKaydet = async () => {
    const hatalar: Record<string, string> = {}
    if (islemForm.BankaHesapId === '') hatalar.BankaHesapId = 'Banka hesabı zorunludur.'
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
      await bankaHareketOlustur({
        BankaHesapId: islemForm.BankaHesapId as number,
        HareketTipi: islemForm.HareketTipi,
        Tutar: tutar,
        HareketTarihi: islemForm.HareketTarihi,
        CariId: islemForm.CariId === '' ? null : islemForm.CariId,
        Aciklama: islemForm.Aciklama,
      })
      toast.basari('Banka hareketi kaydedildi.')
      setIslemAcik(false)
      await yenidenYukle()
    } catch (e) {
      setDialogHata(e instanceof Error ? e.message : 'İşlem başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  const transferKaydet = async () => {
    const hatalar: Record<string, string> = {}
    if (transferForm.KaynakHesapId === '') hatalar.KaynakHesapId = 'Kaynak hesap zorunludur.'
    if (transferForm.HedefHesapId === '') hatalar.HedefHesapId = 'Hedef hesap zorunludur.'
    if (
      transferForm.KaynakHesapId !== '' &&
      transferForm.HedefHesapId !== '' &&
      transferForm.KaynakHesapId === transferForm.HedefHesapId
    ) {
      hatalar.HedefHesapId = 'Kaynak ve hedef hesap aynı olamaz.'
    }
    const tutar = Number(transferForm.Tutar.replace(',', '.'))
    if (!(tutar > 0)) hatalar.Tutar = 'Tutar sıfırdan büyük olmalıdır.'
    if (!transferForm.HareketTarihi) hatalar.HareketTarihi = 'Tarih zorunludur.'
    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) return

    setKaydediliyor(true)
    setDialogHata('')
    try {
      await bankaTransferYap({
        KaynakHesapId: transferForm.KaynakHesapId as number,
        HedefHesapId: transferForm.HedefHesapId as number,
        Tutar: tutar,
        HareketTarihi: transferForm.HareketTarihi,
        Aciklama: transferForm.Aciklama,
      })
      toast.basari('Transfer tamamlandı.')
      setTransferAcik(false)
      await yenidenYukle()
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
          <h1>Banka</h1>
          <p>Banka hesapları, IBAN, bakiye, hareket ve transfer işlemleri.</p>
        </div>
        <div className="ax-urun-sayfa__aksiyonlar">
          <Button
            variant="outline"
            disabled={b.sekme === 'hesaplar' ? b.liste.length === 0 : b.hareketler.length === 0}
            onClick={() =>
              b.sekme === 'hesaplar'
                ? csvIndir('banka-hesaplari', [
                    { baslik: 'Banka', deger: (x) => x.BankaAdi },
                    { baslik: 'Hesap', deger: (x) => x.HesapAdi },
                    { baslik: 'IBAN', deger: (x) => x.Iban },
                    { baslik: 'Şube', deger: (x) => x.SubeAdi },
                    { baslik: 'Para Birimi', deger: (x) => x.ParaBirimi },
                    { baslik: 'Bakiye', deger: (x) => x.Bakiye },
                    { baslik: 'Durum', deger: (x) => (x.AktifMi ? 'Aktif' : 'Pasif') },
                  ], b.liste)
                : csvIndir('banka-hareketleri', [
                    { baslik: 'Tarih', deger: (x) => x.HareketTarihi?.slice(0, 10) },
                    { baslik: 'Hesap', deger: (x) => x.HesapAdi },
                    { baslik: 'Tip', deger: (x) => x.HareketTipi },
                    { baslik: 'Cari', deger: (x) => x.CariAdi },
                    { baslik: 'Tutar', deger: (x) => x.Tutar },
                    { baslik: 'Para Birimi', deger: (x) => x.ParaBirimi },
                    { baslik: 'Önceki Bakiye', deger: (x) => x.OncekiBakiye },
                    { baslik: 'Sonraki Bakiye', deger: (x) => x.SonrakiBakiye },
                    { baslik: 'Açıklama', deger: (x) => x.Aciklama },
                  ], b.hareketler)
            }
          >
            Excel'e Aktar
          </Button>
          {ekleGoster ? (
            <Button variant="primary" onClick={yeniAc}>
              Yeni Banka Hesabı
            </Button>
          ) : null}
          {islemGoster ? (
            <Button variant="secondary" onClick={() => islemAc()}>
              Banka İşlemi
            </Button>
          ) : null}
          {transferGoster ? (
            <Button variant="secondary" onClick={() => transferAcFn()}>
              Transfer
            </Button>
          ) : null}
        </div>
      </div>

      {b.hata && <div className="hata">{b.hata}</div>}

      <BankaListeTablo
        sekme={b.sekme}
        yukleniyor={b.yukleniyor}
        liste={b.liste}
        hareketler={b.hareketler}
        filtreHesaplar={tumHesaplar}
        toplamKayit={b.toplamKayit}
        sayfa={b.sayfa}
        sayfaBoyutu={b.sayfaBoyutu}
        arama={b.arama}
        subeFiltresi={b.subeFiltresi}
        hesapFiltresi={b.hesapFiltresi}
        paraBirimiFiltresi={b.paraBirimiFiltresi}
        hareketTipiFiltresi={b.hareketTipiFiltresi}
        aktifMiFiltresi={b.aktifMiFiltresi}
        baslangicTarihi={b.baslangicTarihi}
        bitisTarihi={b.bitisTarihi}
        subeler={oturum?.Subeler ?? []}
        duzenleGoster={duzenleGoster}
        islemGoster={islemGoster}
        transferGoster={transferGoster}
        onArama={b.setArama}
        onSube={b.setSubeFiltresi}
        onHesap={b.setHesapFiltresi}
        onParaBirimi={b.setParaBirimiFiltresi}
        onHareketTipi={b.setHareketTipiFiltresi}
        onAktifMi={b.setAktifMiFiltresi}
        onBaslangic={b.setBaslangicTarihi}
        onBitis={b.setBitisTarihi}
        onSekme={b.setSekme}
        onSayfa={b.setSayfa}
        onDuzenle={duzenleAc}
        onIslem={islemAc}
        onTransfer={transferAcFn}
      />

      {formAcik ? (
        <BankaFormDialog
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
        <BankaIslemDialog
          acik
          form={islemForm}
          hesaplar={tumHesaplar}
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
        <BankaTransferDialog
          acik
          form={transferForm}
          hesaplar={tumHesaplar}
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

export default BankaSayfa
