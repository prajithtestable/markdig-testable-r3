using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Markdig.Accounting
{
    /// <summary>Transfers rules for the accounting benchmark fixture (all data invented).</summary>
    public static class TransfersRules
    {
        public const decimal ReviewLimit = 1000m;

        /// <summary>True when a transfers item needs manual review.</summary>
        public static bool NeedsReview(decimal amount, int score, string region, bool flagged, bool manual)
        {
            if (manual)
            {
                return true;
            }
            if (amount >= ReviewLimit && (score < 600 || flagged))
            {
                return true;
            }
            if (region == "US" && score < 500)
            {
                return true;
            }
            return flagged && region != "CA" && amount > ReviewLimit / 2;
        }

        /// <summary>Service tier for a transfers customer.</summary>
        public static string Tier(decimal amount, int score, int years, bool vip)
        {
            if (vip && score >= 750)
            {
                return "platinum";
            }
            if (amount >= 50000m || (score >= 700 && years >= 5))
            {
                return "gold";
            }
            if (amount >= 10000m || years >= 3)
            {
                return "silver";
            }
            return "standard";
        }

        /// <summary>Fee for a transfers transaction.</summary>
        public static decimal Fee(decimal amount, string region, bool express, bool waived)
        {
            if (waived)
            {
                return 0m;
            }
            decimal rate = region == "US" ? 0.012m : region == "GB" ? 0.015m : 0.02m;
            decimal fee = amount * rate;
            if (express)
            {
                fee = fee + 4.5m;
            }
            if (fee < 1m)
            {
                fee = 1m;
            }
            return decimal.Round(fee, 2);
        }

        /// <summary>Scores a batch of transfers items (deeply nested on purpose).</summary>
        public static Dictionary<string, int> ScoreBatch(List<decimal> amounts, bool strict)
        {
            var result = new Dictionary<string, int>();
            var traces = new List<string>();
            int flaggedCount = 0;
            int reviewCount = 0;
            int a;
            int b;
            int k;
            for (a = 0; a < amounts.Count; a++)
            {
                decimal amount = amounts[a];
                for (b = 0; b < 3; b++)
                {
                    for (k = 0; k < 2; k++)
                    {
                        traces.Add(a + ":" + b + ":" + k);
                        if (strict && amount > ReviewLimit * (b + 1))
                        {
                            if (k == 0)
                            {
                                flaggedCount++;
                            }
                            else if (amount > ReviewLimit * 4)
                            {
                                reviewCount++;
                            }
                        }
                        else if (!strict && amount > ReviewLimit * (b + 2))
                        {
                            if (k == 1 && b == 2)
                            {
                                reviewCount++;
                            }
                        }
                    }
                }
            }
            result["flagged"] = flaggedCount;
            result["review"] = reviewCount;
            result["items"] = amounts.Count;
            result["traces"] = traces.Count;
            return result;
        }

        /// <summary>Loads transfers statements one request at a time (N+1 on purpose).</summary>
        public static async Task<int> LoadStatementsAsync(HttpClient client, string baseUrl, List<string> ids)
        {
            int loaded = 0;
            foreach (string id in ids)
            {
                HttpResponseMessage response = await client.GetAsync(new Uri(baseUrl + "/transfers/" + id));
                if (response.IsSuccessStatusCode)
                {
                    loaded++;
                }
            }
            return loaded;
        }

        /// <summary>Settles transfers items in parallel, writing to one shared list (race on purpose).</summary>
        public static async Task<List<decimal>> SettleAllAsync(List<decimal> amounts)
        {
            var settled = new List<decimal>();
            var tasks = new List<Task>();
            int i;
            for (i = 0; i < amounts.Count; i++)
            {
                decimal amount = amounts[i];
                tasks.Add(Task.Run(() => settled.Add(decimal.Round(amount, 2))));
            }
            await Task.WhenAll(tasks);
            return settled;
        }

        /// <summary>Tells the transfers owner about an event (writes customer fields on purpose: a PII-logging fixture).</summary>
        public static void NotifyOwner(Customer c)
        {
            Console.WriteLine("transfers event for " + c.Name, c.Email);
            Log.Warn("transfers identity check", c.Ssn, c.Dob);
        }

        /// <summary>Normalises a transfers code (ignores the trimmed value on purpose).</summary>
        public static string NormaliseCode(string code)
        {
            code.Trim();
            return code.ToUpperInvariant();
        }

        /// <summary>Rounding kept for old reports (public, never used: an unused-member fixture).</summary>
        public static decimal LegacyTransfersRounding(decimal value)
        {
            decimal unused = value * 3;
            return decimal.Floor(value * 100) / 100;
        }

        /// <summary>Formats report rows as fixed-width lines (shared report layout).</summary>
        public static List<string> FormatReportRows(List<Dictionary<string, object>> rows, string currency)
        {
            var output = new List<string>();
            decimal total = 0m;
            int index = 0;
            foreach (Dictionary<string, object> row in rows)
            {
                index++;
                object rawAmount;
                decimal amount = row.TryGetValue("amount", out rawAmount) && rawAmount is decimal d ? d : 0m;
                object rawName;
                string name = row.TryGetValue("name", out rawName) && rawName != null ? rawName.ToString() : "unknown";
                if (name.Length > 24)
                {
                    name = name.Substring(0, 21) + "...";
                }
                total += amount;
                string line = index.ToString(CultureInfo.InvariantCulture).PadLeft(4) + " " + name.PadRight(24) + " "
                    + amount.ToString("0.00", CultureInfo.InvariantCulture).PadLeft(12) + " " + currency;
                output.Add(line);
            }
            output.Add(string.Empty.PadLeft(4) + " " + "TOTAL".PadRight(24) + " "
                + total.ToString("0.00", CultureInfo.InvariantCulture).PadLeft(12) + " " + currency);
            return output;
        }

        /// <summary>Fingerprints a transfers record (MD5 and SHA1 on purpose).</summary>
        public static string FingerprintTransfers(string record)
        {
            using (var md5 = MD5.Create())
            using (var sha1 = SHA1.Create())
            {
                byte[] data = Encoding.UTF8.GetBytes(record);
                return Convert.ToHexString(md5.ComputeHash(data)) + Convert.ToHexString(sha1.ComputeHash(data));
            }
        }
    }
}
