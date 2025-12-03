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
    public class EmailValidate : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string email = value.ToString().Trim();
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult(false, "Email не может быть пустым");
            }

            if (!email.Contains("@"))
            {
                return new ValidationResult(false, "Email должен содержать символ @");
            }

            if (!Regex.IsMatch(email, emailPattern))
            {
                return new ValidationResult(false, "Некорректный формат email");
            }

            if (email.Contains(email.ToLower()))
            {
                return new ValidationResult(false, "Email уже существует");
            }
            return ValidationResult.ValidResult;
        }
    }
}
