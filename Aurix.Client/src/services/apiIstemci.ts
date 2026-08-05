import { API_TABAN_ADRESI } from './apiAyarlari'
import { otomatikTokenYenile } from './AuthService'
import { oturumGetir, oturumTemizle } from './oturumDeposu'

export async function apiIstek(yol: string, init: RequestInit = {}): Promise<Response> {
  const iste = async (): Promise<Response> => {
    const oturum = oturumGetir({ suresiDolanlariAl: true })
    const basliklar = new Headers(init.headers)

    if (oturum?.AccessToken) {
      basliklar.set('Authorization', `Bearer ${oturum.AccessToken}`)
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

export async function apiHataOku(yanit: Response, varsayilan: string): Promise<string> {
  try {
    const metin = await yanit.text()
    if (!metin.trim()) {
      return varsayilan
    }
    try {
      const json = JSON.parse(metin) as { mesaj?: string; Mesaj?: string }
      return json.mesaj || json.Mesaj || metin
    } catch {
      return metin
    }
  } catch {
    return varsayilan
  }
}
