using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    internal class Account
    {
        public string AccountNumber { get;  set; }
        public decimal CurrentBalance { get;   set; }
        public string AccountType { get;   set; }
        public DateOnly OpeningDate { get;  set; }
        /* one-to-many branch-accounts relationship */
        public Branch Branch { get; set; } //navigation property for one-to-many branch-accounts Relationship
        public int BranchId { get; set; } //foreign key for one-to-many branch-accounts relationship
        public AccountStatus AccountStatus { get; set; }
        public ICollection<CustomersAccounts> CustomersAccounts { get; set; } //navigation property for m-m relationship
        public ICollection<Transaction> Transactions { get; set; } 

    }
}
