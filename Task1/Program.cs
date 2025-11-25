using System;
using BankApp; // Reference to the BankAccount class namespace

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a bank account with initial balance
            BankAccount myAccount = new BankAccount("ACC123456", 1000);

            // Display account number
            Console.WriteLine($"Account Number: {myAccount.AccountNumber}");
            Console.WriteLine($"Initial Balance: {myAccount.Balance:C}");

            // Deposit money
            myAccount.Deposit(500);

            // Withdraw money
            myAccount.Withdraw(300);

            // Display remaining balance
            Console.WriteLine($"Final Balance: {myAccount.Balance:C}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
