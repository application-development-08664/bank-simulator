class BankingServices
{
    private double balance = 1000.00;
    private List<string> transactions = new List<string>();

    public double GetBalance()
    {
        return balance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            transactions.Add("Deposited: ₱" + amount.ToString("F2"));
            Console.WriteLine("Deposit successful.");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            transactions.Add("Withdrawn: ₱" + amount.ToString("F2"));
            Console.WriteLine("Withdrawal successful.");
        }
        else
        {
            Console.WriteLine("Insufficient balance or invalid amount.");
        }
    }

    public List<string> GetTransactions()
    {
        return transactions;
    }
}
