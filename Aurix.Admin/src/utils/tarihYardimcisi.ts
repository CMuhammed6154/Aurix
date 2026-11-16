/** Görüntüleme: 04.08.2026 */
export function tarihGoster(deger?: string | null): string {
  if (!deger) {
    return '—'
  }

  const sadeceTarih = /^(\d{4})-(\d{2})-(\d{2})$/.exec(deger)
  if (sadeceTarih) {
    const [, yil, ay, gun] = sadeceTarih
    return `${gun}.${ay}.${yil}`
  }

  const tarih = new Date(deger)
  if (Number.isNaN(tarih.getTime())) {
    return deger
  }

  return new Intl.DateTimeFormat('tr-TR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    timeZone: 'Europe/Istanbul',
  }).format(tarih)
}

/** Görüntüleme: 04.08.2026 15:32 */
export function tarihSaatGoster(deger?: string | null): string {
  if (!deger) {
    return '—'
  }

  const tarih = new Date(deger)
  if (Number.isNaN(tarih.getTime())) {
    return tarihGoster(deger)
  }

  return new Intl.DateTimeFormat('tr-TR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
    timeZone: 'Europe/Istanbul',
  }).format(tarih)
}
