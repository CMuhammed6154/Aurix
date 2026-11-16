import { API_TABAN_ADRESI } from './apiAyarlari'
import { otomatikTokenYenile } from './KimlikServisi'
import { oturumGetir, oturumTemizle } from './oturumDeposu'

export { apiGovdeOku, apiHataOku, apiZarfCoz } from './apiGovde'

function girisSayfasinaYonlendir(): void {
  if (typeof window === 'undefined') {
    return
  }
  if (!window.location.pathname.startsWith('/yonetim/login')) {
    window.location.href = '/yonetim/login'
  }
}

export async function apiIstek(yol: string, init: RequestInit = {}): Promise<Response> {
  const istekYap = (token: string | undefined) => {
    const basliklar = new Headers(init.headers)
    if (token) {
      basliklar.set('Authorization', `Bearer ${token}`)
    }
    if (init.body && !basliklar.has('Content-Type')) {
      basliklar.set('Content-Type', 'application/json')
    }
    return fetch(`${API_TABAN_ADRESI}${yol}`, { ...init, headers: basliklar })
  }

  const oturum = oturumGetir()
  let yanit = await istekYap(oturum?.Token)

  if (yanit.status === 401) {
    const yenilenen = await otomatikTokenYenile()
    if (yenilenen?.Token) {
      yanit = await istekYap(yenilenen.Token)
    } else {
      oturumTemizle()
      girisSayfasinaYonlendir()
    }
  }

  return yanit
}
