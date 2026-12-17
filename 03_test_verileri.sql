-- ============================================================
-- 3. COMMIT: Trigger, Ek Test Verileri ve Genel İstatistikler
-- ============================================================

-- 1. Üye Silme Kontrol Trigger'ı
-- Borcu olan üyeyi silmeyip 'Pasif' yapar, borcu olmayanı tamamen siler.
CREATE TRIGGER trg_UyeSilmeKontrol
ON Uyeler
INSTEAD OF DELETE
AS
BEGIN
    -- Borcu olan üyeyi silme, sadece Pasif yap
    UPDATE Uyeler
    SET Durum = 'Pasif'
    WHERE UyeID IN (SELECT UyeID FROM deleted)
      AND UyeID IN (SELECT UyeID FROM Uyelikler WHERE KalanBorc > 0);

    -- Borcu olmayan üyeyi normal şekilde sil
    DELETE FROM Uyeler
    WHERE UyeID IN (SELECT UyeID FROM deleted)
      AND UyeID NOT IN (SELECT UyeID FROM Uyelikler WHERE KalanBorc > 0);
END;
GO

-- 2. Ek Antrenör Test Verileri
INSERT INTO Antrenorler (Ad, Soyad, Cinsiyet, DogumTarihi, Uzmanlik, Telefon)
VALUES 
('Caner', 'Aydın', 'Erkek', '1992-05-14', 'Vücut Geliştirme', '05321002030'),
('Selin', 'Koç', 'Kadın', '1995-08-22', 'Pilates & Esneklik', '05432003040');
GO

-- 3. Ek Üye Test Verileri
INSERT INTO Uyeler (Ad, Soyad, Telefon, Cinsiyet, DogumTarihi, KayitTarihi, Durum, AntrenorID)
VALUES 
('Zeynep', 'Kaya', '05321112233', 'Kadın', '1998-03-10', '2026-12-17', 'Aktif', 1),
('Mert', 'Demir', '05434445566', 'Erkek', '1996-11-05', '2026-12-17', 'Aktif', 2),
('Burak', 'Yılmaz', '05557778899', 'Erkek', '1994-07-19', '2026-10-01', 'Pasif', 1);
GO

-- 4. Genel İstatistikler View'ı 
CREATE VIEW vw_GenelIstatistikler AS
SELECT
    (SELECT COUNT(*) FROM Uyeler WHERE Durum = 'Aktif') AS AktifUyeSayisi,
    (SELECT COUNT(*) FROM Uyeler WHERE Durum = 'Pasif') AS PasifUyeSayisi,
    (SELECT ISNULL(SUM(KalanBorc), 0) FROM Uyelikler) AS ToplamAlacak,
    (SELECT ISNULL(SUM(OdenenTutar), 0) FROM Odemeler) AS ToplamTahsilat,
    (SELECT AVG(DATEDIFF(YEAR, DogumTarihi, GETDATE())) FROM Uyeler WHERE DogumTarihi IS NOT NULL) AS YasOrtalamasi;
GO

-- 5. Canlı Test Senaryosu (Örnek: UyeID = 4 Elif üzerinden)
-- Borçlu üye silinmeye çalışıldığında Pasif olmalı:
-- DELETE FROM Uyeler WHERE UyeID = 4;
-- SELECT * FROM vw_UyeDetayListesi WHERE UyeID = 4;

-- Pasif üyenin borcu ödendiğinde KalanBorc 0.00 olmalı:
-- INSERT INTO Odemeler (UyelikID, OdemeTarihi, OdenenTutar, OdemeTipi) VALUES (4, '2026-12-17', 9500.00, 'Kredi Kartı');
-- SELECT * FROM vw_UyeDetayListesi WHERE UyeID = 4;

-- Borcu 0.00 olan üye tekrar silindiğinde tamamen kaldırılmalı:
-- DELETE FROM Uyeler WHERE UyeID = 4;
-- SELECT * FROM vw_UyeDetayListesi WHERE UyeID = 4;

-- 6. Kontrol Sorguları
SELECT * FROM Antrenorler;
SELECT * FROM vw_UyeDetayListesi;
SELECT * FROM vw_GenelIstatistikler;