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
   public class GroupNameValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string email = value.ToString().Trim();
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult(false, "Поле не может быть пустым");
            }

            if (email.Contains(email.ToLower()))
            {
                return new ValidationResult(false, "Группа уже существует");
            }
            return ValidationResult.ValidResult;
        }
    }
}
