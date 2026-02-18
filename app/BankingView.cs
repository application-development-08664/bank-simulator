class BankingView
{
    private BankingServices services = new BankingServices();

    public void Start()
    {
        Console.WriteLine("Stephen Abueva");
        Console.WriteLine("=== Simple ATM System ===\n");
        Console.WriteLine("Starting Balance: ₱" + services.GetBalance().ToString("F2"));

        int choice = 0;

        while (choice != 5)
        {
            ShowMenu();
            Console.Write("Select an option: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Current Balance: ₱" + services.GetBalance().ToString("F2"));
                    break;

                case 2:
                    Console.Write("Enter deposit amount: ");
                    if (double.TryParse(Console.ReadLine(), out double deposit))
                        services.Deposit(deposit);
                    break;

                case 3:
                    Console.Write("Enter withdrawal amount: ");
                    if (double.TryParse(Console.ReadLine(), out double withdraw))
                        services.Withdraw(withdraw);
                    break;

                case 4:
                    ShowMiniStatement();
                    break;

                case 5:
                    Console.WriteLine("Thank you for using the ATM.");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine("\nATM Menu");
        Console.WriteLine("1: Check Balance");
        Console.WriteLine("2: Deposit Money");
        Console.WriteLine("3: Withdraw Money");
        Console.WriteLine("4: Print Mini Statement");
        Console.WriteLine("5: Exit");
    }

    private void ShowMiniStatement()
    {
        List<string> transactions = services.GetTransactions();

        Console.WriteLine("\n--- Mini Statement ---");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions yet.");
        }
        else
        {
            foreach (string t in transactions)
            {
                Console.WriteLine(t);
            }
        }
    }
}
