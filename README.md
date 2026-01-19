# 🛒 E-Ticaret Backend Sistemi (.NET 9)

Bu proje, **kurumsal ölçekte geliştirilebilir modern bir E-Ticaret Backend sistemi** örneğidir.  
.NET ekosisteminde **Clean Architecture**, **Domain-Driven Design (DDD)** ve **Event-Driven Architecture** prensipleri temel alınarak geliştirilmiştir.

Projenin amacı; gerçek hayatta kullanılan mimari yaklaşımları, modern backend pattern’larını ve ölçeklenebilir sistem tasarımını uygulamalı olarak göstermektir.

---

## 🚀 Kullanılan Teknolojiler

### Backend
- **.NET 9**
- **ASP.NET Core Web API**
- **Minimal API**
- **Entity Framework Core**
- **MediatR**
- **FluentValidation**
- **ASP.NET Identity**
- **OData**
- **Background Services**

### Mimari & Pattern’lar
- **Clean Architecture**
- **Domain-Driven Design (DDD)**
- **CQRS (Command / Query Responsibility Segregation)**
- **Domain Events**
- **Event-Driven Architecture**
- **Result Pattern**
- **Generic Repository Pattern**
- **Unit of Work**
- **SOLID Principles**
- **Dependency Injection**
- **Asynchronous Programming**

---


### 🔹 Domain Katmanı
- Entity’ler
- Domain Event’ler
- Interface’ler
- İş kuralları

> Hiçbir framework veya dış bağımlılık içermez.  
> Uygulamanın merkezidir.

---

### 🔹 Application Katmanı
- CQRS yapısı (Command & Query)
- MediatR handler’ları
- Validation (FluentValidation)
- Domain Event Handler’ları
- Result Pattern ile kontrollü response yönetimi

---

### 🔹 Infrastructure Katmanı
- EF Core implementasyonları
- Repository & Unit of Work
- Email servisleri
- Encryption servisleri
- Background Service’ler

---

### 🔹 Web API Katmanı
- Minimal API & Controller tabanlı endpoint’ler
- OData ile gelişmiş filtreleme, sıralama ve sayfalama
- Global Exception Handling
- Validation & error yönetimi

---

## 📦 Öne Çıkan Özellikler

### ✅ Result Pattern
- Exception fırlatmak yerine kontrollü sonuç yönetimi
- Tutarlı API response’ları
- Frontend entegrasyonu kolaylığı

---

### ✅ Domain Events & Event-Driven Yapı
- Sipariş oluşturulduğunda stok düşürme
- Kullanıcı kayıt olduğunda rol atama
- Kayıt sonrası e-posta doğrulama süreci

---

### ✅ Background Services
- Süresi dolmuş e-posta doğrulama kodlarının temizlenmesi
- Doğrulanmamış kullanıcıların otomatik silinmesi
- Loglama ile sistem takibi

---

### ✅ Güvenlik
- Kullanıcı verileri şifrelenerek saklanır
- E-posta doğrulama sistemi
- Zaman sınırlı doğrulama kodları
- Rol bazlı yetkilendirme

---

## 🎯 Bu Proje Ne Gösteriyor?

- Kurumsal backend mimarisi
- Clean Architecture & DDD uygulaması
- Event-driven sistem tasarımı
- Modern .NET backend geliştirme yaklaşımı
- Ölçeklenebilir ve sürdürülebilir yapı

---

## 📌 Hedef Kitle

- Backend Developer’lar
- Clean Architecture öğrenmek isteyenler
- DDD & CQRS uygulamalarını görmek isteyenler
- Gerçek hayata yakın E-Ticaret backend sistemi incelemek isteyenler


