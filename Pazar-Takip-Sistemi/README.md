# SDLC Pazar Depo ve Dağıtım Takip Sistemi

Depolardaki ürün stoklarını, depolardan mağazalara yapılan sevkiyatları ve kullanıcı işlemlerini tek bir masaüstü uygulamasından takip etmeyi sağlayan, **C# / Windows Forms** ile geliştirilmiş bir depo ve dağıtım yönetim sistemidir. Üniversite *Yazılım Mimarileri ve SDLC* dersi projesi olarak hazırlanmıştır. Uygulama katmanlı mimariyle yazılmıştır ve yerel bir **SQLite** veritabanı kullanır (ayrı bir veritabanı sunucusu gerekmez).

> Uygulama içindeki "Hakkında" penceresinde sürüm **v1.0.4** olarak görünür.

---

## Temel Özellikler

- **Rol tabanlı giriş:** Yönetici (Admin), Depo Sorumlusu ve Mağaza Yetkilisi rolleriyle kullanıcı adı / şifre / rol doğrulaması. Pasif hesaplar giriş yapamaz.
- **Ana Sayfa (Gösterge Paneli):** Depo doluluk oranı (%) ve en çok talep edilen 5 ürün için sütun grafikleri.
- **Ürün / Depo yönetimi (CRUD):** Ürün kaydı **ekleme, güncelleme, silme, listeleme ve arama** (ürün adı, şehir veya ID ile). Doğrulama kuralları (negatif stok/fiyat engeli, talep oranı 0–1 aralığı, geçerli depo kontrolü, tekrar eden ID kontrolü) iş mantığı katmanında uygulanır.
- **Veri raporlama:** Seçilen kaydın (PK: `UrunID`) tüm alanları hem aynı pencerede alt panelde hem de *Raporla* butonu / çift tıklama ile açılan ayrı detay penceresinde gösterilir.
- **Sevkiyat takibi:** Sevkiyat talebi oluşturma (Mağaza / Admin), sevkiyat oluşturma ve durum güncelleme (Depo / Admin), ürüne göre sevkiyat listeleme.
- **Kullanıcı yönetimi (yalnızca Admin):** Kullanıcı ekleme, şifre güncelleme, aktif/pasif yapma.
- **İşlem günlüğü / Audit Log (yalnızca Admin):** Giriş, ekleme, güncelleme, silme gibi işlemlerin kaydı ve listelenmesi.
- **Otomatik veritabanı kurulumu:** İlk çalıştırmada `Data/pazar_takip_init.sql` betiği ile tablolar ve örnek veriler oluşturulur (5 tablo: Kullanici, Depo, UrunDepoKayit, Sevkiyat, AuditLog).
- **Türkçe arayüz ve kültür ayarı** (`tr-TR`).

### Rol / yetki özeti

| İşlem | Admin | Depo Sorumlusu | Mağaza Yetkilisi |
|---|:---:|:---:|:---:|
| Ürün ekleme / güncelleme / silme | ✔ | ✔ | ✔ |
| Sevkiyat talep etme | ✔ | ✘ | ✔ |
| Sevkiyat oluşturma / durum güncelleme | ✔ | ✔ | ✘ |
| İşlem günlüğünü görüntüleme | ✔ | ✘ | ✘ |
| Kullanıcı yönetimi | ✔ | ✘ | ✘ |

---

## Kullanılan Teknolojiler ve Kütüphaneler

| Teknoloji | Açıklama |
|---|---|
| **C# 11** | Programlama dili |
| **.NET 6** (`net6.0-windows`) | Çalışma zamanı / SDK |
| **Windows Forms** | Masaüstü arayüzü |
| **SQLite** | Yerel ilişkisel veritabanı |
| [`System.Data.SQLite.Core`](https://www.nuget.org/packages/System.Data.SQLite.Core) 1.0.118 | SQLite veri erişimi (ADO.NET) |
| [`WinForms.DataVisualization`](https://www.nuget.org/packages/WinForms.DataVisualization) 1.10.0 | Gösterge panelindeki grafikler |

**Mimari:** Katmanlı yapı — `Presentation` (arayüz) → `Business` (iş kuralları) → `DataAccess` (SQL/repository) → `Entities` (veri modelleri).

---

## Yeni Klasör Yapısı

```
SDLC-Pazar-Takip-Sistemi/
├── README.md
├── .gitignore
├── docs/
│   └── ORIJINAL_README.txt            # Proje teslimindeki özgün açıklama notları
└── src/
    └── SDLC_Pazar_Takip_Sistemi/      # Proje kök klasörü (.csproj burada)
        ├── SDLC_Pazar_Takip_Sistemi.csproj
        ├── Program.cs                 # Uygulama giriş noktası
        ├── Assets/
        │   └── app.ico                # Uygulama simgesi
        ├── Data/
        │   ├── pazar_takip_init.sql   # Çalışma zamanında kullanılan kurulum + örnek veri betiği
        │   └── VeritabaniOlustur.sql  # Açıklamalı veritabanı oluşturma betiği (referans)
        ├── Business/                  # İş mantığı servisleri (Auth, Urun, Sevkiyat, Kullanici, Depo, AuditLog, Oturum)
        ├── DataAccess/                # Repository'ler, DatabaseHelper, bağlantı ayarları
        ├── Entities/                  # Varlık sınıfları (UrunDepoKayit, Depo, Sevkiyat, Kullanici, AuditLog, DashboardVeri)
        ├── Helpers/                   # Yardımcı sınıflar (KayitDetayYardimci)
        └── Presentation/              # Formlar (Login, Main, UrunYonetim, Rapor, About) ve UiTheme
```

> **Not:** `.csproj` dosyası `Data\**\*` ve `Assets\**\*` klasörlerini kendi konumuna göre derleme çıktısına kopyalar. Bu nedenle `Data/` ve `Assets/` klasörleri `.csproj` ile **aynı klasörde** kalmalıdır.

---

## Kurulum ve Çalıştırma Adımları

### Hızlı çalıştırma (derleme gerekmez)
1. GitHub sayfasındaki **Releases** bölümünden `SDLC_Pazar_Takip_Sistemi_Uygulama.zip` dosyasını indirin.
2. Zip'i bir klasöre çıkarın.
3. `SDLC_Pazar_Takip_Sistemi.exe` dosyasına çift tıklayın. (.NET kurmanız gerekmez; uygulama kendi çalışma zamanıyla birlikte gelir.)
4. İlk açılışta `Data/pazar_takip.db` veritabanı otomatik oluşturulur.

> Çıkardığınız klasördeki tüm dosyalar aynı yerde kalmalıdır; `.exe` dosyasını tek başına başka yere taşımayın.

### Kaynaktan derleme için gereksinimler
- **Windows 10 / 11** (Windows Forms uygulaması olduğu için yalnızca Windows)
- [**.NET 6 SDK**](https://dotnet.microsoft.com/download/dotnet/6.0)
- (İsteğe bağlı) Visual Studio 2022

### Komut satırı ile
```bash
# 1) Depoyu klonlayın
git clone https://github.com/<kullanici-adiniz>/SDLC-Pazar-Takip-Sistemi.git
cd SDLC-Pazar-Takip-Sistemi

# 2) Bağımlılıkları indirip derleyin
dotnet build src/SDLC_Pazar_Takip_Sistemi/SDLC_Pazar_Takip_Sistemi.csproj -c Release

# 3) Uygulamayı çalıştırın
dotnet run --project src/SDLC_Pazar_Takip_Sistemi/SDLC_Pazar_Takip_Sistemi.csproj
```

### Visual Studio ile
1. `src/SDLC_Pazar_Takip_Sistemi/SDLC_Pazar_Takip_Sistemi.csproj` dosyasını **File ▸ Open ▸ Project/Solution** ile açın.
2. NuGet paketleri otomatik geri yüklenir.
3. **F5** ile çalıştırın.

### İlk çalıştırma
- Uygulama, derleme çıktısındaki `Data/` klasöründe `pazar_takip.db` dosyasını **otomatik oluşturur** ve örnek verileri yükler.
- Veritabanını sıfırlamak için `pazar_takip.db` dosyasını silip uygulamayı yeniden açmanız yeterlidir.

### Demo giriş bilgileri
| Rol | Kullanıcı adı | Şifre |
|---|---|---|
| Yönetici (Admin) | `admin` | `admin123` |
| Depo Sorumlusu | `depo1` | `depo123` |
| Mağaza Yetkilisi | `magaza1` | `magaza123` |

Örnek veri: 11 kullanıcı, 10 depo, 14 ürün, 12 sevkiyat, 12 işlem günlüğü kaydı.

### Bağımsız (self-contained) sürüm üretmek (isteğe bağlı)
```bash
dotnet publish src/SDLC_Pazar_Takip_Sistemi/SDLC_Pazar_Takip_Sistemi.csproj -c Release -r win-x64 --self-contained true -o publish
```
`publish/` klasörü `.gitignore` ile dışarıda bırakılmıştır; çalışan sürüm GitHub'da **Releases** bölümünden zip olarak paylaşılır.

---

## Bilinen Sınırlamalar

- Bu bir **eğitim / demo projesidir**: şifreler `SifreHash` sütununda düz metin olarak saklanır; gerçek ortamda parola hash'leme (ör. PBKDF2/bcrypt) kullanılmalıdır.
- Yalnızca Windows'ta çalışır (Windows Forms).

---

## Geliştirici

**Yaşar Eryılmaz**
