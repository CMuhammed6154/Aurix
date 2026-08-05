import { API_TABAN_ADRESI } from './apiAyarlari'
import { oturumGetir, oturumTemizle } from './oturumDeposu'

export { apiGovdeOku, apiHataOku, apiZarfCoz } from './apiGovde'

export async function apiIstek(yol: string, init: RequestInit = {}): Promise<Response> {
  const oturum = oturumGetir()
  const basliklar = new Headers(init.headers)

  if (oturum?.Token) {
    basliklar.set('Authorization', `Bearer ${oturum.Token}`)
  }

  if (init.body && !basliklar.has('Content-Type')) {
    basliklar.set('Content-Type', 'application/json')
  }

  const yanit = await fetch(`${API_TABAN_ADRESI}${yol}`, {
    ...init,
    headers: basliklar,
  })

  if (yanit.status === 401) {
    oturumTemizle()
  }

  return yanit
}
