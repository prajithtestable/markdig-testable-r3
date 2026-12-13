using System.Collections.Generic;
using Markdig.Accounting.Posting;

namespace Markdig.Tests.Accounting
{
    [TestFixture]
    public class PostingTests
    {
        [Test]
        public void PostsEntriesWithThePendingTotal()
        {
            Assert.That(PostingService.PostEntries(new List<decimal> { 10m, -5m, 20m }), Is.EqualTo(25m + 1245m));
        }
    }
}
