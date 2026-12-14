# Kütüphane Otomasyonu — Kapsamlı Test Kontrol Listesi (QA Planı)

Bu belge, projeyi temiz kurduktan sonra ([Setup_Guide.pdf](./Setup_Guide.pdf)) uygulamadaki tüm ekranları, roller arası yetkilendirmeyi, veritabanı kısıtlarını, iş kurallarını ve onay pencerelerini uçtan uca test etmek için hazırlanmıştır.

> **Önerilen Başlangıç:** Testlere temiz veriyle başlamak için önce `database/01_schema.sql` ve `database/02_seed.sql` betiklerini çalıştırın (veya var olan test veritabanını temizlemek için [99_reset_DANGER.sql](../database/99_reset_DANGER.sql) betiğini kullanın).

---

## 0. Hazır Test Hesapları Referansı

| Rol (`RoleId`) | E-posta | Şifre | Beklenen Açılış Ekranı |
|---|---|---|---|
| `Yonetici` (`1`) | `admin@isikun.edu.tr` | `123456` | `staffMainForm` → **Hesabım** (`MustChangePassword = 1` uyarısı ile) — 9 sekme |
| `Referans` (`2`) | `referans@isikun.edu.tr` | `Test1234!` | `staffMainForm` → **Banko (Ödünç / İade)** — 3 sekme |
| `Katalogcu` (`3`) | `katalog@isikun.edu.tr` | `Test1234!` | `staffMainForm` → **Fiziksel Katalog** — 2 sekme |
| `Arsivci` (`4`) | `arsiv@isikun.edu.tr` | `Test1234!` | `staffMainForm` → **Arşiv Yönetimi** — 2 sekme |
| `ElektronikKaynaklar` (`5`) | `ekaynak@isikun.edu.tr` | `Test1234!` | `staffMainForm` → **Elektronik Kaynaklar** — 2 sekme |
| `SatinAlma` (`6`) | `satinalma@isikun.edu.tr` | `Test1234!` | `staffMainForm` → **Talep & Satın Alma** — 2 sekme |
| `Ogrenci` (`7`) | `ayse.yilmaz@isik.edu.tr` | `Test1234!` | `userMainForm` → **Katalog Arama** — 7 sekme |
| `Ogrenci` (`7`) | `mehmet.demir@isik.edu.tr` | `Test1234!` | `userMainForm` → **Katalog Arama** — 7 sekme |
| `Akademisyen` (`8`) | `prof.kaya@isikun.edu.tr` | `Test1234!` | `userMainForm` → **Katalog Arama** — 7 sekme |

---

## 1. Veritabanı Kurulumu, Tekrarlanabilirlik ve Sıfırlama Testleri

- [ ] **1.1 İlk Kurulum:** `database/01_schema.sql` SSMS üzerinden hatasız çalışır (`KutuphaneOtomasyonu_Yeni`, 19 tablo, 2 görünüm, 8 saklı yordam oluşur).
- [ ] **1.2 Tohumlama:** `database/02_seed.sql` hatasız çalışır (`Roles=8`, `MemberRules=6`, `EmailDomainRules=2`, `Users=9`, `Categories=7`, `Resources=19`, `PhysicalCopies=15`, `ElectronicResources=6`, `ArchiveItems=2`).
- [ ] **1.3 Idempotency (Tekrar Çalıştırma):** `01_schema.sql` ve `02_seed.sql` art arda ikinci kez çalıştırıldığında hata vermez ve kayıt sayılarını ikiye katlamaz.
- [ ] **1.4 Sıfırlama Güvenlik Kilidi:** `database/99_reset_DANGER.sql` varsayılan `@ConfirmReset = N'NO'` haliyle çalıştırıldığında `ISLEM DURDURULDU` hatası verir ve veritabanını **silmez**.
- [ ] **1.5 Kontrollü Sıfırlama & Yeniden Kurulum:** `@ConfirmReset = N'RESET'` yapıldığında (uygulama açıkken bile `SINGLE_USER WITH ROLLBACK IMMEDIATE` ile) veritabanını temiz siler; ardından `01_schema.sql` + `02_seed.sql` yeniden sıfırdan kurulur.

---

## 2. Kimlik Doğrulama, Kayıt ve Şifre Sıfırlama (`SignInForm`, `RegisterForm`, `ForgotPasswordForm`)

### 2.1 Giriş (`Form1.cs` — `SignInForm`)
- [ ] **Boş / Geçersiz Giriş:** Geçersiz e-posta formatı (`abc`) veya boş şifrede Türkçe uyarı çıkar; veritabanına gitmeden durur.
- [ ] **Hatalı Şifre:** `ayse.yilmaz@isik.edu.tr` + yanlış şifrede *"E-posta veya şifre hatalı."* uyarısı çıkar.
- [ ] **Pasif Hesap Engeli:** `Yonetici` panelinden pasife alınan (`IsActive = 0`) kullanıcı giriş yapamaz.
- [ ] **Şifre Görünürlüğü:** `Şifreyi Göster` onay kutusu maskeyi açıp kapatır.
- [ ] **İlk Giriş Zorunlu Şifre Uyarısı:** `admin@isikun.edu.tr` (`123456`) ile girişte *"Güvenliğiniz için lütfen şifrenizi değiştiriniz."* uyarısı görünür ve `staffMainForm` doğrudan **Hesabım** sekmesinde açılır.

### 2.2 Hesap Oluşturma Durumu (`SignInForm` / `Yonetici`)
- [ ] **Giriş Ekranında Kayıt Bağlantısı Kapalı (`8324f0e`):** `SignInForm` üzerinde *Hesabınız yok mu? Kayıt Ol* bağlantısının görünmediğini/pasif olduğunu (`Visible = false`, `Enabled = false`) doğrulayın.
- [ ] **Yönetici Tarafından Hesap Açma:** Yeni üye veya personel hesapları `admin@isikun.edu.tr` ile **Kullanıcılar & Kurallar → Yeni Kullanıcı Oluştur** üzerinden açılır (bkz. Bölüm 4.8). *(Not: `RegisterForm` ve `sp_RegisterMember` kod tabanında korunmaktadır, ancak giriş ekranından erişime kapalıdır.)*

### 2.3 Şifremi Unuttum (`ForgotPasswordForm`)
- [ ] **Kod Gönder (`Kod Gönder`):** Geçersiz/kayıtsız e-posta reddedilir; kayıtlı hesapta onay sormadan 6 haneli demo kodu `lblCodeNotice` alanında gösterilir, `PasswordResetCodes` ve `MailQueue` (`SifreSifirlama`) tablolarına yazılır.
- [ ] **Hatalı Kod:** Yanlış doğrulama koduyla `Şifreyi Sıfırla` reddedilir.
- [ ] **Onay Penceresi (`ConfirmAction`):** Doğru kod + geçerli yeni şifre girilip `Şifreyi Sıfırla` tıklandığında **"Şifre Sıfırlama Onayı"** penceresi **Hayır** odaklı açılır; `Hayır` işlemi iptal eder, `Evet` şifreyi günceller ve yeni şifreyle giriş yapılabilir.

### 2.4 Misafir Modu (`Misafir Olarak Giriş Yap`)
- [ ] **Kısıtlı Görünüm:** Misafir olarak girildiğinde yan menüde sadece **Katalog Arama** görünür; `Rezervasyon Yap`, hızlı okuma listesi alanı ve diğer 6 sekme gizlidir.
- [ ] **Misafir Çıkışı:** Sol alttaki `Giriş Ekranına Dön` tıklandığında onay penceresi **açılmadan** doğrudan giriş formuna döner.

---

## 3. Üye Portalı (`userMainForm` — `ayse.yilmaz@isik.edu.tr`)

### 3.1 Katalog Arama
- [ ] **Arama ve Filtre:** Kelime (`Ara` veya `Enter`), Kategori (`Tüm Kategoriler` / alt kategori) ve Tür (`Fiziksel`, `Elektronik`, `Arsiv`) filtreleri ile `Temizle` doğru çalışır.
- [ ] **Türkçe Karakter & Yazım Hatası Toleranslı Arama:** `Suc`, `Sue`, `suç ve ceza`, `dosyevski` veya `algritma` gibi eksik/hatalı aramalarda beklenen kayıtlar (`Suç ve Ceza`, `Algoritmalara Giriş`) listelenir; Türkçe karakterler (`ç, ğ, ı, ö, ş, ü`) esnek eşleştirilir.
- [ ] **Durum Renklendirme:** `CopyStatus` sütununda `Rafta` yeşil, `Rezerve` kehribar, `Oduncte` / `Hasarli` kırmızı renkte görünür.
- [ ] **Elektronik Kaynak Aç (`E-Kaynağı Aç`):** `IEEE Xplore Digital Library` seçildiğinde tarayıcıda URL açılır; `Eski Dönem Ekonomi E-Dergisi (Süresi Dolmuş)` (`ElectronicIsActive = 0`) seçildiğinde *"lisansı aktif değil veya süresi dolmuş"* uyarısı verir.
- [ ] **Rezervasyon Kuralları (`Rezervasyon Yap`):**
  - Ödünç verilemez (`Referans` / `CiltliDergi` / `DevletDokumani`, örn. `Mühendislik Terimleri Ansiklopedisi`) kaynakta buton pasiftir.
  - Kullanıcının zaten üzerinde ödünç olan kaynakta (`Clean Code`) rezervasyon engellenir.
  - Zaten `Beklemede` / `Hazir` rezervasyonu olan kaynakta (`Suç ve Ceza`) ikinci rezervasyon engellenir.
  - Başka uygun fiziksel kaynakta (`Derin Öğrenme Temelleri`) `Rezervasyon Yap` yeni `Beklemede` rezervasyonu oluşturur.
- [ ] **Listeye Ekle (`Listeye Ekle`):** Seçili kaynağı açılır listeden seçilen okuma listesine ekler; aynı listeye ikinci kez eklenirse mükerrer uyarısı verir (`UQ_List_Resource`).

### 3.2 Ödünç İşlemlerim
- [ ] **Kural Özeti & Liste:** Üst barda üyenin kural özeti (`Lisans: 10 kitap / 30 gün`), alt tabloda `BRK-10003` (25 gün kalmış), `BRK-30002` (2 gün kalmış), `BRK-10001` (4 gün gecikmiş + canlı ceza) ve geçmiş iadeler görünür.
- [ ] **Başarılı Süre Uzatma (`Seçili Ödüncün Süresini Uzat`):** `BRK-10003` (`Clean Code`) seçildiğinde `ConfirmAction` açılır; `Hayır` uzatmaz, `Evet` teslim tarihini +30 gün uzatır ve `RenewalCount = 1` olur.
- [ ] **Uzatma Engelleri:**
  - Gecikmiş kayıtta (`BRK-10001`) süre uzatma *"Suresi gecmis yayin uzatilamaz"* ile reddedilir.
  - Uzatma limiti dolmuş kayıtta (`mehmet.demir@isik.edu.tr` → `RenewalCount = 1`) uzatma reddedilir.
  - Başka okuyucunun `Beklemede`/`Hazir` rezervasyonu bulunan kayıtta (`prof.kaya` → `Suç ve Ceza`) uzatma reddedilir.

### 3.3 Rezervasyonlarım
- [ ] **İptal Onayı (`Seçili Rezervasyonu İptal Et`):** Seçili satır yokken uyarı çıkar; satır seçiliyse `ConfirmDanger` açılır (`Hayır` odaklı).
- [ ] **Hazır Kopyanın Serbest Kalması:** Ayşe'nin `Hazir` durumundaki `BRK-10006` (`Algoritmalara Giriş`) rezervasyonu iptal edildiğinde kopya durumu yeniden `Rafta` (veya sıradaki bekleyen üyeye `Rezerve`) olur.

### 3.4 Cezalarım
- [ ] **Özet Toplam:** Ayşe'de `3,00 TL` ödenmemiş ceza `MahoganyRed` renkte, toplam/geçmiş satırlarıyla birlikte doğru görünür; tüm cezaları ödenmiş kullanıcıda `0,00 TL` yeşil görünür.

### 3.5 Okuma Listelerim
- [ ] **Liste Oluştur / Kaynak Çıkar / Sil:** Yeni liste oluşturma çalışır; `Seçili Kaynağı Listeden Çıkar` ve `Listeyi Sil` işlemlerinde `ConfirmDanger` çıkar ve `Hayır` iptal eder. `Listeyi Sil` liste içi kayıtlarla (`ON DELETE CASCADE`) sorunsuz silinir.

### 3.6 Kaynak Talebi
- [ ] **Zorunlu Alan Doğrulaması (`Talep Gönder`):** `Kaynak Adı`, `Yazar`, `Yayınevi`, `ISBN / ISSN` ve `Talep Gerekçesi / Açıklama` alanlarından herhangi biri boş bırakıldığında ilk eksik alana odaklanarak Türkçe uyarı verir.
- [ ] **Başarılı Talep Oluşturma:** Tüm alanlar doldurulup gönderildiğinde alttaki tabloda `Beklemede` durumuyla görünür.
- [ ] **Talep Silme (`Seçili Talebi Sil`):**
  - Satır seçili değilse uyarı çıkar (onay sorulmaz).
  - Durumu `Beklemede` olmayan (ör. `Onaylandi`, `Satinalmada`) talep seçildiğinde *"Yalnızca 'Beklemede' durumundaki kaynak talepleri silinebilir."* uyarısı ile engellenir.
  - `Beklemede` durumundaki kendi talebi seçiliyse `ConfirmDanger` açılır (`Hayır` odaklı); onaylanınca kayıt tablodan silinir.

### 3.7 Hesabım & Çıkış Onayı
- [ ] **E-posta Değiştirme Kısıtı:** Üye `Hesabım` ekranında **Yeni E-posta** alanı görünmez (yalnızca telefon ve şifre güncellenebilir; yönetici olmayan hesaplar e-posta değiştiremez).
- [ ] **Doğrulama:** Mevcut şifre boşsa veya yanlışsa güncelleme reddedilir; yeni şifreler uyuşmuyorsa veya şifre politikasına uymuyorsa uyarı verir.
- [ ] **Güncelleme Onayı (`Bilgileri Güncelle`):** `ConfirmAction` açılır; onaylandıktan sonra yeni şifreyle çıkış yapıp tekrar giriş yapılabilir.
- [ ] **Üye Çıkış Onayı (`Çıkış Yap`):** `ConfirmAction` penceresi açılır; `Hayır` oturumu açık tutar, `Evet` giriş ekranına döndürür.

---

## 4. Personel & Yönetici Portalı (`staffMainForm`)

### 4.1 Rol Görünürlük Matrisi
Her personelle giriş yaparak **yalnızca** kendi yetkili sekmelerinin göründüğünü doğrulayın (`Test1234!`, admin `123456`):

| Hesap | Beklenen Sekme Sayısı | Görünmesi Gereken Sekmeler |
|---|---|---|
| `admin@isikun.edu.tr` | **9** | Tüm 8 operasyonel/admin sekmesi + `Hesabım` |
| `referans@isikun.edu.tr` | **3** | `Banko (Ödünç / İade)`, `Ceza, Rezervasyon & Hasar`, `Hesabım` |
| `katalog@isikun.edu.tr` | **2** | `Fiziksel Katalog`, `Hesabım` |
| `arsiv@isikun.edu.tr` | **2** | `Arşiv Yönetimi`, `Hesabım` |
| `ekaynak@isikun.edu.tr` | **2** | `Elektronik Kaynaklar`, `Hesabım` |
| `satinalma@isikun.edu.tr` | **2** | `Talep & Satın Alma`, `Hesabım` |

### 4.2 Banko (`StaffDeskControl` — `referans` / `admin`)
- [ ] **Üye Arama & Filtre:** Üye arama (`Bul`) ve aktif ödünç filtresi / `Sadece Gecikenler` filtresi doğru çalışır; geciken gün sayısı kırmızı (`MahoganyRed`) görünür.
- [ ] **Ödünç Verme (`Ödünç Ver`):**
  - Barkod veya üye boşken doğrulama uyarısı `ConfirmAction`'dan önce gelir.
  - Rafta kopya (`BRK-10002`) + üye (`Ayşe Yılmaz`) seçilince `ConfirmAction` barkod ve üye adını gösterir; onaylanınca kopya `Oduncte` olur.
  - Başkasına `Hazir` rezerve edilmiş kopya (`BRK-10006` başka üyeye verilmek istendiğinde) `50003` hatası ile engellenir; doğru rezerve sahibi (`Ayşe Yılmaz`) için verildiğinde rezervasyon `Tamamlandi` olur.
  - Saat `16:00` sonrası `RezervMateryal` (`BRK-20001`) ödünç verildiğinde son teslim tarihi ertesi gün `09:30` olarak hesaplanır.
- [ ] **Normal & Gecikmeli İade (`Seçili Ödüncü İade Al`):**
  - Hasarsız iadede `ConfirmAction` açılır.
  - Gecikmiş kayıtta (`BRK-10001`, 4 gün gecikme) iade alındığında `Fines` tablosuna `4,00 TL` ödenmemiş ceza ve `MailQueue` tablosuna `Ceza` kaydı otomatik eklenir.
  - Bekleyen rezervasyonu olan bir kitabın kopyası (`BRK-10007` üzerinde `Beklemede` rezervasyon varsa veya eklendiyse) iade edildiğinde sıradaki ilk rezervasyon otomatik `Hazir` (`ReadyUntil = +2 gün`), kopya `Rezerve` olur ve `MailQueue`'ya `Rezervasyon` bildirimi eklenir.
- [ ] **Hasarlı İade (`Hasarlı` onay kutusu + `Seçili Ödüncü İade Al`):**
  - `ConfirmDanger` uyarısı (*"DİKKAT: Hasarlı iade olarak işaretlenecektir"*) açılır.
  - Onaylanınca kopya `Hasarli` olur ve `DamagedItemReports` altında çözülmemiş kayıt oluşur.
- [ ] **Geri Çağır (`Geri Çağır (Bildirim Gönder)`):** `ConfirmDanger` açılır; onaylanınca `IsRecalled = 1` olur ve `MailQueue`'ya `Hatirlatma` e-postası eklenir.

### 4.3 Ceza, Rezervasyon & Hasar (`StaffDeskSupportControl` — `referans` / `admin`)
- [ ] **Ceza Tahsilatı:** Ödenmemiş bir ceza seçilip `Seçili Cezayı Ödendi İşaretle` tıklandığında üye adı ve tutarı içeren `ConfirmAction` açılır; onaylanınca `IsPaid = 1` ve `PaidAt` dolar.
- [ ] **Rezervasyon Onaylama (`Onayla / Kopya Ayır`):**
  - `Beklemede` olmayan satırda işlem engellenir.
  - Rafta uygun kopyası bulunan `Beklemede` satırda (`Mehmet Demir` → `Veritabanı Sistemleri Tasarımı`) `ConfirmAction` sonrası `BRK-10002` kopyası `Rezerve`, rezervasyon `Hazir` olur (`ReadyUntil = +2 gün`) ve `MailQueue`'ya bildirim eklenir.
  - Tüm kopyaları ödünçte olan kaynakta (`Suç ve Ceza`) rafta boş kopya olmadığı uyarısı gösterilir.
- [ ] **Hazır Rezervasyonu Teslim Etme (`Ödünç Teslim Et`):** `Hazir` durumundaki kayıt (`Ayşe Yılmaz` → `BRK-10006`) seçilip `ConfirmAction` onaylandığında yayın ödünç verilir ve rezervasyon `Tamamlandi` olur.
- [ ] **Rezervasyon İptali (`Rezervasyonu İptal Et`):** `Beklemede` veya `Hazir` kayıt seçildiğinde `ConfirmDanger` açılır; onaylanınca rezervasyon `Iptal` olur ve ayrılmış kopya varsa `Rafta` (veya sıradaki bekleyene) geçirilir.
- [ ] **Süresi Dolan Hazır Rezervasyonlar:** `Süresi Dolan Hazır Rezervasyonları Kapat` `ConfirmDanger` ile onay ister; `ReadyUntil < SYSDATETIME()` olan `Hazir` kayıtları `SuresiDoldu` durumuna geçirir ve kopyayı sıradaki bekleyene devreder veya `Rafta` yapar.
- [ ] **Hasar Çözümleme (`Hasar Kaydını Çözümle`):** Hedef durum `Rafta` / `Onarimda` iken `ConfirmAction`, `Kayip` seçiliyken `ConfirmDanger` açılır; onaylanınca rapor `IsResolved = 1` ve kopya yeni durumuna geçer.
- [ ] **Kaynak Talepleri (`Kaynak Talepleri` alt sekmesi):** Durum filtresi ve Türkçe yazım toleranslı arama (`Ara`/`Temizle`) çalışır; `Onayla` (`ConfirmAction`), `Reddet` (`ConfirmDanger`), `Tamamlandı İşaretle` (`ConfirmAction`), `Beklemeye Al` (`ConfirmAction`) ve `Talebi Sil` (`ConfirmDanger`) işlemleri doğrudan çalışır, aktif satın alma siparişi varken `Reddet`/`Beklemeye Al`/`Talebi Sil` engellenir ve `MailQueue` (`Bilgi`) bildirimi eklenir.

### 4.4 Fiziksel Katalog (`StaffCatalogControl` — `katalog` / `admin`)
- [ ] **Kategori Ekleme (`Kategori Ekle`):** Yeni kategori eklenip açılır listeye yansır.
- [ ] **Kaynak CRUD:** `Yeni Kaynak Ekle` yeni kaynak oluşturur; `Seçiliyi Güncelle` (`ConfirmAction`) ve `Seçiliyi Sil` (`ConfirmDanger`) seçili kaynak adını gösterir; bağlı kopyası olan kaynak silinmeye çalışılırsa dostça FK hatası verilir.
- [ ] **Kopya CRUD:** `Kopya Ekle`, `Kopya Güncelle` (`ConfirmAction`) ve `Kopya Sil` (`ConfirmDanger`) barkod bazlı çalışır; mükerrer barkodda dostça SQL tekillik hatası gösterilir.

### 4.5 Arşiv Yönetimi (`StaffArchiveControl` — `arsiv` / `admin`)
- [ ] **Arama & CRUD:** `Arşivde Ara`, `Yeni Ekle`, `Güncelle` (`ConfirmAction`), `Sil` (`ConfirmDanger`) çalışır; mükerrer `ArchiveCode` (`ARS-1996-001`) engellenir ve arama hem üye kataloğuna hem arşiv listesine yansır.

### 4.6 Elektronik Kaynaklar (`StaffElectronicControl` — `ekaynak` / `admin`)
- [ ] **Lisans Tarih Kısıtı:** Bitiş tarihi başlangıçtan küçük seçildiğinde `CK_ElectronicResources_Dates` hatası dostça yakalanır.
- [ ] **CRUD & Onaylar:** `Yeni Ekle`, `Güncelle` (`ConfirmAction`), `Sil` (`ConfirmDanger`) çalışır; `Aktif` kutusu kapatılan e-kaynak üye tarafında açılamaz.

### 4.7 Talep & Satın Alma (`StaffPurchasingControl` — `satinalma` / `admin`)
- [ ] **Talep Filtre, Arama & Sütunlar:** Durum filtresi ve arama (`Ara`/`Temizle`) çalışır; tabloda `ISBN / ISSN` ve `Gerekçe` sütunları görünür.
- [ ] **Talep İşlemleri (`Onayla` / `Reddet` / `Tamamlandı İşaretle` / `Beklemeye Al` / `Talebi Sil`):**
  - Aynı duruma tekrar geçiş yapılmaya çalışıldığında onay açılmadan bilgi mesajı verir.
  - `Onayla` (`Onaylandi`), `Reddet` (`Reddedildi`), `Tamamlandı İşaretle` (`Tamamlandi`) işlemleri `MailQueue` tablosuna `Bilgi` e-postası ekler.
  - Aktif `SiparisVerildi` siparişi bulunan talep `Reddedildi`/`Beklemede` yapılamaz ve bağlı siparişi olan talep silinemez.
- [ ] **Talepten Sipariş Oluşturma:** `Reddedildi` veya `Tamamlandi` talep seçiliyken `Sipariş Bilgisi Doldur` engellenir; uygun talepte form alanlarını doldurur ve `Yeni Sipariş Oluştur` (`ConfirmAction`, adet/toplam gösterir) siparişi oluşturup bağlı talebi `Satinalmada` yapar (`MailQueue` `Bilgi` bildirimi eklenir).
- [ ] **Teslim Alındı / İptal:** `Teslim Alındı İşaretle` (`ConfirmAction`) `DeliveredDate`'i yazar ve bağlı talebi `Tamamlandi` (+ `MailQueue` `Bilgi`) yapar; `Siparişi İptal Et` (`ConfirmDanger`) siparişi `Iptal` yapar ve başka aktif sipariş yoksa bağlı talebi yeniden `Onaylandi` durumuna alır.

### 4.8 Kullanıcılar & Kurallar (`StaffUsersRulesControl` — Yalnızca `admin`)
- [ ] **Yeni Kullanıcı Oluştur (`Yeni Kullanıcı Oluştur`):** Zorunlu alan/e-posta/şifre doğrulamalarından sonra `ConfirmAction` açılır; onaylanınca yeni kullanıcı oluşturulur.
- [ ] **Kullanıcı Güncelle (`Seçiliyi Güncelle`):** Rol, üyelik kuralı veya `Aktif` durumu değiştirildiğinde `ConfirmAction` onay ister.
- [ ] **Kullanıcı Şifre Sıfırla (`Seçili Kullanıcının Şifresini Sıfırla`):** Geçici şifre politikası kontrolünden sonra `ConfirmDanger` açılır; onaylanınca şifre sıfırlanır.
- [ ] **Üyelik Kuralları (`Üyelik Kuralları`):** Negatif/geçersiz işlem ücreti engellenir; `Seçili Kuralı Güncelle` `ConfirmAction` ile günceller.
- [ ] **E-posta Alan Adı Kuralları (`E-posta Alan Adları`):** `Yeni Alan Adı Ekle` ve `Seçiliyi Güncelle` (`ConfirmAction`) yeni kayıt eklenen domain için bireysel kayıt izinlerini kontrol eder.

### 4.9 Raporlar & Bildirimler (`StaffReportsControl` — Yalnızca `admin`)
- [ ] **KPI Kartları:** 6 özet kart (Toplam Kaynak, Rafta/Toplam Kopya, Aktif Ödünç, Gecikmiş Ödünç, Ödenmemiş Ceza Toplamı, Bekleyen Talep / Açık Hasar) canlı verilerle tutarlıdır.
- [ ] **Bildirim Kuyruğunu Çalıştır (`ConfirmAction`):** `sp_ProcessNotificationsAndLostItems` çalışır; teslimine `0`–`2` gün kalan ödünçler için (`BRK-30002`) `Hatirlatma`, gecikmişler için (`BRK-10001`, `BRK-10005`) `Ceza` kaydını `MailQueue` tablosuna ekler; aynı gün tekrar çalıştırıldığında mükerrer mail atmaz.
- [ ] **Gönderildi İşaretle (`ConfirmAction`):** Seçili bekleyen e-postayı `IsSent = 1` olarak işaretler.

### 4.10 Personel Hesabım & Çıkış (`StaffAccountControl`, `staffMainForm`)
- [ ] **Rol Bazlı E-posta Alanı Kontrolü:**
  - `admin@isikun.edu.tr` (`RoleId = 1`) ile girişte **Hesabım** kartında **Yeni E-posta** alanı görünür ve çalışır.
  - Yönetici dışındaki personel hesaplarında (`referans`, `katalog`, `arsiv`, `ekaynak`, `satinalma` — `RoleId` `2`–`6`) **Yeni E-posta** alanı gizlidir; yalnızca telefon ve şifre güncellenebilir.
- [ ] **Yönetici Şifre Değişimi:** `admin@isikun.edu.tr` ile şifre değiştirildiğinde (`ConfirmAction`) `MustChangePassword = 0` olur ve bir sonraki girişte şifre değiştirme uyarısı tekrar çıkmaz.
- [ ] **Personel Çıkış Onayı:** `Çıkış Yap` tıklandığında `ConfirmAction` açılır; `Hayır` pencereyi açık tutar, `Evet` giriş ekranına döndürür.

---

## 5. Genel Regresyon Kontrolleri (Onay & Doğrulama Sırası)

- [ ] **Varsayılan Buton (`Hayır`):** Tüm `Onay` / `Dikkat` pencerelerinde açılışta **Hayır** seçilidir; kullanıcı kazara `Enter` veya `Space` tuşuna basarsa işlem iptal edilir.
- [ ] **Önce Doğrulama Sonra Onay:** Satır seçili değilken veya form girişi hatalıyken önce uyarı mesajı çıkar; hiçbir zaman geçersiz girdi için *"Emin misiniz?"* penceresi açılmaz.
- [ ] **Türkçe Arayüz Bütünlüğü:** Tüm hata mesajları (SQL tekillik `2627`/`2601` ve FK `547` hataları dahil), butonlar, sütun başlıkları ve onay pencereleri Türkçe görünür.
