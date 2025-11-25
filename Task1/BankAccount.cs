using System;

namespace BankApp
{
    public class BankAccount
    {
        // Private fields
        private string accountNumber;
        private double balance;

        // Constructor
        public BankAccount(string accNumber, double initialBalance)
        {
            if (initialBalance <= 0)
                throw new ArgumentException("Initial balance must be greater than 0.");

            accountNumber = accNumber;
            balance = initialBalance;
        }

        // Read-only property: AccountNumber
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Read-only property: Balance with private setter
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                    balance = value;
                else
                    throw new ArgumentException("Balance cannot be negative or zero.");
            }
        }

        // Deposit method
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than zero.");
                return;
            }

            balance += amount;
            Console.WriteLine($"Deposited: {amount:C}. New Balance: {balance:C}");
        }

        // Withdraw method
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than zero.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance for this withdrawal.");
                return;
            }

            balance -= amount;
            Console.WriteLine($"Withdrawn: {amount:C}. Remaining Balance: {balance:C}");
        }
    }
}
