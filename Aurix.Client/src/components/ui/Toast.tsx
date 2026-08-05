import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import { createPortal } from 'react-dom'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

export type ToastTipi = 'success' | 'error' | 'warning' | 'info'

type ToastOge = {
  id: string
  tip: ToastTipi
  mesaj: string
}

type ToastContextDegeri = {
  goster: (mesaj: string, tip?: ToastTipi) => void
  basari: (mesaj: string) => void
  hata: (mesaj: string) => void
  uyari: (mesaj: string) => void
  bilgi: (mesaj: string) => void
}

const ToastContext = createContext<ToastContextDegeri | null>(null)

let sayac = 0

export function ToastProvider({ children }: { children: ReactNode }) {
  const [liste, setListe] = useState<ToastOge[]>([])

  const kaldir = useCallback((id: string) => {
    setListe((onceki) => onceki.filter((t) => t.id !== id))
  }, [])

  const goster = useCallback(
    (mesaj: string, tip: ToastTipi = 'info') => {
      const id = `toast-${++sayac}`
      setListe((onceki) => [...onceki, { id, tip, mesaj }])
      window.setTimeout(() => kaldir(id), 4000)
    },
    [kaldir],
  )

  const deger = useMemo<ToastContextDegeri>(
    () => ({
      goster,
      basari: (m) => goster(m, 'success'),
      hata: (m) => goster(m, 'error'),
      uyari: (m) => goster(m, 'warning'),
      bilgi: (m) => goster(m, 'info'),
    }),
    [goster],
  )

  return (
    <ToastContext.Provider value={deger}>
      {children}
      {typeof document !== 'undefined' &&
        createPortal(
          <div className="ax-toast-viewport" aria-live="polite">
            {liste.map((t) => (
              <div
                key={t.id}
                className={sinifBirlestir('ax-toast', `ax-toast--${t.tip}`)}
                role="status"
              >
                <p className="ax-toast__message">{t.mesaj}</p>
                <button
                  type="button"
                  className="ax-toast__close"
                  aria-label="Kapat"
                  onClick={() => kaldir(t.id)}
                >
                  ×
                </button>
              </div>
            ))}
          </div>,
          document.body,
        )}
    </ToastContext.Provider>
  )
}

export function useToast(): ToastContextDegeri {
  const ctx = useContext(ToastContext)
  if (!ctx) {
    throw new Error('useToast yalnızca ToastProvider içinde kullanılabilir.')
  }
  return ctx
}

/** Bağımsız tek toast satırı (provider dışında gösterim için) */
function Toast({
  tip,
  mesaj,
  onKapat,
}: {
  tip: ToastTipi
  mesaj: string
  onKapat?: () => void
}) {
  if (!mesaj) return null
  return (
    <div className={sinifBirlestir('ax-toast', `ax-toast--${tip}`)} role="status">
      <p className="ax-toast__message">{mesaj}</p>
      {onKapat && (
        <button
          type="button"
          className="ax-toast__close"
          aria-label="Kapat"
          onClick={onKapat}
        >
          ×
        </button>
      )}
    </div>
  )
}

export default Toast
