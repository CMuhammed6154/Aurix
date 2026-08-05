import type { FirmaOturum } from '../models/FirmaOturum'
import { login } from './AuthService'

/** Geriye dönük uyumluluk: AuthService.login kullanır. */
export async function firmaGirisYap(
  email: string,
  sifre: string,
  altAlanAdi: string,
): Promise<FirmaOturum> {
  return login(email, sifre, altAlanAdi)
}
