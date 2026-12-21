# SporSalonuOTM - Spor Salonu Otomasyonu

## Projenin Amacı

  Bu proje, spor salonlarında üye, antrenör, paket, üyelik ve ödeme işlemlerinin dijital ortamda yönetilmesini sağlamak amacıyla geliştirilmiştir.

## Kullanılan Teknolojiler

- C#
- Windows Forms
- .NET Framework
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- ADO.NET
- Stored Procedures
- Triggers
- Git ve GitHub

## Projenin Özellikleri

- Kullanıcı giriş sistemi (Şifreyi göster/gizle ve Enter tuşu ile giriş)
- Ana menü üzerinden modüller arasında geçiş ve özet dashboard ekranı
- Üye ekleme, silme, güncelleme, listeleme ve canlı arama
- Antrenör ekleme, silme, güncelleme ve listeleme
- Paket ekleme, silme, güncelleme ve listeleme
- Üyelik oluşturma ve paket tanımlama
- Ödeme alma (Nakit, Kredi Kartı, Havale / EFT) ve ödeme geçmişi görüntüleme
- Ödeme eklendiğinde veya silindiğinde kalan borcun trigger ile otomatik güncellenmesi
- Ödenmemiş borcu bulunan üyelerin ve ilişkili antrenörlerin silinmesinin engellenmesi
- Tarih aralığı, ödeme tipi ve üye adına göre rapor filtreleme
- Rapor ekranında toplam ciro, nakit, kart, havale/EFT ve işlem sayısı özetleri
- Hatalı ve boş veri girişlerinin kontrolü

## Veritabanı Yapısı

   Projede 6 tablo, 12 Stored Procedure ve 4 Trigger bulunmaktadır.

## Tablo  Açıklamaları

Kullanicilar| Kullanıcı giriş bilgileri 
Uyeler      | Üye bilgileri ve antrenör eşleşmesi 
Antrenorler | Antrenör bilgileri 
Paketler    | Üyelik paketi, süre ve fiyat bilgileri 
Uyelikler   | Üye paket kayıtları, tarih ve kalan borç bilgileri 
Odemeler    |Tahsilat ve ödeme tipi kayıtları 

Tablolar arasında Primary Key ve Foreign Key ilişkileri bulunmaktadır.

## Tablo İlişkileri

- Antrenorler ile Uyeler arasında bire çok ilişki bulunmaktadır.
- Uyeler ile Uyelikler arasında bire çok ilişki bulunmaktadır.
- Paketler ile Uyelikler arasında bire çok ilişki bulunmaktadır.
- Uyelikler ile Odemeler arasında bire çok ilişki bulunmaktadır.

İlişkili tablolardaki bilgiler INNER JOIN ve LEFT JOIN kullanılarak birleştirilmektedir.

## CRUD İşlemleri

 Temel veritabanı işlemleri Stored Procedure kullanılarak gerçekleştirilmektedir.

## Kullanılan Stored Procedure'ler

- sp_GirisKontrol
- sp_UyeEkle
- sp_UyeGuncelle
- sp_UyeSil
- sp_AntrenorEkle
- sp_AntrenorGuncelle
- sp_AntrenorSil
- sp_PaketEkle
- sp_PaketGuncelle
- sp_PaketSil
- sp_YeniUyelikOlustur
- sp_OdemeAl

## Trigger İşlemleri

   Veri bütünlüğünü korumak ve borç takibini otomatikleştirmek amacıyla 4 trigger kullanılmaktadır:

- trg_AntrenorSilmeEngelle (dbo.Antrenorler): İlişkili kaydı bulunan antrenörlerin silinmesini engeller.
- trg_OdemeSonrasiBorcDus (dbo.Odemeler): Odemeler tablosuna yeni bir ödeme eklendiğinde ilgili üyeliğin KalanBorc tutarını otomatik olarak düşürür.
- trg_OdemeSilininceBorcEkle (dbo.Odemeler): Bir ödeme kaydı silindiğinde ilgili tutarı üyeliğin KalanBorc alanına geri ekler.
- trg_UyeSilmeKontrol (dbo.Uyeler): Üye silme işlemi öncesinde borç ve kayıt kontrolü yaparak veri bütünlüğünü korur.

## Kurulum

1. GitHub üzerinden proje dosyalarını indirin.
2. SQL Server Management Studio uygulamasını açın.
3. Veritabanı ve tablo/prosedür/trigger script'lerini yeni kurulum için çalıştırın.
4. SporSalonuOTM.sln dosyasını Visual Studio ile açın.
5. SqlBaglantisi.cs içerisindeki bağlantı ayarlarını kendi SQL Server sunucunuza göre düzenleyin.
6. Projeyi derleyin ve çalıştırın.

## Demo Kullanıcı Bilgileri

- Kullanıcı adı: admin
- Şifre: 1234


## Yapılan Testler

 - Kullanıcı giriş ve hatalı şifre testi
 - Şifreyi göster ve çıkış butonu testi
 - Üye, antrenör ve paket CRUD işlemleri testi
 - Borçlu üyenin ve ilişkili antrenörün silinmesinin engellenmesi testi
 - Üyelik oluşturma ve ödeme alma testi
 - Ödeme ekleme ve silme sonrası otomatik borç güncelleme trigger testleri
 - Raporlarda tarih aralığı ve ödeme tipi filtreleme testi

