using System.Collections.Generic;
using Markdig.Accounting.Posting;

namespace Markdig.Accounting.Settlement
{
    /// <summary>Settlement helpers (uses Posting: a namespace cycle on purpose).</summary>
    public static class SettlementService
    {
        public static decimal PendingTotal(List<decimal> entries)
        {
            decimal negatives = 0m;
            foreach (decimal e in entries)
            {
                if (e < 0m)
                {
                    negatives += e;
                }
            }
            return decimal.Round(PostingService.OpeningBalance() + negatives, 2);
        }
    }
}
