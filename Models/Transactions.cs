using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Billion_Banks.Models
{
    public class Transactions
    {
        public int TransactionsID { get; set; }
        public int? SourceAccountsID { get; set; }
        //public int SourceAccountsID { get; set; 
        // public int CustomersID {  get; set; }
        // public string AccountsNumber { get; set; }
        //  public string AccountsType { get; set; }

        public int? ReceiverAccountsID { get; set; }

        public string TransactionsType { get; set; }
        public decimal TransactionAmount { get; set; }
        public string TransactionDescription { get; set; }
        public DateTime TransactionDate { get; set; }

        public Transactions()
        {
            TransactionDate = DateTime.Now;
            TransactionsType = "eWallet";
        }
    }

}