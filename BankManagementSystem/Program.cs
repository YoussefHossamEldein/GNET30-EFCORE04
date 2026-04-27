using BankManagementSystem.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using BankManagementSystem.Models;
namespace BankManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            while(true)
            {
                Console.Clear();
                Console.WriteLine("=======================================");
                Console.WriteLine("        National BankAccount           ");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Add a new customer");
                Console.WriteLine("2. Open a new account fpr a customer");
                Console.WriteLine("3. Update Account Status (Active / Closed)");
                Console.WriteLine("4. Remove an account from a customer");
                Console.WriteLine("5. List Customers");
                Console.WriteLine("0. Exit");
                Console.Write("Enter Choice: ");
                var choice = Console.ReadLine();
                try
                {

                switch(choice)
                {
                    case "1": 
                            AddCustomer(context);
                            break;
                    case "2": 
                            OpenAccount(context);
                            break;
                    case "3":
                            UpdateAccountStatus(context);
                            break;
                    case "4":
                            RemoveAnAccountFromCustomer(context);
                            break;
                    case "5":
                            ListCustomers(context);
                            break;
                    case "0":return;
                    default: Console.WriteLine("Invalid"); break;
                }
            } catch(Exception ex)
                {
                    Console.WriteLine($"Error {ex.Message}");
                }
                Pause();
            }


        }
        public static void Pause()
        {
            Console.WriteLine("\nPress Any Key To Continue");
            Console.ReadKey();
        }
        public static void AddCustomer(AppDbContext context)
        {
            DateTime dob;
            Console.Write("Full Name: ");
            string name = Console.ReadLine();

            Console.Write("National ID: ");
            string nationalId = Console.ReadLine();

            Console.Write("DOB (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out  dob))
                throw new Exception("Invalid Date");

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Phone: ");
            string phone = Console.ReadLine();

            Console.Write("Address: ");
            string address = Console.ReadLine();

            Console.Write("Customer Type (1 = Individual, 2 = Business): ");
            int typeInput = int.Parse(Console.ReadLine());
            var customer = new Customer
            {
                FullName = name,
                NationalId = nationalId,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                DateOfBirth = dob
            };
            context.Customers.Add(customer);
            context.SaveChanges();
            Console.WriteLine("Customer Added Successfully.");
                
        }
        public static void OpenAccount(AppDbContext context)
        {
           
                Console.Write("Account Number: ");
                string accNumber = Console.ReadLine();

                Console.Write("Customer ID: ");
                int customerId = int.Parse(Console.ReadLine());

                var customer = context.Customers.Find(customerId);
                if (customer == null)
                    throw new Exception("Customer not found.");

                var account = new Account
                {
                    AccountNumber = accNumber
                };

                context.Accounts.Add(account);
                context.SaveChanges();

            var relation = new CustomersAccounts
            {
                CustomerId = customerId,
                AccountId = account.AccountNumber,
                OwnershipStartDate = DateTime.Now,
                OwnershipType = OwnerShipType.Primary,
                AccountStatus = AccountStatus.Active
            };

                context.CustomersAccounts.Add(relation);
                context.SaveChanges();

                Console.WriteLine("Account created successfully.");
            }
        
        public static void UpdateAccountStatus(AppDbContext context)
        {
            static void UpdateAccountStatus(AppDbContext context)
            {
                Console.Write("Account Number: ");
                string accNumber = Console.ReadLine();

                Console.Write("Customer ID: ");
                int customerId = int.Parse(Console.ReadLine());

                var relation = context.CustomersAccounts
                    .FirstOrDefault(ca => ca.CustomerId == customerId &&
                                          ca.Account.AccountNumber == accNumber);

                if (relation == null)
                    throw new Exception("Relation not found.");

                relation.AccountStatus = relation.AccountStatus == AccountStatus.Active
                    ? AccountStatus.Closed
                    : AccountStatus.Active;

                context.SaveChanges();

                Console.WriteLine("Account status updated.");
            }
        }
        public static void RemoveAnAccountFromCustomer(AppDbContext context)
        {
         
                Console.Write("Account Number: ");
                string accNumber = Console.ReadLine();

                Console.Write("Customer ID: ");
                int customerId = int.Parse(Console.ReadLine());

                var relation = context.CustomersAccounts
                    .FirstOrDefault(ca => ca.CustomerId == customerId &&ca.Account.AccountNumber == accNumber);

                if (relation == null)
                    throw new Exception("Relation not found.");

                context.CustomersAccounts.Remove(relation);
                context.SaveChanges();

                Console.WriteLine("Account removed from customer.");
            
        }
        public static void ListCustomers(AppDbContext context)
        {
            var customers = context.Customers.Include(c => c.CustomersAccounts).ThenInclude(ca => ca.Account).ToList();
            foreach(var c in customers)
            {
                Console.WriteLine($"Customer : {c.FullName}");
                foreach(var ca in c.CustomersAccounts)
                {
                    Console.WriteLine($"Account Number : {ca.Account.AccountNumber} | Account Type : {ca.Account.AccountType} ");
                }
            }

        }
    }
}
