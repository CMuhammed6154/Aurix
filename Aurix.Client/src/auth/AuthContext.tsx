import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import type { FirmaOturum, FirmaSubeOzet } from '../models/FirmaOturum'
import { logout as authLogout } from '../services/AuthService'
import { oturumGetir, oturumKaydet, tokenVarMi } from '../services/oturumDeposu'
import { kullaniciYetkileriniGetir } from '../services/YetkiService'
import { yetkiVarMi } from '../utils/yetkiYardimcisi'

type AuthContextDegeri = {
  oturum: FirmaOturum | null
  girisYapildi: boolean
  aktifSube: FirmaSubeOzet | null
  yetkiKontrol: (kod: string) => boolean
  oturumuAyarla: (oturum: FirmaOturum) => void
  aktifSubeSec: (subeId: number) => void
  cikisYap: () => Promise<void>
  yetkileriYenile: () => Promise<void>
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

  const girisYapildi = oturum !== null && tokenVarMi()

  /**
   * Güncel yetkileri backend'den (GET /api/yetki) çeker ve mevcut oturuma işler.
   * Hata durumunda (ağ sorunu, oturum geçersizliği vb.) mevcut yetkileri OLDUĞU GİBİ
   * bırakır — asla daha geniş/varsayılan bir izin kümesine düşmez (fail-closed).
   * apiIstek 401'de otomatik refresh deneyip başarısız olursa oturumu zaten temizler;
   * bu durumda yerel state de senkronize edilip erişim kapatılır.
   */
  const yetkileriYenile = useCallback(async () => {
    try {
      const yetkiler = await kullaniciYetkileriniGetir()
      setOturum((onceki) => {
        if (!onceki) {
          return onceki
        }
        const guncel: FirmaOturum = { ...onceki, Yetkiler: yetkiler }
        oturumKaydet(guncel)
        return guncel
      })
    } catch {
      if (!oturumGetir({ suresiDolanlariAl: true })) {
        setOturum(null)
      }
    }
  }, [])

  useEffect(() => {
    if (!girisYapildi) {
      return
    }
    void yetkileriYenile()
    // Yalnızca oturum açıldığında (mount / yeniden giriş) bir kez çalışır.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [girisYapildi])

  const deger = useMemo(
    () => ({
      oturum,
      girisYapildi,
      aktifSube,
      yetkiKontrol,
      oturumuAyarla,
      aktifSubeSec,
      cikisYap,
      yetkileriYenile,
    }),
    [oturum, girisYapildi, aktifSube, yetkiKontrol, oturumuAyarla, aktifSubeSec, cikisYap, yetkileriYenile],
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
