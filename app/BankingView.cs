using ATMApp.Services;

namespace ATMApp.View
{
    public static class BankingView
{
    public static void Run()
    {
        Console.WriteLine("=== Simple ATM System ===");

        double balance = 1000;
        double lastAmount = 0;

        while (true)
        {
            // ATM Menu
            Console.WriteLine("\n1. Check Balance");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Print Mini Statement");
            Console.WriteLine("5. Exit");
            Console.Write("Enter option: ");

            if (!int.TryParse(Console.ReadLine(), out int option))
            {
                Console.WriteLine("Invalid input, please enter 1-5.");
                continue;
            }

            switch (option)
            {
                case 1: // Check Balance
                    Console.WriteLine($"Current Balance: {BankingServices.GetBalance(balance)}");
                    break;

                case 2: // Deposit Money
                    Console.Write("Enter amount to deposit: ");
                    if (double.TryParse(Console.ReadLine(), out double depositAmount) && depositAmount > 0)
                    {
                        BankingServices.Deposit(ref balance, depositAmount);
                        lastAmount = depositAmount;

                        Console.WriteLine("Deposit successful.");
                        Console.WriteLine($"Updated Balance: {balance}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid deposit amount. Please enter a positive value.");
                        continue;
                    }
                    break;

                case 3: // Withdraw Money
                    Console.Write("Enter amount to withdraw: ");
                    if (double.TryParse(Console.ReadLine(), out double withdrawAmount) && withdrawAmount > 0)
                    {
                        bool isSuccessful;
                        BankingServices.Withdraw(ref balance, withdrawAmount, out isSuccessful);

                        if (isSuccessful)
                        {
                            lastAmount = -withdrawAmount;
                            Console.WriteLine("Withdrawal successful.");
                            Console.WriteLine($"Updated Balance: {balance}");
                        }
                        else
                        {
                            Console.WriteLine("Withdrawal failed. Insufficient balance.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid withdrawal amount. Please enter a positive value.");
                        continue;
                    }
                    break;

                case 4: // Print Mini Statement
                    Console.WriteLine("\n--- Mini Statement ---");
                    Console.WriteLine($"Current Balance: {BankingServices.GetBalance(balance)}");
                    Console.WriteLine($"Last Transaction Amount: {lastAmount}");
                    break;

                case 5: // Exit
                    Console.WriteLine("Thank you for using the ATM. Goodbye!");
                    return; 

                default:
                    Console.WriteLine("Invalid option selected. Please try again.");
                    break;
            }
        }
    }
}
}
