<h1 align="center">✈️ Uçuş Bilet Takip Sistemi</h1>

<p align="center">
  ASP.NET Core MVC ve MongoDB ile geliştirilmiş, <b>admin panelli</b> uçuş listeleme ve bilet takip uygulaması.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/MongoDB-47A248?style=for-the-badge&logo=mongodb&logoColor=white"/>
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white"/>
  <img src="https://img.shields.io/badge/AutoMapper-BE1E2D?style=for-the-badge"/>
  <img src="https://img.shields.io/badge/FluentValidation-2C3E50?style=for-the-badge"/>
</p>

---

## 📌 Özellikler

- 🛫 **Uçuş listeleme**: kalkış/varış havalimanı, saat, süre, koltuk ve fiyat bilgileri
- 🛠️ **Admin paneli** (`/Admin`): yeni uçuş ekleme ve uçuş listesini yönetme
- 🗄️ **MongoDB** ile NoSQL veri saklama
- 🔁 **DTO + AutoMapper** ile entity–view model dönüşümleri
- ✅ **FluentValidation** ile form doğrulama
- 🧩 **ViewComponent** tabanlı modüler arayüz (slider, popüler rotalar, uçuş durumu, SSS...)
- 💱 Çoklu para birimi (TRY, EUR, USD) ve uçuş durumu (Planlandı, Gecikti, İptal, Tamamlandı)

## 🏗️ Mimari

~~~
FlightBooking/
├── Areas/Admin/        → Admin paneli (Controllers, Views, ViewComponents)
├── Controllers/        → Kullanıcı tarafı controller'lar
├── Dtos/FlightDtos/    → Create / Update / Result / GetById DTO'ları
├── Entities/           → Flight entity (MongoDB dokümanı)
├── Mapping/            → AutoMapper profilleri
├── Services/           → IFlightService / FlightService (iş katmanı)
├── Settings/           → MongoDB bağlantı ayarları
├── ViewComponents/     → Arayüz bileşenleri
└── wwwroot/            → CSS, JS ve tema dosyaları
~~~

## ✈️ Flight Modeli

| Alan | Örnek |
|:--|:--|
| FlightNumber | TK123 |
| AirlineCode | TK |
| Departure → Arrival | IST (İstanbul Havalimanı) → LHR (London Heathrow) |
| DepartureTime / ArrivalTime | 2026-08-13 09:00 / 12:45 |
| TotalSeats / AvailableSeats | 180 / 42 |
| BasePrice + Currency | 2499 TRY |
| Status | Scheduled · Delayed · Cancelled · Completed |

## 🚀 Kurulum

**Gereksinimler:** .NET 8 SDK, MongoDB (yerelde `localhost:27017`)

~~~bash
git clone https://github.com/kahraman-efe/ucus-bilet-takip-sistemi1.git
cd ucus-bilet-takip-sistemi1/FlightBooking
dotnet restore
dotnet run
~~~

Bağlantı ayarları `appsettings.json` içindeki `DatabaseSettingsKey` bölümündedir:

~~~json
"ConnectionString": "mongodb://localhost:27017",
"DatabaseName": "FlightBookingDbDev",
"FlightCollectionName": "Flights"
~~~

Uygulama açıldıktan sonra:
- 🌐 Kullanıcı arayüzü → `https://localhost:xxxx/`
- 🛠️ Admin paneli → `https://localhost:xxxx/Admin/Flights/FlightList`

## 🗺️ Yol Haritası

- [ ] Bilet satın alma / rezervasyon akışı
- [ ] Admin girişi için kimlik doğrulama
- [ ] Uçuş arama ve filtreleme
- [ ] Docker ile MongoDB + uygulama kurulumu

---

<p align="center">
  Geliştiren: <a href="https://github.com/kahraman-efe"><b>Kahraman Efe</b></a> · ⭐ Beğendiysen yıldız bırakmayı unutma!
</p>
