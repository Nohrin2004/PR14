using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace PR12.ValidationRules
{
    public class DateTimeValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "Дата и время не могут быть пустыми");
            }


            if (value is DateTime dateTime)
            {
                if (dateTime < DateTime.Now)
                {
                    return new ValidationResult(false, "Дата и время не могут быть ранее текущей даты");
                }

            }
            else
            {
                return new ValidationResult(false, "Некорректный формат даты и времени");
            }

            return ValidationResult.ValidResult;
        }
    }
}
