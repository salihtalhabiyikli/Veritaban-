-- ============================================================================
-- Dosya: SabitOrnekVeriler.sql
-- Açıklama: Projeden bağımsız olarak ef_ogrenci veritabanındaki dbo.Ogrenciler
--           tablosuna önceden belirlenmiş 10 adet sabit öğrenci kaydı ekler.
-- Kullanım: SQL Server Management Studio (SSMS) üzerinden açıp F5 (Execute)
--           tuşu ile çalıştırabilirsiniz.
-- ============================================================================

USE [ef_ogrenci];
GO

INSERT INTO dbo.Ogrenciler (Numara, AdSoyad, Bolum)
VALUES
    (101, N'Ahmet Yılmaz', N'Bilgisayar Programcılığı'),
    (102, N'Ayşe Kaya', N'Bilgisayar Programcılığı'),
    (103, N'Mehmet Demir', N'Elektronik Teknolojisi'),
    (104, N'Zeynep Çelik', N'Radyo Tv Teknolojisi'),
    (105, N'Ali Şahin', N'Elektronik Teknolojisi'),
    (106, N'Elif Yıldız', N'Bilgisayar Programcılığı'),
    (107, N'Mustafa Öztürk', N'Elektronik Teknolojisi'),
    (108, N'Selin Aydın', N'Radyo Tv Teknolojisi'),
    (109, N'Burak Arslan', N'Radyo Tv Teknolojisi'),
    (110, N'Deniz Doğan', N'Bilgisayar Programcılığı');
GO
