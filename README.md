# STDERP_EYS

STDERP_EYS, şirket içi dokümanların yönetilmesi amacıyla geliştirilen bir **WPF tabanlı Doküman Yönetim Sistemi (Document Management System)** uygulamasıdır.  
Uygulama özellikle **ISO 27001 Bilgi Güvenliği Yönetim Sistemi** kapsamında kullanılan dokümanların düzenli bir şekilde saklanması ve yönetilmesi için tasarlanmıştır.

Kullanıcılar uygulama üzerinden doküman kategorilerini yönetebilir, yeni dokümanlar ekleyebilir, mevcut dokümanları güncelleyebilir ve doküman dosyalarına hızlı erişim sağlayabilir.

---

# Proje Amacı

Kurumsal şirketlerde kullanılan dokümanların;

- Kategorilere ayrılması
- Revizyon bilgilerinin tutulması
- Sorumlu kişilerin belirlenmesi
- Doküman dosyalarının kolay erişilebilir olması

gibi ihtiyaçları karşılamak amacıyla geliştirilmiştir.

Bu uygulama sayesinde kullanıcılar:

- Doküman ekleyebilir
- Doküman güncelleyebilir
- Doküman silebilir
- Doküman kategorilerini yönetebilir
- Doküman dosyalarını sistem üzerinden açabilir

---

# Veritabanı Yapısı

Uygulama iki temel tablo üzerinden çalışmaktadır.

## tbl_EysDokumanKategorileri

Doküman kategorilerini tutar.

| Alan         | Açıklama     |
| ------------ | ------------ |
| id           | Primary Key  |
| kayit_tarihi | Kayıt tarihi |
| kategori_adi | Kategori adı |

Örnek kategoriler:

- Prosedür
- Talimat
- Yönerge
- Politika
- Form
- Liste
- Plan
- Şartname

---

## tbl_EysDokumanListesi

Dokümanlara ait detaylı bilgileri tutar.

| Alan               | Açıklama                  |
| ------------------ | ------------------------- |
| id                 | Primary Key               |
| kategori_id        | Kategori ID (Foreign Key) |
| dokuman_no         | Doküman numarası          |
| dokuman_adi        | Doküman adı               |
| yayin_tarihi       | Yayın tarihi              |
| revizyon_no        | Revizyon numarası         |
| revizyon_tarihi    | Revizyon tarihi           |
| revizyon_gerekcesi | Revizyon açıklaması       |
| saklama_suresi     | Doküman saklama süresi    |
| dokuman_sorumlusu  | Doküman sorumlusu         |
| hazirlayan         | Dokümanı hazırlayan       |
| onaylayan          | Dokümanı onaylayan        |
| departman          | İlgili departman          |
| durumu             | Aktif / Pasif             |
| dosya_klasor_yolu  | Doküman dosya yolu        |

---

# Uygulama Özellikleri

## Doküman Yönetimi

- Doküman listeleme
- Yeni doküman ekleme
- Doküman güncelleme
- Doküman silme
- Doküman dosya yolu seçme
- Doküman dosyasını uygulama üzerinden açabilme

## Kategori Yönetimi

- Kategori listeleme
- Yeni kategori ekleme
- Kategori güncelleme
- Kategori silme

---

# Arayüz Bileşenleri

Uygulamada aşağıdaki WPF kontrolleri kullanılmaktadır:

- **DataGrid** → Doküman listesi
- **TextBox** → Metin alanları
- **ComboBox** → Kategori seçimi
- **DatePicker** → Tarih alanları
- **CheckBox** → Aktif / Pasif durumu
- **Button** → CRUD işlemleri
