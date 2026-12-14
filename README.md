# Kütüphane Otomasyonu

**Kütüphane Otomasyonu**, üniversite kütüphanesi süreçlerini (katalog arama, ödünç/iade, süre uzatma, rezervasyon sırası, gecikme/hasar cezaları, arşiv, elektronik kaynaklar, talep & satın alma ve bildirim kuyruğu) uçtan uca yöneten **.NET Framework 4.7.2 (WinForms)** ve **Microsoft SQL Server** tabanlı masaüstü uygulamasıdır.

---

## Öne Çıkan Özellikler

- **Rol Bazlı Portallar (`RoleId` 1–8) & Misafir Erişimi:**
  - **Yönetici (`1`):** Tüm 8 operasyonel/yönetim modülü + `Hesabım` (9 sekme).
  - **Referans / Banko (`2`):** Ödünç verme, iade, geri çağırma, ceza tahsilatı, rezervasyon onaylama/teslim/iptal, hasar çözümü ve üye kaynak talebi yönetimi (3 sekme).
  - **Katalogcu (`3`):** Fiziksel kaynak, kategori ve barkod/raf bazlı kopya yönetimi (2 sekme).
  - **Arşivci (`4`):** Kurumsal arşiv belgeleri, koleksiyon ve erişim koşulları (2 sekme).
  - **Elektronik Kaynaklar (`5`):** E-kitap, e-dergi, veritabanı, erişim URL ve lisans tarihleri (2 sekme).
  - **Satın Alma (`6`):** Üye taleplerini arama/filtreleme, onaylama/reddetme/tamamlama/silme ve tedarikçi sipariş takibi (2 sekme).
  - **Üyeler (`7` Öğrenci, `8` Akademisyen):** Katalog arama, aktif/geçmiş ödünçler & süre uzatma, rezervasyonlar, cezalar, okuma listeleri, zorunlu alanlı/silinebilir kaynak talepleri ve profil güncelleme (7 sekme).
  - **Misafir Modu:** Giriş yapmadan yalnızca katalog arama ve aktif e-kaynak erişimi.
- **Türkçe Karakter & Yazım Hatası Toleranslı Arama:**
  - Katalog ve personel arama ekranları Türkçe karakter katlama (`ç/ğ/ı/ö/ş/ü`) ve yazım hatası toleransı (`Damerau-Levenshtein`) içerir; örneğin `Suc` veya `Sue` aramaları `Suç ve Ceza` kaydını sonuçlarda gösterir.
- **Akıllı İş Kuralları (SQL Saklı Yordam & Görünümler):**
  - `Lisans`, `YuksekLisansDoktora`, `OgretimUyesi`, `OgretimUyesiYariZamanli`, `IdariPersonel` ve `ILL` profillerine göre otomatik limit ve süre hesabı.
  - Saat `16:00` sonrası `RezervMateryal` ödünçlerinde ertesi gün `09:30` teslim kuralı.
  - Geciken yayınlar için kademeli ceza hesabı (`vw_LoansCalculation`: `Kitap` 1–10 gün `1 TL/gün`, 11–20 gün `2 TL/gün`, 21+ gün `3 TL/gün`; `Multimedya` `2 TL/gün`; `RezervMateryal` `1 TL/saat`).
  - İade sırasında bekleyen en eski rezervasyonun (`FIFO`) otomatik **`Hazir`** duruma geçirilmesi ve `MailQueue` bildirimi.
- **Güvenlik ve Onay Mekanizması:**
  - Giriş ekranında bireysel hesap oluşturma bağlantısı güvenlik amacıyla kapalıdır (`Visible = false`); yeni kullanıcılar **Yönetici** tarafından oluşturulur.
  - Yönetici dışındaki hesaplar (`RoleId` `2`–`8`) kendi e-posta adresini değiştiremez; yalnızca şifre ve telefon güncelleyebilir.
  - Ödünç/iade, silme, iptal, şifre sıfırlama, sipariş, kural güncelleme ve oturum çıkışı gibi tüm önemli işlemler, giriş/seçim doğrulamasından sonra **Hayır** varsayılanlı Türkçe onay penceresi (`Onay` / `Dikkat`) açar.
  - E-posta bildirimleri harici SMTP sunucusu gerektirmeden `dbo.MailQueue` tablosunda tutulur; *Şifremi Unuttum* ekranı 5 dakikalık doğrulama kodunu demo bildirimi olarak ekranda gösterir.

---

## Gereksinimler ve Uyumlu Sürümler

| Bileşen | Uyumlu Sürüm Aralığı | Geliştirme / Test Ortamı | Notlar |
|---|---|---|---|
| **İşletim Sistemi** | Windows 10 (64-bit) / Windows 11 | Windows 10 / 11 | WinForms masaüstü uygulamasıdır. |
| **Visual Studio** | **VS 2022 (`17.13+`, önerilen `17.14+`)** veya **VS 2026 (`18.x`)** | **VS Community 2026 (`18.12.2`)** | Çözüm dosyası `.slnx` biçimindedir; daha eski sürümler açamaz. |
| **.NET Bileşeni** | `.NET masaüstü geliştirme` + `.NET Framework 4.7.2` | `.NET Framework 4.7.2` | Harici NuGet paketi gerekmez. |
| **SQL Server Express** | **2019 (`15.x`)**, **2022 (`16.x`)** veya **2025 (`17.x`)** | **SQL Server 2025 Express** | Varsayılan örnek adı: `.\SQLEXPRESS`. |
| **SSMS** | **19.x**, **20.x**, **21.x** veya **22.x** | **SSMS 22 (`22.13.0`)** | SSMS 20/21/22 bağlantısında **Trust server certificate** işaretlenmelidir. |

---

## Hızlı Kurulum

Ayrıntılı görsel anlatım ve sorun giderme için **[Kurulum Rehberi (PDF)](./docs/Setup_Guide.pdf)** belgesine bakabilirsiniz.

1. **Projeyi indirin:**
   ```powershell
   git clone https://github.com/merve-1907/library.git
   cd library
   ```
2. **SSMS ile yerel SQL Server'a bağlanın:**
   - **Server name:** `.\SQLEXPRESS`
   - **Authentication:** `Windows Authentication`
   - **SSMS 20/21/22 notu:** **Trust server certificate** kutucuğunu işaretleyin.
3. **Veritabanını ve örnek verileri kurun:**
   - Önce [`database/01_schema.sql`](./database/01_schema.sql) dosyasını açıp **Execute (`F5`)** ile çalıştırın (`KutuphaneOtomasyonu_Yeni`, 19 tablo, 2 görünüm, 8 saklı yordam).
   - Ardından [`database/02_seed.sql`](./database/02_seed.sql) dosyasını çalıştırın (roller, üyelik kuralları, 9 test kullanıcısı, 19 kaynak ve örnek hareket kayıtları).
4. **Bağlantı dizesini kontrol edin:**
   - Farklı bir SQL Server örnek adı kullanıyorsanız [`App.config`](./App.config) içindeki `Data Source=.\SQLEXPRESS` değerini güncelleyin.
5. **Derleyin ve çalıştırın:**
   - `LibraryOtomation.slnx` dosyasını Visual Studio'da açın, **Build → Build Solution (`Ctrl+Shift+B`)** yapın ve **`F5`** ile başlatın.

### Test İçin Veritabanını Sıfırlama

Temiz test başlangıcı yapmak için [`database/99_reset_DANGER.sql`](./database/99_reset_DANGER.sql) dosyasındaki güvenlik kilidini (`DECLARE @ConfirmReset NVARCHAR(10) = N'NO';`) geçici olarak `N'RESET'` yapıp SSMS'te çalıştırabilir, ardından sırayla `01_schema.sql` ve `02_seed.sql` betiklerini yeniden yükleyebilirsiniz. *(İşlem sonrasında güvenlik kilidini tekrar `N'NO'` yapmayı unutmayın.)*

---

## Hazır Test Hesapları

| Rol (`RoleId`) | E-posta | Şifre | Açılan Alan |
|---|---|---|---|
| **Yonetici (`1`)** | `admin@isikun.edu.tr` | `123456` | Personel/Yönetim Portalı (9 sekme; ilk girişte *Hesabım* açılır) |
| **Referans (`2`)** | `referans@isikun.edu.tr` | `Test1234!` | Banko, Ceza/Rezervasyon/Hasar, Hesabım (3 sekme) |
| **Katalogcu (`3`)** | `katalog@isikun.edu.tr` | `Test1234!` | Fiziksel Katalog, Hesabım (2 sekme) |
| **Arsivci (`4`)** | `arsiv@isikun.edu.tr` | `Test1234!` | Arşiv Yönetimi, Hesabım (2 sekme) |
| **ElektronikKaynaklar (`5`)** | `ekaynak@isikun.edu.tr` | `Test1234!` | Elektronik Kaynaklar, Hesabım (2 sekme) |
| **SatinAlma (`6`)** | `satinalma@isikun.edu.tr` | `Test1234!` | Talep & Satın Alma, Hesabım (2 sekme) |
| **Ogrenci (`7` — Lisans)** | `ayse.yilmaz@isik.edu.tr` | `Test1234!` | Üye Portalı (aktif/gecikmiş ödünç, ceza, rezervasyon ve liste verili) |
| **Ogrenci (`7` — YL/Dr)** | `mehmet.demir@isik.edu.tr` | `Test1234!` | Üye Portalı (uzatma limiti dolmuş ödünç ve hasar cezası örneği) |
| **Akademisyen (`8`)** | `prof.kaya@isikun.edu.tr` | `Test1234!` | Üye Portalı (60 günlük akademisyen kuralı örneği) |

---

## Proje Yapısı ve Belgeler

```text
library/
├── database/
│   ├── 01_schema.sql          # Taşınabilir veritabanı şeması (SQL Express 2019–2025)
│   ├── 02_seed.sql            # Bağımsız sistem ve test verisi tohum betiği
│   └── 99_reset_DANGER.sql    # Güvenlik kilitli veritabanı sıfırlama betiği
├── docs/
│   ├── Setup_Guide.pdf        # Sıfırdan kurulum ve sorun giderme rehberi (PDF)
│   └── Testing_Checklist.md   # Tüm ekran ve iş kuralları için QA test listesi
├── Staff/                     # 9 modüler personel/yönetici ekran bileşeni
├── DatabaseFunctions*.cs      # Tüm parametreli SQL sorgu ve saklı yordam çağrıları
├── UiTheme.cs                 # Warm Library Wood & Parchment tasarım sistemi ve onay pencereleri
├── AGENTS.md                  # UI, Designer ve kodlama standardı
├── App.config                 # Veritabanı bağlantı ayarı (LibraryDb)
└── LibraryOtomation.slnx      # Visual Studio 2022 17.13+ / 2026 çözüm dosyası
```

- **Kurulum Kılavuzu:** [`docs/Setup_Guide.pdf`](./docs/Setup_Guide.pdf)
- **Kapsamlı Test Listesi:** [`docs/Testing_Checklist.md`](./docs/Testing_Checklist.md)
- **Tasarım ve Kodlama Standardı:** [`AGENTS.md`](./AGENTS.md)
