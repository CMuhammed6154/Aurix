import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

/**
 * Oturum açmış kullanıcının anlık (DB'den hesaplanan) gerçek yetki kodlarını döner.
 * Giriş/refresh akışındaki yetkilerle aynı kaynağı kullanır — frontend bunu çağırarak
 * yeniden giriş yapmadan güncel yetki durumuna geçebilir.
 */
export async function kullaniciYetkileriniGetir(): Promise<string[]> {
  const yanit = await apiIstek('/api/yetki')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Yetki bilgisi alınamadı.'))
  }
  return apiGovdeOku<string[]>(yanit)
}
