# Akilli Kampus Duyuru Sistemi - Yayinlama Rehberi

## GitHub'a Yukleme

1. GitHub'da yeni ve bos bir repository olusturun.
2. Repository adini `akilli-kampus-duyuru-sistemi` yapabilirsiniz.
3. README, `.gitignore` veya lisans eklemeyin.
4. GitHub'un gosterdigi repository adresini kullanarak proje klasorunde komutlari calistirin:

```powershell
git add .
git commit -m "Akilli kampus duyuru sistemini ekle"
git branch -M main
git remote add origin https://github.com/KULLANICI_ADINIZ/akilli-kampus-duyuru-sistemi.git
git push -u origin main
```

## Render Uzerinden Yayinlama

1. Render hesabina giris yapin.
2. Dashboard ekraninda `New +` secenegine tiklayin.
3. `Blueprint` secenegini acin.
4. GitHub hesabinizi baglayin.
5. `akilli-kampus-duyuru-sistemi` repository'sini secin.
6. Render, kok dizindeki `render.yaml` dosyasini otomatik okuyacaktir.
7. `Deploy Blueprint` butonuna tiklayin.
8. Ilk Docker build isleminin tamamlanmasini bekleyin.
9. Servis sayfasinda verilen `https://...onrender.com` adresini acin.

Ana sayfa:

```text
https://...onrender.com/
```

Yonetici ekrani:

```text
https://...onrender.com/admin.html
```

Swagger:

```text
https://...onrender.com/swagger
```
