using System.Collections.Generic;
using Markdig.Accounting.Settlement;

namespace Markdig.Accounting.Posting
{
    /// <summary>Posting helpers (uses Settlement, which uses Posting: a namespace cycle on purpose).</summary>
    public static class PostingService
    {
        public static decimal OpeningBalance()
        {
            return 1250m;
        }

        public static decimal PostEntries(List<decimal> entries)
        {
            decimal total = 0m;
            foreach (decimal e in entries)
            {
                total += e;
            }
            return total + SettlementService.PendingTotal(entries);
        }
    }
}
