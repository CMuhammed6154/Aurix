import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import type { FirmaOturum, FirmaSubeOzet } from '../models/FirmaOturum'
import { logout as authLogout } from '../services/AuthService'
import { oturumGetir, oturumKaydet, tokenVarMi } from '../services/oturumDeposu'
import { yetkiVarMi } from '../utils/yetkiYardimcisi'

type AuthContextDegeri = {
  oturum: FirmaOturum | null
  girisYapildi: boolean
  aktifSube: FirmaSubeOzet | null
  yetkiKontrol: (kod: string) => boolean
  oturumuAyarla: (oturum: FirmaOturum) => void
  aktifSubeSec: (subeId: number) => void
  cikisYap: () => Promise<void>
}

const AuthContext = createContext<AuthContextDegeri | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [oturum, setOturum] = useState<FirmaOturum | null>(() =>
    oturumGetir({ suresiDolanlariAl: true }),
  )

  const oturumuAyarla = useCallback((yeni: FirmaOturum) => {
    oturumKaydet(yeni)
    setOturum(oturumGetir({ suresiDolanlariAl: true }))
  }, [])

  const aktifSubeSec = useCallback((subeId: number) => {
    setOturum((onceki) => {
      if (!onceki) {
        return onceki
      }

      if (!onceki.Subeler.some((s) => s.SubeId === subeId)) {
        return onceki
      }

      const guncel: FirmaOturum = { ...onceki, AktifSubeId: subeId }
      oturumKaydet(guncel)
      return guncel
    })
  }, [])

  const cikisYap = useCallback(async () => {
    await authLogout()
    setOturum(null)
  }, [])

  const aktifSube = useMemo(() => {
    if (!oturum?.AktifSubeId) {
      return null
    }
    return oturum.Subeler.find((s) => s.SubeId === oturum.AktifSubeId) ?? null
  }, [oturum])

  const yetkiKontrol = useCallback(
    (kod: string) => yetkiVarMi(oturum?.Yetkiler, kod),
    [oturum],
  )

  const deger = useMemo(
    () => ({
      oturum,
      girisYapildi: oturum !== null && tokenVarMi(),
      aktifSube,
      yetkiKontrol,
      oturumuAyarla,
      aktifSubeSec,
      cikisYap,
    }),
    [oturum, aktifSube, yetkiKontrol, oturumuAyarla, aktifSubeSec, cikisYap],
  )

  return <AuthContext.Provider value={deger}>{children}</AuthContext.Provider>
}

export function useAuth(): AuthContextDegeri {
  const ctx = useContext(AuthContext)
  if (!ctx) {
    throw new Error('useAuth yalnızca AuthProvider içinde kullanılabilir.')
  }
  return ctx
}
