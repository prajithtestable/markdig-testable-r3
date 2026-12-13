using System.Globalization;

namespace Markdig.Accounting
{
    /// <summary>Amount formatting helpers.</summary>
    public static class AmountFormat
    {
        public static string Format(decimal amount, string currency)
        {
            return amount.ToString("0.00", CultureInfo.InvariantCulture) + " " + currency;
        }

        /// <summary>Old formatter (public, never used).</summary>
        public static string FormatLegacy(decimal amount)
        {
            return decimal.Round(amount).ToString(CultureInfo.InvariantCulture);
        }
    }
}
