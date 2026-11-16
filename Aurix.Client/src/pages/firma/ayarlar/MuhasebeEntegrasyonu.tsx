import { durumEtiketi, saglayiciDesteklimi, MUHASEBE_SAGLAYICILARI } from '../../../models/MuhasebeEntegrasyonu'
import { Button, FormField, Input, Loading, Select } from '../../../components/ui'
import { useMuhasebeEntegrasyonu } from '../../../hooks/useMuhasebeEntegrasyonu'

function MuhasebeEntegrasyonu() {
  const m = useMuhasebeEntegrasyonu()

  if (m.yukleniyor) {
    return (
      <div className="ax-page">
        <Loading blokMu metin="Muhasebe entegrasyon ayarı yükleniyor…" />
      </div>
    )
  }

  const saglayiciSecenekleri = MUHASEBE_SAGLAYICILARI.map((s) => ({ value: s.deger, label: s.etiket }))
  const durumSecenekleri = [
    { value: '', label: 'Tümü' },
    { value: 'Beklemede', label: 'Beklemede' },
    { value: 'Gonderildi', label: 'Gönderildi' },
    { value: 'Hata', label: 'Hata' },
    { value: 'Desteklenmiyor', label: 'Desteklenmiyor' },
  ]

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Muhasebe Entegrasyonu</h1>
          <p>
            Satış/alış hareketleriniz tamamlandığında seçtiğiniz muhasebe programına otomatik
            gönderilir.
          </p>
        </div>
      </div>

      {m.hata && <div className="hata">{m.hata}</div>}
      {m.basari && <div className="basari">{m.basari}</div>}

      <form className="ax-form-card" onSubmit={(e) => void m.kaydet(e)} noValidate>
        <div className="ax-form-grid">
          <FormField label="Muhasebe programı" htmlFor="saglayici">
            <Select
              id="saglayici"
              value={m.saglayici}
              onChange={(e) => m.setSaglayici(e.target.value)}
              options={saglayiciSecenekleri}
            />
          </FormField>

          <FormField label="Durum" htmlFor="aktifMi">
            <Select
              id="aktifMi"
              value={m.aktifMi ? 'aktif' : 'pasif'}
              onChange={(e) => m.setAktifMi(e.target.value === 'aktif')}
              options={[
                { value: 'aktif', label: 'Aktif' },
                { value: 'pasif', label: 'Pasif' },
              ]}
            />
          </FormField>

          <FormField label="Otomatik gönderim" htmlFor="otomatikGonderimMi">
            <label className="ax-checkbox" htmlFor="otomatikGonderimMi">
              <input
                id="otomatikGonderimMi"
                type="checkbox"
                checked={m.otomatikGonderimMi}
                onChange={(e) => m.setOtomatikGonderimMi(e.target.checked)}
              />
              <span>Tamamlanan satış/alış hareketlerini otomatik gönder</span>
            </label>
          </FormField>
        </div>

        {!saglayiciDesteklimi(m.saglayici) && m.saglayici !== 'Yok' && (
          <p className="ax-text-muted" style={{ margin: '0 0 12px' }}>
            {m.saglayici === 'Logo' ? 'Logo' : 'Mikro'} için otomatik gönderim bu sürümde
            desteklenmiyor (yerel kurulum gerektirir). Ayarı kaydedebilirsiniz; hareketler kuyrukta
            "Desteklenmiyor" olarak işaretlenecektir.
          </p>
        )}

        <div className="ax-form-grid">
          <FormField label="API adresi" htmlFor="apiUrl" className="ax-field--full">
            <Input
              id="apiUrl"
              value={m.apiUrl}
              onChange={(e) => m.setApiUrl(e.target.value)}
              placeholder="https://api.parasut.com"
              maxLength={500}
            />
          </FormField>

          <FormField label="Firma kodu (company id)" htmlFor="firmaKodu">
            <Input
              id="firmaKodu"
              value={m.firmaKodu}
              onChange={(e) => m.setFirmaKodu(e.target.value)}
              maxLength={100}
            />
          </FormField>

          <FormField label="Client Id / Ek bilgi" htmlFor="ekBilgi">
            <Input
              id="ekBilgi"
              value={m.ekBilgi}
              onChange={(e) => m.setEkBilgi(e.target.value)}
              maxLength={200}
            />
          </FormField>

          <FormField label="Kullanıcı adı / E-posta" htmlFor="kullaniciAdi">
            <Input
              id="kullaniciAdi"
              value={m.kullaniciAdi}
              onChange={(e) => m.setKullaniciAdi(e.target.value)}
              maxLength={150}
            />
          </FormField>

          <FormField
            label="Şifre"
            htmlFor="sifre"
            aciklama={m.sifreTanimliMi ? 'Tanımlı — değiştirmek için yazın, boş bırakın.' : 'Tanımlı değil'}
          >
            <Input
              id="sifre"
              type="password"
              value={m.sifre}
              onChange={(e) => m.setSifre(e.target.value)}
              placeholder={m.sifreTanimliMi ? '••••••••' : ''}
              maxLength={300}
            />
          </FormField>

          <FormField
            label="Client Secret / API anahtarı"
            htmlFor="apiAnahtari"
            aciklama={m.apiAnahtariTanimliMi ? 'Tanımlı — değiştirmek için yazın, boş bırakın.' : 'Tanımlı değil'}
          >
            <Input
              id="apiAnahtari"
              type="password"
              value={m.apiAnahtari}
              onChange={(e) => m.setApiAnahtari(e.target.value)}
              placeholder={m.apiAnahtariTanimliMi ? '••••••••' : ''}
              maxLength={500}
            />
          </FormField>
        </div>

        <div className="ax-form-actions">
          <Button type="submit" variant="primary" loading={m.kaydediliyor}>
            Kaydet
          </Button>
        </div>
      </form>

      <div className="ax-page__header" style={{ marginTop: 24 }}>
        <div>
          <h2>Gönderim Kuyruğu</h2>
          <p>Son satış/alış hareketlerinin muhasebe programına gönderim durumu.</p>
        </div>
        <Select
          value={m.kuyrukDurumFiltre}
          onChange={(e) => m.setKuyrukDurumFiltre(e.target.value)}
          options={durumSecenekleri}
        />
      </div>

      {m.kuyrukYukleniyor ? (
        <Loading metin="Kuyruk yükleniyor…" />
      ) : m.kuyruk.length === 0 ? (
        <p className="ax-text-muted">Gönderim kaydı yok.</p>
      ) : (
        <div className="ax-table-wrap">
          <table className="ax-table">
            <thead>
              <tr>
                <th>Hareket</th>
                <th>No</th>
                <th>Durum</th>
                <th>Deneme</th>
                <th>Hata</th>
                <th>Tarih</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {m.kuyruk.map((k) => (
                <tr key={k.Id}>
                  <td>{k.HareketTipi === 'Satis' ? 'Satış' : 'Alış'}</td>
                  <td>{k.HareketNo ?? '—'}</td>
                  <td>{durumEtiketi(k.Durum)}</td>
                  <td>{k.DenemeSayisi}</td>
                  <td className="ax-text-muted">{k.HataMesaji || '—'}</td>
                  <td>{new Date(k.OlusturmaTarihi).toLocaleString('tr-TR')}</td>
                  <td>
                    {(k.Durum === 'Hata' || k.Durum === 'Beklemede') && (
                      <Button
                        type="button"
                        variant="secondary"
                        loading={m.yenidenDenenenId === k.Id}
                        onClick={() => void m.yenidenDene(k.Id)}
                      >
                        Yeniden Dene
                      </Button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}

export default MuhasebeEntegrasyonu
