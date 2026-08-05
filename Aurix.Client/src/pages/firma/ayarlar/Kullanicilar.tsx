import KullaniciForm from '../../../components/kullanici/KullaniciForm'
import KullaniciListe from '../../../components/kullanici/KullaniciListe'
import KullaniciSifreForm from '../../../components/kullanici/KullaniciSifreForm'
import { Button, StatCard } from '../../../components/ui'
import { useKullanicilar } from '../../../hooks/useKullanicilar'

function KullanicilarSayfasi() {
  const k = useKullanicilar()

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Kullanıcılar</h1>
          <p>Firma personelini, rollerini ve şube erişimlerini yönetin.</p>
        </div>
        <Button variant="primary" onClick={k.yeniAc}>
          Yeni Kullanıcı
        </Button>
      </div>

      {k.hata && <div className="hata">{k.hata}</div>}
      {k.basari && <div className="basari">{k.basari}</div>}

      <section className="ax-stat-grid ax-stat-grid--3">
        <StatCard
          baslik="Toplam Kullanıcı"
          deger={k.liste.length}
          aciklama="Kayıtlı tüm hesaplar"
          ikon="◇"
        />
        <StatCard
          baslik="Aktif"
          deger={k.aktifSayisi}
          aciklama="Giriş yapabilir"
          ikon="●"
          trend={<span className="ax-stat-card__trend--up">Canlı hesaplar</span>}
        />
        <StatCard
          baslik="Pasif"
          deger={k.pasifSayisi}
          aciklama="Erişimi kapalı"
          ikon="○"
        />
      </section>

      {k.formAcik && (
        <KullaniciForm
          baslik={k.duzenlenen ? 'Kullanıcı Düzenle' : 'Yeni Kullanıcı'}
          adSoyad={k.adSoyad}
          email={k.email}
          sifre={k.sifre}
          sifreGoster={!k.duzenlenen}
          aktifMi={k.aktifMi}
          rolIdleri={k.rolIdleri}
          subeIdleri={k.subeIdleri}
          roller={k.roller}
          subeler={k.subeler}
          kaydediliyor={k.kaydediliyor}
          onAdSoyad={k.setAdSoyad}
          onEmail={k.setEmail}
          onSifre={k.setSifre}
          onAktifMi={k.setAktifMi}
          onRolToggle={k.rolToggle}
          onSubeToggle={k.subeToggle}
          onSubmit={(e) => void k.kaydet(e)}
          onIptal={k.formuSifirla}
        />
      )}

      {k.sifreKullanici && (
        <KullaniciSifreForm
          kullanici={k.sifreKullanici}
          yeniSifre={k.yeniSifre}
          kaydediliyor={k.kaydediliyor}
          onYeniSifre={k.setYeniSifre}
          onSubmit={(e) => void k.sifreKaydet(e)}
          onIptal={k.sifreIptal}
        />
      )}

      <KullaniciListe
        yukleniyor={k.yukleniyor}
        listeBosMu={k.liste.length === 0}
        filtrelenmis={k.filtrelenmis}
        arama={k.arama}
        durumFiltresi={k.durumFiltresi}
        onArama={k.setArama}
        onDurumFiltresi={k.setDurumFiltresi}
        onYeni={k.yeniAc}
        onDuzenle={k.duzenleAc}
        onSifre={k.sifreAc}
        onPasif={(id) => void k.pasifYap(id)}
      />
    </div>
  )
}

export default KullanicilarSayfasi
