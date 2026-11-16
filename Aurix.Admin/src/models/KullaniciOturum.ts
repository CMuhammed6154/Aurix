export type KullaniciOturum = {
  Token: string
  /** Düz refresh token (C-19) — yalnızca istemcide saklanır, DB'ye hash'lenerek yazılır. */
  RefreshToken?: string
  SonKullanma: string
  SistemYoneticisiId: number
  Email: string
  AdSoyad: string
}
