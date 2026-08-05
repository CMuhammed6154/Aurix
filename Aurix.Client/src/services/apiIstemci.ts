import { API_TABAN_ADRESI } from './apiAyarlari'
import { otomatikTokenYenile } from './AuthService'
import { oturumGetir, oturumTemizle } from './oturumDeposu'

export { apiGovdeOku, apiHataOku, apiZarfCoz } from './apiGovde'

export async function apiIstek(yol: string, init: RequestInit = {}): Promise<Response> {
  const iste = async (): Promise<Response> => {
    const oturum = oturumGetir({ suresiDolanlariAl: true })
    const basliklar = new Headers(init.headers)

    if (oturum?.AccessToken) {
      basliklar.set('Authorization', `Bearer ${oturum.AccessToken}`)
    }

    // Tenant çözümleme — API Host'ta subdomain yoksa X-AltAlanAdi ile taşınır
    if (!basliklar.has('X-AltAlanAdi') && oturum?.AltAlanAdi) {
      basliklar.set('X-AltAlanAdi', oturum.AltAlanAdi)
    }

    // Aktif şube bağlamı — V1 ERP istekleri için zorunlu olacak
    if (!basliklar.has('X-Sube-Id') && oturum?.AktifSubeId != null) {
      const aktif = oturum.Subeler.find((s) => s.SubeId === oturum.AktifSubeId)
      if (aktif?.SubeGuid) {
        basliklar.set('X-Sube-Id', aktif.SubeGuid)
      }
    }

    if (init.body && !(init.body instanceof FormData) && !basliklar.has('Content-Type')) {
      basliklar.set('Content-Type', 'application/json')
    }

    return fetch(`${API_TABAN_ADRESI}${yol}`, {
      ...init,
      headers: basliklar,
    })
  }

  let yanit = await iste()

  if (yanit.status === 401) {
    const yenilendi = await otomatikTokenYenile()
    if (yenilendi) {
      yanit = await iste()
    } else {
      oturumTemizle()
    }
  }

  return yanit
}
