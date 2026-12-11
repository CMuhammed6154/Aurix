/** Code 39 barkod çizimi (SVG). n = dar, w = geniş; 9 eleman: bar-boşluk dönüşümlü. */
const DESEN: Record<string, string> = {
  '0': 'nnnwwnwnn', '1': 'wnnwnnnnw', '2': 'nnwwnnnnw', '3': 'wnwwnnnnn', '4': 'nnnwwnnnw',
  '5': 'wnnwwnnnn', '6': 'nnwwwnnnn', '7': 'nnnwnnwnw', '8': 'wnnwnnwnn', '9': 'nnwwnnwnn',
  A: 'wnnnnwnnw', B: 'nnwnnwnnw', C: 'wnwnnwnnn', D: 'nnnnwwnnw', E: 'wnnnwwnnn',
  F: 'nnwnwwnnn', G: 'nnnnnwwnw', H: 'wnnnnwwnn', I: 'nnwnnwwnn', J: 'nnnnwwwnn',
  K: 'wnnnnnnww', L: 'nnwnnnnww', M: 'wnwnnnnwn', N: 'nnnnwnnww', O: 'wnnnwnnwn',
  P: 'nnwnwnnwn', Q: 'nnnnnnwww', R: 'wnnnnnwwn', S: 'nnwnnnwwn', T: 'nnnnwnwwn',
  U: 'wwnnnnnnw', V: 'nwwnnnnnw', W: 'wwwnnnnnn', X: 'nwnnwnnnw', Y: 'wwnnwnnnn', Z: 'nwwnwnnnn',
  '-': 'nwnnnnwnw', '.': 'wwnnnnwnn', ' ': 'nwwnnnwnn', '*': 'nwnnwnwnn',
  $: 'nwnwnwnnn', '/': 'nwnwnnnwn', '+': 'nwnnnwnwn', '%': 'nnnwnwnwn',
}

/** Metni Code 39'da kodlanabilir hâle getirir (büyük harf; desteklenmeyen karakterler atılır). */
export function code39Temizle(metin: string): string {
  return metin
    .toUpperCase()
    .split('')
    .filter((c) => c !== '*' && DESEN[c] != null)
    .join('')
}

export type BarkodCizim = { genislik: number; barlar: { x: number; w: number }[] }

/** Birim genişlikte (dar çubuk = 1) bar dizisi üretir. */
export function code39Barlar(metin: string): BarkodCizim | null {
  const temiz = code39Temizle(metin)
  if (!temiz) return null
  const tam = `*${temiz}*`
  const geniş = 3
  const barlar: { x: number; w: number }[] = []
  let x = 0
  tam.split('').forEach((c, ci) => {
    const d = DESEN[c]
    for (let i = 0; i < 9; i++) {
      const w = d[i] === 'w' ? geniş : 1
      if (i % 2 === 0) barlar.push({ x, w })
      x += w
    }
    if (ci < tam.length - 1) x += 1 // karakterler arası dar boşluk
  })
  return { genislik: x, barlar }
}
