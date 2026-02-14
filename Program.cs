using System;

public class BankingService {
    private double balance = 1000.00;
    private double lastTransaction = 0.00;

    public double CheckBalance(){
        return balance;
    }

    public void Deposit(double amountToDeposit){
        if (amountToDeposit > 0){
            balance += amountToDeposit;
            lastTransaction = amountToDeposit;
        } else {
            Console.WriteLine("Invalid deposit amount. Please enter a positive value.");
        }
    }

    public void Withdraw(double amountToWithdraw, out bool withdrawalStatus){
        withdrawalStatus = false;
        if (amountToWithdraw <= 0){
            Console.WriteLine("Invalid withdrawal amount. Please enter a positive value.");
        }
        if (amountToWithdraw <= balance){
            balance -= amountToWithdraw;
            lastTransaction = -amountToWithdraw;
            withdrawalStatus = true;
        } else {
            Console.WriteLine("Withdrawal Failed. Insufficient Balance");
        }
    }

    public void PrintMiniStatement(){
        Console.WriteLine("--- Mini Statement ---");
        Console.WriteLine($"Current Balance: P{balance:F2}");
        Console.WriteLine($"Last Transaction Amount: P{lastTransaction:F2}");
    }
}

public class BankingView {
    public void DisplayMenu(){
        Console.WriteLine("Zashkie Jake P. Bontia");
        Console.WriteLine("=== Simple ATM System ===");
        Console.WriteLine("1: Check Balance");
        Console.WriteLine("2: Deposit Money");
        Console.WriteLine("3: Withdraw Money");
        Console.WriteLine("4: Print Mini Statement");
        Console.WriteLine("5: Exit");
    }

    public void DisplayBalance(double balance) {
        Console.WriteLine($"Current Balance: P{balance:F2}");
    }

    public double GetDepositAmount(){
        Console.WriteLine("Enter Amount Deposit: ");
        return Convert.ToDouble(Console.ReadLine());
    }

    public double GetWithdrawAmount(){
        Console.WriteLine("Enter Amount Withdraw: P");
        return Convert.ToDouble(Console.ReadLine());
    }

    public void DisplayDepositMessage(double balance){
        Console.WriteLine($"Deposit Successful!");
        Console.WriteLine($"Updated Balance: P{balance:F2}");
    }

    public void DisplayInvalidOption(){
        Console.WriteLine("Invalid option selected. Please try again.");
    }

    public void DisplayExitMessage(){
        Console.WriteLine("Thank you for using the ATM. Goodbye!");
    }

    public void DisplayWithdrawalMessage(double balance)
    {
        Console.WriteLine("Withdrawal Successful!");
        Console.WriteLine($"Updated Balance: P{balance:F2}");
    }
}

class Program{
    static void Main(string[] args){
        BankingService bankingService = new BankingService();
        BankingView bankingView = new BankingView();
        bool withdrawalStatus;

        while (true){
            bankingView.DisplayMenu();
            Console.WriteLine("Please Select an Option: ");
            int option = Convert.ToInt32(Console.ReadLine());

            switch(option){
                case 1:
                    bankingView.DisplayBalance(bankingService.CheckBalance());
                    break;
                case 2:
                    double depositAmount = bankingView.GetDepositAmount();
                    bankingService.Deposit(depositAmount);
                    bankingView.DisplayDepositMessage(bankingService.CheckBalance());
                    break;
                case 3:
                    double withdrawAmount = bankingView.GetWithdrawAmount();
                    bankingService.Withdraw(withdrawAmount, out withdrawalStatus);
                    if (withdrawalStatus){
                        bankingView.DisplayWithdrawalMessage(bankingService.CheckBalance());
                    }
                    break;
                case 4:
                    bankingService.PrintMiniStatement();
                    break;
                case 5:
                    bankingView.DisplayExitMessage();
                    return;
                case 6:
                    bankingView.DisplayInvalidOption();
                    break;
            }
        }
    }
}
