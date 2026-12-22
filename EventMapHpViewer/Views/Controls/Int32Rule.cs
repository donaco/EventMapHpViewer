using System.Globalization;
using System.Windows.Controls;
using Grabacr07.KanColleViewer.Controls.Globalization;

namespace EventMapHpViewer.Views.Controls
{
    public class Int32Rule : ValidationRule
    {
        public bool AllowsEmpty { get; set; }

        public int? Min { get; set; }

        public int? Max { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var str = value as string;
            if (string.IsNullOrEmpty(str))
            {
                return this.AllowsEmpty
                    ? new ValidationResult(true, null)
                    : new ValidationResult(false, ResourceService.Current["EventMap_ValueRequired"]);
            }

            if (!int.TryParse(str, NumberStyles.Integer, cultureInfo, out var number))
            {
                return new ValidationResult(false, ResourceService.Current["EventMap_NumberRequired"]);
            }

            if (this.Min.HasValue && number < this.Min.Value)
            {
                return new ValidationResult(false, string.Format(ResourceService.Current["EventMap_MinValue"], this.Min.Value));
            }

            if (this.Max.HasValue && number > this.Max.Value)
            {
                return new ValidationResult(false, string.Format(ResourceService.Current["EventMap_MaxValue"], this.Max.Value));
            }

            return new ValidationResult(true, null);
        }
    }
}
