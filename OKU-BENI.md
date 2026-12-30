# Doğalgaz Takip - GitHub Pages (tarayıcı uygulaması)

Yönetici: Ali Kıyak

## Kurulum (bir kez, ~5 dk, ücretsiz)
1. github.com'da **New repository** > adı `dogalgaz` > **Public** > Create.
2. **uploading an existing file** bağlantısına tıkla, bu zip'in **içindekileri** (index.html, manifest.webmanifest, sw.js, icons klasörü, .github klasörü) sürükle > **Commit changes**.
   (.github klasörü görünmezse: Add file > Create new file > adına `.github/workflows/pages.yml` yaz, dosyanın içeriğini yapıştır.)
3. Repo > **Settings > Pages > Build and deployment > Source: GitHub Actions** seç.
4. **Actions** sekmesinde "Yayinla" yeşil olunca adres: `https://KULLANICI.github.io/dogalgaz/`
5. iPhone: bu adresi **Safari**'de aç > Paylaş > **Ana Ekrana Ekle**. Uygulamadaki "Ana ekran" düğmesi de aynısını anlatır.

## Güncelleme
index.html'i repoda yeni sürümle değiştirip Commit et; birkaç dakikada yayınlanır. Telefonda uygulamayı kapatıp aç.

## Önemli
- Kayıtlar bu cihazın tarayıcı depolamasında tutulur (Claude sayfasındaki hesap kaydı burada yok). Düzenli **yedek** al, sayfadaki yedekleme/içe aktarma bölümünü kullan.
- Fatura fotoğrafından otomatik okuma Claude'a bağlı olduğu için burada çalışmaz. QR okuma çalışır.
- Eski Claude sayfandaki kayıtları buraya taşımak için oradan yedek al, burada içe aktar.
