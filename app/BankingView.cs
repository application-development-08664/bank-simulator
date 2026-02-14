using System;
using ATMApp.Services;

namespace ATMApp.View
{
    public static class BankingView
    {
        public static void Run()
        {
            string studentName = "Francis Justin B. Ingalls";
            double balance = 1000.00;

            Console.WriteLine(studentName);
            Console.WriteLine("=== Simple ATM System ===");
            Console.WriteLine($"Initial Balance: ₱{balance:F2}");

            while (true)
            {
                Console.WriteLine("\n1: Check Balance");
                Console.WriteLine("2: Deposit Money");
                Console.WriteLine("3: Withdraw Money");
                Console.WriteLine("4: Print Mini Statement");
                Console.WriteLine("5: Exit");

                Console.Write("\nSelect an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        double currentBalance = BankingServices.GetBalance(balance);
                        Console.WriteLine($"Current Balance: ₱{currentBalance:F2}");
                        break;

                    case "2":
                        Console.Write("Enter amount to deposit: ");
                        if (!double.TryParse(Console.ReadLine(), out double depositAmount))
                        {
                            Console.WriteLine("Invalid deposit amount. Please enter a positive value.");
                            continue;
                        }

                        if (BankingServices.Deposit(ref balance, depositAmount))
                        {
                            Console.WriteLine("Deposit successful.");
                            Console.WriteLine($"Updated Balance: ₱{balance:F2}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid deposit amount. Please enter a positive value.");
                            continue;
                        }
                        break;

                    case "3":
                        Console.Write("Enter amount to withdraw: ");
                        if (!double.TryParse(Console.ReadLine(), out double withdrawAmount))
                        {
                            Console.WriteLine("Invalid withdrawal amount. Please enter a positive value.");
                            continue;
                        }

                        BankingServices.Withdraw(ref balance, withdrawAmount, out bool success);

                        if (success)
                        {
                            Console.WriteLine("Withdrawal successful.");
                            Console.WriteLine($"Updated Balance: ₱{balance:F2}");
                        }
                        else if (withdrawAmount > balance)
                        {
                            Console.WriteLine("Withdrawal failed. Insufficient balance.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid withdrawal amount. Please enter a positive value.");
                            continue;
                        }
                        break;

                    case "4":
                        var statement = BankingServices.GetMiniStatement(balance);
                        Console.WriteLine("--- Mini Statement ---");
                        Console.WriteLine($"Current Balance: ₱{statement.currentBalance:F2}");
                        Console.WriteLine($"Last Transaction Amount: ₱{statement.lastTransaction:F2}");
                        break;

                    case "5":
                        Console.WriteLine("Thank you for using the ATM. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option selected. Please try again.");
                        continue;
                }

                if (choice == "5")
                    break;
            }
        }
    }
}

