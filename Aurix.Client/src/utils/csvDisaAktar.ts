/** Tarayıcıda CSV üretir ve indirir (Excel uyumlu: UTF-8 BOM + noktalı virgül). */
export type CsvKolon<T> = { baslik: string; deger: (satir: T) => string | number | null | undefined }

function hucre(v: string | number | null | undefined): string {
  if (v === null || v === undefined) return ''
  const s = String(v)
  return /[";\r\n]/.test(s) ? `"${s.replace(/"/g, '""')}"` : s
}

export function csvIndir<T>(dosyaAdi: string, kolonlar: CsvKolon<T>[], satirlar: T[]): void {
  const baslik = kolonlar.map((k) => hucre(k.baslik)).join(';')
  const govde = satirlar.map((s) => kolonlar.map((k) => hucre(k.deger(s))).join(';'))
  const icerik = '﻿' + [baslik, ...govde].join('\r\n')
  const url = URL.createObjectURL(new Blob([icerik], { type: 'text/csv;charset=utf-8' }))
  const a = document.createElement('a')
  a.href = url
  a.download = `${dosyaAdi}-${new Date().toISOString().slice(0, 10)}.csv`
  document.body.appendChild(a)
  a.click()
  a.remove()
  URL.revokeObjectURL(url)
}
