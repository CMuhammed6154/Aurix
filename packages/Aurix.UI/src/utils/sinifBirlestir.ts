/** Koşullu className birleştirici */
export function sinifBirlestir(
  ...siniflar: Array<string | false | null | undefined>
): string {
  return siniflar.filter(Boolean).join(' ')
}
