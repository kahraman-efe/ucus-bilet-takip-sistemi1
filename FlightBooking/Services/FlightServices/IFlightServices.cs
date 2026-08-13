// FlightBooking projesinin Services katmanı altındaki FlightServices klasörüne ait namespace (isim alanı)
// Bu, kodu organize etmek ve isim çakışmalarını önlemek için kullanılır
using FlightBooking.Dtos.FlightDtos;

namespace FlightBooking.Services.FlightServices
{
    // IFlightServices adında bir interface (arayüz) tanımlanıyor
    // Interface'ler sadece metotların "imzasını" (adı, parametreleri, dönüş tipi) tanımlar
    // Gerçek kodu (implementasyonu) bu interface'i uygulayan bir sınıf yazar
    public interface IFlightService
    {
        // Tüm uçuşları asenkron olarak getiren metot
        // Task<List<ResultFlightDto>> -> geriye, ResultFlightDto tipinde nesnelerden oluşan bir liste dönecek (asenkron şekilde)
        // "Asnyc" kelimesi yanlış yazılmış, doğrusu "Async" olmalı (typo)
        Task<List<ResultFlightDto>> GetAllFlightsAsync();

        // Belirli bir id'ye sahip uçuşu/uçuşları getiren metot
        // Parametre olarak string tipinde bir "id" alıyor
        // Dikkat: metot adı "GetAllFlightByIdAsnyc" fakat dönüş tipi List<GetFlightByIdDto> yani liste dönüyor
        // Genelde id ile arama yapılan metotlar tek bir kayıt döner (List değil), bu isimlendirme biraz tutarsız olabilir
        Task<List<GetFlightByIdDto>> GetAllFlightByIdAsync(string id);

        // Yeni bir uçuş oluşturmak için kullanılan metot
        // CreateFlightDto parametresi, yeni uçuş oluşturmak için gereken verileri (kalkış, varış, tarih vb.) taşır
        // Task -> geriye bir değer dönmüyor, sadece işlemi asenkron olarak gerçekleştiriyor
        Task CreateFlightAsync(CreateFlightDto createFlightDto);

        // Belirtilen id'ye sahip uçuşu silen metot
        // Parametre olarak silinecek uçuşun id'sini alıyor
        Task DeleteFlightAsync(string id);

        // Var olan bir uçuşu güncelleyen metot
        // UpdateFlightDto parametresi, güncellenecek verileri (muhtemelen id dahil) taşır
        Task UpdateFlightAsync(UpdateFlightDto updateFlightDto);
    }
}