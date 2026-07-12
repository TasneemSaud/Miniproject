namespace Mini_project1;

class Program
{
    static void Main(string[] args)
    {
        
        Console.Write("Enter customer name: ");
        string customerName = Console.ReadLine();

        Console.Write("Enter account number: ");
        int accountNumber = Convert.ToInt32(Console.ReadLine());

        if (AccountNumbers.Contains(AccountNumber))
        {
            Console.WriteLine("Error: Account number already exists.");
        }
        else
        {
            Console.Write("Enter initial deposit amount: ");
            double balance = Convert.ToDouble(Console.ReadLine());

            if (balance < 0)
            {
                Console.WriteLine("Error: Deposit amount cannot be negative.");
            }
            if
            {
                customerNames.Add(customerName);
                accountNumbers.Add(accountNumber);
                balances.Add(balance);

                Console.WriteLine("Account created successfully!");
                Console.WriteLine("Name: " + customerName);
                Console.WriteLine("Account Number: " + accountNumber);
                Console.WriteLine("Balance: " + balance);
            }
            Console.Write("Enter account number: ");
            int accountNumber = Convert.ToInt32(Console.ReadLine());

            int index = accountNumbers.IndexOf(accountNumber);

            if (index == -1)
            {
                Console.WriteLine("Error: Account not found.");
            }
            else
            {
                Console.Write("Enter deposit amount: ");

                if (depositAmount >= 0)
                {
                    Console.WriteLine("Error: Deposit amount must be positive.");
                }
                else
                {
                    balances[index] = balances[index] + depositAmount;
                }
                
                Console.Write("Enter account number: ");
                int accountNumber = Convert.ToInt32(Console.ReadLine());

                int index = accountNumbers.IndexOf(accountNumber);

                if (index == -1)
                {
                    Console.WriteLine("Error: Account not found.");
                }
                else
                {
                    Console.Write("Enter withdrawal amount: ");
                    double withdrawAmount = Convert.ToDouble(Console.ReadLine());

                    if (withdrawAmount <= 0)
                    {
                        Console.WriteLine("Error: Withdrawal amount must be positive.");
                    }
                    else if (withdrawAmount > balances[index])
                    {
                        Console.WriteLine("Error: Insufficient balance.");
                    }
                    else
                    {
                        balances[index] = balances[index] - withdrawAmount;

                        Console.WriteLine("Withdrawal successful!");
                      
                    }
                }
            }
    
    
