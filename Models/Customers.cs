//EDUV9318080 
//KIMBERLY MANYIKA
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Billion_Banks.Models
{
    public class Customers
    {
        public int CustomersID {  get; set; }
        public string Email {  get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string SecurityQuestion { get; set; }
        public string ContactDetails { get; set; }
        public DateTime DateRegistered {  get; set; }   
        public string SecurityAnswer { get; set; }
        public bool IsActive { get; set; }

        public Customers()
        {
            DateRegistered = DateTime.Now;
            IsActive = true;
        }
    }
    
}