namespace ATMApp.Services
{
    public static class BankingServices
    {
        // Store the last transaction amount
        private static double _lastTransactionAmount = 0;

        // Option 1: Pass-by-value
        public static double GetBalance(double balance)
        {
            return balance;
        }

        // Option 2: ref (Deposit)
        public static bool Deposit(ref double balance, double amount)
        {
            if (amount <= 0)
            {
                return false; // Invalid deposit
            }

            balance += amount;            // Update balance
            _lastTransactionAmount = amount; // Store last transaction
            return true;                  // Deposit successful
        }

        // Option 3: ref + out (Withdraw)
        public static void Withdraw(
            ref double balance,
            double amount,
            out bool isSuccessful)
        {
            isSuccessful = false;

            if (amount <= 0)
            {
                return; // Invalid amount
            }

            if (amount > balance)
            {
                return; // Insufficient balance
            }

            balance -= amount;            // Deduct from balance
            _lastTransactionAmount = amount; // Store last transaction
            isSuccessful = true;          // Withdrawal successful
        }

        // Additional: Mini Statement (Pass-by-value)
        public static (double currentBalance, double lastTransaction) GetMiniStatement(double balance)
        {
            return (balance, _lastTransactionAmount);
        }
    }
}
