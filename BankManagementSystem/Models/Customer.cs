using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    internal class Customer
    {
        [Key]
        public int Id { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public string CustomerType { get; set; }
        public string NationalId { get; set; }

        public ICollection<CustomersAccounts> CustomersAccounts { get; set; } //navigation property for m-m relationship

    }
}
