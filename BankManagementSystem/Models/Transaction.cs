using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    internal class Transaction
    {
        public int TransactionNumber { get; set; }

        public DateOnly TransactionDate { get; set; }
        public decimal Amount { get; set; }

        public string TransactionType { get; set; }
        public string Note { get; set; }
        /* one-to-many accountTransactions relationship */
        public Account Account { get; set; } //navigation property for 1-m account transactions relationship
        public int AccountId { get; set; }
    }
}
