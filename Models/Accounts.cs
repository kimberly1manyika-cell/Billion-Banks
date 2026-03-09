using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Billion_Banks.Models
{
    public class Accounts
    {
        public int AccountID { get; set; }
        public int CoustomersID { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public decimal AvailableBalance { get; set; }
        public bool IsActive { get; set; }

        public Accounts()

        {
            IsActive = true;
            AccountType = string.Empty;
        }

    }
}