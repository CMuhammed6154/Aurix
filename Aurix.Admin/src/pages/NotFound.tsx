import { useNavigate } from 'react-router-dom'
import { Button } from '../components/ui'
import { tokenVarMi } from '../services/oturumDeposu'

/**
 * Tanımsız rota yakalayıcı (C-20). Hem üst seviyede (girişsiz/dışarıdan) hem de
 * /yonetim/* altında (girişli, AppShell içinde) kullanılır; CTA oturum durumuna göre değişir.
 */
function NotFound() {
  const navigate = useNavigate()
  const girisliMi = tokenVarMi()

  return (
    <div className="notfound-sayfa">
      <div className="notfound-kutu">
        <div className="notfound-kod" aria-hidden="true">
          404
        </div>
        <h1>Sayfa Bulunamadı</h1>
        <p className="aciklama">
          Aradığınız sayfa taşınmış, kaldırılmış olabilir ya da hiç var olmamış olabilir. Adresi
          kontrol edin veya aşağıdaki bağlantıyı kullanın.
        </p>
        <div className="notfound-aksiyonlar">
          {girisliMi ? (
            <Button
              type="button"
              variant="primary"
              onClick={() => navigate('/yonetim', { replace: true })}
            >
              Yönetim Paneline Dön
            </Button>
          ) : (
            <Button
              type="button"
              variant="primary"
              onClick={() => navigate('/yonetim/login', { replace: true })}
            >
              Giriş Sayfasına Dön
            </Button>
          )}
          <Button type="button" variant="secondary" onClick={() => navigate(-1)}>
            Geri Dön
          </Button>
        </div>
      </div>
    </div>
  )
}

export default NotFound
