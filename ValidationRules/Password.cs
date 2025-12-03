using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace PR12.ValidationRules
{
    public class Password : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string password = value.ToString();
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult(false, "Пароль не может быть пустым");
            }

            if (password.Length < 8)
            {
                return new ValidationResult(false, "Пароль должен содержать не менее 8 символов");
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                return new ValidationResult(false, "Пароль должен содержать цифры");
            }

            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                return new ValidationResult(false, "Пароль должен содержать буквы в верхнем регистре");
            }

            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                return new ValidationResult(false, "Пароль должен содержать буквы в нижнем регистре");
            }
            return ValidationResult.ValidResult;
        }
    }
}
