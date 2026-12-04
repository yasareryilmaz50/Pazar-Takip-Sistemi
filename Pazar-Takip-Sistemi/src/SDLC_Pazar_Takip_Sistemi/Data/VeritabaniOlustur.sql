-- =============================================================================
-- VeritabaniOlustur.sql
-- SDLC Projesi: Pazar Depo ve Dagitim Takip Sistemi
-- Veritabani: SQLite (pazar_takip.db)
-- Ana tablo: UrunDepoKayit (12 ornek kayit, 8+ kolon, PK: UrunID)
-- =============================================================================

-- Yabanci anahtar kontrolunu ac
PRAGMA foreign_keys = ON;

-- Eski tablolari temizle (kurulum tekrarinda)
DROP TABLE IF EXISTS AuditLog;
DROP TABLE IF EXISTS Sevkiyat;
DROP TABLE IF EXISTS UrunDepoKayit;
DROP TABLE IF EXISTS Depo;
DROP TABLE IF EXISTS Kullanici;

-- Kullanici tablosu: giris ve rol yonetimi
CREATE TABLE Kullanici (
    KullaniciID INTEGER PRIMARY KEY AUTOINCREMENT,  -- PK (int)
    KullaniciAdi VARCHAR(50) NOT NULL,              -- string
    SifreHash TEXT NOT NULL,                       -- string
    Rol CHAR(1) NOT NULL,                          -- string
    AdSoyad TEXT NOT NULL,                         -- string
    AktifMi BOOLEAN NOT NULL DEFAULT 1,            -- bool
    OlusturmaTarihi DATETIME NOT NULL              -- datetime
);

-- Depo tablosu: depo kapasite bilgileri
CREATE TABLE Depo (
    DepoID INTEGER PRIMARY KEY AUTOINCREMENT,        -- PK (int)
    DepoAdi TEXT NOT NULL,                           -- string
    Sehir TEXT NOT NULL,                             -- string
    Kapasite REAL NOT NULL,                          -- double
    MevcutDoluluk REAL NOT NULL,                     -- double
    DepoDolulukOrani NUMERIC NOT NULL,               -- decimal
    AktifMi BOOLEAN NOT NULL DEFAULT 1,              -- bool
    KayitTarihi DATETIME NOT NULL                    -- datetime
);

-- UrunDepoKayit: SDLC ana veri tablosu (CRUD + raporlama hedefi)
-- Kolon turleri: int, string, double, datetime, bool, decimal
CREATE TABLE UrunDepoKayit (
    UrunID INTEGER PRIMARY KEY,                      -- PK (int) - benzersiz
    UrunAdi TEXT NOT NULL,                           -- string
    StokMiktari INTEGER NOT NULL,                    -- int
    DepoID INTEGER NOT NULL,                           -- int (FK)
    Sehir TEXT NOT NULL,                             -- string
    SevkMiktari INTEGER NOT NULL,                    -- int
    TalepOrani REAL NOT NULL,                        -- double
    KayitTarihi DATETIME NOT NULL,                   -- datetime
    KritikStokSeviyesi INTEGER NOT NULL,             -- int
    BirimFiyat NUMERIC NOT NULL,                     -- decimal
    ParaBirimi CHAR(3) NOT NULL,                     -- string
    AktifMi BOOLEAN NOT NULL DEFAULT 1,              -- bool
    OncelikSeviyesi CHAR(1) NOT NULL,                -- string
    Aciklama VARCHAR(255),                           -- string (opsiyonel)
    FOREIGN KEY (DepoID) REFERENCES Depo(DepoID)
);

-- Sevkiyat tablosu: dagitim kayitlari
CREATE TABLE Sevkiyat (
    SevkiyatID INTEGER PRIMARY KEY AUTOINCREMENT,
    UrunID INTEGER NOT NULL,
    HedefSehir TEXT NOT NULL,
    HedefMagaza TEXT NOT NULL,
    SevkMiktari INTEGER NOT NULL,
    DurumKodu TEXT NOT NULL,
    PlanlananCikisTarihi DATETIME NOT NULL,
    GercekCikisTarihi DATETIME,
    TeslimTarihi DATETIME,
    Aciklama VARCHAR(255),
    FOREIGN KEY (UrunID) REFERENCES UrunDepoKayit(UrunID)
);

-- AuditLog: islem izleme
CREATE TABLE AuditLog (
    LogID INTEGER PRIMARY KEY AUTOINCREMENT,
    KullaniciAdi TEXT NOT NULL,
    IslemTipi TEXT NOT NULL,
    Aciklama TEXT NOT NULL,
    TarihSaat DATETIME NOT NULL
);

-- Ornek kullanicilar (11 kayit - en az 10 sarti)
INSERT INTO Kullanici (KullaniciAdi, SifreHash, Rol, AdSoyad, AktifMi, OlusturmaTarihi) VALUES
('admin', 'admin123', 'A', 'Yonetici Yasar', 1, datetime('now','-30 days')),
('admin2', 'admin456', 'A', 'Yonetici Yardimcisi Elif', 1, datetime('now','-28 days')),
('depo1', 'depo123', 'D', 'Depo Sorumlusu Ahmet', 1, datetime('now','-25 days')),
('depo2', 'depo456', 'D', 'Depo Sorumlusu Mehmet', 1, datetime('now','-22 days')),
('depo3', 'depo789', 'D', 'Depo Sorumlusu Zeynep', 1, datetime('now','-20 days')),
('depo4', 'depo000', 'D', 'Depo Sorumlusu Can', 1, datetime('now','-18 days')),
('magaza1', 'magaza123', 'M', 'Magaza Yetkilisi Ayse', 1, datetime('now','-15 days')),
('magaza2', 'magaza456', 'M', 'Magaza Yetkilisi Burak', 1, datetime('now','-12 days')),
('magaza3', 'magaza789', 'M', 'Magaza Yetkilisi Deniz', 1, datetime('now','-10 days')),
('magaza4', 'magaza000', 'M', 'Magaza Yetkilisi Selin', 1, datetime('now','-8 days')),
('eski_kullanici', 'eski123', 'M', 'Pasif Kullanici Test', 0, datetime('now','-60 days'));

-- Ornek depolar (10 kayit - en az 10 sarti)
INSERT INTO Depo (DepoAdi, Sehir, Kapasite, MevcutDoluluk, DepoDolulukOrani, AktifMi, KayitTarihi) VALUES
('Merkez Depo', 'Istanbul', 10000.0, 7500.0, 75.0, 1, datetime('now','-40 days')),
('Ege Bolge Deposu', 'Izmir', 7000.0, 4200.0, 60.0, 1, datetime('now','-38 days')),
('Ic Anadolu Deposu', 'Ankara', 8000.0, 6400.0, 80.0, 1, datetime('now','-36 days')),
('Akdeniz Deposu', 'Antalya', 5500.0, 3300.0, 60.0, 1, datetime('now','-34 days')),
('Karadeniz Deposu', 'Samsun', 6000.0, 3600.0, 60.0, 1, datetime('now','-32 days')),
('Marmara Deposu', 'Bursa', 9000.0, 5400.0, 60.0, 1, datetime('now','-30 days')),
('Guneydogu Deposu', 'Gaziantep', 6500.0, 5200.0, 80.0, 1, datetime('now','-28 days')),
('Dogu Anadolu Deposu', 'Erzurum', 5000.0, 2500.0, 50.0, 1, datetime('now','-26 days')),
('Trakya Deposu', 'Edirne', 4500.0, 2700.0, 60.0, 1, datetime('now','-24 days')),
('Kapadokya Deposu', 'Nevsehir', 3500.0, 2100.0, 60.0, 1, datetime('now','-22 days'));

-- Ornek urun kayitlari (14 kayit - en az 10 sarti)
INSERT INTO UrunDepoKayit
(UrunID, UrunAdi, StokMiktari, DepoID, Sehir, SevkMiktari, TalepOrani, KayitTarihi, KritikStokSeviyesi, BirimFiyat, ParaBirimi, AktifMi, OncelikSeviyesi, Aciklama) VALUES
(1001, 'Aycicek Yagi 5L', 500, 1, 'Istanbul', 200, 0.85, datetime('now','-7 days'), 100, 150.50, 'TRY', 1, 'H', 'En cok talep edilen urun'),
(1002, 'Un 10Kg', 300, 1, 'Istanbul', 120, 0.70, datetime('now','-6 days'), 80, 95.75, 'TRY', 1, 'Y', 'Firın talebi yuksek'),
(1003, 'Seker 5Kg', 450, 2, 'Izmir', 180, 0.65, datetime('now','-5 days'), 90, 110.20, 'TRY', 1, 'H', 'Kampanya donemi'),
(1004, 'Makarna 1Kg', 800, 3, 'Ankara', 160, 0.60, datetime('now','-4 days'), 150, 12.90, 'TRY', 1, 'D', 'Mevsimsel dalgalanma'),
(1005, 'Zeytinyagi 1L', 250, 2, 'Izmir', 100, 0.90, datetime('now','-3 days'), 60, 180.00, 'TRY', 1, 'H', 'Premium urun'),
(1006, 'Pirinc 5Kg', 600, 1, 'Istanbul', 140, 0.55, datetime('now','-2 days'), 120, 89.99, 'TRY', 1, 'Y', 'Stabil talep'),
(1007, 'Domates Salcasi', 350, 3, 'Ankara', 90, 0.75, datetime('now','-1 days'), 70, 45.00, 'TRY', 1, 'H', 'Kis aylarinda talep artar'),
(1008, 'Sut 1L', 1200, 1, 'Istanbul', 260, 0.40, datetime('now','-10 days'), 300, 12.50, 'TRY', 1, 'Y', 'Duzenli perakende talebi'),
(1009, 'Cay 500G', 2200, 2, 'Izmir', 180, 0.60, datetime('now','-9 days'), 250, 85.00, 'TRY', 1, 'H', 'Ofis ve ev talebi'),
(1010, 'Kahve 250G', 480, 3, 'Ankara', 90, 0.88, datetime('now','-8 days'), 60, 240.00, 'TRY', 1, 'H', 'Yuksek talep'),
(1011, 'Kuru Fasulye 1Kg', 760, 2, 'Izmir', 140, 0.52, datetime('now','-7 days'), 110, 55.00, 'TRY', 1, 'Y', 'Aksam yemegi rotasyonu'),
(1012, 'Bulgur 1Kg', 980, 1, 'Istanbul', 150, 0.58, datetime('now','-6 days'), 130, 32.50, 'TRY', 1, 'D', 'Kampanya doneminde artar'),
(1013, 'Bal 850G', 320, 4, 'Antalya', 85, 0.72, datetime('now','-5 days'), 50, 195.00, 'TRY', 1, 'H', 'Akdeniz bolgesi'),
(1014, 'Misin 500G', 540, 6, 'Bursa', 110, 0.48, datetime('now','-4 days'), 90, 28.90, 'TRY', 1, 'Y', 'Marmara dagitimi');

-- Ornek sevkiyatlar (12 kayit - en az 10 sarti)
INSERT INTO Sevkiyat (UrunID, HedefSehir, HedefMagaza, SevkMiktari, DurumKodu, PlanlananCikisTarihi, GercekCikisTarihi, TeslimTarihi, Aciklama) VALUES
(1001, 'Istanbul', 'Merkez Magaza', 150, 'Teslim Edildi', datetime('now','-12 days'), datetime('now','-12 days'), datetime('now','-11 days'), 'Planlandigi gibi teslim'),
(1002, 'Bursa', 'Bursa Magaza', 50, 'Teslim Edildi', datetime('now','-10 days'), datetime('now','-10 days'), datetime('now','-9 days'), 'Zamaninda teslim'),
(1003, 'Manisa', 'Manisa Sube 1', 80, 'Yolda', datetime('now','-3 days'), datetime('now','-3 days'), NULL, 'Yogunluk nedeniyle gecikme olabilir'),
(1004, 'Konya', 'Konya Sube 1', 120, 'Teslim Edildi', datetime('now','-8 days'), datetime('now','-8 days'), datetime('now','-7 days'), 'Ic Anadolu hatti'),
(1005, 'Aydin', 'Aydin Sube 2', 60, 'Beklemede', datetime('now','+1 days'), NULL, NULL, 'Onay bekliyor'),
(1006, 'Sakarya', 'Sakarya Magaza', 90, 'Yolda', datetime('now','-2 days'), datetime('now','-2 days'), NULL, 'Depodan cikti'),
(1007, 'Trabzon', 'Trabzon Sube', 45, 'Teslim Edildi', datetime('now','-6 days'), datetime('now','-6 days'), datetime('now','-5 days'), 'Karadeniz sevkiyati'),
(1008, 'Adana', 'Adana Magaza', 200, 'Yolda', datetime('now','-1 days'), datetime('now','-1 days'), NULL, 'Sut urunu soguk zincir'),
(1009, 'Balikesir', 'Balikesir Sube', 70, 'Beklemede', datetime('now','+2 days'), NULL, NULL, 'Planlama asamasinda'),
(1010, 'Konya', 'Konya Sube 3', 70, 'Talep Edildi', datetime('now','+3 days'), NULL, NULL, 'Magaza talebi'),
(1011, 'Antalya', 'Antalya Magaza', 40, 'Teslim Edildi', datetime('now','-4 days'), datetime('now','-4 days'), datetime('now','-3 days'), 'Turizm sezonu'),
(1012, 'Edirne', 'Edirne Magaza', 55, 'Yolda', datetime('now'), datetime('now'), NULL, 'Trakya bolgesi');

-- Ornek islem gunlugu (12 kayit - en az 10 sarti)
INSERT INTO AuditLog (KullaniciAdi, IslemTipi, Aciklama, TarihSaat) VALUES
('admin', 'Sistem', 'Veritabani ilk kurulum ve ornek veriler yuklendi.', datetime('now','-30 days')),
('admin', 'Giris', 'Yonetici sisteme giris yapti.', datetime('now','-20 days')),
('depo1', 'Giris', 'Depo sorumlusu giris yapti.', datetime('now','-18 days')),
('depo1', 'Ekleme', 'Yeni urun kaydi eklendi (ID:1001).', datetime('now','-15 days')),
('magaza1', 'Giris', 'Magaza yetkilisi giris yapti.', datetime('now','-14 days')),
('depo2', 'Guncelleme', 'Stok miktari guncellendi (ID:1003).', datetime('now','-12 days')),
('admin', 'Silme', 'Test kaydi silindi.', datetime('now','-10 days')),
('magaza2', 'Sevkiyat', 'Sevkiyat talebi olusturuldu.', datetime('now','-8 days')),
('depo3', 'Durum', 'Sevkiyat durumu Yolda olarak guncellendi.', datetime('now','-6 days')),
('admin2', 'Giris', 'Ikinci yonetici giris yapti.', datetime('now','-4 days')),
('magaza3', 'Arama', 'Urun listesinde arama yapildi.', datetime('now','-2 days')),
('admin', 'Rapor', 'Urun detay raporu goruntulendi.', datetime('now','-1 days'));
