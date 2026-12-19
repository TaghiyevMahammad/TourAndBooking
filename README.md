# Tur rezervasiya sistemi

C# Console App + SQL Server (Entity Framework Core) ilə yazılmış tur və rezervasiya idarəetmə sistemi.

## Arxitektura

| Layihə | Qat | Məzmun |
|---|---|---|
| `TourAndBooking` | Təqdimat | `Program.cs`, menyular, `Controllers`, `ConsoleInput`, `ConsolePrinter` |
| `Service` | Biznes məntiqi | `TourService`, `BookingService`, `UserService`, yoxlamalar, exception-lar, mesajlar |
| `Repository` | Məlumat | `AppDbContext`, `BaseRepository<T>` və repository-lər, migration-lar |
| `Domain` | Modellər | `Tour`, `Booking`, `BookingStatus`, `User` |

Sorğu bu ardıcıllıqla gedir: **Controller → Service → Repository → SQL Server**.

## İşə salmaq

1. `Repository/Data/AppDbContext.cs` faylında `Server=` hissəsinə öz SQL Server adınızı yazın.
2. Visual Studio-da `TourAndBooking` layihəsini **Startup Project** edin.
3. Package Manager Console-da **Default project: Repository** seçib yazın: `Update-Database`
4. `Ctrl + F5`.

## İmkanlar

- **Register / Login:** ad və soyad, e-poçt, şifrə və şifrə təkrarı yoxlanılır; şifrə bazada hash (PBKDF2 + salt) kimi saxlanılır; e-poçt böyük-kiçik hərfdən asılı olmayaraq unikaldır.
- **Tour:** CRUD, `SearchTours`, `FilterTours` (istiqamət, qiymət aralığı, tarix aralığı, ASC/DESC), `GetAvailableSeats`, `GetMostBookedTours`.
- **Booking:** CRUD, `GetBookingsByTour`, `SearchBookings`, `FilterBookings` (status, tarix aralığı, ASC/DESC), `CancelBooking`.
- Aktiv yerlərin cəmi turun tutumunu keçə bilməz; ləğv edilmiş rezervasiya bazada tarixçə kimi qalır.
- Bütün səhv girişlər və exception-lar tutulur, proqram çökmür.
