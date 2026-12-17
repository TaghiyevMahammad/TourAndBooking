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
        public const string DestinationTooLong = "İstiqamət 100 simvoldan uzun ola bilməz.";
        public const string PriceMustBePositive = "Qiymət 0-dan böyük olmalıdır.";
        public const string PriceTooBig = "Qiymət 99999999,99 AZN-dən çox ola bilməz.";
        public const string CapacityMustBePositive = "Tutum 0-dan böyük olmalıdır.";
        public const string CapacityTooSmall = "Tutum aktiv rezervasiyalardakı yer sayından az ola bilməz. Tutulmuş yer: ";

        public const string BookingNotFound = "Bu Id ilə rezervasiya tapılmadı.";
        public const string EmptyCustomerName = "Müştərinin adı boş ola bilməz.";
        public const string CustomerNameMustHaveLetter = "Müştərinin adı ən azı 1 hərf ehtiva etməlidir.";
        public const string CustomerNameTooLong = "Müştərinin adı 100 simvoldan uzun ola bilməz.";
        public const string SeatCountMustBePositive = "Yer sayı 0-dan böyük olmalıdır.";
        public const string NotEnoughSeats = "Kifayət qədər boş yer yoxdur. Boş yer: ";
        public const string BookingAlreadyCancelled = "Bu rezervasiya artıq ləğv edilib.";
        public const string CancelledBookingCannotChange = "Ləğv edilmiş rezervasiya dəyişdirilə bilməz.";

        public const string WrongPriceRange = "Minimum qiymət maksimum qiymətdən böyük ola bilməz.";
        public const string WrongDateRange = "Başlanğıc tarix son tarixdən böyük ola bilməz.";
        public const string TopCountMustBePositive = "Nəticə sayı 0-dan böyük olmalıdır.";
    }
}
