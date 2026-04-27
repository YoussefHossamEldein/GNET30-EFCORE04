using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    internal class Branch
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        /* Relationship one-to-one branch-manager */
        public Manager BranchManager { get; set; } //navigation property for 1-1 branch-manager relationship
        public int ManagerId { get; set; } //foreign key one - to - one relationship with branch

        public ICollection<Account> BranchAccounts { get; set; }
    }
}
