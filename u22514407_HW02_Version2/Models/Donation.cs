using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u22514407_HW02_Version2.Models
{
    public class Donation
    {
        public int DonationId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonationDate { get; set; } = DateTime.Now;
    }
}