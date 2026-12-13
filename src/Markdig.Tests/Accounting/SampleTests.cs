using Markdig.Accounting;

namespace Markdig.Tests.Accounting
{
    [TestFixture]
    public class SampleTests
    {
        [Test]
        public void SamplesHaveEightFields()
        {
            Assert.That(CustomerSamples.Rows.Length, Is.EqualTo(120));
            foreach (string[] row in CustomerSamples.Rows)
            {
                Assert.That(row.Length, Is.EqualTo(8));
            }
        }

        [Test]
        public void NotifyOwnerLogs()
        {
            int before = Log.Count;
            var c = new Customer { Name = "Test Person", Email = "test.person@example.com", Ssn = "000-00-0000", Dob = "1970-01-01" };
            LedgerRules.NotifyOwner(c);
            Assert.That(Log.Count, Is.GreaterThan(before));
        }
    }
}
