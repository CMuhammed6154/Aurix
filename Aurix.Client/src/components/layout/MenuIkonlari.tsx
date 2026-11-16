import type { ReactNode } from 'react'

/** Hafif satır ikonları — dış paket yok */
type IkonProps = { size?: number }

function Svg({
  size = 18,
  children,
}: IkonProps & { children: ReactNode }) {
  return (
    <svg
      width={size}
      height={size}
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.75"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden
    >
      {children}
    </svg>
  )
}

export function IkonDashboard(p: IkonProps) {
  return (
    <Svg {...p}>
      <rect x="3" y="3" width="7" height="9" rx="1" />
      <rect x="14" y="3" width="7" height="5" rx="1" />
      <rect x="14" y="12" width="7" height="9" rx="1" />
      <rect x="3" y="16" width="7" height="5" rx="1" />
    </Svg>
  )
}

export function IkonBina(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M3 21h18" />
      <path d="M5 21V7l7-4 7 4v14" />
      <path d="M9 21v-6h6v6" />
    </Svg>
  )
}

export function IkonAnahtar(p: IkonProps) {
  return (
    <Svg {...p}>
      <circle cx="8" cy="15" r="4" />
      <path d="M11.5 12.5 21 3" />
      <path d="M16 5l3 3" />
    </Svg>
  )
}

export function IkonPaket(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M21 8 12 3 3 8v8l9 5 9-5V8Z" />
      <path d="M12 22V13" />
      <path d="m3 8 9 5 9-5" />
    </Svg>
  )
}

export function IkonKullanici(p: IkonProps) {
  return (
    <Svg {...p}>
      <circle cx="12" cy="8" r="4" />
      <path d="M4 21c1.5-4 5-6 8-6s6.5 2 8 6" />
    </Svg>
  )
}

/** Cari — kişi / kart */
export function IkonCari(p: IkonProps) {
  return (
    <Svg {...p}>
      <circle cx="9" cy="8" r="3.5" />
      <path d="M3 20c1.2-3.2 3.8-5 6-5s4.8 1.8 6 5" />
      <path d="M16 8h5" />
      <path d="M16 12h5" />
      <path d="M19 16h2" />
    </Svg>
  )
}

/** Ürünler — kutu / ürün kartı */
export function IkonUrun(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M21 8 12 3 3 8v8l9 5 9-5V8Z" />
      <path d="M12 22V13" />
      <path d="m3 8 9 5 9-5" />
      <path d="M7.5 10.5 12 13l4.5-2.5" />
    </Svg>
  )
}

/** Tamir / Servis — anahtar / tamir */
export function IkonTamir(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M14.7 6.3a4.5 4.5 0 0 0-6.4 6.4L3 18v3h3l5.3-5.3a4.5 4.5 0 0 0 6.4-6.4Z" />
      <path d="m12.5 8.5 3 3" />
    </Svg>
  )
}

/** Stok — katmanlı raflar */
export function IkonStok(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M3 7h18" />
      <path d="M3 12h18" />
      <path d="M3 17h18" />
      <path d="M6 7v10" />
      <path d="M12 7v10" />
      <path d="M18 7v10" />
    </Svg>
  )
}

/** Alış — aşağı ok / giriş */
export function IkonAlis(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M12 3v12" />
      <path d="m7 10 5 5 5-5" />
      <path d="M5 21h14" />
    </Svg>
  )
}

/** Satış — sepet / çıkış */
export function IkonSatis(p: IkonProps) {
  return (
    <Svg {...p}>
      <circle cx="9" cy="20" r="1.5" />
      <circle cx="18" cy="20" r="1.5" />
      <path d="M3 4h2l2.4 11.2a2 2 0 0 0 2 1.6h7.8a2 2 0 0 0 2-1.5L21 8H7" />
    </Svg>
  )
}

/** Kasa — kasa / çekmece */
export function IkonKasa(p: IkonProps) {
  return (
    <Svg {...p}>
      <rect x="3" y="6" width="18" height="14" rx="2" />
      <path d="M3 11h18" />
      <path d="M12 14v2" />
      <path d="M8 6V5a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v1" />
    </Svg>
  )
}

/** Banka — bina / sütun */
export function IkonBanka(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M3 10l9-6 9 6" />
      <path d="M5 10v9" />
      <path d="M9 10v9" />
      <path d="M15 10v9" />
      <path d="M19 10v9" />
      <path d="M3 21h18" />
    </Svg>
  )
}

/** Kurlar — döviz / altın */
export function IkonKur(p: IkonProps) {
  return (
    <Svg {...p}>
      <circle cx="12" cy="12" r="9" />
      <path d="M12 6v12" />
      <path d="M15.5 9.5c0-1.5-1.5-2.5-3.5-2.5S8.5 8 8.5 9.5 10 11.5 12 12s3.5 1 3.5 2.5S14 17 12 17s-3.5-1-3.5-2.5" />
    </Svg>
  )
}

/** Raporlar — grafik */
export function IkonRapor(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M4 19V5" />
      <path d="M4 19h16" />
      <path d="M8 16v-5" />
      <path d="M12 16V8" />
      <path d="M16 16v-8" />
      <path d="M20 16v-3" />
    </Svg>
  )
}

export function IkonGuncelleme(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M21 12a9 9 0 1 1-2.6-6.3" />
      <path d="M21 3v6h-6" />
    </Svg>
  )
}

export function IkonLog(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M8 6h13" />
      <path d="M8 12h13" />
      <path d="M8 18h13" />
      <path d="M3 6h.01" />
      <path d="M3 12h.01" />
      <path d="M3 18h.01" />
    </Svg>
  )
}

export function IkonAyar(p: IkonProps) {
  return (
    <Svg {...p}>
      <circle cx="12" cy="12" r="3" />
      <path d="M19.4 15a1.7 1.7 0 0 0 .3 1.8l.1.1a2 2 0 1 1-2.8 2.8l-.1-.1a1.7 1.7 0 0 0-1.8-.3 1.7 1.7 0 0 0-1 1.5V21a2 2 0 1 1-4 0v-.1a1.7 1.7 0 0 0-1-1.5 1.7 1.7 0 0 0-1.8.3l-.1.1a2 2 0 1 1-2.8-2.8l.1-.1a1.7 1.7 0 0 0 .3-1.8 1.7 1.7 0 0 0-1.5-1H3a2 2 0 1 1 0-4h.1a1.7 1.7 0 0 0 1.5-1 1.7 1.7 0 0 0-.3-1.8l-.1-.1a2 2 0 1 1 2.8-2.8l.1.1a1.7 1.7 0 0 0 1.8.3h.1a1.7 1.7 0 0 0 1-1.5V3a2 2 0 1 1 4 0v.1a1.7 1.7 0 0 0 1 1.5 1.7 1.7 0 0 0 1.8-.3l.1-.1a2 2 0 1 1 2.8 2.8l-.1.1a1.7 1.7 0 0 0-.3 1.8v.1a1.7 1.7 0 0 0 1.5 1H21a2 2 0 1 1 0 4h-.1a1.7 1.7 0 0 0-1.5 1Z" />
    </Svg>
  )
}

export function IkonArama(p: IkonProps) {
  return (
    <Svg {...p}>
      <circle cx="11" cy="11" r="7" />
      <path d="m20 20-3.5-3.5" />
    </Svg>
  )
}

export function IkonBildirim(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M6 8a6 6 0 1 1 12 0c0 7 3 7 3 9H3c0-2 3-2 3-9" />
      <path d="M10 21a2 2 0 0 0 4 0" />
    </Svg>
  )
}

export function IkonMenu(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M4 6h16" />
      <path d="M4 12h16" />
      <path d="M4 18h16" />
    </Svg>
  )
}

export function IkonDaralt(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M15 6 9 12l6 6" />
    </Svg>
  )
}

export function IkonGenislet(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="m9 6 6 6-6 6" />
    </Svg>
  )
}

export function IkonCikis(p: IkonProps) {
  return (
    <Svg {...p}>
      <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4" />
      <path d="M16 17l5-5-5-5" />
      <path d="M21 12H9" />
    </Svg>
  )
}
