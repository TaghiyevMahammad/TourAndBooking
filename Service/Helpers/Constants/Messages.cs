namespace Service.Helpers.Constants
{
    public static class Messages
    {
        public const string EmptyName = "Ad boş ola bilməz.";
        public const string NameMustHaveLetter = "Ad ən azı 1 hərf ehtiva etməlidir.";
        public const string NameTooLong = "Ad 100 simvoldan uzun ola bilməz.";

        public const string TourNotFound = "Bu Id ilə tur tapılmadı.";
        public const string TourHasBookings = "Bu turun rezervasiyaları var, ona görə silinə bilməz. Əvvəlcə rezervasiyaları silin.";
        public const string EmptyDestination = "İstiqamət boş ola bilməz.";
        public const string DestinationMustHaveLetter = "İstiqamət ən azı 1 hərf ehtiva etməlidir.";
        public const string DestinationHasDigit = "İstiqamətdə rəqəm ola bilməz.";
        public const string DestinationInvalidSymbol = "İstiqamətdə yalnız hərf, boşluq, defis (-) və apostrof (') ola bilər.";
        public const string DestinationTooLong = "İstiqamət 100 simvoldan uzun ola bilməz.";
        public const string PriceMustBePositive = "Qiymət 0-dan böyük olmalıdır.";
        public const string PriceTooBig = "Qiymət 99999999,99 AZN-dən çox ola bilməz.";
        public const string CapacityMustBePositive = "Tutum 0-dan böyük olmalıdır.";
        public const string CapacityTooSmall = "Tutum aktiv rezervasiyalardakı yer sayından az ola bilməz. Tutulmuş yer: ";

        public const string BookingNotFound = "Bu Id ilə rezervasiya tapılmadı.";
        public const string EmptyCustomerName = "Müştərinin adı boş ola bilməz.";
        public const string CustomerNameMustHaveLetter = "Müştərinin adı ən azı 1 hərf ehtiva etməlidir.";
        public const string CustomerNameHasDigit = "Müştərinin adında rəqəm ola bilməz.";
        public const string CustomerNameInvalidSymbol = "Müştərinin adında yalnız hərf, boşluq, defis (-) və apostrof (') ola bilər.";
        public const string CustomerNameTooLong = "Müştərinin adı 100 simvoldan uzun ola bilməz.";
        public const string SeatCountMustBePositive = "Yer sayı 0-dan böyük olmalıdır.";
        public const string NotEnoughSeats = "Kifayət qədər boş yer yoxdur. Boş yer: ";
        public const string BookingAlreadyCancelled = "Bu rezervasiya artıq ləğv edilib.";
        public const string CancelledBookingCannotChange = "Ləğv edilmiş rezervasiya dəyişdirilə bilməz.";

        public const string WrongPriceRange = "Minimum qiymət maksimum qiymətdən böyük ola bilməz.";
        public const string WrongDateRange = "Başlanğıc tarix son tarixdən böyük ola bilməz.";
        public const string TopCountMustBePositive = "Nəticə sayı 0-dan böyük olmalıdır.";

        public const string DestinationCannotChange = "Bu turun aktiv rezervasiyaları var, istiqaməti dəyişmək olmaz.";
        public const string DuplicateBooking = "Bu müştərinin bu turda artıq aktiv rezervasiyası var. Bir şəxs bir tur üçün yalnız 1 rezervasiya edə bilər.";
        public const string TourIsFull = "Bu turda boş yer qalmayıb.";
        public const string StartDateInPast = "Turun başlama tarixi keçmiş tarix ola bilməz.";

        public const string EmptyFullName = "Ad və soyad boş ola bilməz.";
        public const string FullNameHasDigit = "Ad və soyadda rəqəm ola bilməz.";
        public const string FullNameMustHaveTwoParts = "Ad və soyad daxil edin (ən azı iki hissə, məs: Aysel Məmmədova).";
        public const string FullNameInvalidSymbol = "Ad və soyadda yalnız Azərbaycan hərfləri, defis (-) və apostrof (') ola bilər. Defis və apostrof hərflərin arasında olmalıdır.";
        public const string FullNameTooLong = "Ad və soyad 100 simvoldan uzun ola bilməz.";
        public const string EmptyEmail = "E-poçt boş ola bilməz.";
        public const string InvalidEmail = "E-poçtun formatı yanlışdır (məs: aysel@gmail.com).";
        public const string EmailTooLong = "E-poçt 150 simvoldan uzun ola bilməz.";
        public const string EmailAlreadyExists = "Bu e-poçtla artıq hesab açılıb.";
        public const string EmptyPassword = "Şifrə boş ola bilməz.";
        public const string WeakPassword = "Şifrə ən azı 8 simvol olmalı, ən azı 1 böyük hərf, 1 kiçik hərf, 1 rəqəm və 1 xüsusi simvol (!@#$ və s.) içərməlidir.";
        public const string EmptyConfirmPassword = "Şifrənin təkrarı boş ola bilməz.";
        public const string PasswordsDoNotMatch = "Şifrə və onun təkrarı eyni deyil.";
        public const string WrongEmailOrPassword = "E-poçt və ya şifrə yanlışdır";

        public const string StartMenu =
@"
========== TUR REZERVASİYA SİSTEMİ ==========
 1 - Qeydiyyat (Register)
 2 - Giriş (Login)
 0 - Proqramdan çıxış
=============================================";

        public const string MainMenu =
@"
================ ƏSAS MENYU ================
 1 - Turlar
 2 - Rezervasiyalar
 0 - Hesabdan çıxış (Logout)
============================================";

        public const string TourMenu =
@"
================== TURLAR ==================
 1 - Tur yarat
 2 - Bütün turları göstər
 3 - Turu Id ilə göstər
 4 - Turu yenilə
 5 - Turu sil
 6 - Turları axtar (ad və ya istiqamət)
 7 - Turları filtrlə
 8 - Turun boş yerlərini göstər
 9 - Ən çox rezerv edilən turlar
 0 - Geri
============================================";

        public const string BookingMenu =
@"
=============== REZERVASİYALAR ===============
 1 - Rezervasiya yarat
 2 - Bütün rezervasiyaları göstər
 3 - Rezervasiyanı Id ilə göstər
 4 - Rezervasiyanı yenilə
 5 - Rezervasiyanı sil
 6 - Tura görə rezervasiyalar
 7 - Müştəri adına görə axtar
 8 - Rezervasiyaları filtrlə
 9 - Rezervasiyanı ləğv et
 0 - Geri
==============================================";

        public const string ChooseOption = "Seçiminizi daxil edin: ";
        public const string WrongChoice = "Belə seçim yoxdur. Menyudakı rəqəmlərdən birini daxil edin.";
        public const string Goodbye = "Proqram bağlandı. Sağ olun!";
        public const string LoggedOut = "Hesabdan çıxdınız.";
        public const string Welcome = "Xoş gəldiniz, ";
        public const string PressAnyKey = "Davam etmək üçün istənilən düyməyə basın...";
        public const string UnexpectedError = "Gözlənilməz xəta baş verdi: ";

        public const string EnterFullName = "Ad və soyad: ";
        public const string EnterEmail = "E-poçt: ";
        public const string EnterPassword = "Şifrə: ";
        public const string EnterConfirmPassword = "Şifrənin təkrarı: ";
        public const string RegisterSuccess = "Hesab uğurla yaradıldı. İndi giriş edə bilərsiniz.";

        public const string EnterTourName = "Turun adı: ";
        public const string EnterDestination = "İstiqamət: ";
        public const string EnterStartDate = "Başlama tarixi (gg.aa.iiii, məs: 25.01.2027): ";
        public const string EnterPrice = "Adambaşına qiymət (AZN, məs: 65,50): ";
        public const string EnterCapacity = "Ümumi yer sayı (tutum): ";
        public const string EnterTourId = "Turun Id-si: ";
        public const string EnterKeyword = "Açar söz: ";
        public const string EnterTopCount = "Neçə tur göstərilsin: ";
        public const string EnterFilterDestination = "İstiqamət (boş buraxsanız, nəzərə alınmayacaq): ";
        public const string EnterMinPrice = "Minimum qiymət (boş buraxıla bilər): ";
        public const string EnterMaxPrice = "Maksimum qiymət (boş buraxıla bilər): ";
        public const string EnterStartFrom = "Başlama tarixi - bu tarixdən (gg.aa.iiii, boş buraxıla bilər): ";
        public const string EnterStartTo = "Başlama tarixi - bu tarixədək (gg.aa.iiii, boş buraxıla bilər): ";
        public const string TourCreated = "Tur uğurla yaradıldı.";
        public const string TourUpdated = "Tur uğurla yeniləndi.";
        public const string TourDeleted = "Tur uğurla silindi.";
        public const string TourListEmpty = "Tur siyahısı boşdur.";
        public const string TourCreateFirst = "Rezervasiya üçün əvvəlcə tur yaradın.";
        public const string AvailableSeats = "Boş yer sayı: ";
        public const string NoBookedTours = "Hələ heç bir turda aktiv rezervasiya yoxdur.";
        public const string DeleteTourQuestion = "Turu silməkdən əminsiniz? (b - bəli / x - xeyr): ";

        public const string EnterCustomerName = "Müştərinin adı: ";
        public const string EnterSeatCount = "Yer sayı: ";
        public const string EnterBookingId = "Rezervasiyanın Id-si: ";
        public const string EnterSearchCustomer = "Müştərinin adı və ya adın bir hissəsi: ";
        public const string EnterStatus = "Status (1 - Active, 2 - Cancelled, boş buraxsanız hamısı): ";
        public const string EnterCreatedFrom = "Yaradılma tarixi - bu tarixdən (gg.aa.iiii, boş buraxıla bilər): ";
        public const string EnterCreatedTo = "Yaradılma tarixi - bu tarixədək (gg.aa.iiii, boş buraxıla bilər): ";
        public const string BookingCreated = "Rezervasiya uğurla yaradıldı.";
        public const string BookingUpdated = "Rezervasiya uğurla yeniləndi.";
        public const string BookingDeleted = "Rezervasiya uğurla silindi.";
        public const string BookingCancelled = "Rezervasiya ləğv edildi. Turda boş yer sayı: ";
        public const string BookingListEmpty = "Rezervasiya siyahısı boşdur.";
        public const string NoActiveBookings = "Ləğv ediləcək aktiv rezervasiya yoxdur.";
        public const string DeleteBookingQuestion = "Rezervasiyanı silməkdən əminsiniz? (b - bəli / x - xeyr): ";
        public const string CancelBookingQuestion = "Rezervasiyanı ləğv etməkdən əminsiniz? (b - bəli / x - xeyr): ";

        public const string EnterSortOrder = "Sıralama: 1 - ASC (azdan çoxa), 2 - DESC (çoxdan aza): ";
        public const string WrongSortOrder = "Yalnız 1 (ASC) və ya 2 (DESC) daxil edin.";
        public const string WrongStatus = "Yalnız 1 (Active), 2 (Cancelled) daxil edin və ya boş buraxın.";
        public const string UpdateHint = "Dəyişmək istəmədiyiniz sahəni boş buraxın, köhnə dəyər qalacaq.";
        public const string NothingChanged = "Heç bir dəyişiklik edilmədi.";
        public const string EmptyKeyword = "Açar söz boş ola bilməz.";
        public const string EmptySearchText = "Axtarış mətni boş ola bilməz.";
        public const string NothingFound = "Uyğun nəticə tapılmadı.";
        public const string OperationCancelled = "Əməliyyat ləğv edildi.";
        public const string SelectedItem = "Seçilmiş:";
        public const string WrongYesNo = "Yalnız b (bəli) və ya x (xeyr) daxil edin.";
        public const string WrongIdFormat = "Id müsbət tam ədəd olmalıdır.";
        public const string WrongPositiveNumber = "Müsbət tam ədəd daxil edin (məs: 5).";
        public const string WrongPriceFormat = "Qiymət müsbət rəqəm olmalıdır, ən çox 2 onluq rəqəmlə (məs: 65,50).";
        public const string WrongDateFormat = "Tarix gg.aa.iiii formatında və 2000-2100 illəri arasında olmalıdır (məs: 25.01.2027).";
    }
}
