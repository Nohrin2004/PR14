using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace PR12.ValidationRules
{
    public class LoginValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var logininput = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(logininput))
            {
                return new ValidationResult(false, "Поле обязательно для заполнения");
            }

            if (logininput.Length < 2)
            {
                return new ValidationResult(false, "Должно быть не менее 2 символов");
            }

            if (!logininput.All(c => char.IsLetter(c) || c == '-' || c == ' '))
            {
                return new ValidationResult(false, "Допустимы только буквы, дефисы и пробелы");
            }

            return ValidationResult.ValidResult;
        }
    }
}
