using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    /* a table for many-to-many Customers Accounts Relationship */
    internal class CustomersAccounts
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public string AccountId { get; set; }
        public Account Account { get; set; }
        public DateTime OwnershipStartDate { get; set; }

        public OwnerShipType OwnershipType { get; set; } 

        public AccountStatus AccountStatus { get; set; } 
    }
}
