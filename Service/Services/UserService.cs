using System.Text.RegularExpressions;
using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Helpers.Security;
using Service.Services.IServices;

namespace Service.Services
{
    public class UserService : IUserService
    {
        private const int MaxFullNameLength = 100;
        private const int MaxEmailLength = 150;
        private const int MinPasswordLength = 8;
        private const string AzerbaijaniLetters = "abcçdeəfgğhxıijkqlmnoöprsştuüvyzABCÇDEƏFGĞHXIİJKQLMNOÖPRSŞTUÜVYZ";
        private const string EmailPattern = @"^[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,}$";

        private readonly IUserRepository _userRepository;

        public UserService()
        {
            _userRepository = new UserRepository();
        }

        public void Register(string fullName, string email, string password, string confirmPassword)
        {
            ValidateFullName(fullName);
            ValidateEmail(email);
            ValidatePassword(password);
            ValidateConfirmPassword(password, confirmPassword);

            User user = new User();
            user.FullName = CleanFullName(fullName);
            user.Email = CleanEmail(email);
            user.PasswordHash = PasswordHasher.Hash(password);

            _userRepository.Create(user);
        }

        public User Login(string email, string password)
        {
            if (email.IsEmpty() || password.IsEmpty())
            {
                throw new LoginFailedException(Messages.WrongEmailOrPassword);
            }

            User? user = _userRepository.GetByEmail(CleanEmail(email));

            if (user == null || !PasswordHasher.Verify(password, user.PasswordHash))
            {
                throw new LoginFailedException(Messages.WrongEmailOrPassword);
            }

            return user;
        }

        public void ValidateFullName(string fullName)
        {
            if (fullName.IsEmpty())
            {
                throw new EmptyValueException(Messages.EmptyFullName);
            }

            string cleanName = CleanFullName(fullName);

            foreach (char symbol in cleanName)
            {
                if (char.IsDigit(symbol))
                {
                    throw new InvalidValueException(Messages.FullNameHasDigit);
                }
            }

            string[] parts = cleanName.Split(' ');

            if (parts.Length < 2)
            {
                throw new InvalidValueException(Messages.FullNameMustHaveTwoParts);
            }

            foreach (string part in parts)
            {
                if (!IsValidNamePart(part))
                {
                    throw new InvalidValueException(Messages.FullNameInvalidSymbol);
                }
            }

            if (cleanName.Length > MaxFullNameLength)
            {
                throw new InvalidValueException(Messages.FullNameTooLong);
            }
        }

        public void ValidateEmail(string email)
        {
            if (email.IsEmpty())
            {
                throw new EmptyValueException(Messages.EmptyEmail);
            }

            string cleanEmail = CleanEmail(email);

            if (cleanEmail.Length > MaxEmailLength)
            {
                throw new InvalidValueException(Messages.EmailTooLong);
            }

            if (!Regex.IsMatch(cleanEmail, EmailPattern)
                || cleanEmail.Contains("..")
                || cleanEmail.StartsWith(".")
                || cleanEmail.Contains(".@")
                || cleanEmail.Contains("@."))
            {
                throw new InvalidValueException(Messages.InvalidEmail);
            }

            if (_userRepository.GetByEmail(cleanEmail) != null)
            {
                throw new AlreadyExistsException(Messages.EmailAlreadyExists);
            }
        }

        public void ValidatePassword(string password)
        {
            if (password.IsEmpty())
            {
                throw new EmptyValueException(Messages.EmptyPassword);
            }

            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;

            foreach (char symbol in password)
            {
                if (char.IsUpper(symbol))
                {
                    hasUpper = true;
                }
                else if (char.IsLower(symbol))
                {
                    hasLower = true;
                }
                else if (char.IsDigit(symbol))
                {
                    hasDigit = true;
                }
                else if (!char.IsWhiteSpace(symbol))
                {
                    hasSpecial = true;
                }
            }

            if (password.Length < MinPasswordLength || !hasUpper || !hasLower || !hasDigit || !hasSpecial)
            {
                throw new InvalidValueException(Messages.WeakPassword);
            }
        }

        public void ValidateConfirmPassword(string password, string confirmPassword)
        {
            if (confirmPassword.IsEmpty())
            {
                throw new EmptyValueException(Messages.EmptyConfirmPassword);
            }

            if (password != confirmPassword)
            {
                throw new InvalidValueException(Messages.PasswordsDoNotMatch);
            }
        }

        private string CleanFullName(string fullName)
        {
            string[] parts = fullName.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            return string.Join(" ", parts);
        }

        private string CleanEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private bool IsValidNamePart(string part)
        {
            if (!IsAzerbaijaniLetter(part[0]) || !IsAzerbaijaniLetter(part[part.Length - 1]))
            {
                return false;
            }

            for (int i = 0; i < part.Length; i++)
            {
                char symbol = part[i];

                if (IsAzerbaijaniLetter(symbol))
                {
                    continue;
                }

                if ((symbol == '-' || symbol == '\'') && IsAzerbaijaniLetter(part[i + 1]))
                {
                    continue;
                }

                return false;
            }

            return true;
        }

        private bool IsAzerbaijaniLetter(char symbol)
        {
            return AzerbaijaniLetters.Contains(symbol);
        }
    }
}
