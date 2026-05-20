using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Transactions;

namespace BankingApplication
{
    internal class Programs
    {
        //static void ShowWelcomeMessage()
        //{
        //    Console.WriteLine("------- Welcome to HNB -------");
        //    Console.WriteLine("your trusted bank");
        //}
        //static void ShowMenu()
        //{
        //    Console.WriteLine("******* menu ******* ");
        //    Console.WriteLine("1. ACCOUNT DEATAILS ");
        //    Console.WriteLine("2. BALANCE ");
        //    Console.WriteLine("3. DEPOSIT MONEY ");
        //    Console.WriteLine("4. WIYHDRAW MONEY ");
        //    Console.WriteLine("5. EXIT ");
        //}
        //static void ShowAccountDeatails()
        //{
        //    string bankname = "HATTON NATIONAL BANK";
        //    string accountHolder = "RAVIKUMAR";
        //    int accountNumber = 09678542;
        //    double accountbalance = 9565.75;
        //    int depost;
        //    int withdrawl;
        //}


        static void Main(string[] args)
        {
            bankaccount account1 = new bankaccount();


            while (true)
            {
                Console.WriteLine("1. BALANCE ");
                Console.WriteLine("2. DEPOSIT MONEY ");
                Console.WriteLine("3. WIYHDRAW MONEY ");
                Console.WriteLine("4. EXIT ");

                Console.WriteLine("Enter your choise (1-5): ");
                int choise = int.Parse(Console.ReadLine());


                switch (choise)
                {
                    case 1:
                        Console.WriteLine($"CURRENT BALANCE : ${account1.accountbalance:F2} ");
                        break;

                    case 2:
                        Console.WriteLine("Enter amount to deposit : $ ");
                        double depositAmount = double.Parse(Console.ReadLine()); ;
                        account1.Deposit(depositAmount);
                        break;

                    case 3:
                        Console.WriteLine("Enter amount to withdraw : $ ");
                        double withdrawAmount = double.Parse(Console.ReadLine());
                        account1.Withdrawl(withdrawAmount);
                        break;

                    case 4:
                        Console.WriteLine("Thank you ! EXIT ");
                        break;

                    default:
                        Console.WriteLine("! invalid choise ! please enter 1-4 ");
                        break;
                }



                account1.bankname = "HATTON NATIONAL BANK";
                account1.accountHolder = "RAVIKUMAR";
                account1.accountNumber = 09678542;


                Console.WriteLine("BANK NAME :" + account1.bankname);
                Console.WriteLine("ACCOUNT HOLDER :" + account1.accountHolder);
                Console.WriteLine("ACCOUNT NUMBER :" + account1.accountNumber);
                Console.WriteLine("ACCOUNT BALANCE :" + account1.accountbalance);

                ShowWelcomeMessage();
                ShowMenu();
                ShowAccountDeatails();

                double accountBalance = 9565.75;
                accountBalance = Depost(accountBalance);
                accountBalance = Withdrawl(accountBalance);
                Console.WriteLine($"Final Balance: {accountBalance}");



                static double Depost(double balance)

                {

                    Console.WriteLine("Enter amount to deposit : $ ");
                    double deposit = double.Parse(Console.ReadLine());
                    if (deposit > 0)
                    {
                        balance += deposit;

                        Console.WriteLine("Valid amount");
                        Console.WriteLine($"Updated balance: {balance}");
                    }
                    else
                    {
                        Console.WriteLine("Amount must be higher than 0");
                    }
                    return balance;
                }



                static double Withdrawl(double balance)

                {

                    Console.WriteLine("Enter amount to deposit : $ ");
                    double Withdrawl = double.Parse(Console.ReadLine());

                    if (Withdrawl > 0)
                    {
                        balance += Withdrawl;

                        Console.WriteLine("Valid amount");
                        Console.WriteLine($"Updated balance: {balance}");
                    }
                    else
                    {
                        Console.WriteLine("Amount must be higher than 0");
                    }
                    return balance;
                }



                static void ShowWelcomeMessage()
                {
                    Console.WriteLine("------- Welcome to HNB -------");
                    Console.WriteLine("your trusted bank");
                }


                static void ShowMenu()
                {
                    Console.WriteLine("******* menu ******* ");
                    Console.WriteLine("1. ACCOUNT DEATAILS ");
                    Console.WriteLine("2. BALANCE ");
                    Console.WriteLine("3. DEPOSIT MONEY ");
                    Console.WriteLine("4. WIYHDRAW MONEY ");
                    Console.WriteLine("5. EXIT ");
                }


                static void ShowAccountDeatails()
                {
                    string bankname = "HATTON NATIONAL BANK";
                    string accountHolder = "RAVIKUMAR";
                    int accountNumber = 09678542;
                    double accountbalance = 9565.75;
                    int deposit;
                    int withdrawl;
                }


                //Console.WriteLine("********************");s
                //Console.WriteLine("HATTON NATIONAL BANK");
                //Console.WriteLine("********************");

                //Console.WriteLine(" ");

                //Console.WriteLine("---------------");
                //Console.WriteLine("Welcome to HNB");
                //Console.WriteLine("---------------");

                //Console.WriteLine(" ");

                //Console.WriteLine("Press any key to continue...");

                //Console.WriteLine($"ACCOUNT HOLDER : {accountHolder}");
                //Console.WriteLine($"ACCOUNT NUMBER : {accountNumber}");
                //Console.WriteLine($"CURRENT BALANCE : {accountbalance}");

                //Console.WriteLine("Enter your opening balance : ");
                //double.TryParse(Console.ReadLine(), out double openingbalance);

                //decimal accountBalance = 9565.75m;
                //Console.WriteLine($"CURRENT BALANCE : ${accountbalance:F2} ");

                //    Console.WriteLine("******* menu ******* ");
                //    Console.WriteLine("1. ACCOUNT DEATAILS ");
                //    Console.WriteLine("2. BALANCE ");
                //    Console.WriteLine("3. DEPOSIT MONEY ");
                //    Console.WriteLine("4. WIYHDRAW MONEY ");
                //    Console.WriteLine("5. EXIT ");
                //    Console.WriteLine("Enter your choise (1-5): ");
                //    int.TryParse(Console.ReadLine(), out int choise);
                //    if (choise == 1)
                //    {
                //        Console.WriteLine($"ACCOUNT HOLDER : {accountHolder}");
                //        Console.WriteLine($"ACCOUNT NUMBER : {accountNumber}");
                //        Console.WriteLine($"CURRENT BALANCE : {accountbalance}");
                //    }
                //    else if (choise == 2)
                //    {
                //        Console.WriteLine($"CURRENT BALANCE : ${accountbalance:F2} ");
                //    }
                //    else if (choise == 3)
                //    {
                //        Console.WriteLine(" DEPOSIT MONEY ");
                //        Console.WriteLine("Enter amount to deposite : $ ");
                //       
                //    }
                //    else if (choise == 4)
                //    {
                //        Console.WriteLine("  WITHDRAW MONEY ");
                //        Console.WriteLine("Enter amount to withdraw : $ ");
                //    }
                //    else if (choise == 5)
                //    {
                //        Console.WriteLine("EXIT");
                //    }
                //    else
                //    {
                //        Console.WriteLine("! invalid choise ! please enter 1-5 ");
                //    }




                string bankname = "HATTON NATIONAL BANK";
                string accountHolder = "RAVIKUMAR";
                int accountNumber = 09678542;
                double accountbalance = 9565.75;
                int deposit;
                int withdrawl;



                while (true)
                {
                    Console.WriteLine("******* menu ******* ");
                    Console.WriteLine("1. ACCOUNT DEATAILS ");
                    Console.WriteLine("2. BALANCE ");
                    Console.WriteLine("3. DEPOSIT MONEY ");
                    Console.WriteLine("4. WIYHDRAW MONEY ");
                    Console.WriteLine("5. EXIT ");

                    Console.WriteLine("Enter your choise (1-5): ");
                    int choise1 = int.Parse(Console.ReadLine());


                    switch (choise1)
                    {
                        case 1:

                            Console.WriteLine($"ACCOUNT HOLDER : {accountHolder}");
                            Console.WriteLine($"ACCOUNT NUMBER : {accountNumber}");
                            Console.WriteLine($"CURRENT BALANCE : {accountbalance}");
                            break;

                        case 2:
                            Console.WriteLine($"CURRENT BALANCE : ${accountbalance:F2} ");
                            break;

                        case 3:
                            Console.WriteLine("Enter amount to deposit : $ ");
                            deposit = int.Parse(Console.ReadLine());

                            if (deposit > 0)
                            {
                                accountbalance += deposit;
                                Console.WriteLine("valid amount");
                                Console.WriteLine($"update balance : {accountbalance}");
                            }
                            else
                            {
                                Console.WriteLine("Amount must be higer than 0");
                            }
                            break;

                        case 4:
                            Console.WriteLine("Enter amount to withdraw : $ ");
                            withdrawl = int.Parse(Console.ReadLine());

                            if (withdrawl > 0)
                            {
                                Console.WriteLine("valid amount");
                            }
                            else
                            {
                                Console.WriteLine("Amount must be higer than 0");
                            }


                            if (withdrawl <= accountbalance)
                            {
                                accountbalance -= withdrawl;
                                Console.WriteLine("succesful");
                                Console.WriteLine($"remaining balance : {accountbalance}");
                            }
                            else
                            {
                                Console.WriteLine("invalid amount");
                            }
                            break;

                        case 5:
                            Console.WriteLine("Thank you ! EXIT ");
                            break;

                        default:
                            Console.WriteLine("! invalid choise ! please enter 1-5 ");
                            break;
                    }
                    Console.Clear();

                }
            }
        }
    }

    class bankaccount
    {
        public string bankname = "HATTON NATIONAL BANK";
        public string accountHolder = "RAVIKUMAR";
        public int accountNumber = 09678542;
        public double accountbalance = 9565.75;
        public int deposit;
        public int withdrawl;

        List<string> transactions = new List<string>();

        double balance = 1000;

        int Deposit(int amount)
        {
            balance += amount;
            transactions.Add($"Deposited {amount}, Balance: {balance}");
            return 5;
        }

        void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                transactions.Add($"Withdrew {amount}, Balance: {balance}");
            }
        }



        void ShowTransactions()
        {
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            foreach (var t in transactions)
            {
                Console.WriteLine(t);
            }
        }



        public void Deposit(double balance)
        {
            if (deposit > 0)
            {
                balance += deposit;

                Console.WriteLine("Valid amount");
                Console.WriteLine($"Updated balance: {balance}");
            }
            else
            {
                Console.WriteLine("Amount must be higher than 0");
            }


        }

        //public void Withdrawl(double balance)
        //{
        //    if (withdrawl > 0)
        //    {
        //        balance += withdrawl;

        //        Console.WriteLine("Valid amount");
        //        Console.WriteLine($"Updated balance: {balance}");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Amount must be higher than 0");
        //    }
        //}

        public bool Withdrawl(double balance)
        {
            if (withdrawl > 0)
            {
                balance += withdrawl;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}






