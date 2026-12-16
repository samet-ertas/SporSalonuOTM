CREATE TABLE Antrenorler (
    AntrenorID INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Cinsiyet NVARCHAR(10),
    DogumTarihi DATE,
    Uzmanlik NVARCHAR(50),
    Telefon  CHAR(15)
);

--  --  --  --  --  --  --  --  --  --  --  --  --  --  --

CREATE TABLE Paketler (
    PaketID INT PRIMARY KEY IDENTITY(1,1),
    PaketAdi NVARCHAR(50) NOT NULL,
    SureGun INT NOT NULL,
    Fiyat DECIMAL(10,2) NOT NULL
);

--  --  --  --  --  --  --  --  --  --  --  --  --  --  --  --

CREATE TABLE Uyeler (
    UyeID INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Telefon CHAR(11) NOT NULL UNIQUE,
    Cinsiyet NVARCHAR(10),
    DogumTarihi DATE,
    KayitTarihi DATE NOT NULL DEFAULT GETDATE(),
    Durum NVARCHAR(10) NOT NULL DEFAULT 'Aktif',
    AntrenorID INT NULL FOREIGN KEY REFERENCES Antrenorler(AntrenorID)
);

--  --  --  --  --  --  --  --  --  --  --  --  --  --  --  --

CREATE TABLE Uyelikler (
    UyelikID INT PRIMARY KEY IDENTITY(1,1),
    UyeID INT NOT NULL FOREIGN KEY REFERENCES Uyeler(UyeID) ON DELETE CASCADE,
    PaketID INT NOT NULL FOREIGN KEY REFERENCES Paketler(PaketID),
    BaslangicTarihi DATE NOT NULL DEFAULT GETDATE(),
    BitisTarihi DATE NOT NULL,
    KalanBorc DECIMAL(10,2) NOT NULL DEFAULT 0
);

--  --  --  --  --  --  --  --  --  --  --  --  --  --  --  --  --

CREATE TABLE Odemeler (
    OdemeID INT PRIMARY KEY IDENTITY(1,1),
    UyelikID INT NOT NULL FOREIGN KEY REFERENCES Uyelikler(UyelikID) ON DELETE CASCADE,
    OdenenTutar DECIMAL(10,2) NOT NULL CHECK (OdenenTutar > 0),
    OdemeTarihi DATE NOT NULL DEFAULT GETDATE(),
    OdemeTipi NVARCHAR(20) NOT NULL
);

--  --  --  --  --  --  --  --  --  --  --  --  --  --  --  --  --

CREATE TABLE Olcumler (
    OlcumID INT PRIMARY KEY IDENTITY(1,1),
    UyeID INT NOT NULL FOREIGN KEY REFERENCES Uyeler(UyeID) ON DELETE CASCADE,
    OlcumTarihi DATE NOT NULL DEFAULT GETDATE(),
    BoyCm DECIMAL(5,2) CHECK (BoyCm > 0),
    Kilo DECIMAL(5,2) CHECK (Kilo > 0),
    YagOrani DECIMAL(4,1) CHECK (YagOrani >= 0)
);

--  --  --  --  --  --  --  --  --  --  --  --  --  --  --  --  --


