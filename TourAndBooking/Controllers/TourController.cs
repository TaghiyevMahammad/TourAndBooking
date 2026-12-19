using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;
using TourAndBooking.Helpers;

namespace TourAndBooking.Controllers
{
    public class TourController
    {
        private readonly ITourService _tourService;

        public TourController()
        {
            _tourService = new TourService();
        }

        public void Create()
        {
            string name;

            do
            {
                name = ConsoleInput.ReadText(Messages.EnterTourName, Messages.EmptyName);
            }
            while (!InputValidator.IsValid(() => _tourService.ValidateName(name)));

            string destination;

            do
            {
                destination = ConsoleInput.ReadText(Messages.EnterDestination, Messages.EmptyDestination);
            }
            while (!InputValidator.IsValid(() => _tourService.ValidateDestination(destination)));

            DateTime startDate;

            do
            {
                startDate = ConsoleInput.ReadDate(Messages.EnterStartDate);
            }
            while (!InputValidator.IsValid(() => _tourService.ValidateStartDate(startDate)));

            decimal price;

            do
            {
                price = ConsoleInput.ReadPrice(Messages.EnterPrice);
            }
            while (!InputValidator.IsValid(() => _tourService.ValidatePrice(price)));

            int capacity = ConsoleInput.ReadPositiveNumber(Messages.EnterCapacity);

            _tourService.Create(name, destination, startDate, price, capacity);

            ConsolePrinter.Success(Messages.TourCreated);
        }

        public void GetAll()
        {
            ShowList(_tourService.GetAll(), Messages.TourListEmpty);
        }

        public void GetById()
        {
            int id = ConsoleInput.ReadId(Messages.EnterTourId);

            Tour tour = _tourService.GetById(id);

            ConsolePrinter.Info(tour.ToInfo());
            ConsolePrinter.Info(Messages.AvailableSeats + _tourService.GetAvailableSeats(id));
        }

        public void Update()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.TourListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterTourId);
            Tour tour = _tourService.GetById(id);

            ConsolePrinter.Info(Messages.SelectedItem);
            ConsolePrinter.Info(tour.ToInfo());
            ConsolePrinter.Warning(Messages.UpdateHint);

            string? name;

            do
            {
                name = ConsoleInput.ReadOptionalText(Messages.EnterTourName);
            }
            while (name != null && !InputValidator.IsValid(() => _tourService.ValidateName(name)));

            string? destination;

            do
            {
                destination = ConsoleInput.ReadOptionalText(Messages.EnterDestination);
            }
            while (destination != null && !InputValidator.IsValid(() => _tourService.ValidateDestination(destination, id)));

            DateTime? startDate;

            do
            {
                startDate = ConsoleInput.ReadOptionalDate(Messages.EnterStartDate);
            }
            while (startDate != null && !InputValidator.IsValid(() => _tourService.ValidateStartDate(startDate.Value, tour.StartDate)));

            decimal? price;

            do
            {
                price = ConsoleInput.ReadOptionalPrice(Messages.EnterPrice);
            }
            while (price != null && !InputValidator.IsValid(() => _tourService.ValidatePrice(price.Value)));

            int? capacity;

            do
            {
                capacity = ConsoleInput.ReadOptionalPositiveNumber(Messages.EnterCapacity);
            }
            while (capacity != null && !InputValidator.IsValid(() => _tourService.ValidateCapacity(capacity.Value, id)));

            if (name == null && destination == null && startDate == null && price == null && capacity == null)
            {
                ConsolePrinter.Warning(Messages.NothingChanged);
                return;
            }

            _tourService.Update(
                id,
                name ?? tour.Name,
                destination ?? tour.Destination,
                startDate ?? tour.StartDate,
                price ?? tour.Price,
                capacity ?? tour.Capacity);

            ConsolePrinter.Success(Messages.TourUpdated);
        }

        public void Delete()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.TourListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterTourId);
            Tour tour = _tourService.GetById(id);

            ConsolePrinter.Info(Messages.SelectedItem);
            ConsolePrinter.Info(tour.ToInfo());

            if (!ConsoleInput.ReadYesNo(Messages.DeleteTourQuestion))
            {
                ConsolePrinter.Warning(Messages.OperationCancelled);
                return;
            }

            _tourService.Delete(id);

            ConsolePrinter.Success(Messages.TourDeleted);
        }

        public void SearchTours()
        {
            string keyword = ConsoleInput.ReadText(Messages.EnterKeyword, Messages.EmptyKeyword);

            ShowList(_tourService.SearchTours(keyword), Messages.NothingFound);
        }

        public void FilterTours()
        {
            string? destination = ConsoleInput.ReadOptionalText(Messages.EnterFilterDestination);
            decimal? minPrice = ConsoleInput.ReadOptionalPrice(Messages.EnterMinPrice);
            decimal? maxPrice = ConsoleInput.ReadOptionalPrice(Messages.EnterMaxPrice);
            DateTime? startFrom = ConsoleInput.ReadOptionalDate(Messages.EnterStartFrom);
            DateTime? startTo = ConsoleInput.ReadOptionalDate(Messages.EnterStartTo);
            bool ascending = ConsoleInput.ReadSortOrder();

            ShowList(_tourService.FilterTours(destination, minPrice, maxPrice, startFrom, startTo, ascending), Messages.NothingFound);
        }

        public void GetAvailableSeats()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.TourListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterTourId);

            ConsolePrinter.Info(Messages.AvailableSeats + _tourService.GetAvailableSeats(id));
        }

        public void GetMostBookedTours()
        {
            int topCount = ConsoleInput.ReadPositiveNumber(Messages.EnterTopCount);

            List<MostBookedTour> tours = _tourService.GetMostBookedTours(topCount);

            if (tours.Count == 0)
            {
                ConsolePrinter.Warning(Messages.NoBookedTours);
                return;
            }

            foreach (MostBookedTour tour in tours)
            {
                ConsolePrinter.Info(tour.ToInfo());
            }
        }

        private void ShowList(List<Tour> tours, string emptyMessage)
        {
            if (tours.Count == 0)
            {
                ConsolePrinter.Warning(emptyMessage);
                return;
            }

            foreach (Tour tour in tours)
            {
                ConsolePrinter.Info(tour.ToInfo());
            }
        }
    }
}
