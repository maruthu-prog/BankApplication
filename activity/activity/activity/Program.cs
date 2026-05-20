using System;
using System.Collections.Generic;

namespace LearnLists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount adam = new BankAccount();

            adam.AccountNumber = "1000A";

            adam.Deposit(2000.00m);
            adam.PrintStatement();

            adam.Deposit(1000.00m);
            adam.PrintStatement();

            Console.ReadKey();
        }
    }

    public class BankAccount
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; private set; }

        private List<Transaction> Transactions = new List<Transaction>();
        private int _nextTransactionId = 1;

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit must be positive.");

            Balance += amount;

            Transactions.Add(new Transaction
            {
                TransactionID = _nextTransactionId++,
                TransactionType = "Deposit",
                Date = DateTime.Now,
                Amount = amount,
                Balance = Balance
            });
        }

        public void PrintStatement()
        {
            foreach (var t in Transactions)
            {
                Console.WriteLine($"{t.Date:g} | {t.TransactionType} | Amount: {t.Amount} | Balance: {t.Balance}");
            }
        }
    }

    public class Transaction
    {
        public int TransactionID;
        public string TransactionType;
        public DateTime Date;
        public decimal Amount;
        public decimal Balance;
    }
}