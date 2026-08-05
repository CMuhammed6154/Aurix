# Aurix Şifre Güvenliği

## Algoritma

- **Yeni hash:** PBKDF2-SHA256, 100.000 iterasyon, 16 bayt salt, 32 bayt çıktı
- **Saklama formatı:** `PBKDF2$v1${iterasyon}${saltBase64}${hashBase64}` tek `SifreHash` kolonunda
- **Eski hash:** Tuzsuz SHA256 hex (64 karakter) — yalnızca doğrulama; yeni yazılmaz

Ayrı `SifreSalt` kolonu **gerekmez** (salt hash string içinde).

## Geçiş (lazy rehash)

1. Kullanıcı doğru şifre ile giriş yapar  
2. Kayıt eski SHA256 ise doğrulanır  
3. Aynı istekte PBKDF2 hash üretilip `SifreHash` güncellenir  
4. Sonraki girişler yalnızca PBKDF2 kullanır  

Mevcut kullanıcılar kilitlenmez; zorunlu reset yok.

## Politika (yeni / değiştirilen şifreler)

- En az 8 karakter  
- En az bir büyük harf  
- En az bir küçük harf  
- En az bir rakam  

Login hata mesajı (kullanıcı/şifre ayrımı yok): **E-posta veya şifre hatalı.**

Kod: `Aurix.Api/Helpers/SifreYardimcisi.cs`
