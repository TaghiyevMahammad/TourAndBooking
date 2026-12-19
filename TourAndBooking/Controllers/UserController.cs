using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services;
using Service.Services.IServices;
using TourAndBooking.Helpers;

namespace TourAndBooking.Controllers
{
    public class UserController
    {
        private readonly IUserService _userService;

        public UserController()
        {
            _userService = new UserService();
        }

        public void Register()
        {
            string fullName;

            while (true)
            {
                fullName = ConsoleInput.ReadText(Messages.EnterFullName, Messages.EmptyFullName);

                if (InputValidator.IsValid(() => _userService.ValidateFullName(fullName)))
                {
                    break;
                }
            }

            string email;

            while (true)
            {
                email = ConsoleInput.ReadText(Messages.EnterEmail, Messages.EmptyEmail);

                if (InputValidator.IsValid(() => _userService.ValidateEmail(email)))
                {
                    break;
                }
            }

            string password;

            while (true)
            {
                password = ConsoleInput.ReadPassword(Messages.EnterPassword);

                if (InputValidator.IsValid(() => _userService.ValidatePassword(password)))
                {
                    break;
                }
            }

            string confirmPassword;

            while (true)
            {
                confirmPassword = ConsoleInput.ReadPassword(Messages.EnterConfirmPassword);

                if (InputValidator.IsValid(() => _userService.ValidateConfirmPassword(password, confirmPassword)))
                {
                    break;
                }
            }

            _userService.Register(fullName, email, password, confirmPassword);

            ConsolePrinter.Success(Messages.RegisterSuccess);
        }

        public User? Login()
        {
            string email = ConsoleInput.ReadOptionalText(Messages.EnterEmail) ?? "";
            string password = ConsoleInput.ReadPassword(Messages.EnterPassword);

            try
            {
                User user = _userService.Login(email, password);

                ConsolePrinter.Success(Messages.Welcome + user.FullName + "!");

                return user;
            }
            catch (LoginFailedException ex)
            {
                ConsolePrinter.Error(ex.Message);

                return null;
            }
        }
    }
}
