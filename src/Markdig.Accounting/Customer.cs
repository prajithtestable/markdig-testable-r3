using System;

namespace Markdig.Accounting
{
    /// <summary>Customer record used by the accounting fixture (fields named as a real system would; all data invented).</summary>
    public class Customer
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Ssn { get; set; }
        public string Dob { get; set; }
        public DateTime Joined { get; set; }
    }
}
