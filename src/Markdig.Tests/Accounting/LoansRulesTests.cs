using System.Collections.Generic;
using Markdig.Accounting;

namespace Markdig.Tests.Accounting
{
    [TestFixture]
    public class LoansRulesTests
    {
        [Test]
        public void ReviewRules()
        {
            Assert.That(LoansRules.NeedsReview(1m, 800, "GB", false, true), Is.True);
            Assert.That(LoansRules.NeedsReview(1500m, 550, "GB", false, false), Is.True);
            Assert.That(LoansRules.NeedsReview(1500m - 1m, 550, "GB", false, false), Is.False);
            Assert.That(LoansRules.NeedsReview(1500m, 800, "GB", true, false), Is.True);
            Assert.That(LoansRules.NeedsReview(10m, 800, "CA", true, false), Is.False);
        }

        [Test]
        public void Tiers()
        {
            Assert.That(LoansRules.Tier(1m, 800, 0, true), Is.EqualTo("platinum"));
            Assert.That(LoansRules.Tier(60000m, 100, 0, false), Is.EqualTo("gold"));
            Assert.That(LoansRules.Tier(100m, 100, 3, false), Is.EqualTo("silver"));
            Assert.That(LoansRules.Tier(100m, 100, 1, false), Is.EqualTo("standard"));
        }

        [Test]
        public void Fees()
        {
            Assert.That(LoansRules.Fee(500m, "US", false, true), Is.EqualTo(0m));
            Assert.That(LoansRules.Fee(1000m, "GB", true, false), Is.GreaterThan(0m));
            Assert.That(LoansRules.Fee(10m, "DE", false, false), Is.GreaterThanOrEqualTo(1m));
        }

        [Test]
        public void Batch()
        {
            var amounts = new List<decimal>();
            for (int n = 0; n < 4; n++)
            {
                amounts.Add(1500m * (n + 1.5m));
            }
            Dictionary<string, int> score = LoansRules.ScoreBatch(amounts, true);
            Assert.That(score["items"], Is.EqualTo(4));
            Assert.That(score["flagged"], Is.GreaterThanOrEqualTo(0));
            var rows = new List<Dictionary<string, object>>();
            foreach (decimal amount in amounts)
            {
                rows.Add(new Dictionary<string, object> { { "amount", amount }, { "name", "loans item" } });
            }
            Assert.That(LoansRules.FormatReportRows(rows, "USD").Count, Is.EqualTo(5));
            Assert.That(LoansRules.SettleAllAsync(new List<decimal> { 1.234m, 2.345m }).Result.Count, Is.GreaterThan(0));
        }
    }
}
