using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Attributes
{
    public class PriceRangeAttribute : ValidationAttribute
    {
        private readonly string _minPriceProperty;

        public PriceRangeAttribute(string minPriceProperty)
        {
            _minPriceProperty = minPriceProperty;
            ErrorMessage = "El precio máximo no puede ser menor que el precio mínimo";
        }


        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var minPriceProperty = validationContext.ObjectType.GetProperty(_minPriceProperty);

            if (minPriceProperty != null) {
                var minPriceValue = (decimal?)minPriceProperty.GetValue(validationContext.ObjectInstance);
                var maxPriceValue = (decimal?)value;

                if ((minPriceValue.HasValue && maxPriceValue.HasValue) && maxPriceValue < minPriceValue)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }

            return ValidationResult.Success;
        }
    }
}
